using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class DanishPostalAdapter(HttpClient httpClient) : ISourceAdapter
{
    public const string Name = "listbase-dk-postal";
    private const string DownloadUrl =
        "https://cdn.en.listbase.org/geography/geo-denmark-postal_EN.csv";

    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (request.Countries.Any(country =>
                !country.Equals("DK", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("The ListBase Denmark source covers DK only.");
        var path = await DownloadAsync(
            request.CacheDirectory ?? Path.Combine("cache", manifest.Id),
            request.ForceDownload,
            cancellationToken);
        var retrieved = new DateTimeOffset(
            File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        await using var stream = File.OpenRead(path);
        foreach (var row in DanishPostalParser.Parse(stream))
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new PostalCodeRecord
            {
                CountryIso = "DK",
                PostalCode = row.PostalCode,
                PostalCodeNormalized = row.PostalCode,
                City = row.PlaceName,
                StateIso = row.StateIso,
                Admin1Name = row.Region,
                Admin2Name = row.Municipality,
                Latitude = row.Latitude,
                Longitude = row.Longitude,
                CoordinateSource = "ListBase Denmark postal dataset",
                CountryCallingCode = "+45",
                SourceRecordKey = Convert.ToHexString(SHA256.HashData(
                    Encoding.UTF8.GetBytes(
                        $"DK|{row.PostalCode}|{row.PlaceName}|{row.Region}"))),
                SourceUrl = DownloadUrl,
                RetrievedAtUtc = retrieved
            };
        }
    }

    private async Task<string> DownloadAsync(
        string directory, bool force, CancellationToken token)
    {
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "geo-denmark-postal_EN.csv");
        if (File.Exists(path) && !force
            && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) < TimeSpan.FromDays(7))
            return path;
        using var response = await httpClient.GetAsync(DownloadUrl, token);
        response.EnsureSuccessStatusCode();
        var temporary = path + ".partial";
        await using (var output = File.Create(temporary))
            await response.Content.CopyToAsync(output, token);
        File.Move(temporary, path, true);
        return path;
    }
}
