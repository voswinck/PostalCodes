using System.Net;
using System.Diagnostics;
using System.Text.Json;

namespace PostalCodes.Core;

public sealed record WikidataPostalResolution(
    string CountryIso,
    string PostalCode,
    string? City,
    string? StateIso,
    decimal? Latitude,
    decimal? Longitude,
    long? Population,
    string WikipediaUrl,
    string Evidence,
    string SourceId = "wikidata-postal");

public sealed class WikidataPostalResolver(HttpClient httpClient)
{
    private const string Endpoint = "https://query.wikidata.org/sparql";

    public async Task<IReadOnlyList<WikidataPostalResolution>> ResolveAsync(
        string countryIso,
        CancellationToken cancellationToken)
    {
        const int pageSize = 5_000;
        var all = new List<WikidataPostalResolution>();
        for (var offset = 0; ; offset += pageSize)
        {
            var page = await ResolvePageAsync(
                countryIso, [], pageSize, offset, cancellationToken);
            all.AddRange(page);
            if (page.Count < pageSize) break;
        }
        return all
            .GroupBy(result => result.PostalCode, StringComparer.Ordinal)
            .Select(group => group
                .OrderByDescending(result => result.Population ?? -1)
                .ThenBy(result => result.City, StringComparer.Ordinal)
                .First())
            .ToArray();
    }

    public Task<IReadOnlyList<WikidataPostalResolution>> ResolveAsync(
        string countryIso,
        IReadOnlyCollection<string> postalCodes,
        CancellationToken cancellationToken)
        => ResolvePageAsync(countryIso, postalCodes, 100_000, 0, cancellationToken);

    private async Task<IReadOnlyList<WikidataPostalResolution>> ResolvePageAsync(
        string countryIso,
        IReadOnlyCollection<string> postalCodes,
        int limit,
        int offset,
        CancellationToken cancellationToken)
    {
        if (countryIso.Length != 2)
            throw new ArgumentException("A two-letter ISO country is required.", nameof(countryIso));
        var postalValues = postalCodes.Count == 0
            ? ""
            : "VALUES ?postal { "
              + string.Join(
                  " ",
                  postalCodes
                      .Select(postal => postal.Replace("\"", "", StringComparison.Ordinal))
                      .Select(postal => $"\"{postal}\""))
              + " }";
        var query = $$"""
            PREFIX wdt: <http://www.wikidata.org/prop/direct/>
            PREFIX wd: <http://www.wikidata.org/entity/>
            PREFIX schema: <http://schema.org/>
            PREFIX wikibase: <http://wikiba.se/ontology#>
            PREFIX bd: <http://www.bigdata.com/rdf#>
            SELECT ?item ?postal ?itemLabel ?stateIso ?population
                   ?coord ?article WHERE {
              {{postalValues}}
              ?country wdt:P297 "{{countryIso.ToUpperInvariant()}}".
              ?item wdt:P17 ?country;
                    wdt:P281 ?postal.
              OPTIONAL { ?item wdt:P1082 ?population. }
              OPTIONAL { ?item wdt:P625 ?coord. }
              OPTIONAL { ?item wdt:P131 ?state.
                         ?state wdt:P300 ?stateIso. }
              OPTIONAL {
                ?article schema:about ?item;
                         schema:isPartOf <https://en.wikipedia.org/>.
              }
              SERVICE wikibase:label { bd:serviceParam wikibase:language "en". }
            }
            ORDER BY ?item ?postal
            LIMIT {{limit}}
            OFFSET {{offset}}
            """;
        using var response = await SendWithRetryAsync(query, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            if (response.StatusCode is HttpStatusCode.TooManyRequests
                or HttpStatusCode.BadGateway
                or HttpStatusCode.InternalServerError
                or HttpStatusCode.GatewayTimeout
                or HttpStatusCode.ServiceUnavailable)
                return [];
            throw new InvalidOperationException(
                $"Wikidata query returned HTTP {(int)response.StatusCode} for {countryIso}.");
        }

        var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
        responseJson = responseJson
            .Replace("\r", " ", StringComparison.Ordinal)
            .Replace("\n", " ", StringComparison.Ordinal)
            .Replace("\t", " ", StringComparison.Ordinal);
        using var document = JsonDocument.Parse(responseJson);
        var bindings = document.RootElement
            .GetProperty("results")
            .GetProperty("bindings");
        var results = new List<WikidataPostalResolution>();
        foreach (var binding in bindings.EnumerateArray())
        {
            var postal = StringValue(binding, "postal");
            if (string.IsNullOrWhiteSpace(postal)) continue;
            var normalized = PostalCodeValidator.NormalizePostalCode(postal);
            if (normalized.Length == 0) continue;
            var point = StringValue(binding, "coord");
            decimal? latitude = null;
            decimal? longitude = null;
            if (TryParsePoint(point, out var parsedLongitude, out var parsedLatitude))
            {
                longitude = parsedLongitude;
                latitude = parsedLatitude;
            }
            long? population = null;
            if (long.TryParse(
                    StringValue(binding, "population"),
                    System.Globalization.NumberStyles.Integer,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out var parsedPopulation)
                && parsedPopulation >= 0)
                population = parsedPopulation;
            var itemUrl = StringValue(binding, "item") ?? "";
            var article = StringValue(binding, "article");
            var sourceUrl = string.IsNullOrWhiteSpace(article) ? itemUrl : article;
            results.Add(new WikidataPostalResolution(
                countryIso,
                normalized,
                EmptyToNull(StringValue(binding, "itemLabel")),
                EmptyToNull(StringValue(binding, "stateIso")),
                latitude,
                longitude,
                population,
                sourceUrl,
                itemUrl));
        }

        return results
            .GroupBy(result => result.PostalCode, StringComparer.Ordinal)
            .Select(group => group
                .OrderByDescending(result => result.Population ?? -1)
                .ThenBy(result => result.City, StringComparer.Ordinal)
                .First())
            .ToArray();
    }

