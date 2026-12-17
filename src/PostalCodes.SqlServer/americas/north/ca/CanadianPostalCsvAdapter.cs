using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class CanadianPostalCsvAdapter(HttpClient httpClient) : ISourceAdapter
{
    public const string Name = "dedolist-ca-postal";
    private const string DownloadUrl =
        "https://raw.githubusercontent.com/dedolist/open-data/"
        + "master/data/business/postal-codes-canada/data.csv";

    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (request.Countries.Any(country =>
                !country.Equals("CA", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("The dedolist postal source covers Canada only.");
        var directory = request.CacheDirectory
            ?? Path.Combine("cache", manifest.Id);
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "postal-codes-canada.csv");
        using (var response = await httpClient.GetAsync(DownloadUrl, cancellationToken))
        {
            response.EnsureSuccessStatusCode();
            await using var output = File.Create(path);
            await response.Content.CopyToAsync(output, cancellationToken);
        }
        var retrieved = DateTimeOffset.UtcNow;
        await using var stream = File.OpenRead(path);
        var rows = CanadianPostalCsvParser.ParsePostal(stream)
            .GroupBy(row => row.PostalCode, StringComparer.Ordinal)
            .Select(group => group
                .OrderBy(row => row.City, StringComparer.Ordinal)
                .First())
            .ToArray();
        foreach (var row in rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return new PostalCodeRecord
            {
                CountryIso = "CA",
                StateIso = ProvinceIso(row.ProvinceCode),
                PostalCode = row.PostalCode,
                PostalCodeNormalized = row.PostalCode,
                City = row.City,
                Latitude = row.Latitude,
                Longitude = row.Longitude,
                CoordinateSource = "dedolist Canadian postal CSV",
                CountryCallingCode = "+1",
                SourceRecordKey = Convert.ToHexString(SHA256.HashData(
                    Encoding.UTF8.GetBytes(
                        $"CA|{row.PostalCode}|{row.City}|{row.ProvinceCode}"))),
                SourceUrl = DownloadUrl,
                RetrievedAtUtc = retrieved
            };
        }
    }

    internal static string ProvinceIso(string provinceCode) =>
        "CA-" + provinceCode.Trim().ToUpperInvariant();
}
