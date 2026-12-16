using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace PostalCodes.Core;

public sealed record OnspdPostcodeRow(
    string PostalCode,
    decimal? Latitude,
    decimal? Longitude,
    string CountryCode,
    string? DistrictCode,
    string? WardCode,
    string? StatKey,
    int? CoordinateQuality);

public static class OnspdPostcodeParser
{
    public static IEnumerable<OnspdPostcodeRow> Parse(Stream stream)
    {
        using var parser = new TextFieldParser(stream, Encoding.UTF8, true, true)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");
        var header = parser.ReadFields() ?? throw new InvalidDataException("ONSPD CSV is empty.");
        var columns = header.Select((name, index) => (name: name.Trim(), index))
            .ToDictionary(x => x.name, x => x.index, StringComparer.OrdinalIgnoreCase);
        var required = new[]
        {
            "pcds", "doterm", "ctry25cd", "lad25cd", "wd25cd", "lat", "long",
            "gridind", "oa11cd", "oa21cd"
        };
        if (required.Any(name => !columns.ContainsKey(name)))
            throw new InvalidDataException("ONSPD CSV is missing required columns.");

        while (!parser.EndOfData)
        {
            var row = parser.ReadFields() ?? throw new InvalidDataException("Missing ONSPD CSV row.");
            if (row.Length != header.Length)
                throw new InvalidDataException($"ONSPD CSV row has {row.Length} fields; expected {header.Length}.");

            string Get(string name) => row[columns[name]].Trim();
            if (Get("doterm").Length > 0) continue;

            var postalCode = Get("pcds").ToUpperInvariant();
            var normalized = PostalCodeValidator.NormalizePostalCode(postalCode);
            if (normalized.Length is < 5 or > 7
                || normalized.Any(character => !char.IsAsciiLetterOrDigit(character)))
                throw new InvalidDataException($"ONSPD CSV contains invalid postcode '{postalCode}'.");

            var statKey = ValidGssCode(Get("oa21cd")) ?? ValidGssCode(Get("oa11cd"));
            var grid = Get("gridind");
            int? quality = int.TryParse(grid, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedGrid)
                ? parsedGrid
                : throw new InvalidDataException($"ONSPD CSV contains invalid grid indicator for {postalCode}.");

            decimal? latitude = null;
            decimal? longitude = null;
            if (quality != 9)
            {
                if (!decimal.TryParse(Get("lat"), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedLatitude)
                    || !decimal.TryParse(Get("long"), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedLongitude))
                    throw new InvalidDataException($"ONSPD CSV contains invalid coordinates for {postalCode}.");
                latitude = parsedLatitude;
                longitude = parsedLongitude;
            }

            yield return new OnspdPostcodeRow(
                postalCode,
                latitude,
                longitude,
                RequiredCode(Get("ctry25cd"), postalCode, "country"),
                ValidGssCode(Get("lad25cd")),
                ValidGssCode(Get("wd25cd")),
                statKey,
                quality);
        }
    }

    private static string RequiredCode(string value, string postcode, string name) =>
        ValidGssCode(value)
        ?? throw new InvalidDataException($"ONSPD CSV contains invalid {name} code for {postcode}.");

    private static string? ValidGssCode(string value)
    {
        if (value.Length == 0 || value.All(character => character == '9')
            || value.EndsWith("99999999", StringComparison.Ordinal)) return null;
        return value.Length <= 20 ? value : null;
    }
}
