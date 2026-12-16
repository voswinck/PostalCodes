using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class NamPostAdapter(HttpClient httpClient) : ISourceAdapter
{
    public const string Name = "nampost";
    private const string PageUrl = "https://www.nampost.com.na/postal/postal-codes";
    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (request.Countries.Any(country =>
                !country.Equals("NA", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("NamPost covers NA only.");
        var path = await DownloadAsync(request.CacheDirectory, request.ForceDownload, cancellationToken);
        var html = await File.ReadAllTextAsync(path, cancellationToken);
        var retrieved = new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        foreach (var row in NamPostPostalParser.Parse(html))
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return ToRecord(row, new Uri(PageUrl), retrieved);
        }
    }

    internal static PostalCodeRecord ToRecord(
        NamPostPostalRecord row, Uri sourceUrl, DateTimeOffset retrievedAtUtc)
    {
        var stateIso = RegionIso(row.Region)
            ?? throw new InvalidDataException(
                $"NamPost region '{row.Region}' has no ISO 3166-2 mapping.");
        return new PostalCodeRecord
        {
            CountryIso = "NA",
            StateIso = stateIso,
            PostalCode = row.PostalCode,
            PostalCodeNormalized = row.PostalCode,
            City = row.Place,
            CountryCallingCode = "+264",
            Admin1Name = row.Region,
            Admin1Code = stateIso,
            SourceRecordKey = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(
                    $"{row.Region}|{row.Place}|{row.PostalCode}"))),
            SourceUrl = sourceUrl.ToString(),
            RetrievedAtUtc = retrievedAtUtc
        };
    }

    internal static string? RegionIso(string region) =>
        region.Trim().ToUpperInvariant() switch
        {
            "ERONGO" => "NA-ER",
            "HARDAP" => "NA-HA",
            "KAVANGO EAST" => "NA-KE",
            "KAVANGO WEST" => "NA-KW",
            "KHOMAS" => "NA-KH",
            "KUNENE" => "NA-KU",
            "OHANGWENA" => "NA-OW",
            "OMAHEKE" => "NA-OH",
            "OMUSATI" => "NA-OS",
            "OSHANA" => "NA-ON",
            "OSHIKOTO" => "NA-OT",
            "OTJOZONDJUPA" => "NA-OD",
            "ZAMBEZI" => "NA-CA",
            "KARAS" or "//KARAS" => "NA-KA",
            _ => null
        };

    private async Task<string> DownloadAsync(
        string? cacheDirectory, bool forceDownload, CancellationToken cancellationToken)
    {
        var directory = string.IsNullOrWhiteSpace(cacheDirectory)
            ? Path.Combine("cache", "nampost")
            : cacheDirectory;
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "postal-codes.html");
        if (File.Exists(path) && !forceDownload
            && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) < TimeSpan.FromDays(7))
            return path;
        using var response = await httpClient.GetAsync(PageUrl, cancellationToken);
        response.EnsureSuccessStatusCode();
        var temporary = path + ".partial";
        await using (var output = File.Create(temporary))
            await response.Content.CopyToAsync(output, cancellationToken);
        File.Move(temporary, path, true);
        return path;
    }
}
