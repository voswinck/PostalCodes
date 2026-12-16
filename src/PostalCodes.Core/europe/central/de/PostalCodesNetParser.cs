using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace PostalCodes.Core;

public static partial class PostalCodesNetParser
{
    public static PostalCodesNetPlace? Parse(string html, Uri sourceUrl, string postcode)
    {
        var document = new HtmlParser().ParseDocument(html);
        var heading = document.QuerySelector("h1")?.TextContent.Trim();
        var canonical = document.QuerySelector("link[rel='canonical']")?.GetAttribute("href");
        if (heading != $"{postcode} Postcode"
            || !Uri.TryCreate(canonical, UriKind.Absolute, out var canonicalUrl)
            || canonicalUrl != sourceUrl)
        {
            throw new InvalidDataException($"Postal-codes.net page does not match postcode {postcode}.");
        }

        var stats = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var stat in document.QuerySelectorAll("dl.stats > div.stat"))
        {
            var label = stat.QuerySelector("dt")?.TextContent.Trim();
            var value = stat.QuerySelector("dd")?.TextContent.Trim();
            if (string.IsNullOrWhiteSpace(label) || value is null)
            {
                continue;
            }
            if (!stats.TryAdd(label, value) && stats[label] != value)
            {
                throw new InvalidDataException($"Postal-codes.net has conflicting {label} values for {postcode}.");
            }
        }

        if (!stats.TryGetValue("Municipality", out var municipality)
            || string.IsNullOrWhiteSpace(municipality)
            || municipality is "-" or "\u2014")
        {
            return null;
        }
        if (municipality.Length > 200)
        {
            throw new InvalidDataException($"Postal-codes.net municipality is too long for {postcode}.");
        }

        var useResidents = stats.TryGetValue("Residents", out var residents) && !IsUnavailable(residents);
        var populationField = useResidents ? "Residents" : "District population";
        if (!stats.TryGetValue(populationField, out var populationText) || IsUnavailable(populationText))
        {
            return null;
        }
        if (!ResidentsPattern().IsMatch(populationText))
        {
            throw new InvalidDataException($"Invalid postal-codes.net {populationField} value for {postcode}: '{populationText}'.");
        }
        var digits = new string(populationText.Where(char.IsAsciiDigit).ToArray());
        if (!long.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var population))
        {
            throw new InvalidDataException($"Postal-codes.net {populationField} value is out of range for {postcode}.");
        }

        if (!useResidents)
        {
            var years = new HashSet<int>();
            foreach (var row in document.QuerySelectorAll("table.ziptab tr")
                .Where(row => row.QuerySelector("th")?.TextContent.Trim() == "District population"))
            {
                var cell = row.QuerySelector("td");
                if (cell is null)
                {
                    continue;
                }
                var cellValue = string.Concat(cell.ChildNodes
                    .Where(node => node.NodeType == NodeType.Text).Select(node => node.TextContent)).Trim();
                if (cellValue == populationText
                    && DateTime.TryParseExact(cell.QuerySelector(".vs")?.TextContent.Trim(),
                        "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                {
                    years.Add(date.Year);
                }
            }
            if (years.Count > 1)
            {
                throw new InvalidDataException($"Conflicting district population years for {postcode}.");
            }
            var district = stats.TryGetValue("District", out var districtName) && !IsUnavailable(districtName)
                ? districtName : "name unspecified";
            var geography = $"district population: {district} (postal-codes.net fallback; not postcode population)";
            if (geography.Length > 200)
            {
                throw new InvalidDataException($"Postal-codes.net district geography is too long for {postcode}.");
            }
            return new PostalCodesNetPlace(municipality, null,
                years.Count == 1 ? years.Single() : null, geography, population);
        }

        var census = document.QuerySelectorAll(".srcnote")
            .Any(note => note.TextContent.Contains("Zensus 2022", StringComparison.Ordinal));
        return new PostalCodesNetPlace(municipality, population, census ? 2022 : null,
            census
                ? "postcode estimate: Zensus 2022 grid assigned to nearest postal-code centre"
                : "postal-codes.net Residents (geography/year unspecified)");
    }

    [GeneratedRegex(@"^(?:[0-9]+|[0-9]{1,3}(?:,[0-9]{3})+|[0-9]{1,3}(?:[\s\u00a0][0-9]{3})+)$")]
    private static partial Regex ResidentsPattern();

    private static bool IsUnavailable(string? value) =>
        string.IsNullOrWhiteSpace(value) || value is "-" or "\u2014" or "N/A";
}

public sealed record PostalCodesNetPlace(
    string Municipality,
    long? Residents,
    int? PopulationYear,
    string PopulationGeography,
    long? DistrictPopulation = null);
