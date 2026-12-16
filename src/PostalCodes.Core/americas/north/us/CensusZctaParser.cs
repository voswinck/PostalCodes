using System.Globalization;
using Microsoft.VisualBasic.FileIO;

namespace PostalCodes.Core;

public sealed record CensusZctaPlace(
    string PostalCode, string PlaceCode, string Name, long LandPart);

public sealed record CensusZctaRecord(
    string PostalCode, decimal Latitude, decimal Longitude,
    string? PlaceCode, string? PlaceName);

public static class CensusZctaParser
{
    public static IReadOnlyDictionary<string, CensusZctaPlace> ReadPlaceRelationships(Stream stream)
    {
        using var parser = CreateParser(stream);
        var header = parser.ReadFields()
            ?? throw new InvalidDataException("Census place relationship file is empty.");
        var columns = HeaderColumns(header);
        var required = new[]
        {
            "GEOID_ZCTA5_20", "GEOID_PLACE_20", "NAMELSAD_PLACE_20", "AREALAND_PART"
        };
        RequireColumns(columns, required, "Census place relationship");
        var places = new Dictionary<string, CensusZctaPlace>(StringComparer.Ordinal);
        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields()
                ?? throw new InvalidDataException("Missing Census relationship row.");
            if (fields.Length != header.Length)
                throw new InvalidDataException("Invalid Census relationship row width.");
            string Get(string name) => fields[columns[name]].Trim();
            var postalCode = Get("GEOID_ZCTA5_20");
            var placeCode = Get("GEOID_PLACE_20");
            var name = Get("NAMELSAD_PLACE_20");
            if (postalCode.Length != 5 || placeCode.Length == 0 || name.Length == 0)
                continue;
            if (!long.TryParse(
                    Get("AREALAND_PART"), NumberStyles.Integer, CultureInfo.InvariantCulture,
                    out var landPart))
                throw new InvalidDataException(
                    $"Census relationship contains invalid land area for {postalCode}.");
            var candidate = new CensusZctaPlace(
                postalCode, placeCode, TrimPlaceSuffix(name), landPart);
            if (!places.TryGetValue(postalCode, out var current) || candidate.LandPart > current.LandPart)
                places[postalCode] = candidate;
        }

        return places;
    }

    public static IEnumerable<CensusZctaRecord> ReadGazetteer(
        Stream stream, IReadOnlyDictionary<string, CensusZctaPlace> places)
    {
        using var parser = CreateParser(stream);
        var header = parser.ReadFields()
            ?? throw new InvalidDataException("Census ZCTA gazetteer is empty.");
        var columns = HeaderColumns(header);
        RequireColumns(
            columns, ["GEOID", "INTPTLAT", "INTPTLONG"], "Census ZCTA gazetteer");
        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields()
                ?? throw new InvalidDataException("Missing Census ZCTA row.");
            if (fields.Length != header.Length)
                throw new InvalidDataException("Invalid Census ZCTA row width.");
            string Get(string name) => fields[columns[name]].Trim();
            var postalCode = Get("GEOID");
            if (postalCode.Length != 5
                || postalCode.Any(character => !char.IsAsciiDigit(character)))
                throw new InvalidDataException($"Invalid Census ZCTA '{postalCode}'.");
            if (!decimal.TryParse(
                    Get("INTPTLAT"), NumberStyles.Float, CultureInfo.InvariantCulture,
                    out var latitude)
                || !decimal.TryParse(
                    Get("INTPTLONG"), NumberStyles.Float, CultureInfo.InvariantCulture,
                    out var longitude))
                throw new InvalidDataException(
                    $"Census ZCTA {postalCode} has invalid coordinates.");
            places.TryGetValue(postalCode, out var place);
            yield return new CensusZctaRecord(
                postalCode, latitude, longitude, place?.PlaceCode, place?.Name);
        }
    }

    public static string TrimPlaceSuffix(string value)
    {
        string[] suffixes =
        [
            " census designated place", " consolidated government",
            " municipio", " metropolitan government", " village",
            " borough", " community", " municipality", " town", " city",
            " zona urbana"
        ];
        foreach (var suffix in suffixes)
        {
            if (value.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                return value[..^suffix.Length].Trim();
        }

        return value.Trim();
    }

    private static TextFieldParser CreateParser(Stream stream)
    {
        var parser = new TextFieldParser(
            stream, System.Text.Encoding.UTF8, detectEncoding: true, leaveOpen: false)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters("|");
        return parser;
    }

    private static Dictionary<string, int> HeaderColumns(string[] header) =>
        header.Select((name, index) => (name: name.Trim(), index))
            .ToDictionary(item => item.name, item => item.index, StringComparer.OrdinalIgnoreCase);

    private static void RequireColumns(
        Dictionary<string, int> columns, IEnumerable<string> required, string name)
    {
        if (required.Any(column => !columns.ContainsKey(column)))
            throw new InvalidDataException($"{name} file is missing required columns.");
    }
}
