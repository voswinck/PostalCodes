using System.Data;
using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed record GlobalQualityRun(
    string CountryIso,
    int WikidataResolutions,
    int GoogleCandidates,
    int GoogleResolutions,
    string Status);

public sealed class GlobalQualityImprovementService(
    HttpClient httpClient,
    string controlConnectionString)
{
    public const int GoogleCallBudget = 10_000;
    private readonly SqlServerCountryDatabaseRouter _router =
        new(controlConnectionString);

    public async Task<IReadOnlyList<GlobalQualityRun>> RunAsync(
        IReadOnlyCollection<string> requestedCountries,
        int googleMaximumCalls,
        bool skipWikidata,
        CancellationToken cancellationToken)
    {
        if (googleMaximumCalls < 0 || googleMaximumCalls > GoogleCallBudget)
            throw new ArgumentOutOfRangeException(
                nameof(googleMaximumCalls),
                $"Google calls must be between 0 and {GoogleCallBudget:N0}.");
        await EnsureControlQualitySchemaAsync(cancellationToken);
        var countries = await ReadCountriesAsync(requestedCountries, cancellationToken);
        var countryConnections =
            new ConcurrentDictionary<string, string>(
                StringComparer.OrdinalIgnoreCase);
        foreach (var country in countries)
        {
            countryConnections[country.CountryIso] =
                await _router.EnsureCountryDatabaseAsync(
                    country.CountryIso, cancellationToken);
        }
        var apiKey = Environment.GetEnvironmentVariable(
            "GOOGLE_GEOCODING_API_KEY", EnvironmentVariableTarget.User);
        GoogleGlobalGeocodingClient? google = null;
        if (!string.IsNullOrWhiteSpace(apiKey) && googleMaximumCalls > 0)
        {
            google = new GoogleGlobalGeocodingClient(
                httpClient, apiKey, Iso3166SubdivisionResolver.Default);
        }

        var wikidata = new WikidataPostalResolver(httpClient);
        var wikiResults =
            new ConcurrentDictionary<string, WikidataCountryResult>(
                StringComparer.OrdinalIgnoreCase);
        await Parallel.ForEachAsync(
            countries,
            new ParallelOptions
            {
                MaxDegreeOfParallelism = 1,
                CancellationToken = cancellationToken
            },
            async (country, token) =>
        {
            var connection = countryConnections[country.CountryIso];
            int wikiCount = 0;
            string? status = null;
            if (skipWikidata)
            {
                wikiResults[country.CountryIso] =
                    new WikidataCountryResult(connection, 0, null);
                return;
            }
            try
            {
                using var sparqlTimeout =
                    CancellationTokenSource.CreateLinkedTokenSource(token);
                sparqlTimeout.CancelAfter(TimeSpan.FromSeconds(45));
                var candidates = await SelectWikidataCandidatesAsync(
                    connection, 250, token);
                var wiki = new List<WikidataPostalResolution>();
                try
                {
                    foreach (var batch in candidates
                                 .Select(candidate => candidate.PostalCode).Chunk(50))
                    {
                        wiki.AddRange(await wikidata.ResolveAsync(
                            country.CountryIso, batch, sparqlTimeout.Token));
                    }
                }
                catch (OperationCanceledException)
                {
                    status = "SPARQL unavailable; used Wikidata EntityData/Wikipedia fallback";
                }
                catch (HttpRequestException)
                {
                    status = "SPARQL unavailable; used Wikidata EntityData/Wikipedia fallback";
                }
                catch (InvalidOperationException)
                {
                    status = "SPARQL unavailable; used Wikidata EntityData/Wikipedia fallback";
                }
                var entityFallback =
                    new WikidataEntityPostalResolver(
                        httpClient, new WikipediaPlaceResolver(httpClient));
                using var fallbackTimeout =
                    CancellationTokenSource.CreateLinkedTokenSource(token);
                fallbackTimeout.CancelAfter(TimeSpan.FromMinutes(5));
                var unresolved = candidates
                    .Where(candidate => !wiki.Any(item =>
                        item.PostalCode == PostalCodeValidator.NormalizePostalCode(
                            candidate.PostalCode)))
                    .Take(25);
                foreach (var candidate in unresolved)
                {
                    var entity = await entityFallback.ResolveAsync(
                        country.CountryIso,
                        candidate.PostalCode,
                        candidate.City,
                        fallbackTimeout.Token);
                    if (entity is not null)
                    {
                        wiki.Add(entity);
                    }
                    else if (!string.IsNullOrWhiteSpace(candidate.City))
                    {
                        var page = await new WikipediaPlaceResolver(httpClient)
                            .ResolveAsync(candidate.City, fallbackTimeout.Token);
                        if (page is not null)
                        {
                            wiki.Add(new WikidataPostalResolution(
                                country.CountryIso,
                                PostalCodeValidator.NormalizePostalCode(
                                    candidate.PostalCode),
                                page.Title,
                                null,
                                page.Latitude,
                                page.Longitude,
                                page.Population,
                                page.PageUrl,
                                JsonSerializer.Serialize(new
                                {
                                    wikipediaPage = page.PageUrl,
                                    extract = page.Extract,
                                    postalMatchedFromRawCandidate = true
                                }),
                                "wikipedia-postal"));
                        }
                    }
                    await Task.Delay(250, fallbackTimeout.Token);
                }
                if (wiki.Count > 0)
                {
                    var wikipedia = new WikipediaPlaceResolver(httpClient);
                    var confirmed = new List<WikidataPostalResolution>();
                    foreach (var resolution in wiki.GroupBy(
                                 item => item.City, StringComparer.OrdinalIgnoreCase)
                                 .Select(group => group.First()))
                    {
                        if (string.IsNullOrWhiteSpace(resolution.City))
                            continue;
                        try
                        {
                            var page = await wikipedia.ResolveAsync(
                                resolution.City, fallbackTimeout.Token);
                            if (page is null) continue;
                            foreach (var item in wiki.Where(item =>
                                         string.Equals(
                                             item.City, resolution.City,
                                             StringComparison.OrdinalIgnoreCase)))
                            {
                                confirmed.Add(item with
                                {
                                    Latitude = item.Latitude ?? page.Latitude,
                                    Longitude = item.Longitude ?? page.Longitude,
                                    Population = item.Population ?? page.Population,
                                    WikipediaUrl = page.PageUrl,
                                    Evidence = JsonSerializer.Serialize(new
                                    {
                                        wikidataItem = item.Evidence,
                                        wikipediaPage = page.PageUrl,
                                        extract = page.Extract
                                    })
                                });
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                    }
                    wiki.Clear();
                    wiki.AddRange(confirmed);
                }
                wikiCount = await PublishWikidataAsync(
                    connection, wiki, cancellationToken);
                if (status is not null)
                    status = $"Completed; {status}; published {wikiCount:N0} fallback resolutions";
            }
            catch (OperationCanceledException)
            {
                status = "Wikidata timeout after 45 seconds";
            }
            catch (Exception exception)
            {
                status = "Wikidata " + exception.Message
                    .Replace('\r', ' ').Replace('\n', ' ');
            }
            wikiResults[country.CountryIso] =
                new WikidataCountryResult(connection, wikiCount, status);
        });

        var remaining = googleMaximumCalls;
        var results = new List<GlobalQualityRun>(countries.Length);
        foreach (var country in countries)
        {
            var wikiResult = wikiResults[country.CountryIso];
            int candidates = 0;
            int googleCount = 0;
            var status = wikiResult.Status;
            try
            {
                if (google is not null && remaining > 0)
                {
                    var limit = Math.Min(remaining, 250);
                    var postcodes = await SelectGoogleCandidatesAsync(
                        wikiResult.ConnectionString, limit, cancellationToken);
                    candidates = postcodes.Count;
                    foreach (var postcode in postcodes)
                    {
                        if (remaining <= 0) break;
                        if (!await ReserveGoogleCallAsync(cancellationToken))
                            break;
                        remaining--;
                        var result = await google.ResolveAsync(
                            country.CountryIso, postcode, cancellationToken);
                        if (result is not null)
                        {
                            await PublishGoogleAsync(
                                wikiResult.ConnectionString,
                                country.CountryIso, postcode, result,
                                cancellationToken);
                            googleCount++;
                        }
                        await Task.Delay(100, cancellationToken);
                    }
                }

                results.Add(new GlobalQualityRun(
                    country.CountryIso, wikiResult.Resolutions,
                    candidates, googleCount,
                    string.IsNullOrWhiteSpace(status)
                        ? "Completed"
                        : status));
            }
            catch (Exception exception)
            {
                results.Add(new GlobalQualityRun(
                    country.CountryIso, wikiResult.Resolutions,
                    candidates, googleCount,
                    exception.Message.Replace('\r', ' ').Replace('\n', ' ')));
            }
        }

        await _router.RebuildGlobalViewAsync(cancellationToken);
        return results;
    }

    private async Task<(string CountryIso, string DatabaseName)[]> ReadCountriesAsync(
        IReadOnlyCollection<string> requested,
        CancellationToken cancellationToken)
    {
        var selected = requested.Count == 0
            ? null
            : requested.ToHashSet(StringComparer.OrdinalIgnoreCase);
        await using var connection = new SqlConnection(controlConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            SELECT CountryIso, DatabaseName
            FROM ingest.CountryDatabase
            WHERE IsActive = 1
            ORDER BY CountryIso;
            """,
            connection);
        var countries = new List<(string, string)>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var iso = reader.GetString(0);
            if (selected is null || selected.Contains(iso))
                countries.Add((iso, reader.GetString(1)));
        }
        return countries.ToArray();
    }

    private static async Task<int> PublishWikidataAsync(
        string connectionString,
        IReadOnlyCollection<WikidataPostalResolution> resolutions,
        CancellationToken cancellationToken)
    {
        if (resolutions.Count == 0) return 0;
        var payload = JsonSerializer.Serialize(resolutions.Select(item => new
        {
            item.CountryIso,
            PostalCodeNormalized = item.PostalCode,
            item.City,
            item.StateIso,
            item.Latitude,
            item.Longitude,
            item.Population,
            SourceId = item.SourceId,
            SourceUrl = item.WikipediaUrl,
            item.Evidence
        }));
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(WikidataUpsertSql, connection)
        {
            CommandTimeout = 600
        };
        command.Parameters.Add("@Payload", SqlDbType.NVarChar, -1).Value = payload;
        return Convert.ToInt32(
            await command.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task<List<string>> SelectGoogleCandidatesAsync(
        string connectionString,
        int limit,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            SELECT TOP (@Limit) keyset.CountryIso, keyset.PostalCodeNormalized
            FROM
            (
                SELECT postal.CountryIso, postal.PostalCodeNormalized,
                       COUNT(DISTINCT NULLIF(LTRIM(RTRIM(postal.City)), N'')) AS CityVariants,
                       COUNT(DISTINCT postal.SourceId) AS SourceCount
                FROM geo.PostalCodeObservation AS postal
                GROUP BY postal.CountryIso, postal.PostalCodeNormalized
            ) AS keyset
            WHERE keyset.CityVariants > 1
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM geo.PostalCodeResolution AS resolution
                  WHERE resolution.CountryIso = keyset.CountryIso
                    AND resolution.PostalCodeNormalized = keyset.PostalCodeNormalized
                    AND resolution.PrecisionScore >= 90
              )
            ORDER BY keyset.CityVariants DESC, keyset.SourceCount DESC,
                     keyset.PostalCodeNormalized;
            """,
            connection);
        command.Parameters.Add("@Limit", SqlDbType.Int).Value = limit;
        var postcodes = new List<string>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            postcodes.Add(reader.GetString(1));
        return postcodes;
    }

    private static async Task<List<WikipediaCandidate>> SelectWikidataCandidatesAsync(
        string connectionString,
        int limit,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            SELECT TOP (@Limit) PostalCode, PostalCodeNormalized, City
            FROM
            (
                SELECT MAX(PostalCode) AS PostalCode,
                       PostalCodeNormalized,
                       MAX(COALESCE(City, N'')) AS City,
                       COUNT(DISTINCT NULLIF(LTRIM(RTRIM(City)), N'')) AS CityVariants,
                       COUNT_BIG(*) AS ObservationCount,
                       MAX(CASE WHEN StateIso IS NULL THEN 1 ELSE 0 END) AS MissingState
                FROM geo.PostalCodeObservation
                GROUP BY PostalCodeNormalized
            ) AS keyset
            WHERE CityVariants > 1 OR MissingState = 1
            ORDER BY CityVariants DESC, ObservationCount DESC, PostalCodeNormalized;
            """,
            connection);
        command.Parameters.Add("@Limit", SqlDbType.Int).Value = limit;
        var candidates = new List<WikipediaCandidate>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            candidates.Add(new WikipediaCandidate(
                reader.GetString(0), reader.IsDBNull(2) ? null : reader.GetString(2)));
        return candidates;
    }

    private static async Task PublishGoogleAsync(
        string connectionString,
        string countryIso,
        string postcode,
        GoogleGlobalGeocodeResult result,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            MERGE geo.PostalCodeResolution AS target
            USING (SELECT @CountryIso, @Postcode) AS source(CountryIso, PostalCodeNormalized)
            ON target.CountryIso = source.CountryIso
               AND target.PostalCodeNormalized = source.PostalCodeNormalized
               AND target.SourceId = N'google-geocoding'
            WHEN MATCHED THEN UPDATE SET
                City = @City, StateIso = @StateIso, Latitude = @Latitude,
                Longitude = @Longitude, Confidence = N'high',
                PrecisionScore = @PrecisionScore,
                Evidence = @Evidence, SourceUrl = @SourceUrl,
                RetrievedAtUtc = SYSUTCDATETIME()
            WHEN NOT MATCHED THEN INSERT
                (CountryIso, PostalCodeNormalized, City, StateIso, Latitude, Longitude,
                 SourceId, Confidence, PrecisionScore, Evidence, SourceUrl, RetrievedAtUtc)
            VALUES
                (@CountryIso, @Postcode, @City, @StateIso, @Latitude, @Longitude,
                 N'google-geocoding', N'high', @PrecisionScore, @Evidence,
                 @SourceUrl, SYSUTCDATETIME());
            """,
            connection);
        command.Parameters.Add("@CountryIso", SqlDbType.Char, 2).Value = countryIso;
        command.Parameters.Add("@Postcode", SqlDbType.NVarChar, 40).Value = postcode;
        command.Parameters.Add("@City", SqlDbType.NVarChar, 200).Value = result.City;
        command.Parameters.Add("@StateIso", SqlDbType.NVarChar, 20)
            .Value = (object?)result.StateIso ?? DBNull.Value;
        command.Parameters.Add("@Latitude", SqlDbType.Decimal).Value =
            (object?)result.Latitude ?? DBNull.Value;
        command.Parameters.Add("@Longitude", SqlDbType.Decimal).Value =
            (object?)result.Longitude ?? DBNull.Value;
        command.Parameters.Add("@PrecisionScore", SqlDbType.Int).Value =
            result.PrecisionScore;
        command.Parameters.Add("@Evidence", SqlDbType.NVarChar, -1).Value =
            JsonSerializer.Serialize(new
            {
                result.SourceResultId,
                result.Precision,
                postcodeExactMatch = true
            });
        command.Parameters.Add("@SourceUrl", SqlDbType.NVarChar, 2048).Value =
            "https://maps.googleapis.com/maps/api/geocode/json";
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task<bool> ReserveGoogleCallAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(controlConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;
            DECLARE @MonthKey char(7) = CONVERT(char(7), SYSUTCDATETIME(), 23);
            MERGE quality.ExternalCallUsage WITH (HOLDLOCK) AS target
            USING (SELECT @MonthKey AS MonthKey, N'google-geocoding' AS Provider) AS source
            ON target.MonthKey = source.MonthKey AND target.Provider = source.Provider
            WHEN NOT MATCHED THEN INSERT (MonthKey, Provider, CallCount, LastCallAtUtc)
                VALUES (source.MonthKey, source.Provider, 0, SYSUTCDATETIME());
            UPDATE quality.ExternalCallUsage
            SET CallCount += 1,
                EstimatedCostUsd = 0,
                LastCallAtUtc = SYSUTCDATETIME(),
                UpdatedAtUtc = SYSUTCDATETIME()
            WHERE MonthKey = @MonthKey AND Provider = N'google-geocoding'
              AND CallCount < 10000;
            DECLARE @Reserved int = @@ROWCOUNT;
            COMMIT TRANSACTION;
            SELECT @Reserved;
            """,
            connection);
        return Convert.ToInt32(
            await command.ExecuteScalarAsync(cancellationToken)) == 1;
    }

    private async Task EnsureControlQualitySchemaAsync(
        CancellationToken cancellationToken)
    {
        await _router.RebuildGlobalViewAsync(cancellationToken);
        await using var connection = new SqlConnection(controlConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            IF SCHEMA_ID(N'quality') IS NULL EXEC(N'CREATE SCHEMA quality');
            IF OBJECT_ID(N'quality.ExternalCallUsage', N'U') IS NULL
            CREATE TABLE quality.ExternalCallUsage
            (
                MonthKey char(7) NOT NULL,
                Provider nvarchar(80) NOT NULL,
                CallCount int NOT NULL,
                EstimatedCostUsd decimal(9,2) NOT NULL DEFAULT (0),
                LastCallAtUtc datetime2(7) NOT NULL,
                UpdatedAtUtc datetime2(7) NOT NULL
                    CONSTRAINT DF_ExternalCallUsage_Updated DEFAULT (SYSUTCDATETIME()),
                CONSTRAINT PK_ExternalCallUsage PRIMARY KEY (MonthKey, Provider)
            );
            """,
            connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private const string WikidataUpsertSql = """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        SELECT * INTO #Wikidata FROM OPENJSON(@Payload) WITH
        (
            CountryIso char(2), PostalCodeNormalized nvarchar(40),
            City nvarchar(200), StateIso nvarchar(20),
            Latitude decimal(9,6), Longitude decimal(9,6),
            Population bigint, SourceId nvarchar(80),
            SourceUrl nvarchar(2048), Evidence nvarchar(max)
        );
        MERGE geo.PostalCodeResolution AS target
        USING #Wikidata AS source
        ON target.CountryIso = source.CountryIso
           AND target.PostalCodeNormalized = source.PostalCodeNormalized
           AND target.SourceId = source.SourceId
        WHEN MATCHED THEN UPDATE SET
            City = source.City, StateIso = source.StateIso,
            Latitude = source.Latitude, Longitude = source.Longitude,
            Population = source.Population,
            Confidence = CASE WHEN source.SourceId = N'wikipedia-confirmed-wikidata'
                              THEN N'high' ELSE N'medium' END,
            PrecisionScore = CASE
                WHEN source.SourceId = N'wikipedia-confirmed-wikidata' THEN 110
                WHEN source.SourceId = N'wikipedia-postal' THEN 75
                ELSE 85 END,
            Evidence = source.Evidence, SourceUrl = source.SourceUrl,
            RetrievedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED AND EXISTS
        (
            SELECT 1 FROM geo.PostalCodeObservation observation
            WHERE observation.CountryIso = source.CountryIso
              AND observation.PostalCodeNormalized = source.PostalCodeNormalized
        ) THEN INSERT
            (CountryIso, PostalCodeNormalized, City, StateIso, Latitude, Longitude,
             Population, SourceId, Confidence, PrecisionScore, Evidence,
             SourceUrl, RetrievedAtUtc)
        VALUES
            (source.CountryIso, source.PostalCodeNormalized, source.City,
             source.StateIso, source.Latitude, source.Longitude,
             source.Population, source.SourceId,
             CASE WHEN source.SourceId = N'wikipedia-confirmed-wikidata'
                  THEN N'high' ELSE N'medium' END,
             CASE WHEN source.SourceId = N'wikipedia-confirmed-wikidata' THEN 110
                  WHEN source.SourceId = N'wikipedia-postal' THEN 75
                  ELSE 85 END,
             source.Evidence, source.SourceUrl, SYSUTCDATETIME());
        SELECT CAST(@@ROWCOUNT AS int);
        """;

    private sealed record WikidataCountryResult(
        string ConnectionString,
        int Resolutions,
        string? Status);
    private sealed record WikipediaCandidate(
        string PostalCode,
        string? City);
}
