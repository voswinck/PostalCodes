using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace PostalCodes.Core;

public sealed record WikipediaEnclaveReference(
    string PostalCountryIso, string PostalCode, string Name, string LocalityCountryIso,
    string LocalityCountryName, string LocalityStateIso, string PostalPrefix,
    string LocalPostalCode, Uri ArticleUrl, Uri TelephoneUrl);

public sealed record WikipediaEnclavePlace(
    string City, long Population, int PopulationYear, string PopulationGeography,
    string AreaCode);

public sealed record WikipediaEnclaveLookup(
    WikipediaEnclavePlace Place, string CountryCallingCode,
    DateTimeOffset RetrievedAtUtc, string ContentSha256,
    DateTimeOffset TelephoneRetrievedAtUtc, string TelephoneContentSha256);

public sealed class WikipediaEnclaveClient(HttpClient httpClient)
{
    public static IReadOnlyList<WikipediaEnclaveReference> References { get; } =
        Array.AsReadOnly(new[]
        {
            new WikipediaEnclaveReference("DE", "87491", "Jungholz", "AT", "Austria", "AT-7",
                "D", "6691", new Uri("https://en.wikipedia.org/wiki/Jungholz"),
                new Uri("https://en.wikipedia.org/wiki/Telephone_numbers_in_Austria"))
        });

    public async Task<WikipediaEnclaveLookup> FindAsync(
        WikipediaEnclaveReference reference, string cacheDirectory,
        bool forceDownload, CancellationToken cancellationToken)
    {
        var client = new CachedHtmlReferenceClient(httpClient);
        var article = await client.ReadAsync(reference.ArticleUrl, cacheDirectory, forceDownload,
            html => { _ = ParsePlace(html, reference); }, cancellationToken);
        if (article.Html is null)
            throw new InvalidDataException($"Wikipedia enclave article not found: {reference.ArticleUrl}");
        var telephone = await client.ReadAsync(reference.TelephoneUrl, cacheDirectory, forceDownload,
            html => { _ = ParseCountryCallingCode(html, reference.LocalityCountryName); }, cancellationToken);
        if (telephone.Html is null)
            throw new InvalidDataException($"Wikipedia telephone reference not found: {reference.TelephoneUrl}");
        return new(ParsePlace(article.Html, reference),
            ParseCountryCallingCode(telephone.Html, reference.LocalityCountryName),
            article.RetrievedAtUtc, article.ContentSha256!,
            telephone.RetrievedAtUtc, telephone.ContentSha256!);
    }

    public static WikipediaEnclavePlace ParsePlace(string html, WikipediaEnclaveReference reference)
    {
        var document = new HtmlParser().ParseDocument(html);
        var title = Clean(document.QuerySelector(".mw-page-title-main") ?? document.QuerySelector("h1"));
        var infobox = document.QuerySelector("table.infobox")
            ?? throw new InvalidDataException("Wikipedia enclave infobox is missing.");
        var fields = Fields(infobox);
        if (title != reference.Name || Field(fields, "Country") != reference.LocalityCountryName)
            throw new InvalidDataException("Wikipedia enclave article title or geographic country does not match.");
        var postal = Field(fields, "Postal code");
        if (!Regex.IsMatch(postal, $@"\b{Regex.Escape(reference.PostalPrefix)}\s*-\s*{Regex.Escape(reference.PostalCode)}\b")
            || !Regex.IsMatch(postal, $@"\bA\s*-\s*{Regex.Escape(reference.LocalPostalCode)}\b"))
            throw new InvalidDataException("Wikipedia enclave postal aliases do not match.");
        if (!infobox.QuerySelectorAll("a[href]").Any(link =>
            Regex.IsMatch(Uri.UnescapeDataString(link.GetAttribute("href")!),
                $@"(?:^|[_?&=])region:{Regex.Escape(reference.LocalityStateIso)}(?:$|[_&#])")))
            throw new InvalidDataException("Wikipedia enclave geographic ISO region does not match.");

        var populationIndex = Array.FindIndex(fields, field =>
            Regex.IsMatch(field.Label, @"^Population\b") && !field.Label.Contains("density", StringComparison.OrdinalIgnoreCase));
        if (populationIndex < 0)
            throw new InvalidDataException("Wikipedia enclave population is missing.");
        var populationField = fields[populationIndex];
        var yearMatch = Regex.Match(populationField.Label, @"\b(?:19|20)[0-9]{2}\b");
        if (!yearMatch.Success)
            throw new InvalidDataException("Wikipedia enclave population reference year is missing.");
        var value = populationField.Value;
        if (value.Length == 0)
        {
            var next = fields.ElementAtOrDefault(populationIndex + 1);
            if (next.Label is null || !Regex.IsMatch(next.Label, @"^(?:•\s*)?Total$"))
                throw new InvalidDataException("Wikipedia enclave total population is missing.");
            value = next.Value;
        }
        if (!Regex.IsMatch(value, @"^[0-9]+(?:,[0-9]{3})*$")
            || !long.TryParse(value.Replace(",", ""), NumberStyles.None, CultureInfo.InvariantCulture, out var population))
            throw new InvalidDataException("Wikipedia enclave population is not a valid nonnegative integer.");
        var domesticAreaCode = Field(fields, "Area code");
        if (!Regex.IsMatch(domesticAreaCode, @"^0[1-9][0-9]+$"))
            throw new InvalidDataException("Wikipedia enclave Austrian domestic area code is invalid.");
        return new(reference.Name, population,
            int.Parse(yearMatch.Value, CultureInfo.InvariantCulture),
            $"municipality: {reference.Name} ({reference.LocalityCountryIso}; Wikipedia)",
            domesticAreaCode[1..]);
    }

    public static string ParseCountryCallingCode(string html, string countryName)
    {
        var document = new HtmlParser().ParseDocument(html);
        var title = Clean(document.QuerySelector(".mw-page-title-main") ?? document.QuerySelector("h1"));
        var infobox = document.QuerySelector("table.infobox")
            ?? throw new InvalidDataException("Wikipedia telephone infobox is missing.");
        var fields = Fields(infobox);
        if (title != $"Telephone numbers in {countryName}" || Field(fields, "Country") != countryName
            || Field(fields, "Long-distance") != "0")
            throw new InvalidDataException("Wikipedia telephone country or domestic trunk prefix does not match.");
        var code = Field(fields, "Country code");
        if (!Regex.IsMatch(code, @"^\+[1-9][0-9]{0,2}$"))
            throw new InvalidDataException("Wikipedia country calling code is invalid.");
        return code;
    }

    private static (string Label, string Value)[] Fields(IElement infobox) =>
        infobox.QuerySelectorAll("tr").Select(row => (
            Clean(row.Children.FirstOrDefault(cell => cell.LocalName == "th")),
            Clean(row.Children.FirstOrDefault(cell => cell.LocalName == "td")))).ToArray();

    private static string Field((string Label, string Value)[] fields, string label)
    {
        var matching = fields.Where(field => field.Label == label).ToArray();
        if (matching.Length != 1)
            throw new InvalidDataException($"Wikipedia infobox must contain exactly one '{label}' field.");
        return matching[0].Value;
    }

    private static string Clean(IElement? element)
    {
        if (element is null) return "";
        var copy = (IElement)element.Clone(true);
        foreach (var ignored in copy.QuerySelectorAll("sup, .reference, style, script")) ignored.Remove();
        foreach (var item in copy.QuerySelectorAll("li")) item.TextContent += " ";
        return Regex.Replace(copy.TextContent, @"\s+", " ").Trim();
    }
}
