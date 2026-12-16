using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Microsoft.VisualBasic.FileIO;

namespace PostalCodes.Core;

public sealed record UkTelephonePlace(
    string CountryIso, string AreaCode, string Name,
    double? Latitude = null, double? Longitude = null, string? ArticleUrl = null);

public sealed record UkTelephoneEstimate(
    UkTelephonePlace Place, double DistanceKm, double? SecondCodeDistanceKm, string? SecondAreaCode)
{
    public bool Ambiguous => SecondCodeDistanceKm is { } second && second - DistanceKm < 5;
    public bool Distant => DistanceKm > 30;
}

public static partial class UkTelephoneDirectory
{
    public static string NormalizeCode(string raw)
    {
        var value = Regex.Replace(raw.Trim(), @"[\s()\-]", "");
        if (value.StartsWith("+44", StringComparison.Ordinal))
            value = value[3..].TrimStart('0');
        else if (value.StartsWith("0044", StringComparison.Ordinal))
            value = value[4..].TrimStart('0');
        else if (value.StartsWith('0'))
            value = value[1..];
        if (!CodePattern().IsMatch(value))
            throw new InvalidDataException($"Not a UK geographic code: '{raw}'.");
        // These are subscriber-number prefixes within a three-digit national area code.
        if (value.StartsWith("23", StringComparison.Ordinal)) return "23";
        if (value.StartsWith("28", StringComparison.Ordinal)) return "28";
        return value;
    }

    public static string CountryForCode(string code) => code switch
    {
        "1481" => "GG",
        "1534" => "JE",
        "1624" => "IM",
        _ => "GB"
    };

