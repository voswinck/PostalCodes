using System.Globalization;
using System.Text;

namespace PostalCodes.Core;

public sealed record UsAreaCodeCity(
    string AreaCode,
    string City,
    string StateName,
    string? StateIso,
    decimal Latitude,
    decimal Longitude);

public static class UsAreaCodeCityParser
{
    public static IEnumerable<UsAreaCodeCity> Parse(Stream stream)
    {
        using var reader = new StreamReader(
            stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var fields = ParseCsvLine(line);
            if (fields.Length < 6 || fields[3] != "US") continue;
            if (fields[0].Length != 3 || fields[0].Any(
                    character => !char.IsAsciiDigit(character)))
                throw new InvalidDataException(
                    $"Invalid US area code '{fields[0]}'.");
            if (!decimal.TryParse(
                    fields[4], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out var latitude)
                || !decimal.TryParse(
                    fields[5], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out var longitude))
                throw new InvalidDataException(
                    $"Invalid coordinates for US area code '{fields[0]}'.");
            yield return new UsAreaCodeCity(
                fields[0], fields[1], fields[2],
                Iso3166SubdivisionResolver.Default.Resolve(
                    "US", fields[2], fields[2]),
                latitude, longitude);
        }
    }

    private static string[] ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        var quoted = false;
        for (var index = 0; index < line.Length; index++)
        {
            var character = line[index];
            if (character == '"')
            {
                if (quoted && index + 1 < line.Length
                    && line[index + 1] == '"')
                {
                    field.Append('"');
                    index++;
                }
                else quoted = !quoted;
            }
            else if (character == ',' && !quoted)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else field.Append(character);
        }
        if (quoted) throw new InvalidDataException("Unterminated CSV field.");
        fields.Add(field.ToString());
        return fields.ToArray();
    }
}
