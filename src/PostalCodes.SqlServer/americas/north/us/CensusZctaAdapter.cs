using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class CensusZctaAdapter(HttpClient httpClient) : ISourceAdapter
{
    public const string Name = "census-zcta";
    private const string GazetteerUrl =
        "https://www2.census.gov/geo/docs/maps-data/data/gazetteer/"
        + "2025_Gazetteer/2025_Gaz_zcta_national.zip";
    private const string PlaceRelationshipUrl =
        "https://www2.census.gov/geo/docs/maps-data/data/rel2020/zcta520/"
        + "tab20_zcta520_place20_natl.txt";

    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var countries = request.Countries.Count == 0
            ? new HashSet<string>(["US", "PR", "VI"], StringComparer.OrdinalIgnoreCase)
            : request.Countries.ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (countries.Any(country => country is not ("US" or "PR" or "VI")))
            throw new ArgumentException("The Census ZCTA source supports US, PR and VI.");
        var gazetteerPath = await DownloadAsync(
            GazetteerUrl, "2025_Gaz_zcta_national.zip",
            request.CacheDirectory, request.ForceDownload, cancellationToken);
        var relationshipPath = await DownloadAsync(
            PlaceRelationshipUrl, "tab20_zcta520_place20_natl.txt",
            request.CacheDirectory, request.ForceDownload, cancellationToken);
        IReadOnlyDictionary<string, CensusZctaPlace> places;
        await using (var relationship = File.OpenRead(relationshipPath))
            places = CensusZctaParser.ReadPlaceRelationships(relationship);
        var retrieved = new DateTimeOffset(File.GetLastWriteTimeUtc(gazetteerPath), TimeSpan.Zero);
        await using var archiveStream = File.OpenRead(gazetteerPath);
        using var archive = new ZipArchive(archiveStream, ZipArchiveMode.Read);
        var entry = archive.Entries.SingleOrDefault(item =>
                item.Name.Equals("2025_Gaz_zcta_national.txt", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException("Census ZCTA ZIP has no gazetteer text file.");
        await using var stream = entry.Open();
        foreach (var row in CensusZctaParser.ReadGazetteer(stream, places))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var identity = CountryForZip(row.PostalCode);
            if (!countries.Contains(identity.CountryIso)) continue;
            yield return ToRecord(row, identity, new Uri(GazetteerUrl), retrieved);
        }
    }

    internal static PostalCodeRecord ToRecord(
        CensusZctaRecord row, (string CountryIso, string? StateIso) identity,
        Uri sourceUrl, DateTimeOffset retrievedAtUtc)
    {
        var stateIso = identity.CountryIso == "US"
            ? StateIsoFromPlaceCode(row.PlaceCode)
            : identity.StateIso;
        var key = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(
                $"{identity.CountryIso}|{row.PostalCode}")));
        return new PostalCodeRecord
        {
            CountryIso = identity.CountryIso,
            StateIso = stateIso,
            PostalCode = row.PostalCode,
            PostalCodeNormalized = row.PostalCode,
            City = row.PlaceName,
            Latitude = row.Latitude,
            Longitude = row.Longitude,
            StatKey = row.PlaceCode,
            CountryCallingCode = "+1",
            CoordinateAccuracy = 6,
            CoordinateSource = "Census 2025 ZCTA internal point",
            SourceRecordKey = key,
            SourceUrl = sourceUrl.ToString(),
            RetrievedAtUtc = retrievedAtUtc
        };
    }

    internal static (string CountryIso, string? StateIso) CountryForZip(string postalCode)
    {
        if (postalCode.StartsWith("00", StringComparison.Ordinal))
        {
            return postalCode.StartsWith("008", StringComparison.Ordinal)
                ? ("VI", null)
                : ("PR", null);
        }

        return ("US", null);
    }

    internal static string? StateIsoFromPlaceCode(string? placeCode)
    {
        if (placeCode is not { Length: >= 2 }) return null;
        return StateFips.TryGetValue(placeCode[..2], out var state)
            ? $"US-{state}"
            : null;
    }

    private static readonly IReadOnlyDictionary<string, string> StateFips =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["01"] = "AL", ["02"] = "AK", ["04"] = "AZ", ["05"] = "AR",
            ["06"] = "CA", ["08"] = "CO", ["09"] = "CT", ["10"] = "DE",
            ["11"] = "DC", ["12"] = "FL", ["13"] = "GA", ["15"] = "HI",
            ["16"] = "ID", ["17"] = "IL", ["18"] = "IN", ["19"] = "IA",
            ["20"] = "KS", ["21"] = "KY", ["22"] = "LA", ["23"] = "ME",
            ["24"] = "MD", ["25"] = "MA", ["26"] = "MI", ["27"] = "MN",
            ["28"] = "MS", ["29"] = "MO", ["30"] = "MT", ["31"] = "NE",
            ["32"] = "NV", ["33"] = "NH", ["34"] = "NJ", ["35"] = "NM",
            ["36"] = "NY", ["37"] = "NC", ["38"] = "ND", ["39"] = "OH",
            ["40"] = "OK", ["41"] = "OR", ["42"] = "PA", ["44"] = "RI",
            ["45"] = "SC", ["46"] = "SD", ["47"] = "TN", ["48"] = "TX",
            ["49"] = "UT", ["50"] = "VT", ["51"] = "VA", ["53"] = "WA",
            ["54"] = "WV", ["55"] = "WI", ["56"] = "WY"
        };

    private async Task<string> DownloadAsync(
        string url, string fileName, string? cacheDirectory,
        bool forceDownload, CancellationToken cancellationToken)
    {
        var directory = string.IsNullOrWhiteSpace(cacheDirectory)
            ? Path.Combine("cache", "census-zcta")
            : cacheDirectory;
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, fileName);
        if (File.Exists(path) && !forceDownload
            && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) < TimeSpan.FromDays(365))
            return path;
        using var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        var temporary = path + ".partial";
        await using (var output = File.Create(temporary))
            await response.Content.CopyToAsync(output, cancellationToken);
        File.Move(temporary, path, true);
        return path;
    }
}
