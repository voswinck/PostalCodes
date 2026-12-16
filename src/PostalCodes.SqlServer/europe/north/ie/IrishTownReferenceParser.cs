using System.Text.Json;
using NetTopologySuite.Geometries;

namespace PostalCodes.SqlServer;

public sealed record IrishTownBoundary(string Code, string Name, Geometry Geometry);

public static class IrishTownReferenceParser
{
    public static IReadOnlyList<IrishTownBoundary> ParseBoundaries(Stream stream)
    {
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;
        if (root.GetProperty("type").GetString() != "FeatureCollection")
        {
            throw new InvalidDataException("CSO town boundaries are not a GeoJSON FeatureCollection.");
        }

        var result = new List<IrishTownBoundary>();
        var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var factory = new GeometryFactory(new PrecisionModel(), 4326);
        foreach (var feature in root.GetProperty("features").EnumerateArray())
        {
            var properties = feature.GetProperty("properties");
            var code = properties.GetProperty("code").GetString();
            var name = properties.GetProperty("en").GetString();
            if (!Guid.TryParse(code, out var guid) || string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidDataException("CSO town feature has an invalid code or name.");
            }

            code = guid.ToString();
            if (!keys.Add(code))
            {
                throw new InvalidDataException($"Duplicate CSO town code '{code}'.");
            }

            var geometry = feature.GetProperty("geometry");
            if (geometry.GetProperty("type").GetString() != "MultiPolygon")
            {
                throw new InvalidDataException($"Town '{code}' is not a MultiPolygon.");
            }

            var polygons = new List<Polygon>();
            foreach (var polygon in geometry.GetProperty("coordinates").EnumerateArray())
            {
                var rings = new List<LinearRing>();
                foreach (var ring in polygon.EnumerateArray())
                {
                    var coordinates = new List<Coordinate>();
                    foreach (var position in ring.EnumerateArray())
                    {
                        if (position.GetArrayLength() < 2)
                        {
                            throw new InvalidDataException($"Invalid coordinate for town '{code}'.");
                        }

                        var longitude = position[0].GetDouble();
                        var latitude = position[1].GetDouble();
                        if (!double.IsFinite(longitude) || !double.IsFinite(latitude)
                            || longitude is < -180 or > 180 || latitude is < -90 or > 90)
                        {
                            throw new InvalidDataException($"Invalid coordinate for town '{code}'.");
                        }

                        coordinates.Add(new Coordinate(longitude, latitude));
                    }

                    rings.Add(factory.CreateLinearRing(coordinates.ToArray()));
                }

                if (rings.Count == 0)
                {
                    throw new InvalidDataException($"Town '{code}' contains an empty polygon.");
                }

                polygons.Add(factory.CreatePolygon(rings[0], rings.Skip(1).ToArray()));
            }

            if (polygons.Count == 0)
            {
                throw new InvalidDataException($"Town '{code}' has no polygons.");
            }

            result.Add(new IrishTownBoundary(code, name.Trim(), factory.CreateMultiPolygon(polygons.ToArray())));
        }

        if (result.Count == 0)
        {
            throw new InvalidDataException("CSO town boundaries contain no features.");
        }

        return result;
    }

    public static IReadOnlyDictionary<string, long?> ParsePopulations(Stream stream)
    {
        using var document = JsonDocument.Parse(stream);
        var root = document.RootElement;
        if (root.TryGetProperty("error", out var error))
        {
            throw new InvalidDataException($"CSO population service error: {error.GetRawText()}");
        }

        if (root.TryGetProperty("exceededTransferLimit", out var exceeded) && exceeded.GetBoolean())
        {
            throw new InvalidDataException("CSO population response exceeded its transfer limit.");
        }

        var result = new Dictionary<string, long?>(StringComparer.OrdinalIgnoreCase);
        foreach (var feature in root.GetProperty("features").EnumerateArray())
        {
            var attributes = feature.GetProperty("attributes");
            if (!Guid.TryParse(attributes.GetProperty("GUID").GetString(), out var guid))
            {
                throw new InvalidDataException("CSO population row has an invalid GUID.");
            }

            var value = attributes.GetProperty("T1_1AGETT");
            long? population = value.ValueKind == JsonValueKind.Null ? null : value.GetInt64();
            if (population < 0 || !result.TryAdd(guid.ToString(), population))
            {
                throw new InvalidDataException($"Invalid or duplicate population for town '{guid}'.");
            }
        }

        if (result.Count == 0)
        {
            throw new InvalidDataException("CSO town population response contains no features.");
        }

        return result;
    }
}
