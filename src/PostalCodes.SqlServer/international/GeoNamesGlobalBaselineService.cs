using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed record GeoNamesCountryScan(
    string CountryIso,
    string ArchiveUrl,
    long ArchiveBytes,
    string ArchiveSha256,
    long Records,
    long Written,
    long Rejected,
    long UniquePostcodes,
    string Status,
    string DatabaseName,
    string Notes);

public sealed class GeoNamesGlobalBaselineService
{
    private readonly HttpClient _httpClient;
    private readonly string _controlConnectionString;
    private readonly SqlServerCountryDatabaseRouter _router;

    public GeoNamesGlobalBaselineService(
        HttpClient httpClient,
        string controlConnectionString)
    {
        _httpClient = httpClient;
        _controlConnectionString = controlConnectionString;
        _router = new SqlServerCountryDatabaseRouter(controlConnectionString);
    }

    public async Task<IReadOnlyList<GeoNamesCountryScan>> RunAsync(
        IReadOnlyCollection<string> requestedCountries,
        long maximumRecords,
        string cacheDirectory,
        string reportPath,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        if (maximumRecords <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(maximumRecords), "The maximum record count must be positive.");
        Directory.CreateDirectory(cacheDirectory);
        var countries = (await ListCountriesAsync(cancellationToken))
            .Where(country => requestedCountries.Count == 0
                || requestedCountries.Contains(country, StringComparer.OrdinalIgnoreCase))
            .Order(StringComparer.Ordinal)
            .ToArray();
        if (countries.Length == 0)
            throw new InvalidDataException("No matching GeoNames country archives were found.");
        if (requestedCountries.Count > 0)
        {
            foreach (var requestedCountry in requestedCountries
                         .Except(countries, StringComparer.OrdinalIgnoreCase))
            {
                await _router.EnsureCountryDatabaseAsync(
                    requestedCountry, cancellationToken);
            }
        }

        var scans = new List<GeoNamesCountryScan>(countries.Length);
        foreach (var country in countries)
        {
            var scan = await RunCountryAsync(
                country, maximumRecords, cacheDirectory, forceDownload,
                cancellationToken);
            scans.Add(scan);
            Console.WriteLine(
                $"{scan.CountryIso}: {scan.Status}; records={scan.Records:N0}; "
                + $"written={scan.Written:N0}; database={scan.DatabaseName}; "
                + $"{scan.Notes}");
        }

        await _router.RebuildGlobalViewAsync(cancellationToken);
        WriteReport(reportPath, scans);
        return scans;
    }

    public async Task<IReadOnlyList<GeoNamesCountryScan>> FinalizeAsync(
        IReadOnlyList<GeoNamesCountryScan> scans,
        CancellationToken cancellationToken)
    {
        foreach (var database in scans
                     .Where(scan => scan.Status is "Ingested" or "EmptyArchive" or "OverLimit")
                     .Select(scan => scan.CountryIso)
                     .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            await _router.FinalizeCountryIndexesAsync(database, cancellationToken);
        }

        await _router.RebuildGlobalViewAsync(cancellationToken);
        return scans;
    }

