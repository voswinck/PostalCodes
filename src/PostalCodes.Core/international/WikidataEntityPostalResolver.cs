using System.Text.Json;

namespace PostalCodes.Core;

public sealed class WikidataEntityPostalResolver(
    HttpClient httpClient,
    WikipediaPlaceResolver wikipedia)
{
    private readonly Dictionary<string, IReadOnlyDictionary<string, JsonElement>> entityCache =
        new(StringComparer.Ordinal);

    public async Task<WikidataPostalResolution?> ResolveAsync(
        string countryIso,
        string postalCode,
        string? city,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(city)) return null;
        var searchUrl = "https://www.wikidata.org/w/api.php?"
            + "action=wbsearchentities&format=json&limit=5&language=en"
            + "&type=item&search=" + Uri.EscapeDataString(city);
        using var searchRequest = new HttpRequestMessage(HttpMethod.Get, searchUrl);
        searchRequest.Headers.UserAgent.ParseAdd(
            "PostalCodesIngest/1.0 (+Wikidata entity fallback)");
        using var searchResponse = await httpClient.SendAsync(
            searchRequest, cancellationToken);
        if (!searchResponse.IsSuccessStatusCode) return null;
        using var searchDocument = await JsonDocument.ParseAsync(
            await searchResponse.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);
        if (!searchDocument.RootElement.TryGetProperty("search", out var search))
            return null;
        foreach (var result in search.EnumerateArray())
        {
            if (!result.TryGetProperty("id", out var idElement)) continue;
            var id = idElement.GetString();
            if (string.IsNullOrWhiteSpace(id)) continue;
            IReadOnlyDictionary<string, JsonElement> entity;
            try
            {
                entity = await LoadEntityAsync(id, cancellationToken);
            }
            catch (KeyNotFoundException)
            {
                continue;
            }
            if (!entity.TryGetValue("P281", out var postalClaims)
                || !ClaimStrings(postalClaims)
                    .Any(value =>
                        PostalCodeValidator.NormalizePostalCode(value)
                            == PostalCodeValidator.NormalizePostalCode(postalCode)))
                continue;
            var resolvedCity = result.TryGetProperty("label", out var label)
                ? label.GetString()
                : city;
            decimal? latitude = null;
            decimal? longitude = null;
            if (entity.TryGetValue("P625", out var coordinateClaims)
                && TryCoordinate(coordinateClaims, out var lon, out var lat))
            {
                latitude = lat;
                longitude = lon;
            }
            long? population = null;
            if (entity.TryGetValue("P1082", out var populationClaims))
            {
                population = ClaimStrings(populationClaims)
                    .Select(ParsePopulation)
                    .FirstOrDefault(value => value.HasValue);
            }
            var wikipediaUrl = $"https://www.wikidata.org/wiki/{id}";
            if (entity.TryGetValue("sitelink", out var sitelink)
                && sitelink.GetProperty("url").GetString() is { } articleUrl)
                wikipediaUrl = articleUrl;
            var page = await wikipedia.ResolveAsync(resolvedCity ?? city, cancellationToken);
            if (page is not null)
            {
                latitude ??= page.Latitude;
                longitude ??= page.Longitude;
                population ??= page.Population;
                wikipediaUrl = page.PageUrl;
            }
            return new WikidataPostalResolution(
                countryIso,
                PostalCodeValidator.NormalizePostalCode(postalCode),
                resolvedCity,
                null,
                latitude,
                longitude,
                population,
                wikipediaUrl,
                JsonSerializer.Serialize(new
                {
                    wikidataId = id,
                    exactPostalClaim = postalCode,
                    wikipediaConfirmed = page is not null
                }),
                "wikipedia-confirmed-wikidata");
        }
        return null;
    }

    private async Task<IReadOnlyDictionary<string, JsonElement>> LoadEntityAsync(
        string id,
        CancellationToken cancellationToken)
    {
        if (entityCache.TryGetValue(id, out var cached)) return cached;
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"https://www.wikidata.org/wiki/Special:EntityData/{id}.json");
        request.Headers.UserAgent.ParseAdd(
            "PostalCodesIngest/1.0 (+Wikidata EntityData fallback)");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
            return new Dictionary<string, JsonElement>();
        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);
        if (!document.RootElement.TryGetProperty("entities", out var entities)
            || !entities.TryGetProperty(id, out var entity)
            || !entity.TryGetProperty("claims", out var claims))
            return new Dictionary<string, JsonElement>();
        var result = new Dictionary<string, JsonElement>();
        foreach (var claim in claims.EnumerateObject())
            result[claim.Name] = claim.Value.Clone();
        if (entity.TryGetProperty("sitelinks", out var sitelinks)
            && sitelinks.TryGetProperty("enwiki", out var enwiki))
            result["sitelink"] = enwiki.Clone();
        entityCache[id] = result;
        return result;
    }

    private static IEnumerable<string> ClaimStrings(JsonElement claims) =>
        claims.EnumerateArray()
            .Where(claim => claim.TryGetProperty("mainsnak", out _))
            .Select(claim =>
                claim.GetProperty("mainsnak").TryGetProperty("datavalue", out var value)
                    ? value.GetProperty("value").ValueKind switch
                    {
                        JsonValueKind.String => value.GetProperty("value").GetString(),
                        _ => null
                    }
                    : null)
            .Where(value => value is not null)!;

    private static bool TryCoordinate(
        JsonElement claims, out decimal longitude, out decimal latitude)
    {
        longitude = 0;
        latitude = 0;
        foreach (var claim in claims.EnumerateArray())
        {
            if (!claim.GetProperty("mainsnak")
                    .TryGetProperty("datavalue", out var dataValue))
                continue;
            var value = dataValue.GetProperty("value");
            if (!value.TryGetProperty("latitude", out var lat)
                || !value.TryGetProperty("longitude", out var lon))
                continue;
            latitude = lat.GetDecimal();
            longitude = lon.GetDecimal();
            return true;
        }
        return false;
    }

    private static long? ParsePopulation(string value) =>
        long.TryParse(
            value,
            System.Globalization.NumberStyles.Integer,
            System.Globalization.CultureInfo.InvariantCulture,
            out var population)
            ? population
            : null;
}
