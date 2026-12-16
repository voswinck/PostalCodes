using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace PostalCodes.Core;

public sealed record SwissPostalLocality(
    string PostalCode, string Locality, string Municipality, string MunicipalityCode,
    string? CantonCode, string EntryId, double Easting, double Northing,
    DateOnly ValidFrom);

public static class SwissPostalLocalityParser
{
    public static IEnumerable<SwissPostalLocality> Parse(Stream stream)
    {
        using var parser = new TextFieldParser(stream, Encoding.UTF8, true, true)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(";");
        var header = parser.ReadFields()
            ?? throw new InvalidDataException("The Swiss locality CSV is empty.");
        var columns = header.Select((name, index) => (name: name.Trim(), index))
            .ToDictionary(item => item.name, item => item.index, StringComparer.OrdinalIgnoreCase);
        var required = new[]
        {
            "Ortschaftsname", "PLZ4", "ZIP_ID", "Gemeindename", "BFS-Nr",
            "Kantonskürzel", "E", "N", "Validity"
        };
        if (required.Any(name => !columns.ContainsKey(name)))
            throw new InvalidDataException("The Swiss locality CSV is missing required columns.");

        while (!parser.EndOfData)
        {
            var row = parser.ReadFields()
                ?? throw new InvalidDataException("The Swiss locality CSV contains a missing row.");
            if (row.Length != header.Length)
                throw new InvalidDataException(
                    $"Swiss locality row has {row.Length} fields; expected {header.Length}.");
            string Get(string name) => row[columns[name]].Trim();
            var postalCode = Get("PLZ4");
            if (postalCode.Length != 4 || postalCode.Any(character => !char.IsAsciiDigit(character)))
                throw new InvalidDataException($"Invalid Swiss postcode '{postalCode}'.");
            if (!double.TryParse(Get("E"), NumberStyles.Float, CultureInfo.InvariantCulture, out var easting)
                || !double.TryParse(Get("N"), NumberStyles.Float, CultureInfo.InvariantCulture, out var northing)
                || easting is < 2_400_000 or > 2_900_000
                || northing is < 1_000_000 or > 1_400_000)
                throw new InvalidDataException($"Invalid LV95 coordinate for Swiss postcode {postalCode}.");
            if (!DateOnly.TryParseExact(
                    Get("Validity"), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var validFrom))
                throw new InvalidDataException($"Invalid Swiss locality date for postcode {postalCode}.");

            yield return new SwissPostalLocality(
                postalCode,
                Required(Get("Ortschaftsname"), postalCode, "locality"),
                Required(Get("Gemeindename"), postalCode, "municipality"),
                Required(Get("BFS-Nr"), postalCode, "municipality code"),
                EmptyToNull(Get("Kantonskürzel")),
                Required(Get("ZIP_ID"), postalCode, "entry ID"),
                easting,
                northing,
                validFrom);
        }
    }

    private static string Required(string value, string postcode, string field) =>
        value.Length > 0
            ? value
            : throw new InvalidDataException($"Swiss postcode {postcode} has no {field}.");

    private static string? EmptyToNull(string value) =>
        value.Length == 0 ? null : value;
}