    private async Task<GeoNamesCountryScan> RunCountryAsync(
        string country,
        long maximumRecords,
        string cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var archiveUrl = $"https://download.geonames.org/export/zip/{country}.zip";
        var database = SqlServerCountryDatabaseRouter.DatabaseNameForCountry(country);
        var connectionString = await _router.EnsureCountryDatabaseAsync(
            country, cancellationToken);
        try
        {
            var path = await DownloadAsync(
                new Uri(archiveUrl), cacheDirectory, forceDownload, cancellationToken);
            var bytes = new FileInfo(path).Length;
            await using var hashInput = File.OpenRead(path);
            var hash = Convert.ToHexString(
                await SHA256.HashDataAsync(hashInput, cancellationToken));
            var records = CountRows(path);
            if (records == 0)
                return new GeoNamesCountryScan(
                    country, archiveUrl, bytes, hash, 0, 0, 0, 0,
                    "EmptyArchive", database,
                    "ISO archive exists but contains no postal data rows; database remains registered.");
            if (records > maximumRecords)
                return new GeoNamesCountryScan(
                    country, archiveUrl, bytes, hash, records, 0, 0, 0,
                    "OverLimit", database,
                    $"Above {maximumRecords:N0}-row full-ingestion threshold.");

            var source = CreateSource();
            var request = new IngestRequest(
                [country], cacheDirectory, false);
            await using var repository =
                new SqlServerIngestionRepository(connectionString);
            var engine = new IngestionEngine(
                repository,
                [new GeoNamesPostalAdapter(_httpClient)]);
            var result = await engine.RunAsync(source, request, cancellationToken);
            var unique = await CountUniquePostcodesAsync(
                connectionString, cancellationToken);
            var enrichment = await ApplyOfficialEnrichmentAsync(
                country, connectionString, cacheDirectory, cancellationToken);
            return new GeoNamesCountryScan(
                country, archiveUrl, bytes, hash, result.RecordsRead,
                result.RecordsInsertedOrUpdated, result.RecordsRejected,
                unique, "Ingested", database, enrichment);
        }
        catch (Exception exception)
        {
            return new GeoNamesCountryScan(
                country, archiveUrl, 0, string.Empty, 0, 0, 0, 0,
                "Failed", database, exception.Message.Replace('\r', ' ').Replace('\n', ' '));
        }
    }

    private async Task<string> ApplyOfficialEnrichmentAsync(
        string country,
        string connectionString,
        string cacheDirectory,
        CancellationToken cancellationToken)
    {
        var notes = new List<string>();
        try
        {
            var source = OfficialAdapter(country, out var adapter);
            if (source is not null && adapter is not null)
            {
                var request = new IngestRequest(
                    [country], Path.Combine(cacheDirectory, "official", source.Id), false);
                await using var repository =
                    new SqlServerIngestionRepository(connectionString);
                var official = await new IngestionEngine(repository, [adapter])
                    .RunAsync(source, request, cancellationToken);
                notes.Add(
                    $"{source.Id}: read {official.RecordsRead:N0}, "
                    + $"written {official.RecordsInsertedOrUpdated:N0}, "
                    + $"rejected {official.RecordsRejected:N0}");
            }
        }
        catch (Exception exception)
        {
            notes.Add($"official adapter blocked: {exception.Message}");
        }

        try
        {
            var placesPath = await DownloadIfSmallAsync(
                new Uri($"https://download.geonames.org/export/dump/{country}.zip"),
                Path.Combine(cacheDirectory, "geonames-places"),
                10_000,
                cancellationToken);
            if (placesPath is not null)
            {
                var places = await new GeoNamesPlaceIngestionService(
                    _httpClient, connectionString).RunAsync(
                    [country],
                    Path.Combine(cacheDirectory, "geonames-places"),
                    false,
                    cancellationToken);
                var ranking = await new SqlServerCityRankingService(connectionString)
                    .RankCountryAsync(country, cancellationToken);
                notes.Add(
                    $"GeoNames places: {places.RecordsWritten:N0}; "
                    + $"ranked {ranking.ObservationsRanked:N0}, "
                    + $"candidates {ranking.CandidatesWritten:N0}");
            }
            else
            {
                notes.Add("GeoNames places skipped: archive absent or above 10,000-row sample threshold");
            }
        }
        catch (Exception exception)
        {
            notes.Add($"population/reference blocked: {exception.Message}");
        }

        if (NanpaCountries.Contains(country))
        {
            try
            {
                var nanpa = await new NanpaIngestionService(
                    _httpClient, connectionString).RunAsync(
                    Path.Combine(cacheDirectory, "nanpa"),
                    false,
                    cancellationToken);
                notes.Add(
                    $"NANPA definitions {nanpa.Definitions:N0}, "
                    + $"postcode assignments {nanpa.Assignments:N0}");
            }
            catch (Exception exception)
            {
                notes.Add($"NANPA blocked: {exception.Message}");
            }
        }

        return string.Join("; ", notes);
    }

