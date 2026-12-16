using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace PostalCodes.Core;

public sealed class Iso3166SubdivisionResolver
{
    private readonly IReadOnlyDictionary<(string Country, string Key), string[]> _subdivisions;
    private static readonly Lazy<Iso3166SubdivisionResolver> Embedded =
        new(CreateEmbeddedResolver, LazyThreadSafetyMode.ExecutionAndPublication);

    public static Iso3166SubdivisionResolver Default => Embedded.Value;

    private Iso3166SubdivisionResolver(
        IReadOnlyDictionary<(string Country, string Key), string[]> subdivisions)
    {
        _subdivisions = subdivisions;
    }

    public string? Resolve(string countryIso, string? providerCode, string? name)
    {
        var country = countryIso.ToUpperInvariant();
        if (TryResolve(country, providerCode, out var result))
            return result;
        if (TryResolve(country, name, out result))
            return result;
        return null;
    }

    public static Iso3166SubdivisionResolver Parse(Stream stream)
    {
        using var document = JsonDocument.Parse(stream);
        var entries = new Dictionary<(string Country, string Key), HashSet<string>>();
        foreach (var subdivision in document.RootElement
                     .GetProperty("3166-2").EnumerateArray())
        {
            var code = subdivision.GetProperty("code").GetString()
                ?? throw new InvalidDataException("ISO 3166-2 subdivision has no code.");
            var name = subdivision.GetProperty("name").GetString()
                ?? throw new InvalidDataException(
                    $"ISO 3166-2 subdivision {code} has no name.");
            var separator = code.IndexOf('-');
            if (separator <= 0 || separator == code.Length - 1)
                throw new InvalidDataException($"Invalid ISO 3166-2 code '{code}'.");
            var country = code[..separator].ToUpperInvariant();
            Add(entries, country, code, code);
            Add(entries, country, code, code[(separator + 1)..]);
            Add(entries, country, code, name);
            if (subdivision.TryGetProperty("local_name", out var localName)
                && localName.ValueKind == JsonValueKind.String)
                Add(entries, country, code, localName.GetString());
            if (subdivision.TryGetProperty("common_name", out var commonName)
                && commonName.ValueKind == JsonValueKind.String)
                Add(entries, country, code, commonName.GetString());
        }

        return new Iso3166SubdivisionResolver(
            entries.ToDictionary(
                pair => pair.Key,
                pair => pair.Value.Order(StringComparer.Ordinal).ToArray()));
    }

    private bool TryResolve(string country, string? value, out string? result)
    {
        result = null;
        if (string.IsNullOrWhiteSpace(value)) return false;
        var key = Normalize(value);
        if (!_subdivisions.TryGetValue((country, key), out var matches)
            || matches.Length != 1)
        {
            if (!key.All(char.IsAsciiDigit) || key.All(character => character == '0'))
                return false;
            var numericKey = key.TrimStart('0');
            if (!_subdivisions.TryGetValue((country, numericKey), out matches)
                || matches.Length != 1)
                return false;
        }
        result = matches[0];
        return true;
    }

    private static Iso3166SubdivisionResolver CreateEmbeddedResolver()
    {
        const string resource = "PostalCodes.Core.Resources.iso_3166-2.json";
        var assembly = typeof(Iso3166SubdivisionResolver).Assembly;
        using var stream = assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException(
                $"Embedded resource '{resource}' was not found.");
        return Parse(stream);
    }

    private static void Add(
        Dictionary<(string Country, string Key), HashSet<string>> entries,
        string country,
        string code,
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return;
        var key = (country, Normalize(value));
        if (!entries.TryGetValue(key, out var codes))
            entries[key] = codes = new HashSet<string>(StringComparer.Ordinal);
        codes.Add(code);
    }

    private static string Normalize(string value)
    {
        var decomposed = value.Trim().Normalize(NormalizationForm.FormD);
        var normalized = decomposed
            .Where(character =>
                CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark
                && (char.IsLetterOrDigit(character) || char.IsWhiteSpace(character)))
            .Select(char.ToUpperInvariant);
        return string.Concat(normalized)
            .Replace(" ", "", StringComparison.Ordinal);
    }
}
