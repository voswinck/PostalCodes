using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace PostalCodes.Core;

public static partial class IrishWikipediaParser
{
    private static readonly Uri WikipediaBase = new("https://en.wikipedia.org/");

    public static IReadOnlyList<IrishMunicipalityTown> ParseMunicipalities(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var tables = document.QuerySelectorAll("table.wikitable").Where(table =>
        {
            var headers = table.QuerySelector("tr")?.Children
                .Where(cell => cell.LocalName == "th").Select(CleanText).ToArray() ?? [];
            return headers.Contains("Core County") && headers.Contains("Council");
        }).ToArray();
        if (tables.Length != 1)
            throw new InvalidDataException($"Expected one Irish municipality table, found {tables.Length}.");
        var table = tables[0];
        var towns = new List<IrishMunicipalityTown>();
        foreach (var row in table.QuerySelectorAll("tr"))
        {
            var cells = row.Children.Where(cell => cell.LocalName == "td").ToArray();
            if (cells.Length == 0) continue;
            if (cells.Length < 3) throw new InvalidDataException("Incomplete Irish municipality row.");
            var link = cells[0].QuerySelector("a[href]");
            var url = link is null ? null : UkTelephoneDirectory.SafeWikipediaArticle(link.GetAttribute("href")!);
            if (url is null) throw new InvalidDataException("Invalid Irish municipality article link.");
            var name = CleanText(link!);
            var aliases = cells[0].QuerySelectorAll("i").Select(CleanText)
                .Concat(Regex.Matches(CleanText(cells[0]), @"\(([^)]+)\)").Select(match => match.Groups[1].Value.Trim()))
                .Append(name).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            towns.Add(new(name, CleanText(cells[2]), url, aliases));
            if (table.QuerySelector("tr")!.Children.Any(cell => CleanText(cell) == "Other Counties") && cells.Length > 3)
                towns[^1] = towns[^1] with { OtherCounties = CleanText(cells[3]) };
        }
        if (towns.Count == 0) throw new InvalidDataException("Irish municipality table is empty.");
        return towns;
    }

