using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace PostalCodes.Core;

public sealed class LocalGbGeoNamesAdapter : ISourceAdapter
{
    public const string Name = "geonames-gb-local";
    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest, IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (!manifest.Settings.TryGetValue("file", out var file))
            throw new ArgumentException("A local licensed GeoNames file is required.");
        var url = new Uri(manifest.Url ?? throw new ArgumentException("A source fingerprint is required."));
        var retrieved = DateTimeOffset.UtcNow;
        await using var stream = File.OpenRead(file);
        using var reader = new StreamReader(stream, Encoding.UTF8, true);
        long row = 0;
        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            row++;
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (!TryParse(line, url, retrieved, out var record))
                throw new InvalidDataException($"Invalid licensed GB GeoNames row {row}; no row contents logged.");
            yield return record;
        }
    }

    internal static bool TryParse(
        string line, Uri sourceUrl, DateTimeOffset retrieved, out PostalCodeRecord record)
    {
        if (!GeoNamesPostalAdapter.TryParse(line, sourceUrl, retrieved, out record, "+44")
            || record.CountryIso != "GB" || string.IsNullOrWhiteSpace(record.City))
            return false;
        var country = record.PostalCodeNormalized switch
        {
            var postcode when postcode.StartsWith("GY", StringComparison.Ordinal) => "GG",
            var postcode when postcode.StartsWith("JE", StringComparison.Ordinal) => "JE",
            var postcode when postcode.StartsWith("IM", StringComparison.Ordinal) => "IM",
            _ => "GB"
        };
        var nation = record.Admin1Code switch
        {
            "ENG" => "GB-ENG", "SCT" => "GB-SCT", "WLS" => "GB-WLS", "NIR" => "GB-NIR",
            _ => null
        };
        if (country == "GB" && nation is null) return false;
        record = record with
        {
            CountryIso = country,
            StateIso = country == "GB" ? nation : null,
            StatKey = country == "GB" && record.Admin3Code is { } code
                && Regex.IsMatch(code, @"^[EWSN][0-9]{8}$") ? code : null,
            CoordinateSource = "GeoNames licensed local postal data"
        };
        return PostalCodeValidator.IsValid(record)
            && record.PostalCode.Length <= 40 && record.City!.Length <= 200
            && new[] { record.Admin1Name, record.Admin2Name, record.Admin3Name }
                .All(name => name is null || name.Length <= 200)
            && new[] { record.Admin1Code, record.Admin2Code, record.Admin3Code }
                .All(code => code is null || code.Length <= 80);
    }
}
