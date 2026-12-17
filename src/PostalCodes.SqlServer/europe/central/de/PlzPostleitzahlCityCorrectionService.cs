using System.Data;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class PlzPostleitzahlCityCorrectionService(
    PlzPostleitzahlClient client,
    string connectionString)
{
    public async Task<PlzPostleitzahlCityCorrectionResult> RunAsync(
        string cacheDirectory,
        bool forceDownload,
        int? limit,
        CancellationToken cancellationToken)
    {
        if (limit is < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(limit), "The optional limit must be positive.");
        }
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var select = new SqlCommand(
            """
            SELECT TOP (@Limit) postal.PostalCode
            FROM geo.vwPostalCode AS postal
            INNER JOIN geo.PostalCodeObservation AS observation
                ON observation.ObservationId = postal.ObservationId
            WHERE postal.CountryIso = 'DE' AND postal.Population IS NULL
              AND LEN(postal.PostalCode) = 5
              AND postal.PostalCode NOT LIKE '%[^0-9]%'
              AND (@Force = 1 OR NOT EXISTS
                  (SELECT 1 FROM geo.PlzPostleitzahlCity AS previous
                   WHERE previous.CountryIso = postal.CountryIso
                     AND previous.PostalCodeNormalized = observation.PostalCodeNormalized))
            ORDER BY postal.PostalCode;
            """, connection)
        {
            CommandTimeout = 60
        };
        select.Parameters.Add("@Limit", SqlDbType.Int).Value = limit ?? int.MaxValue;
        select.Parameters.Add("@Force", SqlDbType.Bit).Value = forceDownload;
        var postcodes = new List<string>();
        await using (var reader = await select.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                postcodes.Add(reader.GetString(0));
            }
        }

        Console.WriteLine($"Selected {postcodes.Count:N0} DE postcodes with NULL population.");
        var corrected = 0;
        var unmatched = 0;
        foreach (var postcode in postcodes)
        {
            var lookup = await client.FindAsync(postcode, cacheDirectory, forceDownload, cancellationToken);
            await using var upsert = new SqlCommand(
                """
                MERGE geo.PlzPostleitzahlCity WITH (HOLDLOCK) AS target
                USING (SELECT N'DE' AS CountryIso, @Postcode AS PostalCodeNormalized) AS source
                ON target.CountryIso = source.CountryIso
                   AND target.PostalCodeNormalized = source.PostalCodeNormalized
                WHEN MATCHED THEN UPDATE SET City = @City, Status = @Status,
                    SourceUrl = @Url, RetrievedAtUtc = @Retrieved, ContentSha256 = @Hash
                WHEN NOT MATCHED THEN INSERT
                    (CountryIso, PostalCodeNormalized, City, Status, SourceUrl, RetrievedAtUtc, ContentSha256)
                VALUES (N'DE', @Postcode, @City, @Status, @Url, @Retrieved, @Hash);
                """, connection);
            upsert.Parameters.Add("@Postcode", SqlDbType.NVarChar, 40).Value = postcode;
            upsert.Parameters.Add("@City", SqlDbType.NVarChar, 200).Value = (object?)lookup.City ?? DBNull.Value;
            upsert.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = lookup.Status;
            upsert.Parameters.Add("@Url", SqlDbType.NVarChar, 2048).Value = lookup.SourceUrl.AbsoluteUri;
            upsert.Parameters.Add("@Retrieved", SqlDbType.DateTimeOffset).Value = lookup.RetrievedAtUtc;
            upsert.Parameters.Add("@Hash", SqlDbType.Char, 64).Value = (object?)lookup.ContentSha256 ?? DBNull.Value;
            await upsert.ExecuteNonQueryAsync(cancellationToken);
            if (lookup.City is null)
            {
                unmatched++;
                Console.WriteLine($"{postcode}: {lookup.Status}");
            }
            else
            {
                corrected++;
            }
            if ((corrected + unmatched) % 100 == 0)
            {
                Console.WriteLine($"Processed {corrected + unmatched:N0}/{postcodes.Count:N0}; corrected {corrected:N0}, unmatched {unmatched:N0}.");
            }
        }
        return new PlzPostleitzahlCityCorrectionResult(postcodes.Count, corrected, unmatched);
    }
}

public sealed record PlzPostleitzahlCityCorrectionResult(int Candidates, int Corrected, int Unmatched);