    public static IReadOnlyDictionary<string, string> ParseCountyIsoCodes(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var counties = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var table in document.QuerySelectorAll("table.wikitable")
            .Where(table => table.QuerySelectorAll("th").Any(th => CleanText(th) == "In province")))
            foreach (var row in table.QuerySelectorAll("tr"))
            {
                var cells = row.Children.Where(cell => cell.LocalName == "td").ToArray();
                if (cells.Length < 4) continue;
                var code = Regex.Match(CleanText(cells[0]), @"^IE-[A-Z]{1,2}$");
                var name = CleanText(cells[1]);
                if (!code.Success || name.Length == 0)
                    throw new InvalidDataException("Invalid Irish county ISO directory row.");
                counties.Add(name, code.Value);
            }
        if (counties.Count == 0) throw new InvalidDataException("Irish county ISO directory is empty.");
        return counties;
    }

    public static IReadOnlyList<string> FindCountyCodes(string? text, IReadOnlyDictionary<string, string> counties) =>
        counties.Where(county => Regex.IsMatch(text ?? "",
                @"(?<![\p{L}])" + Regex.Escape(county.Key) + @"(?![\p{L}])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            .Select(county => county.Value)
            .Concat(Regex.IsMatch(text ?? "", @"(?<![\p{L}])(Antrim|Armagh|Down|Fermanagh|Londonderry|Derry|Tyrone)(?![\p{L}])",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant) ? ["non-IE-county"] : [])
            .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();

    public static IrishTownMetadata ParseTownMetadata(string html, IReadOnlyDictionary<string, string> counties)
    {
        var document = new HtmlParser().ParseDocument(html);
        var fields = document.QuerySelectorAll("table.infobox tr").Select(row => (
            Label: row.Children.FirstOrDefault(cell => cell.LocalName == "th"),
            Value: row.Children.FirstOrDefault(cell => cell.LocalName == "td")))
            .Where(row => row.Label is not null).Select(row => (
                Label: CleanText(row.Label!), Value: row.Value is null ? "" : CleanText(row.Value))).ToArray();
        var countyRaw = string.Join("; ", fields.Where(field =>
            GeographicMatcher.NormalizePlaceName(field.Label) is "COUNTY" or "COUNTIES").Select(field => field.Value));
        var populationFields = new List<object>();
        var parish = document.QuerySelector("table.infobox .infobox-subheader") is { } subheader
            && GeographicMatcher.NormalizePlaceName(CleanText(subheader)) == "PARISH";
        long? population = null;
        int? year = null;
        string? geography = null;
        string? section = null;
        int? sectionYear = null;
        var populationConflict = false;
        foreach (var field in fields)
        {
            var direct = Regex.IsMatch(field.Label, @"^Population\b", RegexOptions.IgnoreCase)
                && !field.Label.Contains("density", StringComparison.OrdinalIgnoreCase)
                && !field.Label.Contains("change", StringComparison.OrdinalIgnoreCase);
            if (direct)
            {
                section = field.Label;
                var match = Regex.Match(section, @"\b(?:19|20)[0-9]{2}\b");
                sectionYear = match.Success ? int.Parse(match.Value, System.Globalization.CultureInfo.InvariantCulture) : null;
            }
            else if (field.Value.Length == 0 && field.Label.Length > 0 && !field.Label.StartsWith('\u2022'))
                section = null;
            if (section is null) continue;
            populationFields.Add(new { field.Label, field.Value });
            if (population is not null || sectionYear is null || !direct
                && !Regex.IsMatch(field.Label, @"^(\u2022\s*)?(Total|Urban|Rural|City|Town)$", RegexOptions.IgnoreCase))
                continue;
            if (!Regex.IsMatch(field.Value, @"^[0-9][0-9,\s\u00a0]*$")) continue;
            var digits = Regex.Replace(field.Value, @"[,\s\u00a0]", "");
            if (!long.TryParse(digits, System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture, out var count)) continue;
            population = count;
            year = sectionYear;
            geography = (parish ? "wikipedia-parish-infobox / " : "wikipedia-town-infobox / ")
                + (direct ? "population" : field.Label.Trim('\u2022', ' '));
        }
        if (parish)
        {
            var history = document.QuerySelectorAll("table.wikitable")
                .Where(table => table.QuerySelectorAll("th").Any(th => CleanText(th) == "Population")
                    && table.QuerySelectorAll("th").Any(th => CleanText(th) == "Change"))
                .SelectMany(table => table.QuerySelectorAll("tr"))
                .Select(row => row.Children.Where(cell => cell.LocalName is "td" or "th").Select(CleanText).ToArray())
                .Where(cells => cells.Length >= 2 && Regex.IsMatch(cells[0], @"^(?:19|20)[0-9]{2}$")
                    && Regex.IsMatch(cells[1], @"^[0-9][0-9,\s]*$"))
                .Select(cells => (Year: int.Parse(cells[0], System.Globalization.CultureInfo.InvariantCulture),
                    Population: long.Parse(Regex.Replace(cells[1], @"[,\s]", ""), System.Globalization.CultureInfo.InvariantCulture)))
                .OrderByDescending(row => row.Year).ToArray();
            if (history.Length > 0)
            {
                populationConflict = population is not null && year is not null
                    && history.Any(row => row.Year == year && row.Population != population);
                populationFields.Add(new { ParishPopulationHistory = history.Select(row => new { row.Year, row.Population }).ToArray(),
                    InfoboxPopulation = population, InfoboxYear = year });
                population = history[0].Population;
                year = history[0].Year;
                geography = "wikipedia-parish-electoral-divisions";
            }
        }
        var codes = FindCountyCodes(countyRaw, counties);
        return new(population, year, geography, populationConflict ? "found-table-infobox-conflict"
            : population is not null ? "found" : populationFields.Count == 0 ? "missing" : "unsupported",
            countyRaw, codes, System.Text.Json.JsonSerializer.Serialize(populationFields));
    }

    public static IrishTelephoneField ParseTownContact(string html, string town, string? requiredRoutingKey)
    {
        var document = new HtmlParser().ParseDocument(html);
        var body = document.Body is null ? "" : WhitespacePattern().Replace(ContactText(document.Body), " ").Trim();
        if (!GeographicMatcher.NormalizePlaceName(document.Title + body)
            .Contains(GeographicMatcher.NormalizePlaceName(town), StringComparison.Ordinal)
            || requiredRoutingKey is not null && !Regex.IsMatch(body,
                @"\b" + Regex.Escape(requiredRoutingKey) + @"\s*[A-Z0-9]{4}\b", RegexOptions.IgnoreCase))
            return new(null, [], "locality-mismatch");
        var raw = document.QuerySelector("a[href^='tel:']")?.GetAttribute("href")?[4..]
            ?? Regex.Match(body, @"(?:School\s+)?Telephone(?:\s+Number)?\s*:\s*([+0-9 ()-]{7,})",
                RegexOptions.IgnoreCase).Groups[1].Value.Trim();
        if (raw.Length == 0) return new(null, [], "missing");
        var digits = Regex.Replace(raw, @"\D", "");
        var national = raw.StartsWith('+') && digits.StartsWith("353", StringComparison.Ordinal) ? digits[3..].TrimStart('0')
            : digits.StartsWith('0') ? digits[1..] : "";
        var codes = IrishTelephoneAreas.PlacesByCode.Keys.Where(code => national.StartsWith(code, StringComparison.Ordinal)
            && national.Length - code.Length is >= 5 and <= 7).ToArray();
        return codes.Length == 1 ? new(raw, codes, "found") : new(raw, [], "unsupported");

        static string ContactText(INode node)
        {
            if (node is IText text) return text.Data;
            if (node is IElement element && element.LocalName is "script" or "style") return "";
            return string.Join(" ", node.ChildNodes.Select(ContactText));
        }
    }

    public static IrishEircodeField ParseEircodeField(string html, IReadOnlySet<string> knownRoutingKeys)
    {
        var document = new HtmlParser().ParseDocument(html);
        var values = document.QuerySelectorAll("table.infobox tr").Select(row => (
            Label: row.Children.FirstOrDefault(cell => cell.LocalName == "th"),
            Value: row.Children.FirstOrDefault(cell => cell.LocalName == "td")))
            .Where(row => row.Label is not null && row.Value is not null
                && GeographicMatcher.NormalizePlaceName(CleanText(row.Label)).StartsWith("EIRCODE", StringComparison.Ordinal))
            .Select(row => CleanText(row.Value!)).ToArray();
        if (values.Length == 0) return new(null, [], "missing");
        var raw = string.Join("; ", values);
        var text = raw.ToUpperInvariant();
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (Match range in Regex.Matches(text, @"\b(?<prefix>[A-Z])(?<first>[0-9]{2})\s*(?:TO|[-\u2013])\s*(?:\k<prefix>)?(?<last>[0-9]{2})\b"))
        {
            var first = int.Parse(range.Groups["first"].Value, System.Globalization.CultureInfo.InvariantCulture);
            var last = int.Parse(range.Groups["last"].Value, System.Globalization.CultureInfo.InvariantCulture);
            if (last < first) continue;
            for (var number = first; number <= last; number++)
            {
                var key = range.Groups["prefix"].Value + number.ToString("D2", System.Globalization.CultureInfo.InvariantCulture);
                if (knownRoutingKeys.Contains(key)) keys.Add(key);
            }
        }
        foreach (Match match in Regex.Matches(text, @"(?<![A-Z0-9])[A-Z][A-Z0-9]{2}(?![A-Z0-9])"))
            if (knownRoutingKeys.Contains(match.Value)) keys.Add(match.Value);
        // A full address Eircode is not evidence for a town-wide routing-key association.
        if (Regex.IsMatch(text, @"\b[A-Z][A-Z0-9]{2}\s*[0-9ACDEFHKNPRTVWXY]{4}\b"))
            return new(raw, [], "address-only-or-mixed");
        return new(raw, keys.Order(StringComparer.Ordinal).ToArray(), keys.Count > 0 ? "found" : "unsupported");
    }

    public static string NormalizeCsoTownName(string name)
    {
        var normalized = GeographicMatcher.NormalizePlaceName(name);
        foreach (var suffix in new[] { "CITYANDSUBURBS", "TOWNANDENVIRONS" })
            if (normalized.EndsWith(suffix, StringComparison.Ordinal))
                return normalized[..^suffix.Length];
        return normalized;
    }

    public static IReadOnlyList<IrishRoutingTown> ParseRoutingTowns(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var tables = document.QuerySelectorAll("table.wikitable")
            .Where(table =>
            {
                var headers = table.QuerySelectorAll("th").Select(x => CleanText(x)).ToArray();
                return headers.Contains("Routing key", StringComparer.OrdinalIgnoreCase)
                    && headers.Contains("Post town", StringComparer.OrdinalIgnoreCase)
                    && headers.Contains("Post county", StringComparer.OrdinalIgnoreCase);
            }).ToArray();
        if (tables.Length != 1)
        {
            throw new InvalidDataException($"Expected one Wikipedia routing-area table, found {tables.Length}.");
        }

        var towns = new List<IrishRoutingTown>();
        foreach (var row in tables[0].QuerySelectorAll("tr"))
        {
            var cells = row.Children.Where(x => x.LocalName == "td").ToArray();
            if (cells.Length == 0)
            {
                continue;
            }

            if (cells.Length != 3 || cells.Any(x => x.HasAttribute("rowspan") || x.HasAttribute("colspan")))
            {
                throw new InvalidDataException("Unexpected Wikipedia routing-area table row.");
            }

            var key = CleanText(cells[0]).ToUpperInvariant();
            var town = CleanText(cells[1]);
            var county = CleanText(cells[2]);
            var href = cells[1].QuerySelector("a[href]")?.GetAttribute("href");
            if (!RoutingKeyPattern().IsMatch(key)
                || string.IsNullOrWhiteSpace(town)
                || string.IsNullOrWhiteSpace(county)
                || !Uri.TryCreate(WikipediaBase, href, out var article)
                || article.Scheme != Uri.UriSchemeHttps
                || !article.IsDefaultPort
                || !article.Host.Equals(WikipediaBase.Host, StringComparison.OrdinalIgnoreCase)
                || !article.AbsolutePath.StartsWith("/wiki/", StringComparison.Ordinal)
                || UkTelephoneDirectory.SafeWikipediaArticle(article.AbsoluteUri) is not { } articleUrl)
            {
                throw new InvalidDataException($"Invalid Wikipedia routing-area row for '{key}'.");
            }

            towns.Add(new IrishRoutingTown(key, town, county, articleUrl));
        }

        if (towns.Count == 0
            || towns.DistinctBy(x => (x.RoutingKey, x.Town, x.PostCounty)).Count() != towns.Count)
        {
            throw new InvalidDataException("Wikipedia routing-area table is empty or contains duplicate places.");
        }

        return towns;
    }

    public static IrishTelephoneField ParseTelephoneField(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var fields = document.QuerySelectorAll("table.infobox tr")
            .Select(row => new
            {
                Label = row.Children.FirstOrDefault(x => x.LocalName == "th"),
                Value = row.Children.FirstOrDefault(x => x.LocalName == "td")
            })
            .Where(row => row.Label is not null && row.Value is not null
                && IsTelephoneLabel(CleanText(row.Label)))
            .Select(row => CleanText(row.Value!))
            .Where(value => value.Length > 0)
            .ToArray();
        if (fields.Length == 0)
        {
            return new IrishTelephoneField(null, [], "missing");
        }

        var raw = string.Join("; ", fields);
        var codes = new HashSet<string>(StringComparer.Ordinal);
        var invalid = false;
        var remainder = TelephoneCodePattern().Replace(raw, match =>
        {
            var code = match.Groups["code"].Value;
            if (!IrishTelephoneAreas.PlacesByCode.ContainsKey(code))
            {
                invalid = true;
            }
            else
            {
                codes.Add(code);
            }

            return " ";
        });
        if (invalid || remainder.Any(char.IsDigit) || codes.Count == 0)
        {
            return new IrishTelephoneField(raw, [], "unsupported");
        }

        return new IrishTelephoneField(raw, codes.Order(StringComparer.Ordinal).ToArray(), "found");
    }

    private static bool IsTelephoneLabel(string label)
    {
        var normalized = GeographicMatcher.NormalizePlaceName(label);
        return normalized is "TELEPHONEAREACODE" or "TELEPHONEAREACODES"
            or "AREACODE" or "AREACODES" or "DIALLINGCODE" or "DIALINGCODE"
            or "TELEPHONECODE";
    }

    private static string CleanText(IElement element)
    {
        var clone = (IElement)element.Clone(true);
        foreach (var reference in clone.QuerySelectorAll("sup, .reference, .mw-editsection"))
        {
            reference.Remove();
        }

        return WhitespacePattern().Replace(clone.TextContent, " ").Trim();
    }

    [GeneratedRegex(@"^[A-Z][A-Z0-9]{2}$", RegexOptions.CultureInvariant)]
    private static partial Regex RoutingKeyPattern();

    [GeneratedRegex(@"(?<!\d)(?:(?:\+\s*353|00353)\s*(?:\(\s*0\s*\)|0)?\s*|0)(?<code>\d{1,3})(?!\d)", RegexOptions.CultureInvariant)]
    private static partial Regex TelephoneCodePattern();

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant)]
    private static partial Regex WhitespacePattern();
}

