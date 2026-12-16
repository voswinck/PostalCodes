using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.FileIO;

namespace PostalCodes.Core;

public static partial class CodePointOpenParser
{
    public static IEnumerable<CodePointOpenRow> Parse(Stream stream)
    {
        using var parser = new TextFieldParser(stream, Encoding.UTF8, true, true)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");
        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields() ?? throw new InvalidDataException("Invalid Code-Point Open CSV row.");
            if (fields.Length != 10)
            {
                throw new InvalidDataException("Code-Point Open requires ten headerless CSV columns.");
            }

            var key = PostalCodeValidator.NormalizePostalCode(fields[0]);
            if (!PostcodePattern().IsMatch(key) || key.StartsWith("BT", StringComparison.Ordinal))
            {
                throw new InvalidDataException($"Invalid GB Code-Point Open postcode '{fields[0]}'.");
            }

            if (!int.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var quality)
                || quality is not (10 or 20 or 30 or 40 or 50 or 60 or 90)
                || !int.TryParse(fields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var easting)
                || !int.TryParse(fields[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out var northing))
            {
                throw new InvalidDataException($"Invalid Code-Point Open location for '{key}'.");
            }

            var state = fields[4] switch
            {
                "E92000001" => "GB-ENG",
                "S92000003" => "GB-SCT",
                "W92000004" => "GB-WLS",
                "" when quality == 90 => null,
                _ => throw new InvalidDataException($"Unexpected Code-Point Open country code '{fields[4]}'.")
            };
            if (quality != 90 && (easting is < 0 or > 700000 || northing is < 0 or > 1300000
                || easting == 0 && northing == 0))
            {
                throw new InvalidDataException($"Code-Point Open grid reference is out of range for '{key}'.");
            }

            yield return new CodePointOpenRow(
                key.Insert(key.Length - 3, " "), key, quality,
                quality == 90 ? null : easting,
                quality == 90 ? null : northing,
                state, fields[4], EmptyToNull(fields[7]), EmptyToNull(fields[8]), EmptyToNull(fields[9]));
        }
    }

    private static string? EmptyToNull(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    [GeneratedRegex(@"^(?:GIR0AA|[A-Z]{1,2}[0-9][A-Z0-9]?[0-9][A-Z]{2})$", RegexOptions.CultureInvariant)]
    private static partial Regex PostcodePattern();
}

public sealed record CodePointOpenRow(
    string PostalCode, string PostalCodeNormalized, int PositionalQuality,
    int? Easting, int? Northing, string? StateIso, string CountryCode,
    string? CountyCode, string? DistrictCode, string? WardCode);
