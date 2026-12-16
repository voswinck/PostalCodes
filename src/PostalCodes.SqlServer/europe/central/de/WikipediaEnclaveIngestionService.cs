using System.Data;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class WikipediaEnclaveIngestionService(
    WikipediaEnclaveClient client, string connectionString)
{
    public async Task<int> RunAsync(
        string cacheDirectory, bool forceDownload, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        var matched = 0;
        foreach (var reference in WikipediaEnclaveClient.References)
        {
            await using var exists = new SqlCommand(
                """
                SELECT CASE WHEN EXISTS
                    (SELECT 1 FROM geo.PostalCodeObservation
                     WHERE CountryIso = @Country AND PostalCodeNormalized = @Postcode)
                    THEN 1 ELSE 0 END;
                """, connection);
            exists.Parameters.Add("@Country", SqlDbType.Char, 2).Value = reference.PostalCountryIso;
            exists.Parameters.Add("@Postcode", SqlDbType.NVarChar, 40).Value = reference.PostalCode;
            if ((int)(await exists.ExecuteScalarAsync(cancellationToken))! == 0)
            {
                Console.WriteLine($"{reference.PostalCountryIso}/{reference.PostalCode}: no postal observation; skipped.");
                continue;
            }
            var lookup = await client.FindAsync(reference, cacheDirectory, forceDownload, cancellationToken);
            await using var upsert = new SqlCommand(
                """
                MERGE geo.WikipediaEnclaveEnrichment WITH (HOLDLOCK) AS target
                USING (SELECT @Country AS CountryIso, @Postcode AS PostalCodeNormalized) AS source
                ON target.CountryIso = source.CountryIso AND target.PostalCodeNormalized = source.PostalCodeNormalized
                WHEN MATCHED THEN UPDATE SET City = @City, LocalityCountryIso = @LocalityCountry,
                    LocalityStateIso = @State, LocalPostalCode = @LocalPostcode,
                    Population = @Population, PopulationYear = @Year, PopulationGeography = @Geography,
                    CountryCallingCode = @CallingCode, AreaCode = @AreaCode,
                    SourceUrl = @Url, RetrievedAtUtc = @Retrieved, ContentSha256 = @Hash,
                    TelephoneSourceUrl = @TelephoneUrl, TelephoneRetrievedAtUtc = @TelephoneRetrieved,
                    TelephoneContentSha256 = @TelephoneHash
                WHEN NOT MATCHED THEN INSERT
                    (CountryIso, PostalCodeNormalized, City, LocalityCountryIso, LocalityStateIso,
                     LocalPostalCode, Population, PopulationYear, PopulationGeography,
                     CountryCallingCode, AreaCode, SourceUrl, RetrievedAtUtc, ContentSha256,
                     TelephoneSourceUrl, TelephoneRetrievedAtUtc, TelephoneContentSha256)
                VALUES (@Country, @Postcode, @City, @LocalityCountry, @State, @LocalPostcode,
                    @Population, @Year, @Geography, @CallingCode, @AreaCode, @Url, @Retrieved, @Hash,
                    @TelephoneUrl, @TelephoneRetrieved, @TelephoneHash);
                """, connection);
            upsert.Parameters.Add("@Country", SqlDbType.Char, 2).Value = reference.PostalCountryIso;
            upsert.Parameters.Add("@Postcode", SqlDbType.NVarChar, 40).Value = reference.PostalCode;
            upsert.Parameters.Add("@City", SqlDbType.NVarChar, 200).Value = lookup.Place.City;
            upsert.Parameters.Add("@LocalityCountry", SqlDbType.Char, 2).Value = reference.LocalityCountryIso;
            upsert.Parameters.Add("@State", SqlDbType.NVarChar, 20).Value = reference.LocalityStateIso;
            upsert.Parameters.Add("@LocalPostcode", SqlDbType.NVarChar, 40).Value = reference.LocalPostalCode;
            upsert.Parameters.Add("@Population", SqlDbType.BigInt).Value = lookup.Place.Population;
            upsert.Parameters.Add("@Year", SqlDbType.Int).Value = lookup.Place.PopulationYear;
            upsert.Parameters.Add("@Geography", SqlDbType.NVarChar, 200).Value = lookup.Place.PopulationGeography;
            upsert.Parameters.Add("@CallingCode", SqlDbType.NVarChar, 20).Value = lookup.CountryCallingCode;
            upsert.Parameters.Add("@AreaCode", SqlDbType.NVarChar, 40).Value = lookup.Place.AreaCode;
            upsert.Parameters.Add("@Url", SqlDbType.NVarChar, 2048).Value = reference.ArticleUrl.AbsoluteUri;
            upsert.Parameters.Add("@Retrieved", SqlDbType.DateTimeOffset).Value = lookup.RetrievedAtUtc;
            upsert.Parameters.Add("@Hash", SqlDbType.Char, 64).Value = lookup.ContentSha256;
            upsert.Parameters.Add("@TelephoneUrl", SqlDbType.NVarChar, 2048).Value = reference.TelephoneUrl.AbsoluteUri;
            upsert.Parameters.Add("@TelephoneRetrieved", SqlDbType.DateTimeOffset).Value = lookup.TelephoneRetrievedAtUtc;
            upsert.Parameters.Add("@TelephoneHash", SqlDbType.Char, 64).Value = lookup.TelephoneContentSha256;
            await upsert.ExecuteNonQueryAsync(cancellationToken);
            matched++;
            Console.WriteLine($"{reference.PostalCountryIso}/{reference.PostalCode}: {lookup.Place.City}, "
                + $"population {lookup.Place.Population} ({lookup.Place.PopulationYear}), "
                + $"{lookup.CountryCallingCode} {lookup.Place.AreaCode}.");
        }
        return matched;
    }
}
