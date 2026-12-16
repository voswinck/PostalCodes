using System.Globalization;
using System.Text;
using AngleSharp.Html.Parser;
using Microsoft.VisualBasic.FileIO;

namespace PostalCodes.Core;

public sealed record DoogalPostcodeRecord(
    string Postcode, string? Road, string? StatKey, int? StatKeyYear, long? Population);

public sealed record DoogalPostalCodeRow(
    string Postcode,
    bool InUse,
    decimal? Latitude,
    decimal? Longitude,
    string? Country,
    string? District,
    string? Ward,
    string? DistrictCode,
    string? WardCode,
    string? BuiltUpArea,
    string? StatKey,
    int? StatKeyYear,
    long? Population,
    string? Road);

public static class DoogalPostcodeParser
{
    public static IEnumerable<DoogalPostcodeRecord> ReadCsv(Stream stream)
    {
        using var parser = new TextFieldParser(stream, Encoding.UTF8, true, true)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");
        var header = parser.ReadFields() ?? throw new InvalidDataException("Doogal CSV is empty.");
        var columns = header.Select((name, index) => (name: name.Trim(), index))
            .ToDictionary(x => x.name, x => x.index, StringComparer.OrdinalIgnoreCase);
        var required = new[] { "Postcode", "Roads", "Population", "Census output area", "Census output area 2021" };
        if (required.Any(name => !columns.ContainsKey(name)))
        {
            throw new InvalidDataException("Doogal CSV is missing required columns.");
        }

        while (!parser.EndOfData)
        {
            var row = parser.ReadFields() ?? throw new InvalidDataException("Missing Doogal CSV row.");
            if (row.Length != header.Length)
            {
                throw new InvalidDataException($"Doogal CSV row has {row.Length} fields; expected {header.Length}.");
            }

            string Get(string name) => row[columns[name]].Trim();
            var postcode = PostalCodeValidator.NormalizePostalCode(Get("Postcode"));
            if (postcode.Length is < 5 or > 7 || postcode.Any(c => !char.IsAsciiLetterOrDigit(c)))
            {
                throw new InvalidDataException("Doogal CSV contains an invalid postcode.");
            }

            string? road = Get("Roads");
            if (road.Length == 0 || road.Contains(',')) road = null;
            if (road?.Length > 500) throw new InvalidDataException($"Doogal road is too long for {postcode}.");
            var oa21 = ValidOutputArea(Get("Census output area 2021"));
            var oa11 = ValidOutputArea(Get("Census output area"));
            var popText = Get("Population");
            long? population = null;
            if (popText.Length > 0)
            {
                if (!long.TryParse(popText, NumberStyles.None, CultureInfo.InvariantCulture, out var value))
                    throw new InvalidDataException($"Invalid Doogal population for {postcode}.");
                population = value;
            }

            yield return new DoogalPostcodeRecord(
                postcode, road, oa21 ?? oa11, oa21 is not null ? 2021 : oa11 is not null ? 2011 : null, population);
        }
    }