    private SourceManifest? OfficialAdapter(string country, out ISourceAdapter? adapter)
    {
        switch (country)
        {
            case "CH":
            case "LI":
                adapter = new SwisstopoPostalAdapter(_httpClient);
                return new SourceManifest
                {
                    Id = "swisstopo-plz",
                    Name = "swisstopo official postcode locality directory",
                    Adapter = SwisstopoPostalAdapter.Name,
                    Provider = "swisstopo",
                    Url = "https://www.swisstopo.admin.ch/en/official-directory-of-towns-and-cities",
                    License = "Swiss federal geodata terms; attribution required",
                    Attribution = "swisstopo",
                    Priority = 10,
                    Countries = ["CH", "LI"]
                };
            case "JP":
                adapter = new JapanPostAdapter(_httpClient);
                return new SourceManifest
                {
                    Id = "japan-post",
                    Name = "Japan Post official postcode locality file",
                    Adapter = JapanPostAdapter.Name,
                    Provider = "Japan Post",
                    Url = "https://www.post.japanpost.jp/service/search/zipcode/download/",
                    License = "Official free download; verify current redistribution terms",
                    Attribution = "Japan Post",
                    Priority = 10,
                    Countries = ["JP"]
                };
            case "NA":
                adapter = new NamPostAdapter(_httpClient);
                return new SourceManifest
                {
                    Id = "nampost",
                    Name = "NamPost region and postcode table",
                    Adapter = NamPostAdapter.Name,
                    Provider = "NamPost",
                    Url = "https://www.nampost.com.na/postal/postal-codes",
                    License = "Public table; redistribution terms not stated",
                    Attribution = "NamPost",
                    Priority = 10,
                    Countries = ["NA"]
                };
            case "FR":
                adapter = new FrenchPostalDatasetAdapter(_httpClient);
                return new SourceManifest
                {
                    Id = "french-postal-code",
                    Name = "French postal-code and commune points",
                    Adapter = "french-postal-code",
                    Provider = "La Poste/data.gouv.fr",
                    Url = "https://www.data.gouv.fr/datasets/base-officielle-des-codes-postaux/",
                    License = "Licence Ouverte 2.0 / ODbL as documented per source",
                    Attribution = "La Poste; Géoclip; OpenStreetMap contributors",
                    Priority = 10,
                    Countries = ["FR"]
                };
            case "RE":
            case "YT":
            case "GP":
            case "MQ":
            case "GF":
            case "PM":
            case "BL":
            case "MF":
            case "WF":
            case "PF":
            case "NC":
                adapter = new FrenchPostalDatasetAdapter(_httpClient);
                return new SourceManifest
                {
                    Id = "french-postal-code",
                    Name = "La Poste overseas postal-code and commune points",
                    Adapter = "french-postal-code",
                    Provider = "La Poste/data.gouv.fr",
                    Url = "https://www.data.gouv.fr/datasets/base-officielle-des-codes-postaux/",
                    License = "Licence Ouverte 2.0 / ODbL as documented per source",
                    Attribution = "La Poste; Géoclip; OpenStreetMap contributors",
                    Priority = 10,
                    Countries = [country]
                };
            case "PR":
            case "VI":
            case "US":
                adapter = new CensusZctaAdapter(_httpClient);
                return new SourceManifest
                {
                    Id = "census-zcta",
                    Name = "US Census ZCTA 2025 points and 2020 place relationship",
                    Adapter = CensusZctaAdapter.Name,
                    Provider = "US Census Bureau",
                    Url = "https://www.census.gov/programs-surveys/geography/guidance/geo-areas/zctas.html",
                    License = "US public domain",
                    Attribution = "US Census Bureau",
                    Priority = 20,
                    Countries = ["US", "PR", "VI"]
                };
            default:
                adapter = null;
                return null;
        }
    }

