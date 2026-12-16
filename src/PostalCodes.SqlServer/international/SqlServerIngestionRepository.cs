using System.Data;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class SqlServerIngestionRepository : IIngestionRepository
{
    private readonly string _connectionString;
    private bool _initialized;

    public SqlServerIngestionRepository(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("A SQL Server connection string is required.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public async ValueTask DisposeAsync()
    {
        await Task.CompletedTask;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        if (_initialized)
        {
            return;
        }

        var schemaSql = ReadEmbeddedSchema();
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        foreach (var statement in SplitSqlBatches(schemaSql))
        {
            await using var command = new SqlCommand(statement, connection)
            {
                CommandTimeout = 600
            };
            await command.ExecuteNonQueryAsync(cancellationToken);
        }

        _initialized = true;
    }

    public async Task<Guid> StartRunAsync(
        SourceManifest source,
        IngestRequest request,
        CancellationToken cancellationToken)
    {
        var runId = Guid.NewGuid();
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(StartRunSql, connection);
        command.Parameters.AddWithValue("@RunId", runId);
        command.Parameters.AddWithValue("@SourceId", source.Id);
        command.Parameters.AddWithValue("@SourceName", source.Name);
        command.Parameters.AddWithValue("@Provider", (object?)source.Provider ?? DBNull.Value);
        command.Parameters.AddWithValue("@Url", (object?)source.Url ?? DBNull.Value);
        command.Parameters.AddWithValue("@Documentation", (object?)source.Documentation ?? DBNull.Value);
        command.Parameters.AddWithValue("@License", (object?)source.License ?? DBNull.Value);
        command.Parameters.AddWithValue("@Attribution", (object?)source.Attribution ?? DBNull.Value);
        command.Parameters.AddWithValue("@Priority", source.Priority);
        command.Parameters.Add("@StageSource", SqlDbType.Bit).Value = source.Adapter == LocalGbGeoNamesAdapter.Name;
        command.Parameters.Add("@Countries", SqlDbType.NVarChar, -1)
            .Value = JsonSerializer.Serialize(request.Countries);
        await command.ExecuteNonQueryAsync(cancellationToken);
        return runId;
    }

    public async Task<long> UpsertBatchAsync(
        Guid runId,
        SourceManifest source,
        IReadOnlyCollection<PostalCodeRecord> records,
        CancellationToken cancellationToken)
    {
        if (records.Count == 0)
        {
            return 0;
        }

        var uniqueRecords = records
            .GroupBy(x => x.SourceRecordKey, StringComparer.Ordinal)
            .Select(x => x.Last())
            .ToArray();
        if (source.Adapter is "codepoint-open" or LocalGbGeoNamesAdapter.Name
            or DoogalPostcodeAdapter.Name or OnspdAdapter.Name)
        {
            return await UpsertPostalBulkBatchAsync(runId, source, uniqueRecords, cancellationToken);
        }

        var json = JsonSerializer.Serialize(uniqueRecords);
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(UpsertBatchSql, connection)
        {
            CommandTimeout = 300
        };
        command.Parameters.AddWithValue("@RunId", runId);
        command.Parameters.AddWithValue("@SourceId", source.Id);
        command.Parameters.Add("@Payload", SqlDbType.NVarChar, -1).Value = json;
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt64(result, System.Globalization.CultureInfo.InvariantCulture);
    }

    private async Task<long> UpsertPostalBulkBatchAsync(
        Guid runId,
        SourceManifest source,
        IReadOnlyCollection<PostalCodeRecord> records,
        CancellationToken cancellationToken)
    {
        using var table = new DataTable();
        table.Columns.Add("SourceRecordKey", typeof(string));
        table.Columns.Add("PostalCode", typeof(string));
        table.Columns.Add("PostalCodeNormalized", typeof(string));
        table.Columns.Add("StateIso", typeof(string));
        table.Columns.Add("Latitude", typeof(decimal));
        table.Columns.Add("Longitude", typeof(decimal));
        table.Columns.Add("Admin1Code", typeof(string));
        table.Columns.Add("Admin2Code", typeof(string));
        table.Columns.Add("Admin3Code", typeof(string));
        table.Columns.Add("CoordinateSource", typeof(string));
        table.Columns.Add("SourceUrl", typeof(string));
        table.Columns.Add("RetrievedAtUtc", typeof(DateTimeOffset));
        table.Columns.Add("CountryIso", typeof(string));
        table.Columns.Add("City", typeof(string));
        table.Columns.Add("StatKey", typeof(string));
        table.Columns.Add("Admin1Name", typeof(string));
        table.Columns.Add("Admin2Name", typeof(string));
        table.Columns.Add("Admin3Name", typeof(string));
        table.Columns.Add("CoordinateAccuracy", typeof(int));
        table.Columns.Add("CountryCallingCode", typeof(string));
        table.Columns.Add("SuburbOrAddress", typeof(string));
        table.Columns.Add("Population", typeof(long));
        foreach (var record in records)
        {
            table.Rows.Add(
                record.SourceRecordKey, record.PostalCode, record.PostalCodeNormalized,
                (object?)record.StateIso ?? DBNull.Value,
                (object?)record.Latitude ?? DBNull.Value,
                (object?)record.Longitude ?? DBNull.Value,
                (object?)record.Admin1Code ?? DBNull.Value,
                (object?)record.Admin2Code ?? DBNull.Value,
                (object?)record.Admin3Code ?? DBNull.Value,
                (object?)record.CoordinateSource ?? DBNull.Value,
                record.SourceUrl, record.RetrievedAtUtc,
                record.CountryIso, (object?)record.City ?? DBNull.Value,
                (object?)record.StatKey ?? DBNull.Value,
                (object?)record.Admin1Name ?? DBNull.Value,
                (object?)record.Admin2Name ?? DBNull.Value,
                (object?)record.Admin3Name ?? DBNull.Value,
                (object?)record.CoordinateAccuracy ?? DBNull.Value,
                (object?)record.CountryCallingCode ?? DBNull.Value,
                (object?)record.SuburbOrAddress ?? DBNull.Value,
                (object?)record.Population ?? DBNull.Value);
        }

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();
        try
        {
            await using (var create = new SqlCommand(
                """
                SELECT TOP (0) SourceRecordKey, PostalCode, PostalCodeNormalized,
                    StateIso, Latitude, Longitude, Admin1Code, Admin2Code, Admin3Code,
                    CoordinateSource, SourceUrl, RetrievedAtUtc, CountryIso, City, StatKey,
                    Admin1Name, Admin2Name, Admin3Name, CoordinateAccuracy, CountryCallingCode,
                    SuburbOrAddress, Population
                INTO #CodePointIncoming
                FROM geo.PostalCodeObservation;
                CREATE UNIQUE CLUSTERED INDEX IX_CodePointIncoming ON #CodePointIncoming(SourceRecordKey);
                """,
                connection, transaction))
            {
                await create.ExecuteNonQueryAsync(cancellationToken);
            }

            using (var bulk = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, transaction)
            {
                DestinationTableName = "#CodePointIncoming",
                BulkCopyTimeout = 300
            })
            {
                foreach (DataColumn column in table.Columns)
                {
                    bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
                }

                await bulk.WriteToServerAsync(table, cancellationToken);
            }

            await using var upsert = new SqlCommand(
                """
                SET NOCOUNT ON;
                UPDATE target
                SET PostalCode = incoming.PostalCode, PostalCodeNormalized = incoming.PostalCodeNormalized,
                    StateIso = incoming.StateIso, Latitude = incoming.Latitude, Longitude = incoming.Longitude,
                    Admin1Code = incoming.Admin1Code, Admin2Code = incoming.Admin2Code,
                    Admin3Code = incoming.Admin3Code, CoordinateSource = incoming.CoordinateSource,
                    CountryIso = incoming.CountryIso,
                    City = CASE WHEN @IncludeLocality = 1 THEN incoming.City ELSE target.City END,
                    StatKey = CASE WHEN @IncludeLocality = 1 THEN incoming.StatKey ELSE target.StatKey END,
                    Admin1Name = CASE WHEN @IncludeLocality = 1 THEN incoming.Admin1Name ELSE target.Admin1Name END,
                    Admin2Name = CASE WHEN @IncludeLocality = 1 THEN incoming.Admin2Name ELSE target.Admin2Name END,
                    Admin3Name = CASE WHEN @IncludeLocality = 1 THEN incoming.Admin3Name ELSE target.Admin3Name END,
                    CoordinateAccuracy = CASE WHEN @IncludeLocality = 1 THEN incoming.CoordinateAccuracy ELSE target.CoordinateAccuracy END,
                    CountryCallingCode = CASE WHEN @IncludeLocality = 1 THEN incoming.CountryCallingCode ELSE target.CountryCallingCode END,
                    SuburbOrAddress = CASE WHEN @IncludeLocality = 1 THEN incoming.SuburbOrAddress ELSE target.SuburbOrAddress END,
                    Population = CASE WHEN @IncludeLocality = 1 THEN incoming.Population ELSE target.Population END,
                    SourceUrl = incoming.SourceUrl, RetrievedAtUtc = incoming.RetrievedAtUtc,
                    IngestionRunId = @RunId, UpdatedAtUtc = SYSUTCDATETIME()
                FROM geo.PostalCodeObservation AS target
                INNER JOIN #CodePointIncoming AS incoming ON incoming.SourceRecordKey = target.SourceRecordKey
                WHERE target.SourceId = @SourceId;
                DECLARE @updated int = @@ROWCOUNT;

                INSERT geo.PostalCodeObservation
                    (SourceId, SourceRecordKey, IngestionRunId, SourceUrl, RetrievedAtUtc,
                     CountryIso, StateIso, PostalCode, PostalCodeNormalized, Latitude, Longitude,
                     Admin1Code, Admin2Code, Admin3Code, CoordinateSource, CountryCallingCode,
                     City, StatKey, Admin1Name, Admin2Name, Admin3Name, CoordinateAccuracy,
                     SuburbOrAddress, Population)
                SELECT @SourceId, incoming.SourceRecordKey, @RunId, incoming.SourceUrl, incoming.RetrievedAtUtc,
                       incoming.CountryIso, incoming.StateIso, incoming.PostalCode, incoming.PostalCodeNormalized,
                       incoming.Latitude, incoming.Longitude, incoming.Admin1Code, incoming.Admin2Code,
                       incoming.Admin3Code, incoming.CoordinateSource, COALESCE(incoming.CountryCallingCode, N'+44'),
                       incoming.City, incoming.StatKey, incoming.Admin1Name, incoming.Admin2Name,
                       incoming.Admin3Name, incoming.CoordinateAccuracy,
                       incoming.SuburbOrAddress, incoming.Population
                FROM #CodePointIncoming AS incoming
                WHERE NOT EXISTS
                    (SELECT 1 FROM geo.PostalCodeObservation AS existing
                     WHERE existing.SourceId = @SourceId AND existing.SourceRecordKey = incoming.SourceRecordKey);
                SELECT CAST(@updated + @@ROWCOUNT AS bigint);
                """,
                connection, transaction) { CommandTimeout = 300 };
            upsert.Parameters.Add("@SourceId", SqlDbType.NVarChar, 80).Value = source.Id;
            upsert.Parameters.Add("@RunId", SqlDbType.UniqueIdentifier).Value = runId;
            upsert.Parameters.Add("@IncludeLocality", SqlDbType.Bit).Value =
                source.Adapter is LocalGbGeoNamesAdapter.Name
                    or DoogalPostcodeAdapter.Name or OnspdAdapter.Name;
            var written = Convert.ToInt64(await upsert.ExecuteScalarAsync(cancellationToken), CultureInfo.InvariantCulture);
            await transaction.CommitAsync(cancellationToken);
            return written;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task CompleteRunAsync(
        Guid runId,
        long recordsRead,
        long recordsWritten,
        long recordsRejected,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            UPDATE ingest.IngestionRun
            SET Status = 'Completed',
                CompletedAtUtc = SYSUTCDATETIME(),
                RecordsRead = @RecordsRead,
                RecordsWritten = @RecordsWritten,
                RecordsRejected = @RecordsRejected
            WHERE RunId = @RunId;
            """,
            connection);
        command.Parameters.AddWithValue("@RunId", runId);
        command.Parameters.AddWithValue("@RecordsRead", recordsRead);
        command.Parameters.AddWithValue("@RecordsWritten", recordsWritten);
        command.Parameters.AddWithValue("@RecordsRejected", recordsRejected);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<long> UpsertStatisticalPlaceBatchAsync(
        SourceManifest source,
        IReadOnlyCollection<StatisticalPlaceRecord> records,
        DateTimeOffset retrievedAtUtc,
        string? sourceUrl,
        CancellationToken cancellationToken)
    {
        if (records.Count == 0)
        {
            return 0;
        }

        var payload = records.Select(x => new
        {
            x.StatisticalSystem,
            x.StatKey,
            x.Name,
            NormalizedName = GeographicMatcher.NormalizePlaceName(x.Name),
            x.CountryIso,
            x.StateIso,
            x.Admin1Code,
            x.Admin2Code,
            x.Latitude,
            x.Longitude,
            x.Population,
            x.PopulationYear,
            x.PopulationGeography,
            x.IsAdministrativeCenter,
            SourceId = source.Id,
            SourceVersion = x.SourceVersion ?? "unversioned",
            RetrievedAtUtc = retrievedAtUtc,
            SourceUrl = sourceUrl ?? source.Url,
            PostalCodes = x.CrossReferencePostalCodes,
            PostalCodeRelationship = x.CrossReferenceRelationship
        });
        var json = JsonSerializer.Serialize(payload);

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(UpsertStatisticalPlaceBatchSql, connection)
        {
            CommandTimeout = 300
        };
        command.Parameters.AddWithValue("@SourceId", source.Id);
        command.Parameters.AddWithValue("@SourceName", source.Name);
        command.Parameters.AddWithValue("@Provider", (object?)source.Provider ?? DBNull.Value);
        command.Parameters.AddWithValue("@Url", (object?)source.Url ?? DBNull.Value);
        command.Parameters.AddWithValue("@Documentation", (object?)source.Documentation ?? DBNull.Value);
        command.Parameters.AddWithValue("@License", (object?)source.License ?? DBNull.Value);
        command.Parameters.AddWithValue("@Attribution", (object?)source.Attribution ?? DBNull.Value);
        command.Parameters.AddWithValue("@Priority", source.Priority);
        command.Parameters.Add("@Payload", SqlDbType.NVarChar, -1).Value = json;
        var result = await command.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt64(result, CultureInfo.InvariantCulture);
    }

    public async Task FailRunAsync(
        Guid runId,
        string error,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            UPDATE ingest.IngestionRun
            SET Status = 'Failed',
                CompletedAtUtc = SYSUTCDATETIME(),
                Error = @Error
            WHERE RunId = @RunId;
            """,
            connection);
        command.Parameters.AddWithValue("@RunId", runId);
        command.Parameters.AddWithValue("@Error", error);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static string ReadEmbeddedSchema()
    {
        var assembly = typeof(SqlServerIngestionRepository).Assembly;
        const string name = "PostalCodes.SqlServer.Database.Schema.sql";
        using var stream = assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Embedded SQL resource '{name}' was not found.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static IEnumerable<string> SplitSqlBatches(string sql)
    {
        return sql.Split("\nGO", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(x => !string.IsNullOrWhiteSpace(x));
    }

    private const string StartRunSql =
        """
        UPDATE ingest.DataSource
        SET [Name] = @SourceName,
            Provider = @Provider,
            Url = @Url,
            Documentation = @Documentation,
            License = @License,
            Attribution = @Attribution,
            Priority = @Priority,
            IsActive = CASE WHEN @StageSource = 1 THEN 0 ELSE IsActive END,
            UpdatedAtUtc = SYSUTCDATETIME()
        WHERE SourceId = @SourceId;

        IF @@ROWCOUNT = 0
        BEGIN
            INSERT ingest.DataSource
                (SourceId, [Name], Provider, Url, Documentation, License, Attribution, Priority, IsActive)
            VALUES
                (@SourceId, @SourceName, @Provider, @Url, @Documentation,
                 @License, @Attribution, @Priority, CASE WHEN @StageSource = 1 THEN 0 ELSE 1 END);
        END;

        INSERT ingest.IngestionRun
            (RunId, SourceId, Status, StartedAtUtc, RequestedCountries)
        VALUES
            (@RunId, @SourceId, 'Running', SYSUTCDATETIME(), @Countries);
        """;

    private const string UpsertBatchSql =
        """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        BEGIN TRANSACTION;

        WITH incoming AS
        (
            SELECT
                JSON_VALUE(value, '$.CountryIso') AS CountryIso,
                JSON_VALUE(value, '$.StateIso') AS StateIso,
                JSON_VALUE(value, '$.PostalCode') AS PostalCode,
                JSON_VALUE(value, '$.PostalCodeNormalized') AS PostalCodeNormalized,
                JSON_VALUE(value, '$.City') AS City,
                JSON_VALUE(value, '$.SuburbOrAddress') AS SuburbOrAddress,
                TRY_CONVERT(decimal(9,6), JSON_VALUE(value, '$.Latitude')) AS Latitude,
                TRY_CONVERT(decimal(9,6), JSON_VALUE(value, '$.Longitude')) AS Longitude,
                JSON_VALUE(value, '$.Hasc') AS Hasc,
                JSON_VALUE(value, '$.HascRegionName') AS HascRegionName,
                JSON_VALUE(value, '$.StatKey') AS StatKey,
                TRY_CONVERT(bigint, JSON_VALUE(value, '$.Population')) AS Population,
                JSON_VALUE(value, '$.TimeZone') AS TimeZone,
                JSON_VALUE(value, '$.CountryCallingCode') AS CountryCallingCode,
                JSON_VALUE(value, '$.AreaCode') AS AreaCode,
                JSON_VALUE(value, '$.Admin1Code') AS Admin1Code,
                JSON_VALUE(value, '$.Admin1Name') AS Admin1Name,
                JSON_VALUE(value, '$.Admin2Code') AS Admin2Code,
                JSON_VALUE(value, '$.Admin2Name') AS Admin2Name,
                JSON_VALUE(value, '$.Admin3Code') AS Admin3Code,
                JSON_VALUE(value, '$.Admin3Name') AS Admin3Name,
                TRY_CONVERT(int, JSON_VALUE(value, '$.CoordinateAccuracy')) AS CoordinateAccuracy,
                JSON_VALUE(value, '$.CoordinateSource') AS CoordinateSource,
                TRY_CONVERT(int, JSON_VALUE(value, '$.CoordinateAddressCount')) AS CoordinateAddressCount,
                JSON_VALUE(value, '$.SourceRecordKey') AS SourceRecordKey,
                JSON_VALUE(value, '$.SourceUrl') AS SourceUrl,
                TRY_CONVERT(datetimeoffset(7), JSON_VALUE(value, '$.RetrievedAtUtc')) AS RetrievedAtUtc
            FROM OPENJSON(@Payload)
        )
        UPDATE target
        SET StateIso = incoming.StateIso,
            PostalCode = incoming.PostalCode,
            PostalCodeNormalized = incoming.PostalCodeNormalized,
            City = incoming.City,
            SuburbOrAddress = incoming.SuburbOrAddress,
            Latitude = incoming.Latitude,
            Longitude = incoming.Longitude,
            Hasc = incoming.Hasc,
            HascRegionName = incoming.HascRegionName,
            StatKey = incoming.StatKey,
            Population = incoming.Population,
            TimeZone = incoming.TimeZone,
            CountryCallingCode = incoming.CountryCallingCode,
            AreaCode = incoming.AreaCode,
            Admin1Code = incoming.Admin1Code,
            Admin1Name = incoming.Admin1Name,
            Admin2Code = incoming.Admin2Code,
            Admin2Name = incoming.Admin2Name,
            Admin3Code = incoming.Admin3Code,
            Admin3Name = incoming.Admin3Name,
            CoordinateAccuracy = incoming.CoordinateAccuracy,
            CoordinateSource = incoming.CoordinateSource,
            CoordinateAddressCount = incoming.CoordinateAddressCount,
            SourceUrl = incoming.SourceUrl,
            RetrievedAtUtc = incoming.RetrievedAtUtc,
            IngestionRunId = @RunId,
            UpdatedAtUtc = SYSUTCDATETIME()
        FROM geo.PostalCodeObservation AS target
        INNER JOIN incoming
            ON incoming.SourceRecordKey = target.SourceRecordKey
           AND target.SourceId = @SourceId;

        DECLARE @updated int = @@ROWCOUNT;

        WITH incoming AS
        (
            SELECT
                JSON_VALUE(value, '$.CountryIso') AS CountryIso,
                JSON_VALUE(value, '$.StateIso') AS StateIso,
                JSON_VALUE(value, '$.PostalCode') AS PostalCode,
                JSON_VALUE(value, '$.PostalCodeNormalized') AS PostalCodeNormalized,
                JSON_VALUE(value, '$.City') AS City,
                JSON_VALUE(value, '$.SuburbOrAddress') AS SuburbOrAddress,
                TRY_CONVERT(decimal(9,6), JSON_VALUE(value, '$.Latitude')) AS Latitude,
                TRY_CONVERT(decimal(9,6), JSON_VALUE(value, '$.Longitude')) AS Longitude,
                JSON_VALUE(value, '$.Hasc') AS Hasc,
                JSON_VALUE(value, '$.HascRegionName') AS HascRegionName,
                JSON_VALUE(value, '$.StatKey') AS StatKey,
                TRY_CONVERT(bigint, JSON_VALUE(value, '$.Population')) AS Population,
                JSON_VALUE(value, '$.TimeZone') AS TimeZone,
                JSON_VALUE(value, '$.CountryCallingCode') AS CountryCallingCode,
                JSON_VALUE(value, '$.AreaCode') AS AreaCode,
                JSON_VALUE(value, '$.Admin1Code') AS Admin1Code,
                JSON_VALUE(value, '$.Admin1Name') AS Admin1Name,
                JSON_VALUE(value, '$.Admin2Code') AS Admin2Code,
                JSON_VALUE(value, '$.Admin2Name') AS Admin2Name,
                JSON_VALUE(value, '$.Admin3Code') AS Admin3Code,
                JSON_VALUE(value, '$.Admin3Name') AS Admin3Name,
                TRY_CONVERT(int, JSON_VALUE(value, '$.CoordinateAccuracy')) AS CoordinateAccuracy,
                JSON_VALUE(value, '$.CoordinateSource') AS CoordinateSource,
                TRY_CONVERT(int, JSON_VALUE(value, '$.CoordinateAddressCount')) AS CoordinateAddressCount,
                JSON_VALUE(value, '$.SourceRecordKey') AS SourceRecordKey,
                JSON_VALUE(value, '$.SourceUrl') AS SourceUrl,
                TRY_CONVERT(datetimeoffset(7), JSON_VALUE(value, '$.RetrievedAtUtc')) AS RetrievedAtUtc
            FROM OPENJSON(@Payload)
        )
        INSERT geo.PostalCodeObservation
            (SourceId, SourceRecordKey, IngestionRunId, SourceUrl, RetrievedAtUtc,
             CountryIso, StateIso, PostalCode, PostalCodeNormalized, City, SuburbOrAddress,
             Latitude, Longitude, Hasc, HascRegionName, StatKey, Population, TimeZone,
             CountryCallingCode, AreaCode, Admin1Code, Admin1Name, Admin2Code, Admin2Name,
             Admin3Code, Admin3Name, CoordinateAccuracy, CoordinateSource,
             CoordinateAddressCount)
        SELECT
            @SourceId, incoming.SourceRecordKey, @RunId, incoming.SourceUrl, incoming.RetrievedAtUtc,
            incoming.CountryIso, incoming.StateIso, incoming.PostalCode,
            incoming.PostalCodeNormalized, incoming.City, incoming.SuburbOrAddress,
            incoming.Latitude, incoming.Longitude, incoming.Hasc, incoming.HascRegionName,
            incoming.StatKey, incoming.Population, incoming.TimeZone,
            incoming.CountryCallingCode, incoming.AreaCode, incoming.Admin1Code,
            incoming.Admin1Name, incoming.Admin2Code, incoming.Admin2Name,
            incoming.Admin3Code, incoming.Admin3Name, incoming.CoordinateAccuracy,
            incoming.CoordinateSource, incoming.CoordinateAddressCount
        FROM incoming
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM geo.PostalCodeObservation AS existing
            WHERE existing.SourceId = @SourceId
              AND existing.SourceRecordKey = incoming.SourceRecordKey
        );

        DECLARE @inserted int = @@ROWCOUNT;
        COMMIT TRANSACTION;
        SELECT CAST(@updated + @inserted AS bigint);
        """;

    private const string UpsertStatisticalPlaceBatchSql =
        """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        BEGIN TRANSACTION;

        UPDATE ingest.DataSource
        SET [Name] = @SourceName,
            Provider = @Provider,
            [Url] = @Url,
            Documentation = @Documentation,
            License = @License,
            Attribution = @Attribution,
            Priority = @Priority,
            UpdatedAtUtc = SYSUTCDATETIME()
        WHERE SourceId = @SourceId;

        IF @@ROWCOUNT = 0
        BEGIN
            INSERT ingest.DataSource
                (SourceId, [Name], Provider, [Url], Documentation, License, Attribution, Priority)
            VALUES
                (@SourceId, @SourceName, @Provider, @Url, @Documentation,
                 @License, @Attribution, @Priority);
        END;

        WITH incoming AS
        (
            SELECT
                JSON_VALUE(value, '$.SourceId') AS SourceId,
                JSON_VALUE(value, '$.StatisticalSystem') AS StatisticalSystem,
                JSON_VALUE(value, '$.StatKey') AS StatKey,
                JSON_VALUE(value, '$.SourceVersion') AS SourceVersion,
                JSON_VALUE(value, '$.CountryIso') AS CountryIso,
                JSON_VALUE(value, '$.Name') AS [Name],
                JSON_VALUE(value, '$.NormalizedName') AS NormalizedName,
                JSON_VALUE(value, '$.StateIso') AS StateIso,
                JSON_VALUE(value, '$.Admin1Code') AS Admin1Code,
                JSON_VALUE(value, '$.Admin2Code') AS Admin2Code,
                TRY_CONVERT(decimal(9,6), JSON_VALUE(value, '$.Latitude')) AS Latitude,
                TRY_CONVERT(decimal(9,6), JSON_VALUE(value, '$.Longitude')) AS Longitude,
                TRY_CONVERT(bigint, JSON_VALUE(value, '$.Population')) AS Population,
                TRY_CONVERT(int, JSON_VALUE(value, '$.PopulationYear')) AS PopulationYear,
                JSON_VALUE(value, '$.PopulationGeography') AS PopulationGeography,
                CONVERT(bit, JSON_VALUE(value, '$.IsAdministrativeCenter')) AS IsAdministrativeCenter,
                TRY_CONVERT(datetimeoffset(7), JSON_VALUE(value, '$.RetrievedAtUtc')) AS RetrievedAtUtc,
                JSON_VALUE(value, '$.SourceUrl') AS SourceUrl
            FROM OPENJSON(@Payload)
        )
        MERGE stats.StatisticalPlace AS target
        USING incoming AS source
          ON target.SourceId = source.SourceId
         AND target.StatisticalSystem = source.StatisticalSystem
         AND target.StatKey = source.StatKey
         AND target.SourceVersion = source.SourceVersion
        WHEN MATCHED THEN UPDATE SET
            CountryIso = source.CountryIso,
            [Name] = source.[Name],
            NormalizedName = source.NormalizedName,
            StateIso = source.StateIso,
            Admin1Code = source.Admin1Code,
            Admin2Code = source.Admin2Code,
            Latitude = source.Latitude,
            Longitude = source.Longitude,
            Population = source.Population,
            PopulationYear = source.PopulationYear,
            PopulationGeography = source.PopulationGeography,
            IsAdministrativeCenter = source.IsAdministrativeCenter,
            RetrievedAtUtc = source.RetrievedAtUtc,
            SourceUrl = source.SourceUrl
        WHEN NOT MATCHED THEN INSERT
            (SourceId, StatisticalSystem, StatKey, SourceVersion, CountryIso,
             [Name], NormalizedName, StateIso, Admin1Code, Admin2Code,
             Latitude, Longitude, Population, PopulationYear, PopulationGeography,
             IsAdministrativeCenter, RetrievedAtUtc, SourceUrl)
        VALUES
            (source.SourceId, source.StatisticalSystem, source.StatKey,
             source.SourceVersion, source.CountryIso, source.[Name],
             source.NormalizedName, source.StateIso, source.Admin1Code,
             source.Admin2Code, source.Latitude, source.Longitude,
             source.Population, source.PopulationYear, source.PopulationGeography,
             source.IsAdministrativeCenter, source.RetrievedAtUtc, source.SourceUrl);

        WITH incomingPostcodes AS
        (
            SELECT
                place.StatisticalPlaceId,
                postal.value AS PostalCode,
                UPPER(REPLACE(REPLACE(REPLACE(postal.value, ' ', ''), '-', ''), N' ', ''))
                    AS PostalCodeNormalized,
                JSON_VALUE(record.value, '$.PostalCodeRelationship') AS Relationship,
                JSON_VALUE(record.value, '$.SourceId') AS SourceId,
                JSON_VALUE(record.value, '$.SourceVersion') AS SourceVersion
            FROM OPENJSON(@Payload) AS record
            CROSS APPLY OPENJSON(record.value, '$.PostalCodes') AS postal
            INNER JOIN stats.StatisticalPlace AS place
                ON place.SourceId = JSON_VALUE(record.value, '$.SourceId')
               AND place.StatisticalSystem = JSON_VALUE(record.value, '$.StatisticalSystem')
               AND place.StatKey = JSON_VALUE(record.value, '$.StatKey')
               AND place.SourceVersion = JSON_VALUE(record.value, '$.SourceVersion')
            WHERE LEN(LTRIM(RTRIM(postal.value))) > 0
        )
        MERGE stats.StatisticalPlacePostalCode AS target
        USING incomingPostcodes AS source
          ON target.StatisticalPlaceId = source.StatisticalPlaceId
         AND target.PostalCodeNormalized = source.PostalCodeNormalized
         AND target.Relationship = source.Relationship
         AND target.SourceId = source.SourceId
         AND target.SourceVersion = source.SourceVersion
        WHEN NOT MATCHED THEN INSERT
            (StatisticalPlaceId, PostalCode, PostalCodeNormalized, Relationship,
             SourceId, SourceVersion, IsAdministrativeSeat)
        VALUES
            (source.StatisticalPlaceId, source.PostalCode,
             source.PostalCodeNormalized, source.Relationship,
             source.SourceId,              source.SourceVersion,
             CASE source.Relationship WHEN N'administrative-seat' THEN 1 ELSE 0 END);

        COMMIT TRANSACTION;
        SELECT COUNT(*) FROM OPENJSON(@Payload);
        """;
}
