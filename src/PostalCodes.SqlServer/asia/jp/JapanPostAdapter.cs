using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class JapanPostAdapter(HttpClient httpClient) : ISourceAdapter
{
    public const string Name = "japan-post";
    private const string DownloadUrl =
        "https://www.post.japanpost.jp/service/search/zipcode/download/"
        + "utf/zip/utf_ken_all.zip";

    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (request.Countries.Any(country =>
                !country.Equals("JP", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Japan Post covers JP only.");
        var path = await DownloadAsync(request.CacheDirectory, request.ForceDownload, cancellationToken);
        var retrieved = new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        await using var input = File.OpenRead(path);
        using var archive = new ZipArchive(input, ZipArchiveMode.Read);
        var entry = archive.Entries.SingleOrDefault(item =>
                item.Name.Equals("utf_ken_all.csv", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException("Japan Post ZIP has no utf_ken_all.csv.");
        await using var stream = entry.Open();
        foreach (var row in JapanPostPostalParser.Parse(stream))
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return ToRecord(row, new Uri(DownloadUrl), retrieved);
        }
    }

    internal static PostalCodeRecord ToRecord(
        JapanPostPostalRecord row, Uri sourceUrl, DateTimeOffset retrievedAtUtc)
    {
        var sourceKey = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
            $"{row.MunicipalityCode}|{row.PostalCode}|{row.Town}")));
        return new PostalCodeRecord
        {
            CountryIso = "JP",
            StateIso = JapanPostPostalParser.StateIso(row.MunicipalityCode),
            PostalCode = row.PostalCode.Insert(3, "-"),
            PostalCodeNormalized = row.PostalCode,
            City = row.Municipality,
            SuburbOrAddress = row.Town == "以下に掲載がない場合" ? null : row.Town,
            CountryCallingCode = "+81",
            Admin1Code = row.MunicipalityCode[..2],
            Admin1Name = row.Prefecture,
            Admin2Code = row.MunicipalityCode,
            Admin2Name = row.Municipality,
            SourceRecordKey = sourceKey,
            SourceUrl = sourceUrl.ToString(),
            RetrievedAtUtc = retrievedAtUtc
        };
    }

    private async Task<string> DownloadAsync(
        string? cacheDirectory, bool forceDownload, CancellationToken cancellationToken)
    {
        var directory = string.IsNullOrWhiteSpace(cacheDirectory)
            ? Path.Combine("cache", "japan-post")
            : cacheDirectory;
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "utf_ken_all.zip");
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
