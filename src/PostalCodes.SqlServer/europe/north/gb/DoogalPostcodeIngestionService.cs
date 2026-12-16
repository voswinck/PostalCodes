using System.Data;
using System.IO.Compression;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class DoogalPostcodeIngestionService(string connectionString)
{
    public const string ArchiveUrl = "https://www.doogal.co.uk/files/postcodes.zip";

    public async Task<long> RunAsync(string archivePath, CancellationToken cancellationToken)
    {
        var path = Path.GetFullPath(archivePath);
        var retrieved = new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        await using var file = File.OpenRead(path);
        var hash = Convert.ToHexString(await SHA256.HashDataAsync(file, cancellationToken));
        file.Position = 0;
        using var archive = new ZipArchive(file, ZipArchiveMode.Read, leaveOpen: true);
        var entry = archive.Entries.SingleOrDefault(x => x.FullName.Equals("postcodes.csv", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException("Doogal archive must contain postcodes.csv.");

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using (var create = new SqlCommand("""
            CREATE TABLE #DoogalStage
            (
                PostalCodeNormalized nvarchar(40) NOT NULL PRIMARY KEY,
                Road nvarchar(500) NULL, StatKey nvarchar(80) NULL,
                StatKeyYear int NULL, Population bigint NULL
            );
            """, connection))
        {
            await create.ExecuteNonQueryAsync(cancellationToken);
        }

        var data = new DataTable();
        data.Columns.Add("PostalCodeNormalized", typeof(string));
        data.Columns.Add("Road", typeof(string));
        data.Columns.Add("StatKey", typeof(string));
        data.Columns.Add("StatKeyYear", typeof(int));
        data.Columns.Add("Population", typeof(long));
        using var bulk = new SqlBulkCopy(connection) { DestinationTableName = "#DoogalStage", BulkCopyTimeout = 600 };
        foreach (DataColumn column in data.Columns) bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
        long read = 0;
        long retained = 0;
        using (var input = entry.Open())
        {
            foreach (var row in DoogalPostcodeParser.ReadPostalCodeRows(input))
            {
                cancellationToken.ThrowIfCancellationRequested();
                read++;
                if (!row.InUse || row.Road is null && row.StatKey is null && row.Population is null) continue;
                data.Rows.Add(row.Postcode, (object?)row.Road ?? DBNull.Value,
                    (object?)row.StatKey ?? DBNull.Value, (object?)row.StatKeyYear ?? DBNull.Value,
                    (object?)row.Population ?? DBNull.Value);
                retained++;
                if (data.Rows.Count == 10_000)
                {
                    await bulk.WriteToServerAsync(data, cancellationToken);
                    data.Clear();
                }
                if (read % 250_000 == 0) Console.WriteLine($"Read {read:N0}; staged {retained:N0}.");
            }
        }
        if (data.Rows.Count != 0) await bulk.WriteToServerAsync(data, cancellationToken);
        if (read == 0) throw new InvalidDataException("Doogal postcode archive contains no records.");

        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        await using var publish = new SqlCommand("""
            DELETE FROM geo.DoogalPostcodeEnrichment;
            INSERT INTO geo.DoogalPostcodeEnrichment (PostalCodeNormalized, Road, StatKey, StatKeyYear, Population)
            SELECT PostalCodeNormalized, Road, StatKey, StatKeyYear, Population FROM #DoogalStage;
            DELETE FROM geo.DoogalPostcodeSnapshot WHERE SnapshotId = 1;
            INSERT INTO geo.DoogalPostcodeSnapshot
                (SnapshotId, SourceUrl, ArchiveSha256, RetrievedAtUtc, ImportedAtUtc)
            VALUES (1, @Url, @Hash, @Retrieved, SYSUTCDATETIME());
            """, connection, transaction) { CommandTimeout = 1800 };
        publish.Parameters.Add("@Url", SqlDbType.NVarChar, 2048).Value = ArchiveUrl;
        publish.Parameters.Add("@Hash", SqlDbType.Char, 64).Value = hash;
        publish.Parameters.Add("@Retrieved", SqlDbType.DateTimeOffset).Value = retrieved;
        await publish.ExecuteNonQueryAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        Console.WriteLine($"Read {read:N0}; published {retained:N0} postcode enrichments.");
        return retained;
    }
}
