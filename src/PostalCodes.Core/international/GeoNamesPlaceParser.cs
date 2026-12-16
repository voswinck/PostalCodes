using System.Globalization;
using System.Text;

namespace PostalCodes.Core;

public static class GeoNamesPlaceParser
{
    public static IEnumerable<StatisticalPlaceRecord> Parse(
        Stream stream, string sourceId, string sourceVersion)
    {
        using var reader = new StreamReader(
            stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var fields = line.Split('\t');
            if (fields.Length < 19)
                throw new InvalidDataException("GeoNames place row has fewer than 19 columns.");
            if (fields[6] != "P" || !fields[7].StartsWith("PPL", StringComparison.Ordinal))
                continue;
            if (!long.TryParse(
                    fields[14], NumberStyles.Integer, CultureInfo.InvariantCulture,
                    out var population)
                || population <= 0
                || !decimal.TryParse(
                    fields[4], NumberStyles.Float, CultureInfo.InvariantCulture,
                    out var latitude)
                || !decimal.TryParse(
                    fields[5], NumberStyles.Float, CultureInfo.InvariantCulture,
                    out var longitude))
                continue;
            var countryIso = fields[8].Trim().ToUpperInvariant();
            if (countryIso.Length != 2) continue;
            var id = fields[0].Trim();
            var name = fields[1].Trim();
            var stateIso = Iso3166SubdivisionResolver.Default.Resolve(
                countryIso, fields[10], fields[10]);
            yield return new StatisticalPlaceRecord
            {
                CountryIso = countryIso,
                StatisticalSystem = "geonames-place",
                StatKey = id,
                Name = name,
                StateIso = stateIso,
                Admin1Code = EmptyToNull(fields[10]),
                Admin2Code = EmptyToNull(fields[11]),
                Latitude = latitude,
                Longitude = longitude,
                Population = population,
                PopulationGeography = "GeoNames populated place estimate",
                IsAdministrativeCenter = fields[7].Contains("PPLA", StringComparison.Ordinal),
                SourceId = sourceId,
                SourceVersion = sourceVersion
            };
        }
    }

    private static string? EmptyToNull(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
