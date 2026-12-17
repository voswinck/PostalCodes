using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class BosniaWikipediaPostalAdapter(HttpClient httpClient) : ISourceAdapter
{
    public const string Name = "ba-wikipedia-postal";
    private const string RawUrl =
        "https://en.wikipedia.org/w/index.php?"
        + "title=Postal_codes_in_Bosnia_and_Herzegovina&action=raw";
    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (request.Countries.Any(country =>
                !country.Equals("BA", StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("The source covers BA only.");
        var directory = request.CacheDirectory
            ?? Path.Combine("cache", "ba-wikipedia-postal");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "postal-codes.txt");
        if (!File.Exists(path) || request.ForceDownload
            || DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) > TimeSpan.FromDays(30))
        {
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get, RawUrl);
            requestMessage.Headers.UserAgent.ParseAdd(
                "PostalCodesIngest/1.0 (+Bosnia postal reference)");
            using var response = await httpClient.SendAsync(
                requestMessage, cancellationToken);
            response.EnsureSuccessStatusCode();
            var temporary = path + ".partial";
            await File.WriteAllTextAsync(
                temporary,
                await response.Content.ReadAsStringAsync(cancellationToken),
                cancellationToken);
            File.Move(temporary, path, true);
        }
        var retrieved = new DateTimeOffset(
            File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        var wikitext = await File.ReadAllTextAsync(path, cancellationToken);
        foreach (var row in BosniaWikipediaPostalParser.Parse(wikitext))
        {
            yield return new PostalCodeRecord
            {
                CountryIso = "BA",
                PostalCode = row.PostalCode,
                PostalCodeNormalized = row.PostalCode,
                City = row.Place,
                CountryCallingCode = "+387",
                CoordinateSource = "Wikipedia postcode/place list; coordinates require fallback",
                SourceRecordKey = Convert.ToHexString(SHA256.HashData(
                    Encoding.UTF8.GetBytes(
                        $"{row.PostalCode}|{row.Place}|{row.Operator}"))),
                SourceUrl = RawUrl,
                RetrievedAtUtc = retrieved
            };
        }
    }
}
