using System.Text.Json;

namespace PostalCodes.Core;

public sealed record WikipediaPlaceResolution(
    string Title,
    string PageUrl,
    long? Population,
    decimal? Latitude,
    decimal? Longitude,
    string Extract);

public sealed class WikipediaPlaceResolver(HttpClient httpClient)
{
    public async Task<WikipediaPlaceResolution?> ResolveAsync(
        string title,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(title)) return null;
        var query = "https://en.wikipedia.org/w/api.php?"
            + "action=query&format=json&formatversion=2&redirects=1"
            + "&prop=extracts%7Cpageprops%7Ccoordinates"
            + "&exintro=1&explaintext=1&colimit=1"
            + "&titles=" + Uri.EscapeDataString(title);
        using var request = new HttpRequestMessage(HttpMethod.Get, query);
        request.Headers.UserAgent.ParseAdd(
            "PostalCodesIngest/1.0 (+Wikipedia place confirmation)");
        using var response = await httpClient.SendAsync(
            request, cancellationToken);
        if (!response.IsSuccessStatusCode) return null;
        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);
        var pages = document.RootElement.GetProperty("query").GetProperty("pages");
        if (pages.GetArrayLength() == 0) return null;
        var page = pages[0];
        if (page.TryGetProperty("missing", out _)) return null;
        var pageTitle = page.GetProperty("title").GetString()
            ?? title;
        var extract = page.TryGetProperty("extract", out var extractElement)
            ? extractElement.GetString() ?? ""
            : "";
        decimal? latitude = null;
        decimal? longitude = null;
        if (page.TryGetProperty("coordinates", out var coordinates)
            && coordinates.GetArrayLength() > 0)
        {
            latitude = coordinates[0].GetProperty("lat").GetDecimal();
            longitude = coordinates[0].GetProperty("lon").GetDecimal();
        }
        return new WikipediaPlaceResolution(
            pageTitle,
            "https://en.wikipedia.org/?curid=" + page.GetProperty("pageid").GetInt32(),
            ParsePopulation(extract),
            latitude,
            longitude,
            extract.Length > 1000 ? extract[..1000] : extract);
    }

    private static long? ParsePopulation(string extract)
    {
        var match = System.Text.RegularExpressions.Regex.Match(
            extract,
            @"\bpopulation\b[^0-9]{0,80}(?<population>\d{1,3}(?:,\d{3})+|\d{4,})",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase
            | System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        return match.Success
            && long.TryParse(
                match.Groups["population"].Value.Replace(",", "", StringComparison.Ordinal),
                out var population)
                ? population
                : null;
    }
}
