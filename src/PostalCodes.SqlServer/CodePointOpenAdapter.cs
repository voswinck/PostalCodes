using System.Globalization;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using DotSpatial.Projections;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class CodePointOpenAdapter : ISourceAdapter
{
    private static readonly ProjectionInfo BritishGrid = ProjectionInfo.FromProj4String(
        "+proj=tmerc +lat_0=49 +lon_0=-2 +k=0.9996012717 +x_0=400000 +y_0=-100000 "
        + "+ellps=airy +towgs84=446.448,-125.157,542.06,0.1502,0.2470,0.8421,-20.4894 +units=m +no_defs");
    private static readonly ProjectionInfo Wgs84 = ProjectionInfo.FromProj4String("+proj=longlat +datum=WGS84 +no_defs");

    public string AdapterId => "codepoint-open";

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (request.Countries.Any(x => !x.Equals("GB", StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("Code-Point Open covers GB only.");
        }

        if (!manifest.Settings.TryGetValue("archive", out var archivePath) || !File.Exists(archivePath))
        {
            throw new FileNotFoundException("Supply a local Code-Point Open ZIP using --archive.");
        }

        var path = Path.GetFullPath(archivePath);
        await using var input = File.OpenRead(path);
        var hash = Convert.ToHexString(await SHA256.HashDataAsync(input, cancellationToken));
        input.Position = 0;
        using var archive = new ZipArchive(input, ZipArchiveMode.Read, true);
        var entries = archive.Entries.Where(entry =>
                entry.FullName.StartsWith("Data/CSV/", StringComparison.OrdinalIgnoreCase)
                && entry.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            .OrderBy(entry => entry.Name, StringComparer.Ordinal).ToArray();
        var metadataEntry = archive.Entries.SingleOrDefault(entry =>
            entry.FullName.Equals("Doc/metadata.txt", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException("Code-Point Open ZIP has no metadata.");
        using var metadataReader = new StreamReader(metadataEntry.Open());
        var metadata = await metadataReader.ReadToEndAsync(cancellationToken);
        var counts = Regex.Matches(metadata, @"(?m)^\s*([A-Z]{1,2})\s+(\d+)\s*$")
            .ToDictionary(match => match.Groups[1].Value,
                match => int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture), StringComparer.Ordinal);
        if (entries.Length == 0 || entries.Length != counts.Count)
        {
            throw new InvalidDataException("Code-Point Open CSV files do not match metadata areas.");
        }

        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var entry in entries)
        {
            var area = Path.GetFileNameWithoutExtension(entry.Name).ToUpperInvariant();
            var actual = 0;
            using var stream = entry.Open();
            foreach (var row in CodePointOpenParser.Parse(stream))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var rowArea = Regex.Match(row.PostalCodeNormalized, "^[A-Z]+").Value;
                if (rowArea != area || !keys.Add(row.PostalCodeNormalized))
                {
                    throw new InvalidDataException($"Duplicate postcode or mismatched area in '{entry.Name}'.");
                }

                actual++;
            }

            if (!counts.TryGetValue(area, out var expected) || actual != expected)
            {
                throw new InvalidDataException($"Code-Point Open metadata count mismatch for '{area}': {actual}.");
            }
        }

        Console.WriteLine($"Validated Code-Point Open: {entries.Length} CSVs; {keys.Count:N0} unique units; SHA-256 {hash}");
        keys.Clear();
        var sourceUrl = new Uri(path).AbsoluteUri;
        var retrievedAtUtc = new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        foreach (var entry in entries)
        {
            using var stream = entry.Open();
            foreach (var batch in CodePointOpenParser.Parse(stream).Chunk(2_000))
            {
                cancellationToken.ThrowIfCancellationRequested();
                var coordinates = batch.SelectMany(row => new[]
                    { (double)(row.Easting ?? 0), (double)(row.Northing ?? 0) }).ToArray();
                Reproject.ReprojectPoints(coordinates, null, BritishGrid, Wgs84, 0, batch.Length);
                for (var index = 0; index < batch.Length; index++)
                {
                    yield return ToPostalRecord(batch[index], coordinates[index * 2],
                        coordinates[index * 2 + 1], sourceUrl, retrievedAtUtc);
                }
            }
        }
    }

    public static PostalCodeRecord ToPostalRecord(
        CodePointOpenRow row, double longitude, double latitude, string sourceUrl, DateTimeOffset retrievedAtUtc)
    {
        if (row.Easting.HasValue && (!double.IsFinite(latitude) || !double.IsFinite(longitude)
            || latitude is < 49 or > 62 || longitude is < -9 or > 3))
        {
            throw new InvalidDataException($"Code-Point Open coordinate conversion failed for '{row.PostalCode}'.");
        }

        return new PostalCodeRecord
        {
            CountryIso = "GB",
            StateIso = row.StateIso,
            PostalCode = row.PostalCode,
            PostalCodeNormalized = row.PostalCodeNormalized,
            Latitude = row.Easting.HasValue ? Math.Round((decimal)latitude, 6) : null,
            Longitude = row.Easting.HasValue ? Math.Round((decimal)longitude, 6) : null,
            Admin1Code = string.IsNullOrWhiteSpace(row.CountryCode) ? null : row.CountryCode,
            Admin2Code = row.DistrictCode,
            Admin3Code = row.WardCode,
            CountryCallingCode = "+44",
            CoordinateSource = row.Easting.HasValue
                ? $"os-codepoint-pqi-{row.PositionalQuality}-helmert" : "os-codepoint-pqi-90",
            SourceRecordKey = Convert.ToHexString(SHA256.HashData(
                Encoding.UTF8.GetBytes(row.PostalCodeNormalized))),
            SourceUrl = sourceUrl,
            RetrievedAtUtc = retrievedAtUtc
        };
    }
}