    public static IEnumerable<DoogalPostalCodeRow> ReadPostalCodeRows(Stream stream)
    {
        using var parser = CreateParser(stream);
        var header = parser.ReadFields() ?? throw new InvalidDataException("Doogal CSV is empty.");
        var columns = header.Select((name, index) => (name: name.Trim(), index))
            .ToDictionary(x => x.name, x => x.index, StringComparer.OrdinalIgnoreCase);
        var required = new[]
        {
            "Postcode", "In Use?", "Latitude", "Longitude", "Country", "District", "Ward",
            "District Code", "Ward Code", "Built up area", "Population",
            "Census output area", "Census output area 2021", "Roads"
        };
        if (required.Any(name => !columns.ContainsKey(name)))
            throw new InvalidDataException("Doogal CSV is missing required postcode baseline columns.");

        while (!parser.EndOfData)
        {
            var row = parser.ReadFields() ?? throw new InvalidDataException("Missing Doogal CSV row.");
            if (row.Length != header.Length)
                throw new InvalidDataException($"Doogal CSV row has {row.Length} fields; expected {header.Length}.");

            string Get(string name) => row[columns[name]].Trim();
            var postcode = PostalCodeValidator.NormalizePostalCode(Get("Postcode"));
            if (postcode.Length is < 5 or > 7 || postcode.Any(c => !char.IsAsciiLetterOrDigit(c)))
                throw new InvalidDataException("Doogal CSV contains an invalid postcode.");

            var inUse = Get("In Use?") switch
            {
                "Yes" => true,
                "No" => false,
                var value => throw new InvalidDataException(
                    $"Doogal CSV contains invalid active status '{value}' for {postcode}.")
            };
            var populationText = Get("Population");
            long? population = null;
            if (populationText.Length > 0)
            {
                if (!long.TryParse(populationText, NumberStyles.None, CultureInfo.InvariantCulture, out var parsedPopulation))
                    throw new InvalidDataException($"Invalid Doogal population for {postcode}.");
                population = parsedPopulation;
            }

            var oa21 = ValidOutputArea(Get("Census output area 2021"));
            var oa11 = ValidOutputArea(Get("Census output area"));
            yield return new DoogalPostalCodeRow(
                postcode,
                inUse,
                ParseOptionalDecimal(Get("Latitude"), postcode, "latitude"),
                ParseOptionalDecimal(Get("Longitude"), postcode, "longitude"),
                EmptyToNull(Get("Country")),
                EmptyToNull(Get("District")),
                EmptyToNull(Get("Ward")),
                EmptyToNull(Get("District Code")),
                EmptyToNull(Get("Ward Code")),
                EmptyToNull(Get("Built up area")),
                oa21 ?? oa11,
                oa21 is not null ? 2021 : oa11 is not null ? 2011 : null,
                population,
                SingleRoad(Get("Roads")));
        }
    }

    public static string? ParsePostTown(string html, string postcode)
    {
        var document = new HtmlParser().ParseDocument(html);
        var postcodes = document.QuerySelectorAll("meta[itemprop='postalCode']")
            .Select(element => PostalCodeValidator.NormalizePostalCode(element.GetAttribute("content") ?? ""))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (postcodes.Length == 0) return null;
        if (postcodes.Length != 1 || postcodes[0] != PostalCodeValidator.NormalizePostalCode(postcode))
            throw new InvalidDataException($"Doogal page does not match postcode {postcode}.");

        var towns = document.QuerySelectorAll("tr")
            .Where(row => string.Equals(row.QuerySelector("th")?.TextContent.Trim(), "Post Town", StringComparison.OrdinalIgnoreCase))
            .Select(row => row.QuerySelector("td")?.TextContent.Trim())
            .Where(town => !string.IsNullOrWhiteSpace(town))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (towns.Length > 1) throw new InvalidDataException($"Doogal page has conflicting post towns for {postcode}.");
        var city = towns.SingleOrDefault();
        if (!GbCityName.IsUsable(city)) return null;
        if (city!.Length > 200) throw new InvalidDataException($"Doogal post town is too long for {postcode}.");
        return city;
    }

    private static string? ValidOutputArea(string value) =>
        value.Length == 9 && value[0] is 'E' or 'W' or 'S' or 'N'
        && value.AsSpan(1).IndexOfAnyExceptInRange('0', '9') < 0
        && !value.AsSpan(1).SequenceEqual("99999999")
            ? value
            : null;

    private static TextFieldParser CreateParser(Stream stream)
    {
        var parser = new TextFieldParser(stream, Encoding.UTF8, true, true)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");
        return parser;
    }

    private static decimal? ParseOptionalDecimal(string value, string postcode, string name)
    {
        if (value.Length == 0) return null;
        if (!decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
            throw new InvalidDataException($"Invalid Doogal {name} for {postcode}.");
        return result;
    }

    private static string? SingleRoad(string value) =>
        value.Length == 0 || value.Contains(',') || value.Length > 500 ? null : value;

    private static string? EmptyToNull(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;
}
