using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace PostalCodes.Core;

public sealed record GbWikipediaArticle(string Name, string Url, string? IsoCode = null, string? NationIso = null);
public sealed record GbWikipediaArea(string CountryIso, string Area, string Name, string Url);
public sealed record GbWikipediaPlace(
    string Name, string ArticleTitle, string? GssCode, string? IsoCode, string? NationIso,
    long? Population, int? PopulationYear, string? PopulationGeography,
    string InfoboxEvidence, string? IsoWarning = null);

public static class GbWikipediaLocalities
{
    public const string AreasUrl = "https://en.wikipedia.org/wiki/List_of_postcode_areas_in_the_United_Kingdom";
    public const string IsoUrl = "https://en.wikipedia.org/wiki/ISO_3166-2:GB";

    public static (GbWikipediaArea[] Areas, GbWikipediaArticle[] Articles) ParseAreas(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var areas = new List<GbWikipediaArea>();
        var articles = new List<GbWikipediaArticle>();
        foreach (var row in document.QuerySelectorAll("table.wikitable tr"))
        {
            var cells = Cells(row);
            if (cells.Length < 2) continue;
            var code = Clean(cells[0]);
            if (!Regex.IsMatch(code, @"^[A-Z]{1,2}$")) continue;
            var url = Links(cells[0]).FirstOrDefault()?.Url;
            if (url is null) continue;
            var country = code switch { "GY" => "GG", "JE" => "JE", "IM" => "IM", _ => "GB" };
            areas.Add(new(country, code, Clean(cells[1]), url));
            articles.AddRange(Links(cells[1]));
        }
        if (areas.Count == 0) throw new InvalidDataException("Wikipedia postcode-area tables were not found.");
        return (areas.Distinct().ToArray(), articles.Distinct().ToArray());
    }

    public static GbWikipediaArticle[] ParsePostTowns(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var articles = new List<GbWikipediaArticle>();
        foreach (var table in document.QuerySelectorAll("table.wikitable"))
        {
            static bool IsTownHeader(IElement cell) =>
                Regex.Replace(Clean(cell), @"[\s-]", "").ToLowerInvariant() is "posttown" or "posttowns";
            static int Span(IElement cell, string name) =>
                int.TryParse(cell.GetAttribute(name), out var value) && value > 0 ? value : 1;
            var rows = table.QuerySelectorAll("tr").ToArray();
            var headerRow = Array.FindIndex(rows, row => Cells(row).Any(IsTownHeader));
            if (headerRow < 0) continue;
            var header = Cells(rows[headerRow]);
            var index = header.TakeWhile(cell => !IsTownHeader(cell)).Sum(cell => Span(cell, "colspan"));
            var width = header.Sum(cell => Span(cell, "colspan"));
            var active = new (IElement? Cell, int Remaining)[width];
            foreach (var row in rows.Skip(headerRow + 1))
            {
                var cells = Cells(row);
                var grid = new IElement?[width];
                var next = 0;
                for (var column = 0; column < width; column++)
                {
                    if (active[column].Remaining > 0)
                    {
                        grid[column] = active[column].Cell;
                        active[column].Remaining--;
                    }
                    else if (next < cells.Length)
                    {
                        var cell = cells[next++];
                        var colspan = Math.Min(Span(cell, "colspan"), width - column);
                        for (var offset = 0; offset < colspan; offset++)
                        {
                            grid[column + offset] = cell;
                            active[column + offset] = (cell, Span(cell, "rowspan") - 1);
                        }
                        column += colspan - 1;
                    }
                }
                if (grid[0] is { } district && Regex.IsMatch(Clean(district), @"^[A-Z]{1,2}[0-9]")
                    && grid[index] is { } town)
                {
                    articles.AddRange(Links(town));
                    articles.AddRange(Links(row).Where(link => UkTelephoneDirectory.SameLocality(Clean(town), link.Name)));
                }
            }
        }
        return articles.Distinct().ToArray();
    }

    public static GbWikipediaArticle[] ParseIsoSubdivisions(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var articles = new List<GbWikipediaArticle>();
        foreach (var row in document.QuerySelectorAll("table.wikitable tr"))
        {
            var cells = Cells(row);
            if (cells.Length != 4) continue;
            var code = Regex.Match(Clean(cells[0]), @"^GB-[A-Z]{3}\b");
            var nation = Regex.Match(Clean(cells[3]), @"\b(ENG|SCT|WLS|NIR)\b");
            if (!code.Success || !nation.Success) continue;
            var link = Links(cells[1]).FirstOrDefault();
            if (link is not null) articles.Add(link with { IsoCode = code.Value, NationIso = "GB-" + nation.Value });
        }
        if (articles.Count == 0) throw new InvalidDataException("Wikipedia ISO subdivision table was not found.");
        return articles.Distinct().ToArray();
    }

