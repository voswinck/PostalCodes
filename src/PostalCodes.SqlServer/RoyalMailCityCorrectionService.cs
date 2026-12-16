using Microsoft.Data.SqlClient;
using PostalCodes.Core;
using System.Data;

namespace PostalCodes.SqlServer;

public sealed class RoyalMailCityCorrectionService(
    RoyalMailPostcodeClient client,
    string connectionString)
{
    private const int AlgorithmVersion = 3;

    public async Task<RoyalMailCityCorrectionResult> RunAsync(
        int? limit,
        bool termsConfirmed,
        string? loqateKey,
        bool retryFailed,
        CancellationToken cancellationToken)
    {
        if (!termsConfirmed)
        {
            throw new InvalidOperationException(
                "Confirm the Royal Mail postcode finder terms with --royal-mail-terms-confirmed before running this command.");
        }

        if (limit is < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(limit),
                "The optional limit must be positive.");
        }

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await client.InitializeAsync(loqateKey, cancellationToken);
        var query = retryFailed
            ? """
            SELECT TOP (@Limit)
                STUFF(checked.PostalCodeNormalized,
                    LEN(checked.PostalCodeNormalized) - 2, 0, N' ') AS PostalCode,
                checked.PostalCodeNormalized
            FROM geo.RoyalMailPostcodeCity AS checked
            WHERE checked.CountryIso = N'GB'
              AND (checked.City IS NULL OR checked.City LIKE N'%,%'
                   OR checked.City LIKE N'%/%' OR LOWER(RTRIM(checked.City)) LIKE N'% ward')
            ORDER BY checked.PostalCodeNormalized;
            """
            : """
            WITH invalidCitySources AS
            (
                SELECT observation.PostalCode, observation.PostalCodeNormalized
                FROM geo.PostalCodeObservation AS observation
                INNER JOIN ingest.DataSource AS source
                    ON source.SourceId = observation.SourceId
                WHERE observation.CountryIso = N'GB'
                  AND (observation.City LIKE N'%,%' OR observation.City LIKE N'%/%'
                       OR LOWER(RTRIM(observation.City)) LIKE N'% ward')
                  AND source.IsActive = 1

                UNION

                SELECT observation.PostalCode, observation.PostalCodeNormalized
                FROM geo.PostalCityCandidate AS candidate
                INNER JOIN stats.StatisticalPlace AS place
                    ON place.StatisticalPlaceId = candidate.StatisticalPlaceId
                INNER JOIN geo.PostalCodeObservation AS observation
                    ON observation.ObservationId = candidate.ObservationId
                INNER JOIN ingest.DataSource AS source
                    ON source.SourceId = observation.SourceId
                WHERE observation.CountryIso = N'GB'
                  AND observation.SourceId NOT LIKE N'geonames-gb-licensed-%'
                  AND (place.[Name] LIKE N'%,%' OR place.[Name] LIKE N'%/%'
                       OR LOWER(RTRIM(place.[Name])) LIKE N'% ward')
                  AND NOT EXISTS
                  (
                      SELECT 1 FROM geo.PostalCityCandidate AS preferred
                      WHERE preferred.ObservationId = candidate.ObservationId
                        AND (preferred.IsPrimary > candidate.IsPrimary
                             OR (preferred.IsPrimary = candidate.IsPrimary
                                 AND preferred.CandidateRank < candidate.CandidateRank))
                  )
                  AND source.IsActive = 1

                UNION

                SELECT observation.PostalCode, observation.PostalCodeNormalized
                FROM geo.PostalCodeObservation AS observation
                INNER JOIN geo.GbWikipediaPostcodeArea AS area
                    ON area.CountryIso = observation.CountryIso
                   AND area.Area = CASE
                       WHEN PATINDEX('%[0-9]%', observation.PostalCodeNormalized) > 1
                           THEN LEFT(
                               observation.PostalCodeNormalized,
                               PATINDEX('%[0-9]%', observation.PostalCodeNormalized) - 1)
                       END
                WHERE observation.CountryIso = N'GB'
                  AND (area.[Name] LIKE N'%,%' OR area.[Name] LIKE N'%/%'
                       OR LOWER(RTRIM(area.[Name])) LIKE N'% ward')
                  AND EXISTS
                  (
                      SELECT 1
                      FROM ingest.DataSource AS source
                      WHERE source.SourceId = observation.SourceId
                        AND source.IsActive = 1
                  )

                UNION

                SELECT observation.PostalCode, observation.PostalCodeNormalized
                FROM geo.PostalCodeObservation AS observation
                INNER JOIN geo.RoyalMailPostcodeCity AS correction
                    ON correction.CountryIso = observation.CountryIso
                   AND correction.PostalCodeNormalized = observation.PostalCodeNormalized
                INNER JOIN ingest.DataSource AS source
                    ON source.SourceId = observation.SourceId
                WHERE observation.CountryIso = N'GB'
                  AND (correction.City LIKE N'%,%' OR correction.City LIKE N'%/%'
                       OR LOWER(RTRIM(correction.City)) LIKE N'% ward')
                  AND source.IsActive = 1
            )
            SELECT TOP (@Limit) MIN(candidate.PostalCode), candidate.PostalCodeNormalized
            FROM invalidCitySources AS candidate
            WHERE NOT EXISTS
              (
                  SELECT 1
                  FROM geo.RoyalMailPostcodeCity AS checked
                  WHERE checked.CountryIso = N'GB'
                    AND checked.PostalCodeNormalized =
                        candidate.PostalCodeNormalized
                    AND ((checked.City IS NOT NULL
                          AND checked.City NOT LIKE N'%,%'
                          AND checked.City NOT LIKE N'%/%'
                          AND LOWER(RTRIM(checked.City)) NOT LIKE N'% ward')
                         OR (checked.AlgorithmVersion = @AlgorithmVersion
                             AND checked.City IS NULL))
              )
            GROUP BY candidate.PostalCodeNormalized
            ORDER BY candidate.PostalCodeNormalized;
            """;
        await using var select = new SqlCommand(query, connection)
        {
            CommandTimeout = 300
        };
        select.Parameters.Add("@AlgorithmVersion", SqlDbType.Int).Value = AlgorithmVersion;
        select.Parameters.Add("@Limit", SqlDbType.Int).Value = limit ?? int.MaxValue;

        var candidates = new List<(string PostalCode, string Normalized)>();
        await using (var reader = await select.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                candidates.Add((reader.GetString(0), reader.GetString(1)));
            }
        }

        var corrected = 0;
        var notFound = 0;
        foreach (var candidate in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var place = await client.FindPlaceAsync(candidate.PostalCode, cancellationToken);
            if (place is null || !GbCityName.IsUsable(place.City))
            {
                await UpsertResultAsync(
                    connection, candidate.Normalized, null, null, cancellationToken);
                notFound++;
            }
            else
            {
                if (place.City.Length > 200)
                {
                    throw new InvalidDataException("Royal Mail returned a locality longer than 200 characters.");
                }
                if (place.SuburbOrAddress?.Length > 500)
                {
                    throw new InvalidDataException("Royal Mail returned an address longer than 500 characters.");
                }

                await UpsertResultAsync(
                    connection, candidate.Normalized, place.City.Trim(),
                    place.SuburbOrAddress?.Trim(), cancellationToken);
                corrected++;
            }

            if ((corrected + notFound) % 250 == 0)
            {
                Console.WriteLine(
                    $"Processed {corrected + notFound:N0}/{candidates.Count:N0}; "
                    + $"corrected={corrected:N0}; unresolved={notFound:N0}");
            }
        }

        return new RoyalMailCityCorrectionResult(candidates.Count, corrected, notFound);
    }

    private static async Task UpsertResultAsync(
        SqlConnection connection,
        string normalizedPostcode,
        string? city,
        string? suburbOrAddress,
        CancellationToken cancellationToken)
    {
        await using var update = new SqlCommand(
            """
            MERGE geo.RoyalMailPostcodeCity WITH (HOLDLOCK) AS target
            USING (SELECT @CountryIso, @PostalCodeNormalized, @City, @SuburbOrAddress,
                    @AlgorithmVersion, @SourceUrl, @RetrievedAtUtc)
                AS source(CountryIso, PostalCodeNormalized, City, SuburbOrAddress,
                    AlgorithmVersion, SourceUrl, RetrievedAtUtc)
            ON target.CountryIso = source.CountryIso
               AND target.PostalCodeNormalized = source.PostalCodeNormalized
            WHEN MATCHED AND (source.City IS NOT NULL OR target.City IS NULL) THEN UPDATE
                SET City = source.City, SuburbOrAddress = source.SuburbOrAddress,
                    AlgorithmVersion = source.AlgorithmVersion,
                    SourceUrl = source.SourceUrl,
                    RetrievedAtUtc = source.RetrievedAtUtc, UpdatedAtUtc = SYSUTCDATETIME()
            WHEN NOT MATCHED THEN INSERT
                (CountryIso, PostalCodeNormalized, City, SuburbOrAddress,
                 AlgorithmVersion, SourceUrl, RetrievedAtUtc)
            VALUES
                (source.CountryIso, source.PostalCodeNormalized, source.City, source.SuburbOrAddress,
                 source.AlgorithmVersion, source.SourceUrl, source.RetrievedAtUtc);
            """,
            connection);
        update.Parameters.Add("@CountryIso", SqlDbType.Char, 2).Value = "GB";
        update.Parameters.Add("@PostalCodeNormalized", SqlDbType.NVarChar, 40).Value =
            normalizedPostcode;
        update.Parameters.Add("@City", SqlDbType.NVarChar, 200).Value =
            (object?)city ?? DBNull.Value;
        update.Parameters.Add("@SuburbOrAddress", SqlDbType.NVarChar, 500).Value =
            (object?)suburbOrAddress ?? DBNull.Value;
        update.Parameters.Add("@AlgorithmVersion", SqlDbType.Int).Value = AlgorithmVersion;
        update.Parameters.Add("@SourceUrl", SqlDbType.NVarChar, 2048).Value =
            RoyalMailPostcodeClient.FinderUrl;
        update.Parameters.Add("@RetrievedAtUtc", SqlDbType.DateTimeOffset).Value =
            DateTimeOffset.UtcNow;
        await update.ExecuteNonQueryAsync(cancellationToken);
    }
}

public sealed record RoyalMailCityCorrectionResult(
    int Candidates,
    int Corrected,
    int NotFound);
