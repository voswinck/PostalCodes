using System.Data;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class GoogleGeocodingCityCorrectionService(
    GoogleGeocodingClient client,
    string connectionString)
{
    public async Task<RoyalMailCityCorrectionResult> RunAsync(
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
            SELECT TOP (@Limit) PostalCodeNormalized
            FROM geo.RoyalMailPostcodeCity
            WHERE CountryIso = N'GB'
              AND (City IS NULL OR City LIKE N'%,%' OR City LIKE N'%/%'
                   OR LOWER(RTRIM(City)) LIKE N'% ward')
            ORDER BY PostalCodeNormalized;
            """, connection);
        select.Parameters.Add("@Limit", SqlDbType.Int).Value = limit ?? int.MaxValue;
        var postcodes = new List<string>();
        await using (var reader = await select.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                postcodes.Add(reader.GetString(0));
            }
        }

        var corrected = 0;
        var notFound = 0;
        foreach (var postcode in postcodes)
        {
            var city = await client.FindCityAsync(postcode, cancellationToken);
            if (city is null)
            {
                Console.WriteLine($"Unresolved (no exact, unambiguous Google city): {postcode}");
                notFound++;
                continue;
            }

            await using var update = new SqlCommand(
                """
                UPDATE geo.RoyalMailPostcodeCity
                SET City = @City, SourceUrl = @SourceUrl,
                    RetrievedAtUtc = @RetrievedAtUtc, UpdatedAtUtc = SYSUTCDATETIME()
                WHERE CountryIso = N'GB' AND PostalCodeNormalized = @Postcode
                  AND (City IS NULL OR City LIKE N'%,%' OR City LIKE N'%/%'
                       OR LOWER(RTRIM(City)) LIKE N'% ward');
                """, connection);
            update.Parameters.Add("@City", SqlDbType.NVarChar, 200).Value = city;
            update.Parameters.Add("@SourceUrl", SqlDbType.NVarChar, 2048).Value = GoogleGeocodingClient.EndpointUrl;
            update.Parameters.Add("@RetrievedAtUtc", SqlDbType.DateTimeOffset).Value = DateTimeOffset.UtcNow;
            update.Parameters.Add("@Postcode", SqlDbType.NVarChar, 40).Value = postcode;
            corrected += await update.ExecuteNonQueryAsync(cancellationToken);
        }

        return new RoyalMailCityCorrectionResult(postcodes.Count, corrected, notFound);
    }
}
