using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class EurostatLauIngestionService(
    HttpClient httpClient,
    string connectionString)
{
    public const string SourceUrl =
        "https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/"
        + "LAU_RG_01M_2023_4326.csv";
    private const string SourceId = "eurostat-lau-2023";

    public async Task<(long Read, long Written)> RunAsync(
        string countryIso,
        string cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        countryIso = countryIso.ToUpperInvariant();
        var path = await DownloadAsync(
            cacheDirectory, forceDownload, cancellationToken);
        var source = new SourceManifest
        {
            Id = SourceId,
            Name = "Eurostat Local Administrative Units 2023",
            Adapter = SourceId,
            Provider = "Eurostat GISCO",
            Url = SourceUrl,
            Documentation =
                "https://ec.europa.eu/eurostat/web/gisco/geodata/"
                + "statistical-units/territorial-units-statistics",
            License = "Eurostat/GISCO reuse terms",
            Attribution = "Eurostat GISCO",
            Priority = 15,
            Countries = [countryIso]
        };
        var rows = new List<StatisticalPlaceRecord>();
        await using var stream = File.OpenRead(path);
        foreach (var record in EurostatLauParser.Parse(stream)
                     .Where(record => record.CountryIso == countryIso))
        {
            rows.Add(new StatisticalPlaceRecord
            {
                CountryIso = countryIso,
                StatisticalSystem = "eurostat-lau",
                StatKey = record.LauId,
                Name = record.Name,
                Population = record.Population,
                PopulationYear = record.Year,
                PopulationGeography = "Eurostat LAU",
                IsAdministrativeCenter = false,
                SourceId = SourceId,
                SourceVersion = "2023",
                CrossReferencePostalCodes = []
            });
        }
        if (rows.Count == 0)
            throw new InvalidDataException(
                $"Eurostat LAU CSV contains no rows for {countryIso}.");
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        long written = 0;
        foreach (var batch in rows.Chunk(2_000))
        {
            written += await repository.UpsertStatisticalPlaceBatchAsync(
                source, batch, DateTimeOffset.UtcNow,
                SourceUrl, cancellationToken);
        }
        return (rows.Count, written);
    }

    private async Task<string> DownloadAsync(
        string cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(cacheDirectory);
        var path = Path.Combine(cacheDirectory, "LAU_RG_01M_2023_4326.csv");
        if (File.Exists(path) && !forceDownload
            && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) < TimeSpan.FromDays(30))
            return path;
        using var response = await httpClient.GetAsync(SourceUrl, cancellationToken);
        response.EnsureSuccessStatusCode();
        var temporary = path + ".partial";
        await using (var output = File.Create(temporary))
            await response.Content.CopyToAsync(output, cancellationToken);
        File.Move(temporary, path, true);
        return path;
    }
}
