using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class FrenchAreaCodeIngestionService
{
    public const string SourceUrl =
        "https://en.wikipedia.org/wiki/Local_telephone_area_codes_in_France";

    private const string SourceVersion = "historical-zones-through-2023";

    private static readonly SourceManifest Source = new()
    {
        Id = "fr-telephone-zones",
        Name = "French historical telephone area zones",
        Adapter = "fr-telephone-zones",
        Description =
            "Historical 01-05 regional numbering zones; not authoritative post-2023 location evidence.",
        Provider = "Reference mapping documented by Wikipedia/ARCEP",
        Url = SourceUrl,
        Documentation = SourceUrl,
        License = "CC BY-SA 4.0; reference mapping only",
        Attribution = "Wikipedia contributors; underlying zone scheme by ARCEP",
        Priority = 30,
        Countries = ["FR"]
    };

    private static readonly IReadOnlyDictionary<string, string> ZoneNames =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["1"] = "Île-de-France historical telephone zone (01)",
            ["2"] = "Northwest and Indian Ocean historical telephone zone (02)",
            ["3"] = "Northeast historical telephone zone (03)",
            ["4"] = "Southeast historical telephone zone (04)",
            ["5"] = "Southwest and Atlantic/Caribbean historical telephone zone (05)"
        };

    private readonly string _connectionString;

    public FrenchAreaCodeIngestionService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<FrenchAreaCodeIngestionResult> RunAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await UpsertDefinitionsAsync(connection, cancellationToken);

        var zonesByObservation = new Dictionary<long, HashSet<string>>();
        var fallbackObservations = new HashSet<long>();
        await using (var command = new SqlCommand(
            """
            SELECT DISTINCT
                candidate.ObservationId,
                place.Admin1Code,
                place.Admin2Code
            FROM geo.PostalCityCandidate AS candidate
            INNER JOIN stats.StatisticalPlace AS place
                ON place.StatisticalPlaceId = candidate.StatisticalPlaceId
            INNER JOIN geo.PostalCodeObservation AS observation
                ON observation.ObservationId = candidate.ObservationId
            WHERE observation.CountryIso = N'FR'
              AND place.SourceId = N'fr-commune-references'
              AND candidate.MatchMethod = N'postal-cross-reference';
            """,
            connection))
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                var zone = FrenchTelephoneZoneResolver.Resolve(
                    reader.IsDBNull(1) ? null : reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2));
                if (zone is null)
                {
                    continue;
                }

                if (!zonesByObservation.TryGetValue(reader.GetInt64(0), out var zones))
                {
                    zones = new HashSet<string>(StringComparer.Ordinal);
                    zonesByObservation.Add(reader.GetInt64(0), zones);
                }

                zones.Add(zone);
            }
        }

        await using (var fallback = new SqlCommand(
            """
            SELECT ObservationId, StateIso, Admin2Code
            FROM geo.PostalCodeObservation
            WHERE CountryIso = N'FR';
            """,
            connection))
        await using (var reader = await fallback.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                var observationId = reader.GetInt64(0);
                if (zonesByObservation.ContainsKey(observationId))
                {
                    continue;
                }

                var zone = FrenchTelephoneZoneResolver.Resolve(
                    reader.IsDBNull(1) ? null : reader.GetString(1),
                    reader.IsDBNull(2) ? null : reader.GetString(2));
                if (zone is not null)
                {
                    zonesByObservation[observationId] =
                        new HashSet<string>(StringComparer.Ordinal) { zone };
                    fallbackObservations.Add(observationId);
                }
            }
        }

        var matches = zonesByObservation
            .SelectMany(pair => pair.Value
                .Order(StringComparer.Ordinal)
                .Select((zone, index) => new FrenchAreaCodeMatch(
                    pair.Key,
                    zone,
                    index + 1,
                    pair.Value.Count == 1,
                    fallbackObservations.Contains(pair.Key)
                        ? "historical-regional-zone-geonames"
                        : "historical-regional-zone-insee")))
            .ToArray();
        await ReplaceAssignmentsAsync(connection, matches, cancellationToken);

        return new FrenchAreaCodeIngestionResult(
            ZoneNames.Count,
            zonesByObservation.Count,
            matches.Length,
            zonesByObservation.Count(x => x.Value.Count > 1));
    }

    private async Task UpsertDefinitionsAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        var payload = JsonSerializer.Serialize(ZoneNames.Select(x => new
        {
            AreaCode = x.Key,
            Name = x.Value,
            SourceId = Source.Id,
            SourceVersion,
            SourceUrl,
            RetrievedAtUtc = DateTimeOffset.UtcNow
        }));
        await using var command = new SqlCommand(
            """
            MERGE ingest.DataSource AS target
            USING (SELECT @SourceId AS SourceId) AS source
              ON target.SourceId = source.SourceId
            WHEN MATCHED THEN UPDATE SET
                [Name] = @SourceName,
                Provider = @Provider,
                [Url] = @Url,
                Documentation = @Documentation,
                License = @License,
                Attribution = @Attribution,
                Priority = @Priority,
                UpdatedAtUtc = SYSUTCDATETIME()
            WHEN NOT MATCHED THEN INSERT
                (SourceId, [Name], Provider, [Url], Documentation, License, Attribution, Priority)
            VALUES
                (@SourceId, @SourceName, @Provider, @Url, @Documentation,
                 @License, @Attribution, @Priority);

            MERGE telephony.AreaCodeDefinition AS target
            USING
            (
                SELECT
                    JSON_VALUE(value, '$.AreaCode') AS AreaCode,
                    JSON_VALUE(value, '$.Name') AS AreaCodeName,
                    JSON_VALUE(value, '$.SourceId') AS SourceId,
                    JSON_VALUE(value, '$.SourceVersion') AS SourceVersion,
                    JSON_VALUE(value, '$.SourceUrl') AS SourceUrl,
                    TRY_CONVERT(datetimeoffset(7), JSON_VALUE(value, '$.RetrievedAtUtc')) AS RetrievedAtUtc
                FROM OPENJSON(@Payload)
            ) AS source
              ON target.SourceId = source.SourceId
             AND target.SourceVersion = source.SourceVersion
             AND target.CountryIso = N'FR'
             AND target.CountryCallingCode = N'+33'
             AND target.AreaCode = source.AreaCode
            WHEN MATCHED THEN UPDATE SET
                AreaCodeName = source.AreaCodeName,
                IsGeographic = 0,
                IsOverlay = 0,
                SourceUrl = source.SourceUrl,
                RetrievedAtUtc = source.RetrievedAtUtc
            WHEN NOT MATCHED THEN INSERT
                (SourceId, SourceVersion, CountryIso, CountryCallingCode,
                 AreaCode, AreaCodeName, IsGeographic, IsOverlay,
                 SourceUrl, RetrievedAtUtc)
            VALUES
                (source.SourceId, source.SourceVersion, N'FR', N'+33',
                 source.AreaCode, source.AreaCodeName, 0, 0,
                 source.SourceUrl, source.RetrievedAtUtc);
            """,
            connection)
        {
            CommandTimeout = 300
        };
        AddSourceParameters(command);
        command.Parameters.Add("@Payload", System.Data.SqlDbType.NVarChar, -1)
            .Value = payload;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task ReplaceAssignmentsAsync(
        SqlConnection connection,
        IReadOnlyCollection<FrenchAreaCodeMatch> matches,
        CancellationToken cancellationToken)
    {
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await using (var delete = new SqlCommand(
                """
                DELETE assignment
                FROM telephony.PostalAreaCodeAssignment AS assignment
                INNER JOIN telephony.AreaCodeDefinition AS definition
                    ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
                WHERE definition.SourceId = @SourceId
                  AND definition.SourceVersion = @SourceVersion;
                """,
                connection,
                (SqlTransaction)transaction))
            {
                delete.Parameters.AddWithValue("@SourceId", Source.Id);
                delete.Parameters.AddWithValue("@SourceVersion", SourceVersion);
                await delete.ExecuteNonQueryAsync(cancellationToken);
            }

            foreach (var batch in matches.Chunk(2_000))
            {
                await using var insert = new SqlCommand(
                    """
                    INSERT telephony.PostalAreaCodeAssignment
                        (ObservationId, AreaCodeDefinitionId, Method, Confidence,
                         MatchScore, CandidateRank, IsPrimary, OverlapPercent, Evidence)
                    SELECT
                        JSON_VALUE(value, '$.ObservationId'),
                        definition.AreaCodeDefinitionId,
                        JSON_VALUE(value, '$.Method'),
                        N'low',
                        8,
                        JSON_VALUE(value, '$.Rank'),
                        JSON_VALUE(value, '$.IsPrimary'),
                        NULL,
                        N'Historical pre-2023 01-05 numbering region; portability makes current location correspondence non-authoritative'
                    FROM OPENJSON(@Batch)
                    INNER JOIN telephony.AreaCodeDefinition AS definition
                        ON definition.SourceId = @SourceId
                       AND definition.SourceVersion = @SourceVersion
                       AND definition.CountryIso = N'FR'
                       AND definition.CountryCallingCode = N'+33'
                       AND definition.AreaCode = JSON_VALUE(value, '$.AreaCode');
                    """,
                    connection,
                    (SqlTransaction)transaction);
                insert.Parameters.AddWithValue("@SourceId", Source.Id);
                insert.Parameters.AddWithValue("@SourceVersion", SourceVersion);
                insert.Parameters.Add(
                    "@Batch",
                    System.Data.SqlDbType.NVarChar,
                    -1).Value = JsonSerializer.Serialize(batch);
                await insert.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static void AddSourceParameters(SqlCommand command)
    {
        command.Parameters.AddWithValue("@SourceId", Source.Id);
        command.Parameters.AddWithValue("@SourceName", Source.Name);
        command.Parameters.AddWithValue("@Provider", (object?)Source.Provider ?? DBNull.Value);
        command.Parameters.AddWithValue("@Url", (object?)Source.Url ?? DBNull.Value);
        command.Parameters.AddWithValue("@Documentation", (object?)Source.Documentation ?? DBNull.Value);
        command.Parameters.AddWithValue("@License", (object?)Source.License ?? DBNull.Value);
        command.Parameters.AddWithValue("@Attribution", (object?)Source.Attribution ?? DBNull.Value);
        command.Parameters.AddWithValue("@Priority", Source.Priority);
    }

    private sealed record FrenchAreaCodeMatch(
        long ObservationId,
        string AreaCode,
        int Rank,
        bool IsPrimary,
        string Method);
}

public sealed record FrenchAreaCodeIngestionResult(
    int Zones,
    int MatchedObservations,
    int AssignmentsWritten,
    int MultiZoneObservations);