    public static IReadOnlyList<UkTelephonePlace> ParseDoogalCsv(string csv)
    {
        using var parser = new TextFieldParser(new StringReader(csv));
        parser.SetDelimiters(",");
        parser.HasFieldsEnclosedInQuotes = true;
        var header = parser.ReadFields();
        if (header is null || !header.SequenceEqual(
            ["Phone Code", "Area", "Example", "Latitude", "Longitude"]))
            throw new InvalidDataException("Unexpected Doogal telephone CSV header.");
        var places = new List<UkTelephonePlace>();
        while (!parser.EndOfData)
        {
            var row = parser.ReadFields();
            if (row is null || row.Length != 5 || string.IsNullOrWhiteSpace(row[1])
                || !double.TryParse(row[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var lat)
                || !double.TryParse(row[4], NumberStyles.Float, CultureInfo.InvariantCulture, out var lon))
                throw new InvalidDataException("Invalid Doogal telephone CSV row.");
            ValidateCoordinates(lat, lon);
            var code = NormalizeCode(row[0]);
            places.Add(new UkTelephonePlace(CountryForCode(code), code, row[1].Trim(), lat, lon));
        }
        return places.Distinct().ToArray();
    }

    public static IReadOnlyList<UkTelephonePlace> ParseWikipedia(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var places = new List<UkTelephonePlace>();
        foreach (var table in document.QuerySelectorAll("table.wikitable")
            .Where(x => x.QuerySelector("th")?.TextContent.Trim() is "Short codes" or "Long codes"))
        {
            foreach (var item in table.QuerySelectorAll("li"))
            {
                var cell = (IElement)item.Clone(true);
                foreach (var nested in cell.QuerySelectorAll("ul, ol, dl, sup")) nested.Remove();
                var match = Regex.Match(cell.TextContent.Trim(), @"^(0[12][\d ]{2,5})\s*[\u2014\u2013-]\s*(.+)");
                if (!match.Success) continue;
                var name = Regex.Replace(match.Groups[2].Value, @"\s+", " ").Trim();
                if (name.Length == 0 || char.IsDigit(name[0])) continue;
                if (Regex.IsMatch(name, @"^(unused|not in use|reserved|unassigned|no longer|was\b|see\b)",
                    RegexOptions.IgnoreCase)) continue;
                name = Regex.Split(name, @"\s*[\[(]")[0].Trim();
                var raw = match.Groups[1].Value.Trim();
                var code = NormalizeCode(raw);
                AddLocalities(places, code, name, cell);
            }
            foreach (var row in table.QuerySelectorAll("tr"))
            {
                var cells = row.Children.Where(x => x.LocalName == "td").ToArray();
                for (var index = 0; index + 1 < cells.Length; index += 2)
                {
                    var raw = cells[index].TextContent.Trim();
                    if (!Regex.IsMatch(raw, @"^0[12]\d{1,4}$")) continue;
                    var cell = (IElement)cells[index + 1].Clone(true);
                    foreach (var reference in cell.QuerySelectorAll("sup, del, s, .reference")) reference.Remove();
                    var name = Regex.Replace(cell.TextContent, @"\s+", " ").Trim();
                    if (Regex.IsMatch(name, @"^(unused|not in use|reserved|unassigned|no longer|was\b|see\b)",
                        RegexOptions.IgnoreCase)) continue;
                    name = Regex.Split(name, @"\s*\(")[0].Trim();
                    if (name.Length == 0) continue;
                    var code = NormalizeCode(raw);
                    AddLocalities(places, code, name, cell);
                }
            }
        }
        if (places.Count == 0) throw new InvalidDataException("No current Wikipedia geographic codes found.");
        return places.Distinct().ToArray();
    }

    private static void AddLocalities(List<UkTelephonePlace> places, string code, string name, IElement cell)
    {
        var links = cell.QuerySelectorAll("a[href]").Select(a =>
            (Name: a.TextContent.Trim(), Url: SafeWikipediaArticle(a.GetAttribute("href")!)))
            .Where(a => a.Url is not null && a.Name.Length > 0 && !char.IsDigit(a.Name[0])).ToArray();
        if (links.Length == 0)
            places.Add(new UkTelephonePlace(CountryForCode(code), code, name));
        else
            places.AddRange(links.Select(a => new UkTelephonePlace(CountryForCode(code), code, a.Name, ArticleUrl: a.Url)));
    }

    public static bool SameLocality(string directoryName, string wikipediaName)
    {
        static string Normalize(string name) => Regex.Replace(name.ToLowerInvariant(), "[^a-z0-9]", "");
        var wiki = Normalize(wikipediaName);
        return Regex.Split(directoryName, @",| - | and ").Append(directoryName)
            .Select(Normalize).Any(name => name.Length > 0
                && (wiki == name || wiki == name + "inwestmorland"));
    }

    public static (double Latitude, double Longitude)? ParseWikipediaCoordinates(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var text = document.QuerySelector(".geo")?.TextContent;
        if (text is null) return null;
        var parts = text.Split(';', StringSplitOptions.TrimEntries);
        if (parts.Length != 2
            || !double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var lat)
            || !double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var lon))
            throw new InvalidDataException($"Unsupported Wikipedia coordinate format: '{text}'.");
        ValidateCoordinates(lat, lon);
        return (lat, lon);
    }

    public static IReadOnlyList<UkTelephonePlace> ParseAreaCodeBase(string html, string code)
    {
        var document = new HtmlParser().ParseDocument(html);
        if (document.QuerySelector("h1")?.TextContent.Trim() != $"National Destination Code:{code}")
            throw new InvalidDataException($"Unexpected AreaCodeBase NDC page for {code}.");
        var places = new List<UkTelephonePlace>();
        var tables = document.QuerySelectorAll("table").Where(x =>
            x.QuerySelectorAll("th").Any(h => h.TextContent.Trim() == "Number Type")).ToArray();
        if (tables.Length == 0) throw new InvalidDataException($"Missing AreaCodeBase table for {code}.");
        foreach (var row in tables.SelectMany(table => table.QuerySelectorAll("tr")))
        {
            var cells = row.Children.Where(x => x.LocalName == "td").ToArray();
            if (cells.Length == 0) continue;
            if (cells.Length != 6) throw new InvalidDataException("Unexpected AreaCodeBase row.");
            if (cells[5].TextContent.Trim() != "G") continue;
            var name = cells[1].TextContent.Trim();
            if (name.Length == 0) throw new InvalidDataException("Geographic NDC has no city.");
            places.Add(new UkTelephonePlace(CountryForCode(code), code, name));
        }
        return places.Distinct().ToArray();
    }

    public static string? SafeWikipediaArticle(string href)
    {
        if (!Uri.TryCreate(new Uri("https://en.wikipedia.org/"), href, out var uri)
            || uri.Scheme != "https" || uri.Host != "en.wikipedia.org" || !uri.IsDefaultPort
            || !uri.AbsolutePath.StartsWith("/wiki/", StringComparison.Ordinal)
            || uri.AbsolutePath.Contains(':') || uri.Query.Length != 0)
            return null;
        return new UriBuilder(uri) { Fragment = "" }.Uri.AbsoluteUri;
    }

    public static double DistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        var dLat = (lat2 - lat1) * Math.PI / 180;
        var dLon = (lon2 - lon1) * Math.PI / 180;
        var a = Math.Pow(Math.Sin(dLat / 2), 2)
            + Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180)
            * Math.Pow(Math.Sin(dLon / 2), 2);
        return 6371.0088 * 2 * Math.Asin(Math.Sqrt(Math.Clamp(a, 0, 1)));
    }

    public static void ValidateCoordinates(double lat, double lon)
    {
        if (!double.IsFinite(lat) || !double.IsFinite(lon) || lat is < 49 or > 62 || lon is < -9 or > 3)
            throw new InvalidDataException($"Coordinate outside UK/Crown Dependency directory extent: {lat}, {lon}.");
    }

    [GeneratedRegex(@"^(?:1\d{2,4}|2[03489](?:\d{1,2})?)$")]
    private static partial Regex CodePattern();
}

