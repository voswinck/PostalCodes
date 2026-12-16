using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using DotSpatial.Projections;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class SwisstopoPostalAdapter(HttpClient httpClient) : ISourceAdapter
{
    public const string Name = "swisstopo-plz";
    private const string DownloadUrl =
        "https://data.geo.admin.ch/ch.swisstopo-vd.ortschaftenverzeichnis_plz/"
        + "ortschaftenverzeichnis_plz/ortschaftenverzeichnis_plz_2056.csv.zip";
    private static readonly ProjectionInfo Lv95 = ProjectionInfo.FromProj4String(
        "+proj=somerc +lat_0=46.95240555555556 +lon_0=7.43958333333333 "
        + "+k_0=1 +x_0=2600000 +y_0=1200000 +ellps=bessel "
        + "+towgs84=674.374,15.056,405.346,0,0,0,0 +units=m +no_defs");
    private static readonly ProjectionInfo Wgs84 =
        ProjectionInfo.FromProj4String("+proj=longlat +datum=WGS84 +no_defs");

    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var countries = request.Countries.Count == 0
            ? new HashSet<string>(["CH", "LI"], StringComparer.OrdinalIgnoreCase)
            : request.Countries.ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (countries.Any(country => country is not ("CH" or "LI")))
            throw new ArgumentException("The swisstopo postcode source covers CH and LI only.");
        var path = await DownloadAsync(request.CacheDirectory, request.ForceDownload, cancellationToken);
        var retrieved = new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        await using var input = File.OpenRead(path);
        using var archive = new ZipArchive(input, ZipArchiveMode.Read);
        var entry = archive.Entries.SingleOrDefault(item =>
                item.Name.Equals("AMTOVZ_CSV_LV95.csv", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException("The swisstopo ZIP has no AMTOVZ_CSV_LV95.csv.");
        await using var stream = entry.Open();
        foreach (var row in SwissPostalLocalityParser.Parse(stream))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var countryIso = IsLiechtenstein(row) ? "LI" : "CH";
            if (!countries.Contains(countryIso)) continue;
            yield return ToRecord(row, countryIso, new Uri(DownloadUrl), retrieved);
        }
    }

    internal static PostalCodeRecord ToRecord(
        SwissPostalLocality row, string countryIso, Uri sourceUrl, DateTimeOffset retrievedAtUtc)
    {
        double[] coordinates = [row.Easting, row.Northing];
        Reproject.ReprojectPoints(coordinates, null, Lv95, Wgs84, 0, 1);
        var countryCallingCode = countryIso == "CH" ? "+41" : "+423";
        var stateIso = countryIso == "CH"
            ? $"CH-{row.CantonCode}"
            : LiechtensteinStateIso(row.Municipality);
        var sourceKey = Convert.ToHexString(SHA256.HashData(
            Encoding.UTF8.GetBytes($"{countryIso}|{row.PostalCode}|{row.EntryId}")));
        return new PostalCodeRecord
        {
            CountryIso = countryIso,
            StateIso = stateIso,
            PostalCode = row.PostalCode,
            PostalCodeNormalized = row.PostalCode,
            City = row.Locality,
            Latitude = Math.Round((decimal)coordinates[1], 6),
            Longitude = Math.Round((decimal)coordinates[0], 6),
            CountryCallingCode = countryCallingCode,
            Admin1Code = row.CantonCode,
            Admin1Name = countryIso == "LI" ? "Liechtenstein" : row.CantonCode,
            Admin2Code = row.MunicipalityCode,
            Admin2Name = row.Municipality,
            CoordinateSource = "swisstopo LV95 transformed to WGS84",
            SourceRecordKey = sourceKey,
            SourceUrl = sourceUrl.ToString(),
            RetrievedAtUtc = retrievedAtUtc
        };
    }

    internal static string? LiechtensteinStateIso(string municipality) =>
        municipality.Trim() switch
        {
            "Balzers" => "LI-01",
            "Eschen" => "LI-02",
            "Gamprin" => "LI-03",
            "Mauren" => "LI-04",
            "Planken" => "LI-05",
            "Ruggell" => "LI-06",
            "Schaan" => "LI-07",
            "Schellenberg" => "LI-08",
            "Triesen" => "LI-09",
            "Triesenberg" => "LI-10",
            "Vaduz" => "LI-11",
            _ => null
        };

    private static bool IsLiechtenstein(SwissPostalLocality row) =>
        row.CantonCode == "FL"
        || int.TryParse(row.MunicipalityCode, out var municipalityCode)
           && municipalityCode is >= 7001 and <= 7011;

    private async Task<string> DownloadAsync(
        string? cacheDirectory, bool forceDownload, CancellationToken cancellationToken)
    {
        var directory = string.IsNullOrWhiteSpace(cacheDirectory)
            ? Path.Combine("cache", "swisstopo-plz")
            : cacheDirectory;
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "ortschaftenverzeichnis_plz_2056.csv.zip");
        if (File.Exists(path) && !forceDownload
            && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) < TimeSpan.FromDays(7))
            return path;
        using var response = await httpClient.GetAsync(DownloadUrl, cancellationToken);
        response.EnsureSuccessStatusCode();
        var temporary = path + ".partial";
        await using (var output = File.Create(temporary))
            await response.Content.CopyToAsync(output, cancellationToken);
        File.Move(temporary, path, true);
        return path;
    }
}
