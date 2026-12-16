using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class GeoNamesPlaceIngestionService(HttpClient httpClient, string connectionString)
{
    private const string SourceId = "geonames-places";

    public async Task<(Guid RunId, long RecordsRead, long RecordsWritten)> RunAsync(
        IReadOnlyCollection<string> countries,
        string cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        if (countries.Count == 0)
            throw new ArgumentException("At least one --countries value is required.");
        var source = new SourceManifest
        {
            Id = SourceId, Name = "GeoNames populated-place gazetteer",
            Adapter = SourceId, Provider = "GeoNames",
            Url = "https://download.geonames.org/export/dump/",
            Documentation = "https://download.geonames.org/export/dump/readme.txt",
            License = "Creative Commons Attribution 4.0",
            Attribution = "GeoNames geographical database, https://www.geonames.org/",
            Priority = 100, Countries = countries.ToList()
        };
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        var run = await repository.StartRunAsync(
            source, new IngestRequest(countries, cacheDirectory, forceDownload),
            cancellationToken);
        long read = 0;
        long written = 0;
        try
        {
            foreach (var country in countries)
            {
                var normalized = country.Trim().ToUpperInvariant();
                if (normalized.Length != 2 || normalized.Any(character => !char.IsAsciiLetter(character)))
                    throw new ArgumentException($"Invalid country code '{country}'.");
                var path = await DownloadAsync(
                    normalized, cacheDirectory, forceDownload, cancellationToken);
                await using var hashInput = File.OpenRead(path);
                var version = Convert.ToHexString(
                    await SHA256.HashDataAsync(hashInput, cancellationToken));
                await using var input = File.OpenRead(path);
                using var archive = new ZipArchive(input, ZipArchiveMode.Read);
                var entry = archive.Entries.SingleOrDefault(item =>
                        item.Name.Equals($"{normalized}.txt", StringComparison.OrdinalIgnoreCase))
                    ?? throw new InvalidDataException(
                        $"GeoNames place archive for {normalized} has no {normalized}.txt.");
                await using var stream = entry.Open();
                var batch = new List<StatisticalPlaceRecord>(2_000);
                var retrievedAtUtc = new DateTimeOffset(
                    File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
                foreach (var record in GeoNamesPlaceParser.Parse(stream, SourceId, version))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    read++;
                    batch.Add(record);
                    if (batch.Count == 2_000)
                    {
                        written += await repository.UpsertStatisticalPlaceBatchAsync(
                            source, batch, retrievedAtUtc,
                            new Uri(Path.GetFullPath(path)).AbsoluteUri,
                            cancellationToken);
                        batch.Clear();
                    }
                }

                if (batch.Count > 0)
                {
                    written += await repository.UpsertStatisticalPlaceBatchAsync(
                        source, batch, retrievedAtUtc,
                        new Uri(Path.GetFullPath(path)).AbsoluteUri,
                        cancellationToken);
                }
            }

            await repository.CompleteRunAsync(run, read, written, 0, cancellationToken);
            return (run, read, written);
        }
        catch (Exception exception)
        {
            await repository.FailRunAsync(run, exception.Message, CancellationToken.None);
            throw;
        }
    }

    private async Task<string> DownloadAsync(
        string country, string cacheDirectory, bool forceDownload,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(cacheDirectory);
        var path = Path.Combine(cacheDirectory, $"{country}.zip");
        if (File.Exists(path) && !forceDownload
            && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) < TimeSpan.FromDays(7))
            return path;
        var url = new Uri(
            $"https://download.geonames.org/export/dump/{country}.zip");
        using var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        var temporary = path + ".partial";
        await using (var output = File.Create(temporary))
            await response.Content.CopyToAsync(output, cancellationToken);
        File.Move(temporary, path, true);
        return path;
    }
}
