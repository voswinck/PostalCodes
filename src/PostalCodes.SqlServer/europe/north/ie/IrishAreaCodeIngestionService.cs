using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class IrishAreaCodeIngestionService(string connectionString)
{
    private const string SourceId = "ie-telephone-areas";
    private const string SourceVersion = "reference-2026-12-12";
    private const string SourceUrl =
        "https://en.wikipedia.org/wiki/List_of_dialling_codes_in_the_Republic_of_Ireland";

    public async Task<IrishAreaCodeIngestionResult> RunAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        var observations = new Dictionary<long, ObservationPlaces>();
        await using (var command = new SqlCommand(
            """
            SELECT observation.ObservationId, observation.City, coverage.Town
            FROM geo.PostalCodeObservation AS observation
            LEFT JOIN stats.vwIrishPostalTownCoverage AS coverage
                ON coverage.ObservationId = observation.ObservationId
            WHERE observation.CountryIso = N'IE'
              AND observation.SourceId IN (N'geonames-postal', N'geonames-global-baseline')
              AND LEN(observation.PostalCodeNormalized) = 3;
            """,
            connection))
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                var id = reader.GetInt64(0);
                if (!observations.TryGetValue(id, out var places))
                {
                    places = new ObservationPlaces(reader.IsDBNull(1) ? null : reader.GetString(1), []);
                    observations.Add(id, places);
                }

                if (!reader.IsDBNull(2))
                {
                    places.Towns.Add(reader.GetString(2));
                }
            }
        }

        if (observations.Count == 0)
        {
            throw new InvalidOperationException(
                "No GeoNames Irish routing-key observations found; ingest IE postal data first.");
        }

        var matches = new List<IrishAreaCodeMatch>();
        var ambiguous = 0;
        foreach (var (observationId, places) in observations)
        {
            var codes = IrishTelephoneAreas.FindCodes(places.Towns.Prepend(places.PostalPlace));
            if (codes.Count > 1)
            {
                ambiguous++;
                continue;
            }

            if (codes.Count == 0)
            {
                continue;
            }

            var direct = IrishTelephoneAreas.FindCodes(places.PostalPlace).Contains(codes[0]);
            var method = direct ? "routing-place-name" : "cso-point-town-name";
            var evidence = direct
                ? $"GeoNames routing-key place '{places.PostalPlace}' matches a listed numbering-area place."
                : $"GeoNames point intersects a CSO town matching a listed numbering-area place: {string.Join(", ", places.Towns)}.";
            matches.Add(new IrishAreaCodeMatch(observationId, codes[0], method, evidence));
        }

        await WriteAsync(connection, matches, cancellationToken);
        return new IrishAreaCodeIngestionResult(
            IrishTelephoneAreas.PlacesByCode.Count,
            observations.Count,
            matches.Count,
            observations.Count - matches.Count - ambiguous,
            ambiguous);
    }

    private static async Task WriteAsync(
        SqlConnection connection,
        IReadOnlyCollection<IrishAreaCodeMatch> matches,
        CancellationToken cancellationToken)
    {
        var definitions = IrishTelephoneAreas.PlacesByCode.Select(entry => new
        {
            AreaCode = entry.Key,
            Name = $"{entry.Value[0]} numbering area"
        });
        await using var command = new SqlCommand(
            """
            SET XACT_ABORT ON;
            SET NOCOUNT ON;
            BEGIN TRY
                BEGIN TRANSACTION;

                MERGE ingest.DataSource AS target
                USING (SELECT @SourceId AS SourceId) AS source
                  ON target.SourceId = source.SourceId
                WHEN MATCHED THEN UPDATE SET
                    [Name] = N'Irish geographic telephone numbering areas',
                    Provider = N'Wikipedia contributors',
                    [Url] = @SourceUrl,
                    Documentation = @SourceUrl,
                    License = N'CC BY-SA 4.0; curated reference facts',
                    Attribution = N'Wikipedia contributors',
                    Priority = 30,
                    UpdatedAtUtc = SYSUTCDATETIME()
                WHEN NOT MATCHED THEN INSERT
                    (SourceId, [Name], Provider, [Url], Documentation, License, Attribution, Priority)
                VALUES
                    (@SourceId, N'Irish geographic telephone numbering areas',
                     N'Wikipedia contributors', @SourceUrl, @SourceUrl,
                     N'CC BY-SA 4.0; curated reference facts', N'Wikipedia contributors', 30);

                MERGE telephony.AreaCodeDefinition AS target
                USING OPENJSON(@Definitions)
                    WITH (AreaCode nvarchar(20), [Name] nvarchar(200)) AS source
                  ON target.SourceId = @SourceId
                 AND target.SourceVersion = @SourceVersion
                 AND target.CountryIso = N'IE'
                 AND target.CountryCallingCode = N'+353'
                 AND target.AreaCode = source.AreaCode
                WHEN MATCHED THEN UPDATE SET
                    AreaCodeName = source.[Name],
                    IsGeographic = 1,
                    IsOverlay = 0,
                    SourceUrl = @SourceUrl,
                    RetrievedAtUtc = @RetrievedAtUtc
                WHEN NOT MATCHED THEN INSERT
                    (SourceId, SourceVersion, CountryIso, CountryCallingCode,
                     AreaCode, AreaCodeName, IsGeographic, IsOverlay, SourceUrl, RetrievedAtUtc)
                VALUES
                    (@SourceId, @SourceVersion, N'IE', N'+353',
                     source.AreaCode, source.[Name], 1, 0, @SourceUrl, @RetrievedAtUtc);

                DELETE assignment
                FROM telephony.PostalAreaCodeAssignment AS assignment
                INNER JOIN telephony.AreaCodeDefinition AS definition
                    ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
                WHERE definition.SourceId = @SourceId AND definition.CountryIso = N'IE';

                INSERT telephony.PostalAreaCodeAssignment
                    (ObservationId, AreaCodeDefinitionId, Method, Confidence,
                     MatchScore, CandidateRank, IsPrimary, OverlapPercent, Evidence)
                SELECT candidate.ObservationId, definition.AreaCodeDefinitionId, candidate.Method,
                       N'low', 22, 1, 1, NULL, candidate.Evidence
                FROM OPENJSON(@Matches)
                    WITH (ObservationId bigint, AreaCode nvarchar(20),
                          Method nvarchar(80), Evidence nvarchar(max)) AS candidate
                INNER JOIN telephony.AreaCodeDefinition AS definition
                    ON definition.SourceId = @SourceId
                   AND definition.SourceVersion = @SourceVersion
                   AND definition.CountryIso = N'IE'
                   AND definition.CountryCallingCode = N'+353'
                   AND definition.AreaCode = candidate.AreaCode;

                IF @@ROWCOUNT <> @MatchCount
                    THROW 50000, 'Irish area-code assignment count mismatch.', 1;
                COMMIT TRANSACTION;
            END TRY
            BEGIN CATCH
                IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                THROW;
            END CATCH;
            """,
            connection)
        {
            CommandTimeout = 300
        };
        command.Parameters.AddWithValue("@SourceId", SourceId);
        command.Parameters.AddWithValue("@SourceVersion", SourceVersion);
        command.Parameters.AddWithValue("@SourceUrl", SourceUrl);
        command.Parameters.AddWithValue(
            "@RetrievedAtUtc",
            new DateTimeOffset(2026, 12, 12, 0, 0, 0, TimeSpan.Zero));
        command.Parameters.AddWithValue("@MatchCount", matches.Count);
        command.Parameters.Add("@Definitions", SqlDbType.NVarChar, -1).Value =
            JsonSerializer.Serialize(definitions);
        command.Parameters.Add("@Matches", SqlDbType.NVarChar, -1).Value =
            JsonSerializer.Serialize(matches);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private sealed record ObservationPlaces(string? PostalPlace, List<string?> Towns);

    private sealed record IrishAreaCodeMatch(
        long ObservationId,
        string AreaCode,
        string Method,
        string Evidence);
}

public sealed record IrishAreaCodeIngestionResult(
    int Definitions,
    int Observations,
    int Matched,
    int Unmatched,
    int Ambiguous);
