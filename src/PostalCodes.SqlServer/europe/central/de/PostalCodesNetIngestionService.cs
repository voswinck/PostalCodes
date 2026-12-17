using System.Data;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class PostalCodesNetIngestionService(
    PostalCodesNetClient client,
    string connectionString)
{
    public async Task<PostalCodesNetIngestionResult> RunAsync(
        string countryIso,
        string countrySlug,
        string cacheDirectory,
        bool forceDownload,
        int? limit,
        CancellationToken cancellationToken)
    {
        if (countryIso.Length != 2 || countryIso.Any(c => !char.IsAsciiLetterUpper(c)))
        {
            throw new ArgumentException("The country must be a two-letter uppercase ISO code.", nameof(countryIso));
        }
        _ = PostalCodesNetClient.GetUrl(countrySlug, "test");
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
            WHERE postal.CountryIso = @CountryIso AND postal.Population IS NULL
              AND (@CountryIso <> N'DE'
                   OR (LEN(postal.PostalCode) = 5
                       AND postal.PostalCode NOT LIKE '%[^0-9]%'))
              AND (@Force = 1 OR NOT EXISTS
                  (SELECT 1 FROM geo.PostalCodesNetEnrichment AS previous
                   WHERE previous.CountryIso = postal.CountryIso
                     AND previous.PostalCodeNormalized = observation.PostalCodeNormalized))
            ORDER BY postal.PostalCode;
            """, connection)
        {
            CommandTimeout = 600
        };
        select.Parameters.Add("@Limit", SqlDbType.Int).Value = limit ?? int.MaxValue;
        select.Parameters.Add("@CountryIso", SqlDbType.Char, 2).Value = countryIso;
        select.Parameters.Add("@Force", SqlDbType.Bit).Value = forceDownload;
        var postcodes = new List<string>();
        await using (var reader = await select.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                postcodes.Add(reader.GetString(0));
            }
        }

        Console.WriteLine($"Selected {postcodes.Count:N0} {countryIso} postcodes with NULL population.");
        var matched = 0;
        var unmatched = 0;
        foreach (var postcode in postcodes)
        {
            var lookup = await client.FindAsync(
                countrySlug, postcode, cacheDirectory, forceDownload, cancellationToken);
            await using var upsert = new SqlCommand(
                """
                MERGE geo.PostalCodesNetEnrichment WITH (HOLDLOCK) AS target
                USING (SELECT @CountryIso AS CountryIso, @Postcode AS PostalCodeNormalized) AS source
                ON target.CountryIso = source.CountryIso
                   AND target.PostalCodeNormalized = source.PostalCodeNormalized
                WHEN MATCHED THEN UPDATE SET
                    City = @City, Residents = @Residents, DistrictPopulation = @DistrictPopulation, PopulationYear = @Year,
                    PopulationGeography = @Geography, Status = @Status, SourceUrl = @Url,
                    RetrievedAtUtc = @Retrieved, ContentSha256 = @Hash
                WHEN NOT MATCHED THEN INSERT
                    (CountryIso, PostalCodeNormalized, City, Residents, DistrictPopulation, PopulationYear,
                     PopulationGeography, Status, SourceUrl, RetrievedAtUtc, ContentSha256)
                VALUES (@CountryIso, @Postcode, @City, @Residents, @DistrictPopulation, @Year, @Geography,
                    @Status, @Url, @Retrieved, @Hash);
                """, connection);
            upsert.Parameters.Add("@CountryIso", SqlDbType.Char, 2).Value = countryIso;
            upsert.Parameters.Add("@Postcode", SqlDbType.NVarChar, 40).Value =
                PostalCodeValidator.NormalizePostalCode(postcode);
            upsert.Parameters.Add("@City", SqlDbType.NVarChar, 200).Value =
                (object?)lookup.Place?.Municipality ?? DBNull.Value;
            upsert.Parameters.Add("@Residents", SqlDbType.BigInt).Value =
                (object?)lookup.Place?.Residents ?? DBNull.Value;
            upsert.Parameters.Add("@DistrictPopulation", SqlDbType.BigInt).Value =
                (object?)lookup.Place?.DistrictPopulation ?? DBNull.Value;
            upsert.Parameters.Add("@Year", SqlDbType.Int).Value =
                (object?)lookup.Place?.PopulationYear ?? DBNull.Value;
            upsert.Parameters.Add("@Geography", SqlDbType.NVarChar, 200).Value =
                (object?)lookup.Place?.PopulationGeography ?? DBNull.Value;
            upsert.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = lookup.Status;
            upsert.Parameters.Add("@Url", SqlDbType.NVarChar, 2048).Value = lookup.SourceUrl.AbsoluteUri;
            upsert.Parameters.Add("@Retrieved", SqlDbType.DateTimeOffset).Value = lookup.RetrievedAtUtc;
            upsert.Parameters.Add("@Hash", SqlDbType.Char, 64).Value =
                (object?)lookup.ContentSha256 ?? DBNull.Value;
            await upsert.ExecuteNonQueryAsync(cancellationToken);
            if (lookup.Place is null)
            {
                unmatched++;
                Console.WriteLine($"{postcode}: {lookup.Status}");
            }
            else
            {
                matched++;
            }
            if ((matched + unmatched) % 100 == 0)
            {
                Console.WriteLine($"Processed {matched + unmatched:N0}/{postcodes.Count:N0}; matched {matched:N0}, unmatched {unmatched:N0}.");
            }
        }

        return new PostalCodesNetIngestionResult(postcodes.Count, matched, unmatched);
    }
}

public sealed record PostalCodesNetIngestionResult(int Candidates, int Matched, int Unmatched);
