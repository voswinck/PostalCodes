using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.FileIO;

namespace PostalCodes.Core;

public static partial class OsPostcodeCsvParser
{
    public static IEnumerable<PostalCodeRecord> Parse(
        Stream stream,
        string region,
        string sourceUrl,
        DateTimeOffset retrievedAtUtc)
    {
        if (region is not ("GB" or "NI"))
        {
            throw new ArgumentException("OS postcode region must be GB or NI.", nameof(region));
        }

        using var parser = new TextFieldParser(stream, Encoding.UTF8, true, true)
        {
            TextFieldType = FieldType.Delimited,
            HasFieldsEnclosedInQuotes = true
        };
        parser.SetDelimiters(",");
        var header = parser.ReadFields() ?? throw new InvalidDataException("OS postcode CSV is empty.");
        var columns = header.Select((name, index) => (Name: name.Trim().ToLowerInvariant(), index))
            .ToDictionary(x => x.Name, x => x.index, StringComparer.Ordinal);
        foreach (var required in new[] { "postcode", "latitude", "longitude", "versionavailabletodate" })
        {
            if (!columns.ContainsKey(required))
            {
                throw new InvalidDataException($"OS postcode CSV lacks required column '{required}'.");
            }
        }

        while (!parser.EndOfData)
        {
            var row = parser.ReadFields() ?? throw new InvalidDataException("Invalid OS postcode CSV row.");
            if (row.Length != header.Length)
            {
                throw new InvalidDataException("OS postcode CSV row has an unexpected column count.");
            }

            if (!string.IsNullOrWhiteSpace(row[columns["versionavailabletodate"]]))
            {
                continue;
            }

            var normalized = PostalCodeValidator.NormalizePostalCode(row[columns["postcode"]]);
            if (!PostcodePattern().IsMatch(normalized)
                || normalized.StartsWith("BT", StringComparison.Ordinal) != (region == "NI"))
            {
                throw new InvalidDataException("OS postcode does not match the requested region or unit format.");
            }

            if (!decimal.TryParse(row[columns["latitude"]], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out var latitude)
                || !decimal.TryParse(row[columns["longitude"]], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out var longitude)
                || latitude is < 49m or > 62m || longitude is < -9m or > 3m)
            {
                throw new InvalidDataException("OS postcode CSV contains invalid UK coordinates.");
            }

            yield return new PostalCodeRecord
            {
                CountryIso = "GB",
                StateIso = region == "NI" ? "GB-NIR" : null,
                PostalCode = normalized.Insert(normalized.Length - 3, " "),
                PostalCodeNormalized = normalized,
                Latitude = latitude,
                Longitude = longitude,
                CoordinateSource = "os-ngd-etrs89",
                CountryCallingCode = "+44",
                SourceRecordKey = Convert.ToHexString(
                    SHA256.HashData(Encoding.UTF8.GetBytes($"{region}|{normalized}"))),
                SourceUrl = sourceUrl,
                RetrievedAtUtc = retrievedAtUtc
            };
        }
    }

    [GeneratedRegex(@"^(?:GIR0AA|[A-Z]{1,2}[0-9][A-Z0-9]?[0-9][A-Z]{2})$", RegexOptions.CultureInvariant)]
    private static partial Regex PostcodePattern();
}
