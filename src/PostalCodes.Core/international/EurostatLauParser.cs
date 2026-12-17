using System.Globalization;
using System.Text;

namespace PostalCodes.Core;

public sealed record EurostatLauRecord(
    string CountryIso,
    string LauId,
    string Name,
    long? Population,
    decimal? AreaSquareKilometers,
    int Year);

public static class EurostatLauParser
{
    public static IEnumerable<EurostatLauRecord> Parse(Stream stream)
    {
        using var reader = new StreamReader(
            stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var header = ParseCsvLine(
            reader.ReadLine() ?? throw new InvalidDataException("Eurostat LAU CSV is empty."));
        var columns = header
            .Select((name, index) => (name, index))
            .ToDictionary(item => item.name, item => item.index, StringComparer.Ordinal);
        foreach (var required in new[] { "CNTR_CODE", "LAU_ID", "LAU_NAME", "YEAR" })
            if (!columns.ContainsKey(required))
                throw new InvalidDataException(
                    $"Eurostat LAU CSV is missing '{required}'.");

        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var values = ParseCsvLine(line);
            var countryIso = Get(values, columns, "CNTR_CODE");
            var lauId = Get(values, columns, "GISCO_ID");
            if (lauId.Length == 0)
                lauId = Get(values, columns, "LAU_ID");
            var name = Get(values, columns, "LAU_NAME");
            if (countryIso.Length != 2 || lauId.Length == 0 || name.Length == 0)
                continue;
            if (!int.TryParse(
                    Get(values, columns, "YEAR"), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out var year))
                year = 2023;
            long? population = long.TryParse(
                Get(values, columns, "POP_2023"), NumberStyles.Integer,
                CultureInfo.InvariantCulture, out var parsedPopulation)
                    ? parsedPopulation
                    : null;
            decimal? area = decimal.TryParse(
                Get(values, columns, "AREA_KM2"), NumberStyles.Float,
                CultureInfo.InvariantCulture, out var parsedArea)
                    ? parsedArea
                    : null;
            yield return new EurostatLauRecord(
                countryIso.ToUpperInvariant(), lauId, name,
                population, area, year);
        }
    }

    private static string Get(
        IReadOnlyList<string> values,
        IReadOnlyDictionary<string, int> columns,
        string name) => columns.TryGetValue(name, out var index) && index < values.Count
            ? values[index].Trim()
            : "";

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
