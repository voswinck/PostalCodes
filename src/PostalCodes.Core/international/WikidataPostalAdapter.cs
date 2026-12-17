using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace PostalCodes.Core;

public sealed class WikidataPostalAdapter(HttpClient httpClient) : ISourceAdapter
{
    public const string Name = "wikidata-postal";

    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var countries = request.Countries.Count == 0
            ? manifest.Countries
            : request.Countries;
        var resolver = new WikidataPostalResolver(httpClient);
        foreach (var rawCountry in countries.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var country = rawCountry.ToUpperInvariant();
            var results = await resolver.ResolveAsync(country, cancellationToken);
            if (results.Count == 0)
                throw new InvalidOperationException(
                    $"Wikidata returned no postal-code observations for {country}; "
                    + "the query may be unavailable or the country may have no P281 claims.");
            foreach (var result in results)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (result.PostalCode.Length > 40)
                    continue;
                if (!IsPlausiblePostalShape(country, result.PostalCode))
                    continue;
                yield return new PostalCodeRecord
                {
                    CountryIso = country,
                    PostalCode = result.PostalCode,
                    PostalCodeNormalized = result.PostalCode,
                    City = country == "DK"
                        ? DanishLocalityNormalizer.NormalizeCity(result.City)
                        : result.City,
                    StateIso = result.StateIso,
                    Latitude = result.Latitude,
                    Longitude = result.Longitude,
                    Population = result.Population,
                    CoordinateSource = result.Latitude.HasValue
                        ? "Wikidata P625"
                        : null,
                    SourceRecordKey = Convert.ToHexString(SHA256.HashData(
                        Encoding.UTF8.GetBytes(
                            $"{country}|{result.PostalCode}|{result.Evidence}"))),
                    SourceUrl = result.WikipediaUrl,
                    RetrievedAtUtc = DateTimeOffset.UtcNow
                };
            }
        }
    }

    private static bool IsPlausiblePostalShape(string countryIso, string postalCode)
    {
        return countryIso switch
        {
            "DE" => postalCode.Length == 5
                && postalCode.All(char.IsAsciiDigit),
            "DK" => postalCode.Length == 4
                && postalCode.All(char.IsAsciiDigit),
            _ => true
        };
    }
}
