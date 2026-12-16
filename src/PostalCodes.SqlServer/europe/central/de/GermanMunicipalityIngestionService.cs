using System.IO.Compression;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class GermanMunicipalityIngestionService
{
    public const string StatisticalPortalUrl =
        "https://www.statistikportal.de/sites/default/files/2026-05/20260131_Anschriften_der_Gemeinde_und_Stadtverwaltungen.xlsx";

    public const string BkgUrl =
        "https://daten.gdz.bkg.bund.de/produkte/vg/vg250-ew_ebenen_1231/aktuell/vg250-ew_12-31.ee.excel.ebenen.zip";

    private static readonly SourceManifest Source = new()
    {
        Id = "de-municipality-references",
        Name = "German municipality references",
        Adapter = "german-municipality-reference",
        Description =
            "Statistikportal municipality administration addresses cross-checked against BKG VG250-EW.",
        Provider = "German statistical offices, BKG and Destatis",
        Url = "https://www.statistikportal.de/",
        Documentation =
            "https://www.destatis.de/DE/Themen/Laender-Regionen/Regionales/Gemeindeverzeichnis/_inhalt.html",
        License = "Source-specific; BKG data uses dl-de/by-2-0",
        Attribution =
            "Statistische Ämter des Bundes und der Länder; © BKG 2026 dl-de/by-2-0",
        Priority = 20,
        Countries = ["DE"]
    };

    private readonly HttpClient _httpClient;
    private readonly SqlServerIngestionRepository _repository;

    public GermanMunicipalityIngestionService(
        HttpClient httpClient,
        SqlServerIngestionRepository repository)
    {
        _httpClient = httpClient;
        _repository = repository;
    }

    public async Task<GermanMunicipalityIngestionResult> RunAsync(
        string? cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetFullPath(cacheDirectory ?? Path.Combine("cache", Source.Id));
        Directory.CreateDirectory(directory);
        await _repository.InitializeAsync(cancellationToken);

        var portalPath = await DownloadAsync(
            new Uri(StatisticalPortalUrl),
            directory,
            forceDownload,
            cancellationToken);
        var bkgPath = await DownloadAsync(
            new Uri(BkgUrl),
            directory,
            forceDownload,
            cancellationToken);

        await using var portalStream = File.OpenRead(portalPath);
        var portal = GermanMunicipalityWorkbookParser.ParseStatisticalPortal(portalStream);

        using var bkgArchive = ZipFile.OpenRead(bkgPath);
        var bkgWorkbook = bkgArchive.Entries
            .SingleOrDefault(x => x.Name.Equals(
                "verwaltungsgebiete.xlsx",
                StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidDataException(
                "BKG archive does not contain verwaltungsgebiete.xlsx.");
        await using var bkgEntryStream = bkgWorkbook.Open();
        await using var bkgStream = new MemoryStream();
        await bkgEntryStream.CopyToAsync(bkgStream, cancellationToken);
        bkgStream.Position = 0;
        var bkg = GermanMunicipalityWorkbookParser.ParseBkg(bkgStream);

        var portalByAgs = portal.ToDictionary(x => x.Ags, StringComparer.Ordinal);
        var bkgByAgs = bkg.ToDictionary(x => x.Ags, StringComparer.Ordinal);
        var missingFromPortal = bkgByAgs.Keys.Except(portalByAgs.Keys, StringComparer.Ordinal).Count();
        var missingFromBkg = portalByAgs.Keys.Except(bkgByAgs.Keys, StringComparer.Ordinal).Count();
        var populationMismatches = portalByAgs.Keys
            .Intersect(bkgByAgs.Keys, StringComparer.Ordinal)
            .Count(ags =>
                portalByAgs[ags].Population.HasValue
                && bkgByAgs[ags].Population.HasValue
                && portalByAgs[ags].Population != bkgByAgs[ags].Population);

        var merged = GermanMunicipalityWorkbookParser.Merge(portal, bkg);
        var records = merged
            .Select(x => new StatisticalPlaceRecord
            {
                CountryIso = "DE",
                StatisticalSystem = "AGS",
                StatKey = x.Ags,
                Name = x.Name,
                StateIso = x.StateIso,
                Admin1Code = x.StateCode,
                Admin2Code = x.DistrictCode,
                Latitude = x.Latitude,
                Longitude = x.Longitude,
                Population = x.Population,
                PopulationYear = x.PopulationYear,
                PopulationGeography = "municipality",
                IsAdministrativeCenter = true,
                SourceId = Source.Id,
                SourceVersion = "2026-01-31+VG250-2025-12-31",
                CrossReferencePostalCodes = x.AdministrativeSeatPostalCode is { Length: > 0 }
                    ? [x.AdministrativeSeatPostalCode]
                    : []
            })
            .ToArray();

        var written = 0L;
        foreach (var batch in records.Chunk(1_000))
        {
            written += await _repository.UpsertStatisticalPlaceBatchAsync(
                Source,
                batch,
                DateTimeOffset.UtcNow,
                StatisticalPortalUrl,
                cancellationToken);
        }

        var postalReferences = merged.Count(
            x => !string.IsNullOrWhiteSpace(x.AdministrativeSeatPostalCode));
        return new GermanMunicipalityIngestionResult(
            portal.Count,
            bkg.Count,
            written,
            postalReferences,
            missingFromPortal,
            missingFromBkg,
            populationMismatches);
    }

    private async Task<string> DownloadAsync(
        Uri uri,
        string directory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var path = Path.Combine(directory, Path.GetFileName(uri.LocalPath));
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

public sealed record GermanMunicipalityIngestionResult(
    int StatisticalPortalRecords,
    int BkgRecords,
    long PlacesWritten,
    int AdministrativeSeatPostalReferences,
    int MissingFromStatisticalPortal,
    int MissingFromBkg,
    int PopulationMismatches);