    private async Task<HttpResponseMessage> SendWithRetryAsync(
        string query,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= 4; attempt++)
        {
            using var content = new FormUrlEncodedContent(
            [
                new KeyValuePair<string, string>("format", "json"),
                new KeyValuePair<string, string>("query", query)
            ]);
            using var request = new HttpRequestMessage(HttpMethod.Post, Endpoint)
            {
                Content = content
            };
            request.Headers.UserAgent.ParseAdd(
                "PostalCodesIngest/1.0 (+Wikidata postal enrichment)");
            request.Headers.Accept.ParseAdd("application/sparql-results+json");
            var response = await httpClient.SendAsync(request, cancellationToken);
            if (response.IsSuccessStatusCode
                || response.StatusCode != HttpStatusCode.TooManyRequests
                    && response.StatusCode != HttpStatusCode.InternalServerError
                    && response.StatusCode != HttpStatusCode.BadGateway
                    && response.StatusCode != HttpStatusCode.ServiceUnavailable
                    && response.StatusCode != HttpStatusCode.GatewayTimeout
                || attempt == 4)
                return response;
            var retryAfter = response.Headers.RetryAfter?.Delta;
            response.Dispose();
            await Task.Delay(
                retryAfter ?? TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                cancellationToken);
        }
        throw new UnreachableException();
    }

    private static bool TryParsePoint(
        string? value, out decimal longitude, out decimal latitude)
    {
        longitude = 0;
        latitude = 0;
        if (value is null) return false;
        var match = System.Text.RegularExpressions.Regex.Match(
            value, @"^Point\((?<lon>-?\d+(?:\.\d+)?) (?<lat>-?\d+(?:\.\d+)?)\)$",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        return match.Success
            && decimal.TryParse(
                match.Groups["lon"].Value,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out longitude)
            && decimal.TryParse(
                match.Groups["lat"].Value,
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out latitude);
    }

    private static string? StringValue(JsonElement binding, string name) =>
        binding.TryGetProperty(name, out var value)
            ? value.GetProperty("value").GetString()
            : null;

    private static string? EmptyToNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
