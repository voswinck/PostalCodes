using System.Globalization;
using System.Text;

namespace PostalCodes.Core;

public static class FrenchCommuneReferenceParser
{
    public static IReadOnlyCollection<FrenchPostalAssociation> ParseLaPoste(
        Stream stream)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        using var reader = new StreamReader(
            stream,
            Encoding.GetEncoding(1252),
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);
        var header = ReadDelimitedRecord(reader, ';')
            ?? throw new InvalidDataException("La Poste postal CSV is empty.");
        var headers = HeaderMap(header);
        var required = new[]
        {
            "Code_commune_INSEE",
            "Nom_de_la_commune",
            "Code_postal"
        };
        if (required.Any(x => !headers.ContainsKey(x)))
        {
            throw new InvalidDataException("La Poste postal CSV has unexpected headers.");
        }

        var records = new List<FrenchPostalAssociation>();
        string[]? row;
        while ((row = ReadDelimitedRecord(reader, ';')) is not null)
        {
            var inseeCode = Get(row, headers, "Code_commune_INSEE");
            var postalCode = Get(row, headers, "Code_postal");
            var name = Get(row, headers, "Nom_de_la_commune");
            if (inseeCode.Length < 5 || postalCode.Length != 5 || name.Length == 0)
            {
                throw new InvalidDataException(
                    $"Invalid La Poste postal row for INSEE '{inseeCode}'.");
            }

            records.Add(new FrenchPostalAssociation(inseeCode, name, postalCode));
        }