public sealed class UkTelephoneNearestMatcher
{
    private readonly Centre[] centres;

    public UkTelephoneNearestMatcher(IEnumerable<UkTelephonePlace> places)
    {
        centres = places.Where(p => p.Latitude.HasValue && p.Longitude.HasValue).Select(p =>
        {
            UkTelephoneDirectory.ValidateCoordinates(p.Latitude!.Value, p.Longitude!.Value);
            var lat = p.Latitude.Value * Math.PI / 180;
            var lon = p.Longitude.Value * Math.PI / 180;
            return new Centre(p, Math.Cos(lat) * Math.Cos(lon), Math.Cos(lat) * Math.Sin(lon), Math.Sin(lat));
        }).OrderBy(p => p.Place.AreaCode, StringComparer.Ordinal).ThenBy(p => p.Place.Name, StringComparer.Ordinal).ToArray();
        if (centres.Length == 0) throw new InvalidDataException("No directory centres available.");
    }

    public UkTelephoneEstimate? Find(string countryIso, string postcode, double latitude, double longitude)
    {
        UkTelephoneDirectory.ValidateCoordinates(latitude, longitude);
        var lat = latitude * Math.PI / 180;
        var lon = longitude * Math.PI / 180;
        var x = Math.Cos(lat) * Math.Cos(lon);
        var y = Math.Cos(lat) * Math.Sin(lon);
        var z = Math.Sin(lat);
        Centre? first = null;
        Centre? second = null;
        var firstDot = double.NegativeInfinity;
        var secondDot = double.NegativeInfinity;
        var northernIreland = postcode.StartsWith("BT", StringComparison.OrdinalIgnoreCase);
        foreach (var centre in centres)
        {
            if (centre.Place.CountryIso != countryIso
                || countryIso == "GB" && (centre.Place.AreaCode == "28") != northernIreland) continue;
            var dot = centre.X * x + centre.Y * y + centre.Z * z;
            if (dot > firstDot)
            {
                if (first?.Place.AreaCode != centre.Place.AreaCode)
                {
                    second = first;
                    secondDot = firstDot;
                }
                first = centre;
                firstDot = dot;
            }
            else if (centre.Place.AreaCode != first?.Place.AreaCode && dot > secondDot)
            {
                second = centre;
                secondDot = dot;
            }
        }
        return first is null ? null : new UkTelephoneEstimate(first.Place,
            UkTelephoneDirectory.DistanceKm(latitude, longitude, first.Place.Latitude!.Value, first.Place.Longitude!.Value),
            second is null ? null : UkTelephoneDirectory.DistanceKm(latitude, longitude,
                second.Place.Latitude!.Value, second.Place.Longitude!.Value), second?.Place.AreaCode);
    }

    private sealed record Centre(UkTelephonePlace Place, double X, double Y, double Z);
}
