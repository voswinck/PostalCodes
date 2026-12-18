using System.Data;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class SqlServerCountryDatabaseRouter
{
    private readonly string _controlConnectionString;

    public SqlServerCountryDatabaseRouter(string controlConnectionString)
    {
        if (string.IsNullOrWhiteSpace(controlConnectionString))
            throw new ArgumentException(
                "A SQL Server control connection string is required.",
                nameof(controlConnectionString));
        _controlConnectionString = controlConnectionString;
    }

    public async Task<string> EnsureCountryDatabaseAsync(
        string countryIso,
        CancellationToken cancellationToken)
    {
        var database = DatabaseNameForCountry(countryIso);
        var master = ConnectionForDatabase("master");
        await using (var connection = new SqlConnection(master))
        {
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(
                $"""
                 IF DB_ID(N'{database}') IS NULL
                     EXEC(N'CREATE DATABASE [{database}]');
                 """,
                connection)
            {
                CommandTimeout = 180
            };
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        var countryConnection = ConnectionForDatabase(database);
        await using (var repository =
                     new SqlServerIngestionRepository(countryConnection))
        {
            await repository.InitializeAsync(cancellationToken);
        }
        await OptimizeCountrySchemaAsync(
            countryConnection, countryIso.ToUpperInvariant(), cancellationToken);

        await EnsureControlSchemaAsync(cancellationToken);
        await using (var connection = new SqlConnection(_controlConnectionString))
        {
            await connection.OpenAsync(cancellationToken);
            await using var register = new SqlCommand(
                """
                MERGE ingest.CountryDatabase AS target
                USING (SELECT @CountryIso, @DatabaseName) AS source(CountryIso, DatabaseName)
                ON target.CountryIso = source.CountryIso
                WHEN MATCHED THEN UPDATE SET
                    DatabaseName = source.DatabaseName,
                    IsActive = 1,
                    UpdatedAtUtc = SYSUTCDATETIME()
                WHEN NOT MATCHED THEN INSERT (CountryIso, DatabaseName, IsActive)
                    VALUES (source.CountryIso, source.DatabaseName, 1);
                """,
                connection);
            register.Parameters.Add("@CountryIso", SqlDbType.Char, 2).Value =
                countryIso.ToUpperInvariant();
            register.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128).Value =
                database;
            await register.ExecuteNonQueryAsync(cancellationToken);
        }

        return countryConnection;
    }

    public async Task RebuildGlobalViewAsync(CancellationToken cancellationToken)
    {
        await EnsureControlSchemaAsync(cancellationToken);
        string[] databases;
        await using (var connection = new SqlConnection(_controlConnectionString))
        {
            await connection.OpenAsync(cancellationToken);
            await using var read = new SqlCommand(
                """
                SELECT DatabaseName
                FROM ingest.CountryDatabase
                WHERE IsActive = 1
                ORDER BY CountryIso;
                """,
                connection);
            var names = new List<string>();
            await using var reader = await read.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                names.Add(reader.GetString(0));
            databases = names.ToArray();
        }

        await using (var connection = new SqlConnection(_controlConnectionString))
        {
            await connection.OpenAsync(cancellationToken);
            var union = databases.Length == 0
                ? """
                  SELECT TOP (0) *
                  FROM geo.vwPostalCode
                  """
                : string.Join(
                    "\nUNION ALL\n",
                    databases.Select(database =>
                        $"SELECT * FROM [{database.Replace("]", "]]")}].geo.vwPostalCode"));
            await using var create = new SqlCommand(
                """
                IF OBJECT_ID(N'geo.vwGlobalPostalCode', N'V') IS NULL
                    EXEC(N'CREATE VIEW geo.vwGlobalPostalCode AS SELECT 1 AS Placeholder;');
                """,
                connection);
            await create.ExecuteNonQueryAsync(cancellationToken);
            await using var alter = new SqlCommand(
                $"ALTER VIEW geo.vwGlobalPostalCode AS\n{union};",
                connection)
            {
                CommandTimeout = 600
            };
            await alter.ExecuteNonQueryAsync(cancellationToken);
        }
    }

        private static async Task OptimizeCountrySchemaAsync(
            string connectionString,
            string countryIso,
            CancellationToken cancellationToken)
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            var drop = new List<string>();
            drop.Add("U:ingest.CountryDatabase");
            if (countryIso != "GB")
            {
                drop.AddRange(
                [
                    "V:geo.vwGbLocalityEnrichment",
                    "V:telephony.vwUkPostalAreaCodeEstimate",
                    "U:telephony.UkTelephoneDirectoryEntry",
                    "U:geo.GbLicensedLocalityScope",
                    "U:geo.GbWikipediaPostcodeArea",
                    "U:stats.GbWikipediaPlace",
                    "U:geo.RoyalMailPostcodeCity",
                    "U:geo.DoogalPostcodeEnrichment",
                    "U:geo.DoogalPostcodeSnapshot",
                    "U:geo.DoogalPostcodeCity"
                ]);
            }
            if (countryIso != "DE")
            {
                drop.AddRange(
                [
                    "U:geo.PostalCodesNetEnrichment",
                    "U:geo.PlzPostleitzahlCity",
                    "U:geo.WikipediaEnclaveEnrichment"
                ]);
            }
            if (countryIso != "IE")
            {
                drop.AddRange(
                [
                    "V:stats.vwIrishTownPostalPointMatch",
                    "V:stats.vwIrishPostalTownCoverage",
                    "V:geo.vwIrishWikipediaRoutingTown",
                    "U:stats.IrishTownPostalPointMatch",
                    "U:stats.IrishTownBoundary",
                    "U:geo.IrishWikipediaRoutingCounty",
                    "U:geo.IrishWikipediaRoutingTown"
                ]);
            }

            await DropObjectsAsync(connection, drop, cancellationToken);
            await RecreateGenericPostalViewAsync(
                connection, countryIso, cancellationToken);
            await DropObjectsAsync(connection, drop, cancellationToken);
    }

    private static async Task DropObjectsAsync(
            SqlConnection connection,
            IReadOnlyCollection<string> entries,
            CancellationToken cancellationToken)
    {
            foreach (var entry in entries)
            {
                var objectType = entry[..1];
                var objectName = entry[2..];
                await using var command = new SqlCommand(
                    $"""
                     IF OBJECT_ID(N'{objectName}', N'{objectType}') IS NOT NULL
                         DROP {(objectType == "V" ? "VIEW" : "TABLE")} {objectName};
                     """,
                    connection)
                {
                    CommandTimeout = 180
                };
                try
                {
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }
                catch (SqlException exception)
                    when (exception.Number is 3729 or 3730)
                {
                    // The owning country view still depends on the object.
                }
            }
        }

        private static async Task RecreateGenericPostalViewAsync(
            SqlConnection connection,
                string countryIso,
            CancellationToken cancellationToken)
        {
            await using (var create = new SqlCommand(
                """
                IF OBJECT_ID(N'geo.vwPostalCode', N'V') IS NULL
                    EXEC(N'CREATE VIEW geo.vwPostalCode AS SELECT 1 AS Placeholder;');
                """,
                connection))
            {
                await create.ExecuteNonQueryAsync(cancellationToken);
            }
            await using var command = new SqlCommand(
                PostalViewSql(countryIso), connection)
            {
                CommandTimeout = 600
            };
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        private const string GenericPostalViewSql = """
            ALTER VIEW geo.vwPostalCode
            AS
            WITH validPostalObservations AS
            (
                SELECT observation.*
                FROM geo.PostalCodeObservation AS observation
                WHERE NOT EXISTS
                (
                    SELECT 1 FROM geo.PostalObservationExclusion AS exclusion
                    WHERE exclusion.SourceId = observation.SourceId
                      AND exclusion.SourceRecordKey = observation.SourceRecordKey
                )
            ),
            postalKeys AS
            (
                -- Normalize Luxembourg's optional source country prefix into its four-digit key.
                SELECT CountryIso,
                       CASE WHEN CountryIso = N'LU'
                                 AND PostalCodeNormalized LIKE N'L[0-9][0-9][0-9][0-9]'
                            THEN SUBSTRING(PostalCodeNormalized, 2, 4)
                            ELSE PostalCodeNormalized
                       END AS PostalCodeNormalized
                FROM validPostalObservations
                WHERE
                    (CountryIso NOT IN
                        (N'FR', N'MC', N'GP', N'MQ', N'GF', N'RE', N'PM',
                         N'YT', N'BL', N'MF', N'WF', N'PF', N'NC')
                     OR PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'CA' OR PostalCodeNormalized LIKE
                       N'[ABCEGHJKLMNPRSTVXY][0-9][ABCEGHJKLMNPRSTVWXYZ][0-9][ABCEGHJKLMNPRSTVWXYZ][0-9]')
                  AND (CountryIso <> N'LU' OR
                       PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9]'
                       OR PostalCodeNormalized LIKE N'L[0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'MD' OR
                       PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9]'
                       OR PostalCodeNormalized LIKE N'MD[0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'NL' OR
                       PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9]'
                       OR PostalCodeNormalized LIKE
                          N'[0-9][0-9][0-9][0-9][A-Z][A-Z]')
                  AND (CountryIso NOT IN (N'DK', N'NO') OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9][0-9]')
                  AND (CountryIso NOT IN (N'AL', N'AM') OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE
                       N'[0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'MA' OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE
                       N'[0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'AD' OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE
                       N'AD[0-9][0-9][0-9]')
                  AND (CountryIso <> N'EC' OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE
                       N'[0-9][0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'MM'
                       OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE N'[0-9][0-9][0-9][0-9][0-9]'
                       OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE N'[0-9][0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso NOT IN (N'BG', N'ZA', N'CH', N'AU', N'HU', N'ET', N'CV')
                       OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'MG' OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9]')
                  AND (CountryIso <> N'PT' OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'JP' OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'SG' OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso NOT IN
                       (N'RO', N'IN', N'RU', N'CO', N'BY', N'CN', N'KZ', N'PY')
                       OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso NOT IN
                       (N'KR', N'MX', N'PL', N'SE', N'ID', N'EE',
                        N'IT', N'SK', N'TR', N'MY', N'FI', N'DZ', N'BT')
                       OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'ID' OR PostalCodeNormalized LIKE
                       N'[1-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'NG'
                       OR PostalCodeNormalized LIKE N'[1-9][0-9][0-9][0-9][0-9][0-9]'
                       OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE
                          N'[A-Z][A-Z][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9]')
                  AND (CountryIso NOT IN (N'UA', N'ES', N'DE')
                       OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'BR' OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'US' OR
                       PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9][0-9]'
                       OR PostalCodeNormalized LIKE
                       N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
                  AND (CountryIso <> N'AR' OR
                       PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9]'
                       OR PostalCodeNormalized LIKE N'[A-Z][0-9][0-9][0-9][0-9]'
                       OR PostalCodeNormalized LIKE
                       N'[A-Z][0-9][0-9][0-9][0-9][A-Z][A-Z][A-Z]')
                GROUP BY CountryIso,
                         CASE WHEN CountryIso = N'LU'
                                   AND PostalCodeNormalized LIKE N'L[0-9][0-9][0-9][0-9]'
                              THEN SUBSTRING(PostalCodeNormalized, 2, 4)
                              ELSE PostalCodeNormalized
                         END
            ),
            observations AS
            (
                SELECT
                    observation.*,
                    postalKey.CountryIso AS KeyCountryIso
                FROM postalKeys AS postalKey
                CROSS APPLY
                (
                    SELECT TOP (1) alternative.ObservationId
                    FROM validPostalObservations AS alternative
                    INNER JOIN ingest.DataSource AS source
                        ON source.SourceId = alternative.SourceId
                    WHERE alternative.CountryIso = postalKey.CountryIso
                      AND (alternative.PostalCodeNormalized = postalKey.PostalCodeNormalized
                           OR (postalKey.CountryIso = N'LU'
                               AND alternative.PostalCodeNormalized =
                                   CONCAT(N'L', postalKey.PostalCodeNormalized)))
                      AND source.IsActive = 1
                    ORDER BY source.Priority,
                             alternative.CoordinateAddressCount DESC,
                             alternative.RetrievedAtUtc DESC,
                             alternative.City,
                             alternative.ObservationId
                ) AS winner
                INNER JOIN validPostalObservations AS observation
                    ON observation.ObservationId = winner.ObservationId
            )
            SELECT
                observation.ObservationId,
                observation.KeyCountryIso AS CountryIso,
                CAST(canonicalState.StateIso AS nvarchar(23)) AS StateIso,
                ISNULL(CAST(CASE WHEN observation.KeyCountryIso = N'LU'
                          THEN CASE WHEN LEFT(observation.PostalCodeNormalized, 1) = N'L'
                                    THEN SUBSTRING(observation.PostalCodeNormalized, 2, 4)
                                    ELSE observation.PostalCodeNormalized
                               END
                          ELSE observation.PostalCode
                     END AS nvarchar(40)), observation.PostalCode) AS PostalCode,
                CAST(CASE
                    WHEN primaryCity.MatchMethod = N'reviewed-entity-locality'
                    THEN primaryCity.City
                    WHEN observation.KeyCountryIso = N'PT'
                     AND NULLIF(LTRIM(RTRIM(observation.City)), N'') IS NOT NULL
                    THEN observation.City
                    WHEN observation.KeyCountryIso IN
                        (N'FR', N'MC', N'GP', N'MQ', N'GF', N'RE', N'PM',
                         N'YT', N'BL', N'MF', N'WF', N'PF', N'NC')
                     AND observation.City LIKE N'%CEDEX%'
                    THEN observation.City
                    ELSE COALESCE(primaryCity.City, resolution.City, observation.City)
                END AS nvarchar(200)) AS City,
                CAST(COALESCE(observation.SuburbOrAddress,
                    CASE WHEN primaryCity.MatchMethod = N'reviewed-entity-locality'
                               AND primaryCity.ObservationId = observation.ObservationId
                               AND COALESCE(primaryCity.SuppressSourceCityAsAddress, N'false') <> N'true'
                               AND observation.City <> primaryCity.City
                         THEN observation.City END) AS nvarchar(500)) AS [Suburb/Address],
                COALESCE(resolution.Latitude, observation.Latitude) AS Latitude,
                COALESCE(resolution.Longitude, observation.Longitude) AS Longitude,
                observation.Hasc,
                observation.HascRegionName,
                CAST(CASE WHEN primaryCity.MatchMethod = N'reviewed-entity-locality'
                          THEN primaryCity.StatKey
                          ELSE COALESCE(primaryCity.StatKey, observation.StatKey) END
                    AS nvarchar(100)) AS StatKey,
                CASE WHEN primaryCity.MatchMethod = N'reviewed-entity-locality'
                           AND primaryCity.UseObservationPopulation = N'true'
                     THEN observation.Population
                     WHEN primaryCity.MatchMethod = N'reviewed-entity-locality'
                     THEN primaryCity.Population
                     ELSE COALESCE(primaryCity.Population, observation.Population) END AS Population,
                CASE WHEN primaryCity.UseObservationPopulation = N'true'
                     THEN NULL ELSE primaryCity.PopulationYear END AS PopulationYear,
                CAST(CASE WHEN primaryCity.UseObservationPopulation = N'true'
                          THEN N'reviewed locality (source observation)'
                          ELSE primaryCity.PopulationGeography END AS nvarchar(200)) AS PopulationGeography,
                observation.TimeZone,
                CAST(CASE
                    WHEN primaryCity.MatchMethod = N'reviewed-entity-locality'
                    THEN primaryCity.City
                    WHEN observation.KeyCountryIso = N'PT'
                     AND NULLIF(LTRIM(RTRIM(observation.City)), N'') IS NOT NULL
                    THEN observation.City
                    WHEN observation.KeyCountryIso IN
                        (N'FR', N'MC', N'GP', N'MQ', N'GF', N'RE', N'PM',
                         N'YT', N'BL', N'MF', N'WF', N'PF', N'NC')
                     AND observation.City LIKE N'%CEDEX%'
                    THEN observation.City
                    ELSE COALESCE(primaryCity.City, resolution.City, observation.City)
                END AS nvarchar(200)) AS LeadingCity,
                followUp.FollowUpCities,
                COALESCE(area.CountryCallingCode, observation.CountryCallingCode)
                    AS CountryCallingCode,
                CAST(CASE
                    WHEN COALESCE(area.CountryCallingCode, observation.CountryCallingCode)
                         IS NOT NULL
                     AND COALESCE(area.AreaCode, observation.AreaCode) IS NOT NULL
                    THEN CONCAT(
                        COALESCE(area.CountryCallingCode, observation.CountryCallingCode),
                        ' ',
                        COALESCE(area.AreaCode, observation.AreaCode))
                    ELSE COALESCE(
                        area.AreaCode, observation.AreaCode,
                        observation.CountryCallingCode, area.CountryCallingCode)
                END AS nvarchar(61)) AS InternationalAreaCode,
                COALESCE(area.AreaCode, observation.AreaCode) AS AreaCode,
                observation.CoordinateAccuracy,
                COALESCE(resolution.SourceId, observation.CoordinateSource)
                    AS CoordinateSource,
                observation.CoordinateAddressCount,
                observation.SourceId,
                observation.SourceUrl,
                observation.RetrievedAtUtc,
                CAST(primaryCity.StatKeyYear AS int) AS StatKeyYear,
                CAST(primaryCity.StatKeySourceUrl AS nvarchar(2048)) AS StatKeySourceUrl,
                CAST(CASE WHEN observation.SuburbOrAddress IS NULL
                                AND primaryCity.MatchMethod = N'reviewed-entity-locality'
                                AND primaryCity.ObservationId = observation.ObservationId
                                AND COALESCE(primaryCity.SuppressSourceCityAsAddress, N'false') <> N'true'
                                AND observation.City <> primaryCity.City
                          THEN observation.SourceUrl END AS nvarchar(2048)) AS AddressSourceUrl,
                CAST(CASE WHEN primaryCity.UseObservationPopulation = N'true'
                          THEN observation.SourceUrl ELSE primaryCity.PopulationSourceUrl END AS nvarchar(2048))
                    AS PopulationSourceUrl
            FROM observations AS observation
            OUTER APPLY
            (
                SELECT TOP (1)
                    candidate.City, candidate.StateIso, candidate.Latitude,
                    candidate.Longitude, candidate.SourceId
                FROM geo.PostalCodeResolution AS candidate
                WHERE candidate.CountryIso = observation.KeyCountryIso
                  AND candidate.PostalCodeNormalized = observation.PostalCodeNormalized
                  AND candidate.SourceId <> N'ign-ar-provincia'
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM geo.PostalObservationExclusion AS exclusion
                      INNER JOIN geo.PostalCodeObservation AS excludedObservation
                          ON excludedObservation.SourceId = exclusion.SourceId
                         AND excludedObservation.SourceRecordKey = exclusion.SourceRecordKey
                      WHERE excludedObservation.CountryIso = candidate.CountryIso
                        AND excludedObservation.PostalCodeNormalized = candidate.PostalCodeNormalized
                        AND excludedObservation.SourceId = candidate.SourceId
                        AND excludedObservation.SourceUrl = candidate.SourceUrl
                  )
                ORDER BY candidate.PrecisionScore DESC,
                         candidate.RetrievedAtUtc DESC, candidate.ResolutionId DESC
            ) AS resolution
            OUTER APPLY
            (
                SELECT TOP (1) boundary.StateIso
                FROM geo.PostalCodeResolution AS boundary
                WHERE boundary.CountryIso = observation.KeyCountryIso
                  AND boundary.PostalCodeNormalized =
                      observation.PostalCodeNormalized
                  AND (boundary.SourceId = N'geoboundaries-adm1'
                       OR (boundary.SourceId = N'ign-ar-provincia'
                           AND observation.KeyCountryIso = N'AR'
                           AND EXISTS (SELECT 1 FROM ingest.DataSource AS boundarySource
                                       WHERE boundarySource.SourceId = boundary.SourceId
                                         AND boundarySource.IsActive = 1)
                           AND TRY_CONVERT(bigint, JSON_VALUE(boundary.Evidence, '$.observationId'))
                               = observation.ObservationId
                           AND TRY_CONVERT(decimal(9,6), JSON_VALUE(boundary.Evidence, '$.latitude'))
                               = observation.Latitude
                           AND TRY_CONVERT(decimal(9,6), JSON_VALUE(boundary.Evidence, '$.longitude'))
                               = observation.Longitude))
                  AND NULLIF(LTRIM(RTRIM(boundary.StateIso)), N'') IS NOT NULL
                ORDER BY CASE WHEN boundary.SourceId = N'ign-ar-provincia' THEN 0 ELSE 1 END,
                         boundary.RetrievedAtUtc DESC
            ) AS boundaryState
            OUTER APPLY
            (
                SELECT TOP (1)
                    COALESCE(CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
                                  THEN JSON_VALUE(candidate.Evidence, '$.DisplayLocality') END,
                             place.Name) AS City,
                    place.StateIso, place.StatKey, place.Population,
                    candidate.MatchMethod, candidate.ObservationId,
                    CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
                         THEN JSON_VALUE(candidate.Evidence, '$.StateIso') END AS ReviewedStateIso,
                    CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
                         THEN JSON_VALUE(candidate.Evidence, '$.SuppressState') END AS SuppressState,
                    CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
                         THEN JSON_VALUE(candidate.Evidence, '$.UseObservationPopulation') END AS UseObservationPopulation,
                    CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
                         THEN JSON_VALUE(candidate.Evidence, '$.SuppressSourceCityAsAddress') END AS SuppressSourceCityAsAddress,
                    place.PopulationYear, place.PopulationGeography,
                    place.RetrievedAtUtc,
                    CAST(NULL AS int) AS StatKeyYear,
                    place.SourceUrl AS StatKeySourceUrl,
                    place.SourceUrl AS PopulationSourceUrl
                FROM geo.PostalCityCandidate AS candidate
                INNER JOIN stats.StatisticalPlace AS place
                    ON place.StatisticalPlaceId = candidate.StatisticalPlaceId
                INNER JOIN validPostalObservations AS rankedObservation
                    ON rankedObservation.ObservationId = candidate.ObservationId
                WHERE rankedObservation.CountryIso = observation.KeyCountryIso
                  AND rankedObservation.PostalCodeNormalized = observation.PostalCodeNormalized
                  AND candidate.IsPrimary = 1
                  AND (candidate.MatchMethod <> N'reviewed-entity-locality'
                       OR candidate.ObservationId = observation.ObservationId)
                ORDER BY CASE WHEN candidate.ObservationId = observation.ObservationId
                                    AND candidate.MatchMethod = N'reviewed-entity-locality'
                              THEN 0 ELSE 1 END,
                         candidate.IsPrimary DESC,
                         candidate.CandidateRank, candidate.MatchScore DESC
            ) AS primaryCity
            OUTER APPLY
            (
                SELECT TOP (1) place.StateIso
                FROM geo.PostalCityCandidate AS stateCandidate
                INNER JOIN validPostalObservations AS rankedObservation
                    ON rankedObservation.ObservationId = stateCandidate.ObservationId
                INNER JOIN stats.StatisticalPlace AS place
                    ON place.StatisticalPlaceId = stateCandidate.StatisticalPlaceId
                WHERE rankedObservation.CountryIso = observation.KeyCountryIso
                  AND rankedObservation.PostalCodeNormalized =
                      observation.PostalCodeNormalized
                  AND stateCandidate.IsPrimary = 1
                  AND NULLIF(LTRIM(RTRIM(place.StateIso)), N'') IS NOT NULL
                ORDER BY stateCandidate.CandidateRank,
                         stateCandidate.MatchScore DESC
            ) AS candidateState
            OUTER APPLY
            (
                SELECT TOP (1) alternative.StateIso
                FROM validPostalObservations AS alternative
                INNER JOIN ingest.DataSource AS source
                    ON source.SourceId = alternative.SourceId
                WHERE alternative.CountryIso = observation.KeyCountryIso
                  AND alternative.PostalCodeNormalized = observation.PostalCodeNormalized
                  AND NULLIF(LTRIM(RTRIM(alternative.StateIso)), N'') IS NOT NULL
                  AND source.IsActive = 1
                ORDER BY CASE
                             WHEN alternative.SourceId LIKE N'%municipality%' THEN 0
                             WHEN alternative.SourceId = N'wikidata-postal' THEN 1
                             ELSE 2
                         END,
                         source.Priority,
                         alternative.RetrievedAtUtc DESC,
                         alternative.ObservationId
            ) AS postalState
            OUTER APPLY
            (
                SELECT CASE
                    WHEN observation.KeyCountryIso = N'CA' THEN
                        CASE LEFT(observation.PostalCodeNormalized, 1)
                            WHEN N'A' THEN N'CA-NL'
                            WHEN N'B' THEN N'CA-NS'
                            WHEN N'C' THEN N'CA-PE'
                            WHEN N'E' THEN N'CA-NB'
                            WHEN N'G' THEN N'CA-QC'
                            WHEN N'H' THEN N'CA-QC'
                            WHEN N'J' THEN N'CA-QC'
                            WHEN N'K' THEN N'CA-ON'
                            WHEN N'L' THEN N'CA-ON'
                            WHEN N'M' THEN N'CA-ON'
                            WHEN N'N' THEN N'CA-ON'
                            WHEN N'P' THEN N'CA-ON'
                            WHEN N'R' THEN N'CA-MB'
                            WHEN N'S' THEN N'CA-SK'
                            WHEN N'T' THEN N'CA-AB'
                            WHEN N'V' THEN N'CA-BC'
                            WHEN N'X' THEN CASE
                                WHEN observation.PostalCodeNormalized LIKE N'X0[ABC]%'
                                    THEN N'CA-NU'
                                WHEN observation.PostalCodeNormalized LIKE N'X0[EG]%'
                                  OR observation.PostalCodeNormalized LIKE N'X1A%'
                                    THEN N'CA-NT'
                                ELSE NULL
                            END
                            WHEN N'Y' THEN N'CA-YT'
                            ELSE NULL
                        END
                    ELSE NULL
                END AS StateIso
            ) AS derivedState
            OUTER APPLY
            (
                SELECT CASE
                    WHEN primaryCity.SuppressState = N'true' THEN NULL
                    WHEN primaryCity.ReviewedStateIso IS NOT NULL
                    THEN primaryCity.ReviewedStateIso
                    WHEN observation.KeyCountryIso = N'DE'
                     AND COALESCE(
                         boundaryState.StateIso, derivedState.StateIso, resolution.StateIso, primaryCity.StateIso,
                         candidateState.StateIso, postalState.StateIso,
                         observation.StateIso) IN
                         (N'BW', N'BY', N'BE', N'BB', N'HB', N'HH', N'HE',
                          N'MV', N'NI', N'NW', N'RP', N'SL', N'SN', N'ST',
                          N'SH', N'TH')
                    THEN CONCAT(
                        N'DE-',
                        COALESCE(
                            boundaryState.StateIso, derivedState.StateIso, resolution.StateIso, primaryCity.StateIso,
                            candidateState.StateIso, postalState.StateIso,
                            observation.StateIso))
                    ELSE COALESCE(
                        boundaryState.StateIso, derivedState.StateIso, resolution.StateIso, primaryCity.StateIso,
                        candidateState.StateIso, postalState.StateIso,
                        observation.StateIso)
                END AS StateIso
            ) AS canonicalState
            OUTER APPLY
            (
                SELECT STRING_AGG(
                    CAST(CONCAT(place.Name, N' (rank ', candidate.CandidateRank, N')')
                        AS nvarchar(max)),
                    N' | ')
                    WITHIN GROUP (ORDER BY candidate.CandidateRank) AS FollowUpCities
                FROM geo.PostalCityCandidate AS candidate
                INNER JOIN stats.StatisticalPlace AS place
                    ON place.StatisticalPlaceId = candidate.StatisticalPlaceId
                WHERE candidate.ObservationId = observation.ObservationId
                  AND candidate.CandidateRank > 1
            ) AS followUp
            OUTER APPLY
            (
                SELECT TOP (1) definition.AreaCode, definition.CountryCallingCode
                FROM telephony.PostalAreaCodeAssignment AS assignment
                INNER JOIN telephony.AreaCodeDefinition AS definition
                    ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
                INNER JOIN validPostalObservations AS assignedObservation
                    ON assignedObservation.ObservationId = assignment.ObservationId
                WHERE assignedObservation.CountryIso = observation.KeyCountryIso
                  AND assignedObservation.PostalCodeNormalized =
                      observation.PostalCodeNormalized
                ORDER BY assignment.IsPrimary DESC,
                         COALESCE(assignment.MatchScore, 0) DESC,
                         assignment.CandidateRank,
                         definition.AreaCode
            ) AS area;
            """;

    private static string PostalViewSql(string countryIso)
    {
            if (countryIso == "LU")
            {
                return GenericPostalViewSql
                    .Replace(
                        "ISNULL(CAST(CASE WHEN observation.KeyCountryIso = N'LU'",
                        "CAST(CASE WHEN observation.KeyCountryIso = N'LU'",
                        StringComparison.Ordinal)
                    .Replace(
                        "END AS nvarchar(40)), observation.PostalCode) AS PostalCode,",
                        "END AS nvarchar(40)) AS PostalCode,",
                        StringComparison.Ordinal);
            }
            if (countryIso == "DK")
            {
                return GenericPostalViewSql.Replace(
                    "COALESCE(primaryCity.City, resolution.City, observation.City)",
                    """
                    COALESCE(
                        CASE primaryCity.City
                            WHEN N'Copenhagen' THEN N'København'
                            WHEN N'Copenhagen Municipality' THEN N'Københavns Kommune'
                            WHEN N'Copenhagen K' THEN N'København K'
                            WHEN N'Copenhagen V' THEN N'København V'
                            WHEN N'Copenhagen N' THEN N'København N'
                            WHEN N'Copenhagen S' THEN N'København S'
                            ELSE primaryCity.City
                        END,
                        CASE resolution.City
                            WHEN N'Copenhagen' THEN N'København'
                            WHEN N'Copenhagen Municipality' THEN N'Københavns Kommune'
                            WHEN N'Copenhagen K' THEN N'København K'
                            WHEN N'Copenhagen V' THEN N'København V'
                            WHEN N'Copenhagen N' THEN N'København N'
                            WHEN N'Copenhagen S' THEN N'København S'
                            ELSE resolution.City
                        END,
                        CASE observation.City
                            WHEN N'Copenhagen' THEN N'København'
                            WHEN N'Copenhagen Municipality' THEN N'Københavns Kommune'
                            WHEN N'Copenhagen K' THEN N'København K'
                            WHEN N'Copenhagen V' THEN N'København V'
                            WHEN N'Copenhagen N' THEN N'København N'
                            WHEN N'Copenhagen S' THEN N'København S'
                            ELSE observation.City
                        END)
                    """,
                    StringComparison.Ordinal);
            }
            if (countryIso != "GB") return GenericPostalViewSql;
            var gb = GenericPostalViewSql
                .Replace(
                    "COALESCE(primaryCity.City, resolution.City, observation.City)",
                    "COALESCE(royalMail.City, doogalCity.City, primaryCity.City, "
                    + "resolution.City, observation.City)",
                    StringComparison.Ordinal)
                .Replace(
                    "COALESCE(observation.SuburbOrAddress,",
                    "COALESCE(royalMail.SuburbOrAddress, observation.SuburbOrAddress, doogal.Road,",
                    StringComparison.Ordinal)
                .Replace(
                    "WHEN observation.SuburbOrAddress IS NULL",
                    "WHEN royalMail.SuburbOrAddress IS NULL AND doogal.Road IS NULL "
                    + "AND observation.SuburbOrAddress IS NULL",
                    StringComparison.Ordinal)
                .Replace(
                    "COALESCE(primaryCity.StatKey, observation.StatKey)",
                    "COALESCE(doogal.StatKey, primaryCity.StatKey, observation.StatKey)",
                    StringComparison.Ordinal)
                .Replace(
                    "FROM observations AS observation",
                    """
                    FROM observations AS observation
                    LEFT JOIN geo.RoyalMailPostcodeCity AS royalMail
                      ON royalMail.CountryIso = observation.KeyCountryIso
                     AND royalMail.PostalCodeNormalized = observation.PostalCodeNormalized
                    LEFT JOIN geo.DoogalPostcodeEnrichment AS doogal
                      ON observation.KeyCountryIso = N'GB'
                     AND doogal.PostalCodeNormalized = observation.PostalCodeNormalized
                    LEFT JOIN geo.DoogalPostcodeCity AS doogalCity
                      ON observation.KeyCountryIso = N'GB'
                     AND doogalCity.PostalCodeNormalized = observation.PostalCodeNormalized
                
                    """,
                    StringComparison.Ordinal);
            return gb;
    }

    public async Task FinalizeCountryIndexesAsync(
        string countryIso,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(
            ConnectionForDatabase(DatabaseNameForCountry(countryIso)));
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            IF NOT EXISTS
            (
                SELECT 1 FROM sys.indexes
                WHERE object_id = OBJECT_ID(N'geo.PostalCodeObservation')
                  AND name = N'CX_PostalCodeObservation_Analytics'
            )
                CREATE COLUMNSTORE INDEX CX_PostalCodeObservation_Analytics
                ON geo.PostalCodeObservation
                    (CountryIso, PostalCodeNormalized, SourceId, City, StateIso,
                     Latitude, Longitude, StatKey, Population, RetrievedAtUtc);
            """,
            connection)
        {
            CommandTimeout = 1_800
        };
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public static string DatabaseNameForCountry(string countryIso)
    {
        if (string.IsNullOrWhiteSpace(countryIso)
            || countryIso.Length != 2
            || countryIso.Any(character => !char.IsAsciiLetter(character)))
            throw new ArgumentException(
                "A two-letter ASCII country code is required.",
                nameof(countryIso));
        return $"PostalCodes_{countryIso.ToUpperInvariant()}";
    }

    private string ConnectionForDatabase(string database)
    {
        var builder = new SqlConnectionStringBuilder(_controlConnectionString)
        {
            InitialCatalog = database
        };
        return builder.ConnectionString;
    }

    private async Task EnsureControlSchemaAsync(CancellationToken cancellationToken)
    {
        await using var repository =
            new SqlServerIngestionRepository(_controlConnectionString);
        await repository.InitializeAsync(cancellationToken);
    }
}
