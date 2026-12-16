using System.Globalization;
using Microsoft.VisualBasic.FileIO;

namespace PostalCodes.Core;

public sealed record JapanPostPostalRecord(
    string MunicipalityCode, string PostalCode, string Prefecture,
    string Municipality, string Town);

public static class JapanPostPostalParser
{
    public static IEnumerable<JapanPostPostalRecord> Parse(Stream stream)
    {
        using var parser = new TextFieldParser(
            stream,
            System.Text.Encoding.UTF8,
            detectEncoding: true,
            leaveOpen: false)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");
        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields()
                ?? throw new InvalidDataException("Japan Post CSV contains an empty row.");
            if (fields.Length != 15)
                throw new InvalidDataException(
                    $"Japan Post CSV row has {fields.Length} fields; expected 15.");
            var municipalityCode = fields[0].Trim();
            var postalCode = fields[2].Trim();
            if (municipalityCode.Length != 5
                || municipalityCode.Any(character => !char.IsAsciiDigit(character)))
                throw new InvalidDataException($"Invalid Japan municipality code '{municipalityCode}'.");
            if (postalCode.Length != 7
                || postalCode.Any(character => !char.IsAsciiDigit(character)))
                throw new InvalidDataException($"Invalid Japan postcode '{postalCode}'.");
            var prefecture = fields[6].Trim();
            var municipality = fields[7].Trim();
            var town = fields[8].Trim();
            if (prefecture.Length == 0 || municipality.Length == 0 || town.Length == 0)
                throw new InvalidDataException($"Japan postcode {postalCode} has no locality value.");
            yield return new JapanPostPostalRecord(
                municipalityCode, postalCode, prefecture, municipality, town);
        }
    }

    public static string StateIso(string municipalityCode)
    {
        var prefix = int.Parse(municipalityCode[..2], CultureInfo.InvariantCulture);
        return prefix is >= 1 and <= 47
            ? $"JP-{prefix:00}"
            : throw new InvalidDataException(
                $"Japan municipality code '{municipalityCode}' has no ISO 3166-2 mapping.");
    }
}
