using System.Globalization;
using System.Text;

namespace PostalCodes.Core;

public sealed record DanishPostalRecord(
    string PostalCode,
    string PlaceName,
    string? Region,
    string? StateIso,
    string? Municipality,
    decimal Latitude,
    decimal Longitude);

public static class DanishPostalParser
{
    public static IEnumerable<DanishPostalRecord> Parse(Stream stream)
    {
        using var reader = new StreamReader(
            stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var header = ParseCsvLine(
            reader.ReadLine() ?? throw new InvalidDataException("Denmark postal CSV is empty."));
        var columns = header
            .Select((name, index) => (name, index))
            .ToDictionary(item => item.name, item => item.index, StringComparer.Ordinal);
        foreach (var required in new[]
                 { "Postal Code", "Place Name", "Region", "Municipality", "Latitude", "Longitude" })
            if (!columns.ContainsKey(required))
                throw new InvalidDataException(
                    $"Denmark postal CSV is missing '{required}'.");

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var values = ParseCsvLine(line);
            var postalCode = Get(values, columns, "Postal Code");
            if (postalCode.Length != 4 || postalCode.Any(c => !char.IsAsciiDigit(c)))
                throw new InvalidDataException($"Invalid Danish postal code '{postalCode}'.");
            if (!decimal.TryParse(
                    Get(values, columns, "Latitude"), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out var latitude)
                || !decimal.TryParse(
                    Get(values, columns, "Longitude"), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out var longitude))
                throw new InvalidDataException(
                    $"Invalid coordinates for Danish postal code '{postalCode}'.");
            var region = EmptyToNull(Get(values, columns, "Region"));
            yield return new DanishPostalRecord(
                postalCode,
                DanishLocalityNormalizer.NormalizeCity(
                    Get(values, columns, "Place Name"))!,
                region,
                RegionIso(region),
                EmptyToNull(Get(values, columns, "Municipality")),
                latitude,
                longitude);
        }
    }

    public static string? RegionIso(string? region) => region?.Trim() switch
    {
        "Capital Region" or "Region Hovedstaden" => "DK-84",
        "Central Denmark" or "Central Jutland" or "Region Midtjylland" => "DK-82",
        "North Denmark" or "Region Nordjylland" => "DK-81",
        "South Denmark" or "Southern Denmark" or "Region Syddanmark" => "DK-83",
        "Zealand" => "DK-85",
        _ => null
    };

    private static string Get(
        IReadOnlyList<string> values,
        IReadOnlyDictionary<string, int> columns,
        string name) => columns[name] < values.Count ? values[columns[name]].Trim() : "";

    private static string? EmptyToNull(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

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
                if (quoted && index + 1 < line.Length && line[index + 1] == '"')
                {
                    field.Append('"');
                    index++;
                }
                else
                {
                    quoted = !quoted;
                }
            }
            else if (character == ',' && !quoted)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else
            {
                field.Append(character);
            }
        }
        if (quoted) throw new InvalidDataException("Unterminated CSV field.");
        fields.Add(field.ToString());
        return fields.ToArray();
    }
}
