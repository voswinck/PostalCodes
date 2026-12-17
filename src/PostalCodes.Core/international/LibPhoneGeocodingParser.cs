namespace PostalCodes.Core;

public sealed record LibPhoneAreaRecord(string FullPrefix, string PlaceName, string AreaCode);

public static class LibPhoneGeocodingParser
{
    public static string? CallingCode(Stream countryInfo, string countryIso)
    {
        using var reader = new StreamReader(countryInfo);
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (line.StartsWith('#')) continue;
            var fields = line.Split('\t');
            if (fields.Length <= 12
                || !fields[0].Equals(
                    countryIso, StringComparison.OrdinalIgnoreCase))
                continue;
            var code = fields[12].Trim();
            return code.Length > 0 && code.All(char.IsAsciiDigit)
                ? code
                : null;
        }
        return null;
    }

    public static IEnumerable<LibPhoneAreaRecord> Parse(
        Stream stream,
        string callingCode)
    {
        using var reader = new StreamReader(stream);
        string? line;
        var seen = new HashSet<string>(StringComparer.Ordinal);
        while ((line = reader.ReadLine()) is not null)
        {
            if (line.Length == 0 || line.StartsWith('#')) continue;
            var separator = line.IndexOf('|');
            if (separator < 1 || separator == line.Length - 1) continue;
            var prefix = line[..separator].Trim();
            var name = line[(separator + 1)..].Trim();
            if (!prefix.All(char.IsAsciiDigit)
                || !prefix.StartsWith(callingCode, StringComparison.Ordinal))
                continue;
            var areaCode = prefix[callingCode.Length..];
            if (areaCode.Length == 0 || !seen.Add(areaCode + "|" + name))
                continue;
            yield return new LibPhoneAreaRecord(prefix, name, areaCode);
        }
    }
}