    public static GbWikipediaPlace ParsePlace(string html, GbWikipediaArticle reference)
    {
        var document = new HtmlParser().ParseDocument(html);
        var title = document.QuerySelector(".mw-page-title-main")?.TextContent.Trim()
            ?? document.QuerySelector("h1")?.TextContent.Trim()
            ?? Uri.UnescapeDataString(new Uri(reference.Url).Segments.Last()).Replace('_', ' ');
        var infobox = document.QuerySelector("table.infobox");
        var fields = infobox?.QuerySelectorAll("tr").Select(row => (
            Label: Clean(row.Children.FirstOrDefault(cell => cell.LocalName == "th")),
            Value: Clean(row.Children.FirstOrDefault(cell => cell.LocalName == "td")))).ToArray() ?? [];
        var gss = fields.Where(f => Regex.IsMatch(f.Label, @"^(GSS|ONS) code", RegexOptions.IgnoreCase))
            .SelectMany(f => Regex.Matches(f.Value, @"\b[EWSN][0-9]{8}\b").Select(m => m.Value))
            .Distinct().ToArray();
        var iso = fields.Where(f => f.Label.StartsWith("ISO 3166", StringComparison.OrdinalIgnoreCase))
            .SelectMany(f => Regex.Matches(f.Value, @"\bGB-[A-Z]{3}\b").Select(m => m.Value))
            .Distinct().ToArray();
        var isoWarning = reference.IsoCode is { } expected && iso.Length > 0 && !iso.Contains(expected)
            ? $"ISO discrepancy at {reference.Url}: directory {expected}, infobox {string.Join(", ", iso)}; directory retained."
            : null;
        var nation = reference.NationIso ?? fields.Select(f => f.Value).Select(value => value switch
        {
            "England" => "GB-ENG", "Scotland" => "GB-SCT", "Wales" => "GB-WLS",
            "Northern Ireland" => "GB-NIR", _ => null
        }).FirstOrDefault(value => value is not null);
        long? population = null;
        int? year = null;
        string? geography = null;
        string? populationSection = null;
        foreach (var field in fields)
        {
            if (population is not null) break;
            var direct = Regex.IsMatch(field.Label, @"^Population\b", RegexOptions.IgnoreCase)
                && !field.Label.Contains("density", StringComparison.OrdinalIgnoreCase);
            if (direct)
            {
                populationSection = field.Label;
                year = Year(field.Label);
            }
            else if (field.Value.Length == 0 && field.Label.Length > 0
                && !field.Label.StartsWith('•')) populationSection = null;
            if (population is not null || populationSection is null || field.Value.Length == 0) continue;
            if (!direct && !Regex.IsMatch(field.Label, @"^(•\s*)?(Total|City|Town)$", RegexOptions.IgnoreCase)) continue;
            var number = Regex.Match(field.Value, @"^[\s\u00a0]*([0-9][0-9,\s\u00a0]*)");
            if (!number.Success || !long.TryParse(Regex.Replace(number.Groups[1].Value, @"[,\s\u00a0]", ""),
                NumberStyles.None, CultureInfo.InvariantCulture, out var parsed)) continue;
            population = parsed;
            year ??= Year(field.Value);
            var entityType = Clean(infobox?.QuerySelector(".infobox-subheader"));
            geography = (entityType.Length == 0 ? "Town infobox" : entityType) + " / " + (direct ? "population" : field.Label.Trim('•', ' '));
            if (geography.Length > 100) geography = geography[..100];
        }
        var specificIso = reference.IsoCode ?? (iso.Length == 1 ? iso[0] : null);
        if (specificIso is "GB-ENG" or "GB-SCT" or "GB-WLS" or "GB-NIR") specificIso = null;
        return new(reference.Name, title, gss.Length == 1 ? gss[0] : null, specificIso, nation,
            population, year, geography, System.Text.Json.JsonSerializer.Serialize(
                fields.Select(field => new { field.Label, field.Value })), isoWarning);
    }

    private static int? Year(string text)
    {
        var match = Regex.Match(text, @"\b(?:19|20)[0-9]{2}\b");
        return match.Success ? int.Parse(match.Value, CultureInfo.InvariantCulture) : null;
    }

    private static IElement[] Cells(IElement row) => row.Children.Where(c => c.LocalName is "td" or "th").ToArray();

    private static GbWikipediaArticle[] Links(IElement cell) => cell.QuerySelectorAll("a[href]")
        .Select(a => (Name: Clean(a), Url: UkTelephoneDirectory.SafeWikipediaArticle(a.GetAttribute("href")!)))
        .Where(a => a.Url is not null && a.Name.Length > 0)
        .Select(a => new GbWikipediaArticle(a.Name, a.Url!)).ToArray();

    private static string Clean(IElement? element)
    {
        if (element is null) return "";
        var copy = (IElement)element.Clone(true);
        foreach (var reference in copy.QuerySelectorAll("sup, .reference")) reference.Remove();
        return Regex.Replace(copy.TextContent, @"\s+", " ").Trim();
    }
}
