using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class SqlServerDetailIngestionRepository(
    string connectionString) : IIngestionRepository
{
    private readonly SqlServerIngestionRepository _base =
        new(connectionString);

    public ValueTask DisposeAsync() => _base.DisposeAsync();
    public Task InitializeAsync(CancellationToken cancellationToken) =>
        _base.InitializeAsync(cancellationToken);
    public Task<Guid> StartRunAsync(
        SourceManifest source, IngestRequest request,
        CancellationToken cancellationToken) =>
        _base.StartRunAsync(source, request, cancellationToken);
    public Task CompleteRunAsync(
        Guid runId, long recordsRead, long recordsWritten,
        long recordsRejected, CancellationToken cancellationToken) =>
        _base.CompleteRunAsync(
            runId, recordsRead, recordsWritten, recordsRejected, cancellationToken);
    public Task FailRunAsync(
        Guid runId, string error, CancellationToken cancellationToken) =>
        _base.FailRunAsync(runId, error, cancellationToken);

    public async Task<long> UpsertBatchAsync(
        Guid runId,
        SourceManifest source,
        IReadOnlyCollection<PostalCodeRecord> records,
        CancellationToken cancellationToken)
    {
        if (records.Count == 0) return 0;
        var unique = records
            .GroupBy(record => record.SourceRecordKey, StringComparer.Ordinal)
            .Select(group => group.Last())
            .ToArray();
        var payload = JsonSerializer.Serialize(unique);
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(UpsertSql, connection)
        {
            CommandTimeout = 600
        };
        command.Parameters.Add("@SourceId", SqlDbType.NVarChar, 80).Value = source.Id;
        command.Parameters.Add("@Payload", SqlDbType.NVarChar, -1).Value = payload;
        return Convert.ToInt64(
            await command.ExecuteScalarAsync(cancellationToken),
            System.Globalization.CultureInfo.InvariantCulture);
    }

    private const string UpsertSql = """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        BEGIN TRANSACTION;
        WITH incoming AS
        (
            SELECT
                JSON_VALUE(value, '$.CountryIso') AS CountryIso,
                JSON_VALUE(value, '$.PostalCodeNormalized') AS PostalCodeNormalized,
                JSON_VALUE(value, '$.PostalCode') AS PostalCode,
                JSON_VALUE(value, '$.City') AS City,
                JSON_VALUE(value, '$.StateIso') AS StateIso,
                JSON_VALUE(value, '$.SuburbOrAddress') AS SuburbOrAddress,
                TRY_CONVERT(decimal(9,6), JSON_VALUE(value, '$.Latitude')) AS Latitude,
                TRY_CONVERT(decimal(9,6), JSON_VALUE(value, '$.Longitude')) AS Longitude,
                JSON_VALUE(value, '$.StatKey') AS StatKey,
                TRY_CONVERT(bigint, JSON_VALUE(value, '$.Population')) AS Population,
                JSON_VALUE(value, '$.CountryCallingCode') AS CountryCallingCode,
                JSON_VALUE(value, '$.AreaCode') AS AreaCode,
                JSON_VALUE(value, '$.Admin1Code') AS Admin1Code,
                JSON_VALUE(value, '$.Admin1Name') AS Admin1Name,
                JSON_VALUE(value, '$.Admin2Code') AS Admin2Code,
                JSON_VALUE(value, '$.Admin2Name') AS Admin2Name,
                JSON_VALUE(value, '$.Admin3Code') AS Admin3Code,
                JSON_VALUE(value, '$.Admin3Name') AS Admin3Name,
                JSON_VALUE(value, '$.CoordinateSource') AS CoordinateSource,
                JSON_VALUE(value, '$.SourceRecordKey') AS SourceRecordKey,
                JSON_VALUE(value, '$.SourceUrl') AS SourceUrl,
                TRY_CONVERT(datetimeoffset, JSON_VALUE(value, '$.RetrievedAtUtc'))
                    AS RetrievedAtUtc
            FROM OPENJSON(@Payload)
        )
        MERGE geo.PostalCodeDetail WITH (HOLDLOCK) AS target
        USING incoming AS source
        ON target.CountryIso = source.CountryIso
           AND target.SourceId = @SourceId
           AND target.SourceRecordKey = source.SourceRecordKey
        WHEN MATCHED THEN UPDATE SET
            PostalCodeNormalized = source.PostalCodeNormalized,
            PostalCode = source.PostalCode, City = source.City,
            StateIso = source.StateIso, SuburbOrAddress = source.SuburbOrAddress,
            Latitude = source.Latitude, Longitude = source.Longitude,
            StatKey = source.StatKey, Population = source.Population,
            CountryCallingCode = source.CountryCallingCode,
            AreaCode = source.AreaCode, Admin1Code = source.Admin1Code,
            Admin1Name = source.Admin1Name, Admin2Code = source.Admin2Code,
            Admin2Name = source.Admin2Name, Admin3Code = source.Admin3Code,
            Admin3Name = source.Admin3Name,
            CoordinateSource = source.CoordinateSource,
            SourceUrl = source.SourceUrl, RetrievedAtUtc = source.RetrievedAtUtc,
            UpdatedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED THEN INSERT
            (CountryIso, PostalCodeNormalized, PostalCode, City, StateIso,
             SuburbOrAddress, Latitude, Longitude, StatKey, Population,
             CountryCallingCode, AreaCode, Admin1Code, Admin1Name,
             Admin2Code, Admin2Name, Admin3Code, Admin3Name, CoordinateSource,
             SourceId, SourceRecordKey, SourceUrl, RetrievedAtUtc)
        VALUES
            (source.CountryIso, source.PostalCodeNormalized, source.PostalCode,
             source.City, source.StateIso, source.SuburbOrAddress,
             source.Latitude, source.Longitude, source.StatKey, source.Population,
             source.CountryCallingCode, source.AreaCode, source.Admin1Code,
             source.Admin1Name, source.Admin2Code, source.Admin2Name,
             source.Admin3Code, source.Admin3Name, source.CoordinateSource,
             @SourceId, source.SourceRecordKey, source.SourceUrl,
             source.RetrievedAtUtc);
        DECLARE @count bigint = @@ROWCOUNT;
        COMMIT TRANSACTION;
        SELECT @count;
        """;
}
