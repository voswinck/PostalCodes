using System.Data;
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
        using var table = CreateIncomingTable();
        foreach (var record in unique)
        {
            table.Rows.Add(
                record.CountryIso, record.PostalCodeNormalized, record.PostalCode,
                (object?)record.City ?? DBNull.Value,
                (object?)record.StateIso ?? DBNull.Value,
                (object?)record.SuburbOrAddress ?? DBNull.Value,
                (object?)record.Latitude ?? DBNull.Value,
                (object?)record.Longitude ?? DBNull.Value,
                (object?)record.StatKey ?? DBNull.Value,
                (object?)record.Population ?? DBNull.Value,
                (object?)record.CountryCallingCode ?? DBNull.Value,
                (object?)record.AreaCode ?? DBNull.Value,
                (object?)record.Admin1Code ?? DBNull.Value,
                (object?)record.Admin1Name ?? DBNull.Value,
                (object?)record.Admin2Code ?? DBNull.Value,
                (object?)record.Admin2Name ?? DBNull.Value,
                (object?)record.Admin3Code ?? DBNull.Value,
                (object?)record.Admin3Name ?? DBNull.Value,
                (object?)record.CoordinateSource ?? DBNull.Value,
                record.SourceRecordKey, record.SourceUrl, record.RetrievedAtUtc);
        }
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();
        try
        {
            await using var create = new SqlCommand(StageSql, connection, transaction);
            await create.ExecuteNonQueryAsync(cancellationToken);
            using (var bulk = new SqlBulkCopy(
                       connection, SqlBulkCopyOptions.Default, transaction)
                   {
                       DestinationTableName = "#PostalCodeDetailIncoming",
                       BulkCopyTimeout = 300
                   })
            {
                foreach (DataColumn column in table.Columns)
                    bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                await bulk.WriteToServerAsync(table, cancellationToken);
            }
            await using var merge = new SqlCommand(UpsertSql, connection, transaction)
            {
                CommandTimeout = 600
            };
            merge.Parameters.Add("@SourceId", SqlDbType.NVarChar, 80).Value =
                source.Id;
            var count = Convert.ToInt64(
                await merge.ExecuteScalarAsync(cancellationToken),
                System.Globalization.CultureInfo.InvariantCulture);
            await transaction.CommitAsync(cancellationToken);
            return count;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static DataTable CreateIncomingTable()
    {
        var table = new DataTable();
        table.Columns.Add("CountryIso", typeof(string));
        table.Columns.Add("PostalCodeNormalized", typeof(string));
        table.Columns.Add("PostalCode", typeof(string));
        table.Columns.Add("City", typeof(string));
        table.Columns.Add("StateIso", typeof(string));
        table.Columns.Add("SuburbOrAddress", typeof(string));
        table.Columns.Add("Latitude", typeof(decimal));
        table.Columns.Add("Longitude", typeof(decimal));
        table.Columns.Add("StatKey", typeof(string));
        table.Columns.Add("Population", typeof(long));
        table.Columns.Add("CountryCallingCode", typeof(string));
        table.Columns.Add("AreaCode", typeof(string));
        table.Columns.Add("Admin1Code", typeof(string));
        table.Columns.Add("Admin1Name", typeof(string));
        table.Columns.Add("Admin2Code", typeof(string));
        table.Columns.Add("Admin2Name", typeof(string));
        table.Columns.Add("Admin3Code", typeof(string));
        table.Columns.Add("Admin3Name", typeof(string));
        table.Columns.Add("CoordinateSource", typeof(string));
        table.Columns.Add("SourceRecordKey", typeof(string));
        table.Columns.Add("SourceUrl", typeof(string));
        table.Columns.Add("RetrievedAtUtc", typeof(DateTimeOffset));
        return table;
    }

    private const string StageSql = """
        SELECT TOP (0)
            CountryIso, PostalCodeNormalized, PostalCode, City, StateIso,
            SuburbOrAddress, Latitude, Longitude, StatKey, Population,
            CountryCallingCode, AreaCode, Admin1Code, Admin1Name,
            Admin2Code, Admin2Name, Admin3Code, Admin3Name, CoordinateSource,
            SourceRecordKey, SourceUrl, RetrievedAtUtc
        INTO #PostalCodeDetailIncoming
        FROM geo.PostalCodeDetail;
        CREATE UNIQUE CLUSTERED INDEX IX_PostalCodeDetailIncoming
            ON #PostalCodeDetailIncoming(CountryIso, SourceRecordKey);
        """;

    private const string UpsertSql = """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        MERGE geo.PostalCodeDetail WITH (HOLDLOCK) AS target
        USING #PostalCodeDetailIncoming AS source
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
        SELECT CAST(@@ROWCOUNT AS bigint);
        """;
}
