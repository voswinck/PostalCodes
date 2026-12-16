using System.IO.Compression;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class FrenchCommuneIngestionService
{
    public const string LaPosteUrl =
        "https://www.data.gouv.fr/api/1/datasets/r/008a2dda-2c60-4b63-b910-998f6f818089";

    public const string LaPosteCentroidsUrl =
        "https://data.laposte.fr/data-fair/api/v1/datasets/laposte-hexasmal/metadata-attachments/base-officielle-codes-postaux.csv";

    public const string CogUrl =
        "https://www.insee.fr/fr/statistiques/fichier/8740222/v_commune_2026.csv";

    public const string OverseasCogUrl =
        "https://www.insee.fr/fr/statistiques/fichier/8740222/v_commune_comer_2026.csv";

    public const string PopulationUrl =
        "https://api.insee.fr/melodi/file/DS_POPULATIONS_REFERENCE/DS_POPULATIONS_REFERENCE_2023_CSV_FR";

    private static readonly SourceManifest Source = new()
    {
        Id = "fr-commune-references",
        Name = "French postal and INSEE commune references",
        Adapter = "fr-commune-reference",
        Description =
            "La Poste postal-to-INSEE associations joined to INSEE COG, legal population and commune points.",
        Provider = "La Poste and INSEE",
        Url = LaPosteUrl,
        Documentation =
            "https://www.data.gouv.fr/datasets/base-officielle-des-codes-postaux",
        License = "Licence Ouverte / Open Licence 2.0",
        Attribution = "La Poste, INSEE and IGN-derived commune coordinates",
        Priority = 10,
        Countries = ["FR"]
    };

    private readonly HttpClient _httpClient;
    private readonly SqlServerIngestionRepository _repository;

    public FrenchCommuneIngestionService(
        HttpClient httpClient,
        SqlServerIngestionRepository repository)
    {
        _httpClient = httpClient;
        _repository = repository;
    }

    public async Task<FrenchCommuneIngestionResult> RunAsync(
        string? cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetFullPath(cacheDirectory ?? Path.Combine("cache", Source.Id));
        Directory.CreateDirectory(directory);
        await _repository.InitializeAsync(cancellationToken);

        var laPostePath = await DownloadAsync(
            new Uri(LaPosteUrl),
            directory,
            "laposte-hexasmal.csv",
            forceDownload,
            cancellationToken);
        var centroidPath = await DownloadAsync(
            new Uri(LaPosteCentroidsUrl),
            directory,
            "base-officielle-codes-postaux.csv",
            forceDownload,
            cancellationToken);
        var cogPath = await DownloadAsync(
            new Uri(CogUrl),
            directory,
            "v_commune_2026.csv",
            forceDownload,
            cancellationToken);
        var overseasCogPath = await DownloadAsync(
            new Uri(OverseasCogUrl),
            directory,
            "v_commune_comer_2026.csv",
            forceDownload,
            cancellationToken);
        var populationPath = await DownloadAsync(
            new Uri(PopulationUrl),
            directory,
            "DS_POPULATIONS_REFERENCE_2023_CSV_FR.zip",
            forceDownload,
            cancellationToken);

        await using var laPosteStream = File.OpenRead(laPostePath);
        var associations = FrenchCommuneReferenceParser.ParseLaPoste(laPosteStream);
        await using var centroidStream = File.OpenRead(centroidPath);
        var centroids = FrenchCommuneReferenceParser.ParseCentroids(centroidStream);
        await using var cogStream = File.OpenRead(cogPath);
        var cog = FrenchCommuneReferenceParser.ParseCog(cogStream)
            .ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal);
        await using var overseasCogStream = File.OpenRead(overseasCogPath);
        foreach (var commune in FrenchCommuneReferenceParser.ParseOverseasCog(overseasCogStream))
        {
            cog.TryAdd(commune.Key, commune.Value);
        }

        using var populationArchive = ZipFile.OpenRead(populationPath);
        var populationEntry = populationArchive.Entries
            .SingleOrDefault(x => x.Name.Equals(
                "DS_POPULATIONS_REFERENCE_2023_data.csv",
                StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException(
                "INSEE population archive does not contain its data CSV.");
        await using var populationEntryStream = populationEntry.Open();
        await using var populationStream = new MemoryStream();
        await populationEntryStream.CopyToAsync(populationStream, cancellationToken);
        populationStream.Position = 0;
        var populations = FrenchCommuneReferenceParser.ParsePopulation(
            populationStream,
            2023);

        var merged = FrenchCommuneReferenceParser.Merge(
            associations,
            cog,
            populations,
            centroids);
        var records = merged.Select(x => new StatisticalPlaceRecord
        {
            CountryIso = "FR",
            StatisticalSystem = "INSEE",
            StatKey = x.InseeCode,
            Name = x.Name,
            StateIso = x.RegionCode,
            Admin1Code = x.RegionCode,
            Admin2Code = x.DepartmentCode,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            Population = x.Population,
            PopulationYear = x.PopulationYear,
            PopulationGeography = x.PopulationGeography,
            SourceId = Source.Id,
            SourceVersion = "LaPoste-2026-12-08+COG-2026+POP-2023",
            CrossReferencePostalCodes = x.PostalCodes,
            CrossReferenceRelationship = "official-postal-commune"
        }).ToArray();

        var written = 0L;
        foreach (var batch in records.Chunk(1_000))
        {
            written += await _repository.UpsertStatisticalPlaceBatchAsync(
                Source,
                batch,
                DateTimeOffset.UtcNow,
                LaPosteUrl,
                cancellationToken);
        }

        var associatedCommunes = associations
            .Select(x => x.InseeCode)
            .Distinct(StringComparer.Ordinal)
            .Count();
        var postalReferences = associations
            .Select(x => (x.InseeCode, x.PostalCode))
            .Distinct()
            .Count();
        var cogMatches = associatedCommunes == 0
            ? 0
            : associations.Select(x => x.InseeCode)
                .Distinct(StringComparer.Ordinal)
                .Count(cog.ContainsKey);
        var populationMatches = merged.Count(x => x.Population.HasValue);
        var coordinateMatches = merged.Count(
            x => x.Latitude.HasValue && x.Longitude.HasValue);

        return new FrenchCommuneIngestionResult(
            associations.Count,
            associatedCommunes,
            cog.Count,
            populations.Count,
            merged.Count,
            postalReferences,
            written,
            cogMatches,
            populationMatches,
            coordinateMatches);
    }

    private async Task<string> DownloadAsync(
        Uri uri,
        string directory,
        string fileName,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var path = Path.Combine(directory, fileName);
        if (!forceDownload
            && File.Exists(path)
            && File.GetLastWriteTimeUtc(path) > DateTime.UtcNow.AddDays(-7))
        {
            return path;
        }

        var temporaryPath = path + ".partial";
        try
        {
            await using (var input = await _httpClient.GetStreamAsync(uri, cancellationToken))
            await using (var output = File.Create(temporaryPath))
            {
                await input.CopyToAsync(output, cancellationToken);
            }

            File.Move(temporaryPath, path, true);
            return path;
        }
        catch
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }

            throw;
        }
    }
}

public sealed record FrenchCommuneIngestionResult(
    int LaPosteRows,
    int LaPosteCommunes,
    int CogCommunes,
    int PopulationRows,
    int MergedCommunes,
    int PostalAssociations,
    long PlacesWritten,
    int CogMatches,
    int PopulationMatches,
    int CoordinateMatches);
