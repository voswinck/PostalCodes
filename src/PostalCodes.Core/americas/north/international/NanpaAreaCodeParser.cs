using Microsoft.VisualBasic.FileIO;

namespace PostalCodes.Core;

public sealed record NanpaAreaCode(
    string AreaCode, string CountryIso, string Location, string CountryName,
    bool InService, bool Overlay);

public static class NanpaAreaCodeParser
{
    public static IEnumerable<NanpaAreaCode> Parse(Stream stream)
    {
        using var parser = new TextFieldParser(
            stream, System.Text.Encoding.UTF8, detectEncoding: true, leaveOpen: false)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");
        var first = parser.ReadFields();
        if (first is null || first.Length < 2 || first[0] != "File Date")
            throw new InvalidDataException("NANPA report has no file-date row.");
        var header = parser.ReadFields()
            ?? throw new InvalidDataException("NANPA report has no header.");
        var columns = header.Select((name, index) => (name: name.Trim(), index))
            .ToDictionary(item => item.name, item => item.index, StringComparer.OrdinalIgnoreCase);
        var required = new[] { "NPA_ID", "LOCATION", "COUNTRY", "IN_SERVICE", "OVERLAY" };
        if (required.Any(name => !columns.ContainsKey(name)))
            throw new InvalidDataException("NANPA report is missing required columns.");

        while (!parser.EndOfData)
        {
            var fields = parser.ReadFields()
                ?? throw new InvalidDataException("Missing NANPA report row.");
            if (fields.Length < header.Length) continue;
            string Get(string name) => fields[columns[name]].Trim();
            var countryIso = CountryIso(Get("COUNTRY"), Get("LOCATION"));
            if (countryIso is null) continue;
            var areaCode = Get("NPA_ID");
            if (areaCode.Length != 3
                || areaCode.Any(character => !char.IsAsciiDigit(character)))
                throw new InvalidDataException($"Invalid NANPA code '{areaCode}'.");
            yield return new NanpaAreaCode(
                areaCode,
                countryIso,
                Get("LOCATION"),
                Get("COUNTRY"),
                Get("IN_SERVICE").Equals("Y", StringComparison.OrdinalIgnoreCase),
                Get("OVERLAY").Equals("Yes", StringComparison.OrdinalIgnoreCase));
        }
    }

    internal static string? CountryIso(string country, string location) =>
        (country.ToUpperInvariant(), location.ToUpperInvariant()) switch
        {
            ("US", "PR") => "PR",
            ("US", "VI") => "VI",
            ("US", "GU") => "GU",
            ("US", "AS") => "AS",
            ("US", "CNMI") => "MP",
            ("US", _) => "US",
            ("CANADA", _) => "CA",
            ("ANGUILLA", _) => "AI",
            ("ANTIGUA/BARBUDA", _) => "AG",
            ("BAHAMAS", _) => "BS",
            ("BARBADOS", _) => "BB",
            ("BERMUDA", _) => "BM",
            ("BRITISH VIRGIN ISLANDS", _) => "VG",
            ("CAYMAN ISLANDS", _) => "KY",
            ("DOMINICA", _) => "DM",
            ("DOMINICAN REPUBLIC", _) => "DO",
            ("GRENADA", _) => "GD",
            ("JAMAICA", _) => "JM",
            ("MONTSERRAT", _) => "MS",
            ("ST. KITTS & NEVIS", _) => "KN",
            ("ST.LUCIA", _) or ("ST. LUCIA", _) => "LC",
            ("ST. VINCENT & GRENADINES", _) => "VC",
            ("TRINIDAD & TOBAGO", _) => "TT",
            ("TURKS & CAICOS ISLANDS", _) => "TC",
            _ => null
        };
}
