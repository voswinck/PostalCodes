using System.Data;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class DoogalCityCorrectionService(DoogalPostcodeClient client, string connectionString)
{
    public async Task<RoyalMailCityCorrectionResult> RunAsync(
        string cacheDirectory, bool forceDownload, int? limit, CancellationToken cancellationToken)
    {
        if (limit is < 1) throw new ArgumentOutOfRangeException(nameof(limit));
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var select = new SqlCommand("""
            SELECT TOP (@Limit) r.PostalCodeNormalized
            FROM geo.RoyalMailPostcodeCity AS r
            LEFT JOIN geo.DoogalPostcodeCity AS d ON d.PostalCodeNormalized = r.PostalCodeNormalized
            WHERE r.CountryIso = N'GB'
              AND (r.City IS NULL OR r.City LIKE N'%,%' OR r.City LIKE N'%/%'
                   OR LOWER(RTRIM(r.City)) LIKE N'% ward')
              AND (d.PostalCodeNormalized IS NULL OR (@Force = 1 AND d.City IS NULL))
            ORDER BY r.PostalCodeNormalized;
            """, connection);
        select.Parameters.Add("@Limit", SqlDbType.Int).Value = limit ?? int.MaxValue;
        select.Parameters.Add("@Force", SqlDbType.Bit).Value = forceDownload;
        var postcodes = new List<string>();
        await using (var reader = await select.ExecuteReaderAsync(cancellationToken))
            while (await reader.ReadAsync(cancellationToken)) postcodes.Add(reader.GetString(0));

        var matched = 0;
        var processed = 0;
        foreach (var postcode in postcodes)
        {
            var formatted = postcode.Insert(postcode.Length - 3, " ");
            var lookup = await client.FindAsync(formatted, cacheDirectory, forceDownload, cancellationToken);
            await using var upsert = new SqlCommand("""
                MERGE geo.DoogalPostcodeCity WITH (HOLDLOCK) AS target
                USING (SELECT @Postcode AS PostalCodeNormalized) AS source
                ON target.PostalCodeNormalized = source.PostalCodeNormalized
                WHEN MATCHED AND target.City IS NULL THEN UPDATE SET
                    City = @City, SourceUrl = @Url, RetrievedAtUtc = @Retrieved, ContentSha256 = @Hash
                WHEN NOT MATCHED THEN INSERT (PostalCodeNormalized, City, SourceUrl, RetrievedAtUtc, ContentSha256)
                    VALUES (@Postcode, @City, @Url, @Retrieved, @Hash);
                """, connection);
            upsert.Parameters.Add("@Postcode", SqlDbType.NVarChar, 40).Value = postcode;
            upsert.Parameters.Add("@City", SqlDbType.NVarChar, 200).Value = (object?)lookup.City ?? DBNull.Value;
            upsert.Parameters.Add("@Url", SqlDbType.NVarChar, 2048).Value = lookup.Url.AbsoluteUri;
            upsert.Parameters.Add("@Retrieved", SqlDbType.DateTimeOffset).Value = lookup.RetrievedAtUtc;
            upsert.Parameters.Add("@Hash", SqlDbType.Char, 64).Value = (object?)lookup.ContentSha256 ?? DBNull.Value;
            await upsert.ExecuteNonQueryAsync(cancellationToken);
            if (lookup.City is not null) matched++;
            else Console.WriteLine($"Unresolved Doogal postcode: {formatted}");
            processed++;
            if (processed % 50 == 0)
                Console.WriteLine($"Processed {processed:N0}/{postcodes.Count:N0}; matched {matched:N0}.");
        }
        return new RoyalMailCityCorrectionResult(postcodes.Count, matched, postcodes.Count - matched);
    }
}