public sealed record IrishRoutingTown(string RoutingKey, string Town, string PostCounty, string ArticleUrl);
public sealed record IrishMunicipalityTown(string Name, string County, string ArticleUrl, IReadOnlyList<string> Aliases,
    string? OtherCounties = null);
public sealed record IrishTownMetadata(long? Population, int? PopulationYear, string? PopulationGeography,
    string PopulationStatus, string CountyRaw, IReadOnlyList<string> CountyCodes, string PopulationEvidence);
public sealed record IrishEircodeField(string? Raw, IReadOnlyList<string> RoutingKeys, string Status);

public sealed record IrishTelephoneField(string? Raw, IReadOnlyList<string> Codes, string Status);

public static class IrishWikipediaAreaMatcher
{
    public static IrishWikipediaAreaDecision Decide(
        IEnumerable<string> listedCodes,
        IEnumerable<string> existingCodes,
        IEnumerable<string>? preferredPrimaryTownCodes = null)
    {
        var preferredCodes = preferredPrimaryTownCodes?.Distinct(StringComparer.Ordinal).ToArray() ?? [];
        var codes = preferredCodes.Length > 0
            ? preferredCodes
            : listedCodes.Distinct(StringComparer.Ordinal).ToArray();
        if (codes.Length == 0)
        {
            return new IrishWikipediaAreaDecision(null, "missing");
        }

        if (codes.Length > 1)
        {
            return new IrishWikipediaAreaDecision(null, "ambiguous");
        }

        var existing = existingCodes.Distinct(StringComparer.Ordinal).ToArray();
        if (existing.Length != 0)
        {
            return new IrishWikipediaAreaDecision(
                null,
                existing.Any(code => code != codes[0]) ? "existing-conflict" : "already-assigned");
        }

        return new IrishWikipediaAreaDecision(codes[0], "assign");
    }
}

public sealed record IrishWikipediaAreaDecision(string? AreaCode, string Status);
