using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class TercetPostalAdapter(HttpClient httpClient) : ISourceAdapter
{
    public const string Name = "tercet-gr-postal";
    private const string ArchiveUrl =
        "https://gisco-services.ec.europa.eu/tercet/NUTS-2024/"
        + "pc2025_EL_NUTS-2024_v1.0.zip";
    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (request.Countries.Any(country =>
                !country.Equals("GR", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("The TERCET source covers Greece only.");
        var path = await DownloadAsync(
            request.CacheDirectory, request.ForceDownload, cancellationToken);
        var retrieved = new DateTimeOffset(
            File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        await using var stream = File.OpenRead(path);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        var entry = archive.Entries.SingleOrDefault(item =>
            item.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException("TERCET archive contains no CSV.");
        await using var csv = entry.Open();
        foreach (var row in TercetPostalParser.Parse(csv))
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new PostalCodeRecord
            {
                CountryIso = "GR",
                PostalCode = row.PostalCode,
                PostalCodeNormalized = row.PostalCode,
                StatKey = row.Nuts3,
                CountryCallingCode = "+30",
                Admin2Code = row.Nuts3,
                CoordinateSource = "Eurostat TERCET NUTS3 postcode crosswalk",
                SourceRecordKey = Convert.ToHexString(SHA256.HashData(
                    Encoding.UTF8.GetBytes(
                        $"GR|{row.PostalCode}|{row.Nuts3}"))),
                SourceUrl = ArchiveUrl,
                RetrievedAtUtc = retrieved
            };
        }
    }

    private async Task<string> DownloadAsync(
        string? cache, bool force, CancellationToken token)
    {
        var directory = string.IsNullOrWhiteSpace(cache)
            ? Path.Combine("cache", "tercet-gr")
            : cache;
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "pc2025_EL_NUTS-2024_v1.0.zip");
        if (File.Exists(path) && !force
            && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) < TimeSpan.FromDays(30))
            return path;
        using var response = await httpClient.GetAsync(ArchiveUrl, token);
        response.EnsureSuccessStatusCode();
        var temporary = path + ".partial";
        await using (var output = File.Create(temporary))
            await response.Content.CopyToAsync(output, token);
        File.Move(temporary, path, true);
        return path;
    }
}