        return records;
    }

    public static IReadOnlyDictionary<string, FrenchCogIdentity> ParseCog(
        Stream stream)
    {
        using var reader = new StreamReader(
            stream,
            new UTF8Encoding(false),
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);
        var header = ReadDelimitedRecord(reader, ',')
            ?? throw new InvalidDataException("INSEE COG CSV is empty.");
        var headers = HeaderMap(header);
        var required = new[] { "TYPECOM", "COM", "REG", "DEP", "LIBELLE", "COMPARENT" };
        if (required.Any(x => !headers.ContainsKey(x)))
        {
            throw new InvalidDataException("INSEE COG CSV has unexpected headers.");
        }

        var records = new Dictionary<string, FrenchCogIdentity>(StringComparer.Ordinal);
        string[]? row;
        while ((row = ReadDelimitedRecord(reader, ',')) is not null)
        {
            var type = Get(row, headers, "TYPECOM");
            if (type is not ("COM" or "ARM"))
            {
                continue;
            }

            var code = Get(row, headers, "COM");
            records[code] = new FrenchCogIdentity(
                code,
                Get(row, headers, "LIBELLE"),
                Get(row, headers, "REG"),
                Get(row, headers, "DEP"),
                EmptyToNull(Get(row, headers, "COMPARENT")),
                type);
        }

        return records;
    }

    public static IReadOnlyDictionary<string, FrenchCogIdentity> ParseOverseasCog(
        Stream stream)
    {
        using var reader = new StreamReader(
            stream,
            new UTF8Encoding(false),
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);
        var header = ReadDelimitedRecord(reader, ',')
            ?? throw new InvalidDataException("INSEE overseas COG CSV is empty.");
        var headers = HeaderMap(header);
        var required = new[] { "COM_COMER", "LIBELLE", "COMER" };
        if (required.Any(x => !headers.ContainsKey(x)))
        {
            throw new InvalidDataException(
                "INSEE overseas COG CSV has unexpected headers.");
        }

        var records = new Dictionary<string, FrenchCogIdentity>(StringComparer.Ordinal);
        string[]? row;
        while ((row = ReadDelimitedRecord(reader, ',')) is not null)
        {
            var code = Get(row, headers, "COM_COMER");
            records[code] = new FrenchCogIdentity(
                code,
                Get(row, headers, "LIBELLE"),
                EmptyToNull(Get(row, headers, "COMER")),
                EmptyToNull(Get(row, headers, "COMER")),
                null,
                "COMER");
        }

        return records;
    }

    public static IReadOnlyDictionary<string, long> ParsePopulation(
        Stream stream,
        int populationYear)
    {
        using var reader = new StreamReader(
            stream,
            new UTF8Encoding(false),
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);
        var header = ReadDelimitedRecord(reader, ';')
            ?? throw new InvalidDataException("INSEE population CSV is empty.");
        var headers = HeaderMap(header);
        var required = new[] { "GEO", "GEO_OBJECT", "POPREF_MEASURE", "TIME_PERIOD", "OBS_VALUE" };
        if (required.Any(x => !headers.ContainsKey(x)))
        {
            throw new InvalidDataException("INSEE population CSV has unexpected headers.");
        }

        var records = new Dictionary<string, long>(StringComparer.Ordinal);
        string[]? row;
        while ((row = ReadDelimitedRecord(reader, ';')) is not null)
        {
            if (Get(row, headers, "GEO_OBJECT") is not ("COM" or "ARM")
                || Get(row, headers, "POPREF_MEASURE") != "PMUN"
                || !int.TryParse(
                    Get(row, headers, "TIME_PERIOD"),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out var year)
                || year != populationYear)
            {
                continue;
            }

            var code = Get(row, headers, "GEO");
            if (!long.TryParse(
                Get(row, headers, "OBS_VALUE"),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value))
            {
                throw new InvalidDataException(
                    $"Invalid INSEE population for commune '{code}'.");
            }

            records[code] = value;
        }

        return records;
    }

    public static IReadOnlyDictionary<string, FrenchCoordinate> ParseCentroids(
        Stream stream)
    {
        using var reader = new StreamReader(
            stream,
            new UTF8Encoding(false),
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);
        var header = ReadDelimitedRecord(reader, ',')
            ?? throw new InvalidDataException("La Poste centroid CSV is empty.");
        var headers = HeaderMap(header);
        var required = new[] { "code_commune_insee", "latitude", "longitude" };
        if (required.Any(x => !headers.ContainsKey(x)))
        {
            throw new InvalidDataException("La Poste centroid CSV has unexpected headers.");
        }

        var records = new Dictionary<string, FrenchCoordinate>(StringComparer.Ordinal);
        string[]? row;
        while ((row = ReadDelimitedRecord(reader, ',')) is not null)
        {
            var code = Get(row, headers, "code_commune_insee");
            if (!decimal.TryParse(
                Get(row, headers, "latitude"),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var latitude)
                || !decimal.TryParse(
                    Get(row, headers, "longitude"),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var longitude))
            {
                continue;
            }

            records.TryAdd(code, new FrenchCoordinate(latitude, longitude));
        }

        return records;
    }

    public static IReadOnlyCollection<FrenchCommuneReference> Merge(
        IReadOnlyCollection<FrenchPostalAssociation> associations,
        IReadOnlyDictionary<string, FrenchCogIdentity> cog,
        IReadOnlyDictionary<string, long> populations,
        IReadOnlyDictionary<string, FrenchCoordinate> coordinates)
    {
        var postalByCommune = associations
            .GroupBy(x => x.InseeCode, StringComparer.Ordinal)
            .ToDictionary(
                x => x.Key,
                x => new
                {
                    Name = x.Select(y => y.Name).First(),
                    PostalCodes = x.Select(y => y.PostalCode)
                        .Distinct(StringComparer.Ordinal)
                        .Order(StringComparer.Ordinal)
                        .ToArray()
                },
                StringComparer.Ordinal);
        var codes = cog.Keys
            .Union(postalByCommune.Keys, StringComparer.Ordinal)
            .Order(StringComparer.Ordinal);

        return codes.Select(code =>
        {
            postalByCommune.TryGetValue(code, out var postal);
            cog.TryGetValue(code, out var identity);
            long? population = populations.TryGetValue(code, out var populationValue)
                ? populationValue
                : null;
            coordinates.TryGetValue(code, out var coordinate);
            return new FrenchCommuneReference
            {
                InseeCode = code,
                Name = identity?.Name ?? postal?.Name
                    ?? throw new InvalidDataException(
                        $"No name is available for INSEE commune '{code}'."),
                RegionCode = identity?.RegionCode,
                DepartmentCode = identity?.DepartmentCode,
                ParentInseeCode = identity?.ParentInseeCode,
                PostalCodes = postal?.PostalCodes ?? [],
                Latitude = coordinate?.Latitude,
                Longitude = coordinate?.Longitude,
                Population = population,
                PopulationYear = 2023,
                PopulationGeography = identity?.Type == "ARM"
                    ? "municipal arrondissement"
                    : "municipality",
                HasCogIdentity = identity is not null
            };
        }).ToArray();
    }

    private static Dictionary<string, int> HeaderMap(string[] values)
    {
        var result = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index].Trim().TrimStart('#');
            if (value.Length > 0 && !result.ContainsKey(value))
            {
                result.Add(value, index);
            }
        }

        return result;
    }

    private static string Get(
        string[] values,
        IReadOnlyDictionary<string, int> headers,
        string header)
    {
        return headers.TryGetValue(header, out var index) && index < values.Length
            ? values[index].Trim()
            : string.Empty;
    }

    private static string[]? ReadDelimitedRecord(StreamReader reader, char delimiter)
    {
        var line = reader.ReadLine();
        if (line is null)
        {
            return null;
        }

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
            else if (character == delimiter && !quoted)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else
            {
                field.Append(character);
            }
        }

        if (quoted)
        {
            throw new InvalidDataException("Delimited record has unterminated quotes.");
        }

        fields.Add(field.ToString());
        return fields.ToArray();
    }

    private static string? EmptyToNull(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}

public sealed record FrenchPostalAssociation(
    string InseeCode,
    string Name,
    string PostalCode);

public sealed record FrenchCogIdentity(
    string InseeCode,
    string Name,
    string? RegionCode,
    string? DepartmentCode,
    string? ParentInseeCode,
    string Type);

public sealed record FrenchCoordinate(decimal Latitude, decimal Longitude);
