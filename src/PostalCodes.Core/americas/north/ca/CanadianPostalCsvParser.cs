using System.Globalization;
using System.Text;

namespace PostalCodes.Core;

public sealed record CanadianPostalCsvRecord(
    string City,
    string ProvinceCode,
    string PostalCode,
    decimal Latitude,
    decimal Longitude);

public sealed record CanadianAreaCity(
    string AreaCode,
    string City,
    string Province,
    decimal Latitude,
    decimal Longitude);

public static class CanadianPostalCsvParser
{
    public static IEnumerable<CanadianPostalCsvRecord> ParsePostal(Stream stream)
    {
        foreach (var fields in ParseRows(stream))
        {
            if (fields.Count < 6 || fields[0] == "city") continue;
            if (!TryCoordinate(fields[4], fields[5], out var lat, out var lon))
                throw new InvalidDataException(
                    $"Invalid Canadian postal coordinate row '{fields[3]}'.");
            var postal = PostalCodeValidator.NormalizePostalCode(fields[3]);
            if (postal.Length != 6
                || !char.IsAsciiLetter(postal[0])
                || !char.IsAsciiDigit(postal[1])
                || !char.IsAsciiLetter(postal[2])
                || !char.IsAsciiDigit(postal[3])
                || !char.IsAsciiLetter(postal[4])
                || !char.IsAsciiDigit(postal[5]))
                continue;
            yield return new CanadianPostalCsvRecord(
                fields[0].Trim(), fields[1].Trim(), postal, lat, lon);
        }
    }

    public static IEnumerable<CanadianAreaCity> ParseAreaCodes(Stream stream)
    {
        foreach (var fields in ParseRows(stream))
        {
            if (fields.Count < 6 || fields[0] == "area-code") continue;
            if (!TryCoordinate(fields[4], fields[5], out var lat, out var lon))
                throw new InvalidDataException(
                    $"Invalid Canadian area-code coordinates '{fields[0]}'.");
            yield return new CanadianAreaCity(
                fields[0], fields[1], fields[2], lat, lon);
        }
    }

    private static bool TryCoordinate(
        string latitude,
        string longitude,
        out decimal parsedLatitude,
        out decimal parsedLongitude)
    {
        parsedLongitude = 0;
        return decimal.TryParse(
            latitude, NumberStyles.Float,
            CultureInfo.InvariantCulture, out parsedLatitude)
        && decimal.TryParse(
            longitude, NumberStyles.Float,
            CultureInfo.InvariantCulture, out parsedLongitude);
    }

    private static IEnumerable<IReadOnlyList<string>> ParseRows(Stream stream)
    {
        using var reader = new StreamReader(
            stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            yield return ParseCsvLine(line);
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