    private async Task<string[]> ListCountriesAsync(CancellationToken cancellationToken)
    {
        var html = await _httpClient.GetStringAsync(
            "https://download.geonames.org/export/zip/", cancellationToken);
        return Regex.Matches(html, "href=\"([A-Z]{2})\\.zip\"")
            .Select(match => match.Groups[1].Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    private async Task<string> DownloadAsync(
        Uri uri,
        string cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(cacheDirectory);
        var path = Path.Combine(cacheDirectory, Path.GetFileName(uri.LocalPath));
        if (File.Exists(path) && !forceDownload
            && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) < TimeSpan.FromHours(24))
            return path;
        using var response = await _httpClient.GetAsync(uri, cancellationToken);
        response.EnsureSuccessStatusCode();
        var temporary = path + ".partial";
        await using (var output = File.Create(temporary))
            await response.Content.CopyToAsync(output, cancellationToken);
        File.Move(temporary, path, true);
        return path;
    }

    private async Task<string?> DownloadIfSmallAsync(
        Uri uri,
        string cacheDirectory,
        long maximumRecords,
        CancellationToken cancellationToken)
    {
        try
        {
            var path = await DownloadAsync(
                uri, cacheDirectory, false, cancellationToken);
            return CountRows(path) <= maximumRecords ? path : null;
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    private static long CountRows(string archivePath)
    {
        using var archive = ZipFile.OpenRead(archivePath);
        var entry = archive.Entries
            .Where(item => item.Name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
                           || item.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            .Where(item => !item.Name.StartsWith("readme", StringComparison.OrdinalIgnoreCase))
            .MaxBy(item => item.Length);
        if (entry is null) return 0;
        using var stream = entry.Open();
        using var reader = new StreamReader(
            stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        long count = 0;
        while (reader.ReadLine() is not null) count++;
        return count;
    }

    private static async Task<long> CountUniquePostcodesAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var connection = new Microsoft.Data.SqlClient.SqlConnection(
            connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command =
            new Microsoft.Data.SqlClient.SqlCommand(
                """
                SELECT COUNT_BIG(*)
                FROM
                (
                    SELECT CountryIso, PostalCodeNormalized
                    FROM geo.PostalCodeObservation
                    GROUP BY CountryIso, PostalCodeNormalized
                ) AS postal;
                """,
                connection);
        return Convert.ToInt64(
            await command.ExecuteScalarAsync(cancellationToken),
            System.Globalization.CultureInfo.InvariantCulture);
    }

    private static SourceManifest CreateSource() => new()
    {
        Id = "geonames-global-baseline",
        Name = "GeoNames global standard-country postal baseline",
        Adapter = "geonames-postal",
        Description = "Standard ISO GeoNames postal archive, excluding licensed full-code variants.",
        Provider = "GeoNames",
        Url = "https://download.geonames.org/export/zip/",
        Documentation = "https://download.geonames.org/export/zip/readme.txt",
        License = "Creative Commons Attribution 4.0",
        Attribution = "GeoNames geographical database, https://www.geonames.org/",
        Priority = 100,
        Settings = new Dictionary<string, string>
        {
            ["baseUrl"] = "https://download.geonames.org/export/zip/",
            ["fullCodeCountries"] = "",
            ["countryInfoUrl"] = "https://download.geonames.org/export/dump/countryInfo.txt",
            ["maxCacheAgeHours"] = "24"
        }
    };

    private static void WriteReport(
        string reportPath,
        IReadOnlyCollection<GeoNamesCountryScan> scans)
    {
        var directory = Path.GetDirectoryName(reportPath);
        if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
        using var writer = new StreamWriter(reportPath, false, new UTF8Encoding(true));
        writer.WriteLine(
            "CountryIso,ArchiveUrl,ArchiveBytes,ArchiveSha256,Records,Written,"
            + "Rejected,UniquePostcodes,Status,DatabaseName,Notes");
        foreach (var scan in scans)
        {
            writer.WriteLine(string.Join(',',
                Csv(scan.CountryIso),
                Csv(scan.ArchiveUrl),
                scan.ArchiveBytes,
                Csv(scan.ArchiveSha256),
                scan.Records,
                scan.Written,
                scan.Rejected,
                scan.UniquePostcodes,
                Csv(scan.Status),
                Csv(scan.DatabaseName),
                Csv(scan.Notes)));
        }
    }

    private static string Csv(string value) =>
        $"\"{value.Replace("\"", "\"\"", StringComparison.Ordinal)}\"";

    private static readonly HashSet<string> NanpaCountries =
        new(StringComparer.Ordinal)
        {
            "US", "CA", "AI", "AG", "BS", "BB", "BM", "VG", "KY", "DM", "DO",
            "GD", "JM", "KN", "LC", "MS", "VC", "TC", "TT", "AS", "GU", "MP",
            "PR", "VI"
        };
}
