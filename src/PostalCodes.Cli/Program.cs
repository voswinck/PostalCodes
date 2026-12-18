using System.Reflection;
using PostalCodes.Core;
using PostalCodes.SqlServer;

return await RunAsync(args);

static async Task<int> RunAsync(string[] args)
{
    if (args.Length == 0 || args.Contains("--help"))
    {
        PrintHelp();
        return 0;
    }

    var command = args[0].ToLowerInvariant();
    var options = ParseOptions(args.Skip(1).ToArray());

    try
    {
        return command switch
        {
            "migrate" => await MigrateAsync(options),
            "list-sources" => ListSources(options),
            "probe-source" => await ProbeSourceAsync(options),
            "run" => await IngestAsync(options),
            "run-detail" => await IngestDetailAsync(options),
            "ingest-fr-references" => await IngestFrenchReferencesAsync(options),
            "ingest-fr-area-codes" => await IngestFrenchAreaCodesAsync(options),
            "ingest-de-references" => await IngestGermanReferencesAsync(options),
            "ingest-de-area-codes" => await IngestGermanAreaCodesAsync(options),
            "ingest-ie-towns" => await IngestIrishTownsAsync(options),
            "ingest-ie-area-codes" => await IngestIrishAreaCodesAsync(options),
            "ingest-ie-wikipedia" => await IngestIrishWikipediaAsync(options),
            "ingest-dk-historic-area-codes" => await IngestDanishHistoricAreaCodesAsync(options),
            "ingest-uk-area-codes" => await IngestUkAreaCodesAsync(options),
            "ingest-nanpa-area-codes" => await IngestNanpaAreaCodesAsync(options),
            "ingest-geonames-places" => await IngestGeoNamesPlacesAsync(options),
            "ingest-geonames-global" => await IngestGeoNamesGlobalAsync(options),
            "ingest-eurostat-lau" => await IngestEurostatLauAsync(options),
            "ingest-libphone-geocoding" => await IngestLibPhoneGeocodingAsync(options),
            "ingest-geoboundaries-state" => await IngestGeoBoundariesStateAsync(options),
            "ingest-argentina-ign-state" => await IngestArgentinaIgnStateAsync(options),
            "ingest-us-area-code-geolocation" => await IngestUsAreaCodeGeolocationAsync(options),
            "ingest-ca-area-code-geolocation" => await IngestCanadianAreaCodesAsync(options),
            "ingest-statcan-boundaries" => await IngestStatCanBoundariesAsync(options),
            "improve-global-quality" => await ImproveGlobalQualityAsync(options),
            "scan-wikipedia-articles" => await ScanWikipediaArticlesAsync(options),
            "discover-wikipedia-localities" => await DiscoverWikipediaLocalitiesAsync(options),
            "register-country-databases" => await RegisterCountryDatabasesAsync(options),
            "import-reviewed-localities" => await ImportReviewedLocalitiesAsync(options),
            "import-reviewed-exclusions" => await ImportReviewedExclusionsAsync(options),
            "ingest-gb-wikipedia" => await IngestGbWikipediaAsync(options),
            "ingest-gb-local-geonames" => await IngestGbLocalGeoNamesAsync(options),
            "ingest-postal-codes-net" => await IngestPostalCodesNetAsync(options),
            "ingest-wikipedia-enclaves" => await IngestWikipediaEnclavesAsync(options),
            "rank-cities" => await RankCitiesAsync(options),
            "resolve-gb-royalmail-cities" => await ResolveGbRoyalMailCitiesAsync(options),
            "resolve-gb-google-cities" => await ResolveGbGoogleCitiesAsync(options),
            "resolve-gb-doogal-cities" => await ResolveGbDoogalCitiesAsync(options),
            "ingest-gb-doogal" => await IngestGbDoogalAsync(options),
            "resolve-de-plz-cities" => await ResolveDePlzCitiesAsync(options),
            "validate-manifest" => ValidateManifest(options),
            _ => throw new ArgumentException($"Unknown command '{command}'.")
        };
    }
    catch (Exception exception)
    {
        Console.Error.WriteLine($"ERROR: {exception.Message}");
        return 1;
    }
}

static async Task<int> MigrateAsync(IReadOnlyDictionary<string, string> options)
{
    var repository = new SqlServerIngestionRepository(GetConnectionString(options));
    await repository.InitializeAsync(CancellationToken.None);
    Console.WriteLine("Database schema is ready.");
    return 0;
}

static async Task<int> ScanWikipediaArticlesAsync(IReadOnlyDictionary<string, string> options)
{
    var countries = GetOption(options, "countries", "")
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(country => country.ToUpperInvariant()).Distinct().ToArray();
    if (countries.Any(country => country.Length != 2 || !country.All(char.IsAsciiLetterUpper)))
        throw new ArgumentException("--countries must contain two-letter country codes.");
    using var handler = new HttpClientHandler
    {
        AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
    };
    using var http = new HttpClient(handler) { Timeout = TimeSpan.FromMinutes(2) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesArticleReview/1.0 (+https://github.com/voswinck/PostalCodes/issues)");
    var scanner = new WikipediaArticleReviewScanner(http, GetConnectionString(options));
    await scanner.ScanAsync(RequireOption(options, "output"), countries, CancellationToken.None);
    return 0;
}

static async Task<int> DiscoverWikipediaLocalitiesAsync(IReadOnlyDictionary<string, string> options)
{
    var countries = GetOption(options, "countries", "")
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(country => country.ToUpperInvariant()).Distinct().ToArray();
    if (countries.Any(country => country.Length != 2 || !country.All(char.IsAsciiLetterUpper)))
        throw new ArgumentException("--countries must contain two-letter country codes.");
    using var handler = new HttpClientHandler
    {
        AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate
    };
    using var http = new HttpClient(handler) { Timeout = TimeSpan.FromMinutes(2) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesArticleReview/1.0 (+https://github.com/voswinck/PostalCodes/issues)");
    var scanner = new WikipediaLocalityDiscoveryScanner(http, GetConnectionString(options));
    await scanner.ScanAsync(RequireOption(options, "output"), countries, CancellationToken.None);
    return 0;
}

static int ListSources(IReadOnlyDictionary<string, string> options)
{
    var directory = GetOption(options, "sources", "sources");
    foreach (var source in SourceManifestLoader.LoadDirectory(directory).Values.OrderBy(x => x.Id))
    {
        Console.WriteLine(
            $"{source.Id,-24} adapter={source.Adapter,-18} enabled={source.Enabled,-5} {source.Name}");
    }

    return 0;
}

static int ValidateManifest(IReadOnlyDictionary<string, string> options)
{
    var path = RequireOption(options, "manifest");
    var source = SourceManifestLoader.Load(path);
    Console.WriteLine($"Manifest '{source.Id}' is valid ({source.Name}).");
    return 0;
}

static async Task<int> ProbeSourceAsync(IReadOnlyDictionary<string, string> options)
{
    var manifestPath = options.TryGetValue("manifest", out var explicitManifest)
        ? explicitManifest
        : FindManifest(
            GetOption(options, "sources", "sources"),
            RequireOption(options, "source"));
    var source = SourceManifestLoader.Load(manifestPath);
    if (source.Adapter is "codepoint-open" or DoogalPostcodeAdapter.Name or OnspdAdapter.Name)
        source.Settings["archive"] = RequireOption(options, "archive");
    if (source.Adapter == "os-ngd-postcodes")
        OsPostcodeAdapter.ValidateLicence(
            Environment.GetEnvironmentVariable("OS_DATA_LICENCE_EXPIRES_ON"), DateTime.UtcNow);

    var limit = int.TryParse(GetOption(options, "limit", "1000"), out var parsedLimit)
        && parsedLimit > 0
            ? parsedLimit
            : throw new ArgumentException("The --limit option must be a positive integer.");
    var countries = GetOption(options, "countries", string.Empty)
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    var request = new IngestRequest(
        countries,
        GetOption(options, "cache", Path.Combine("cache", "probe", source.Id)),
        GetBooleanOption(options, "force-download"));

    using var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/0.1 (+source quality probe)");
    using var osHttpClient = new HttpClient(
        new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromMinutes(20)
    };
    osHttpClient.DefaultRequestHeaders.UserAgent.ParseAdd("PostalCodesIngest/1.0");
    ISourceAdapter[] adapters =
    [
        new GeoNamesPostalAdapter(httpClient),
        new WikidataPostalAdapter(httpClient),
        new WikipediaPostalTableAdapter(httpClient),
        new DanishPostalAdapter(httpClient),
        new CanadianPostalCsvAdapter(httpClient),
        new SwisstopoPostalAdapter(httpClient),
        new JapanPostAdapter(httpClient),
        new CensusZctaAdapter(httpClient),
        new NamPostAdapter(httpClient),
        new TercetPostalAdapter(httpClient),
        new BosniaWikipediaPostalAdapter(httpClient),
        new FrenchPostalDatasetAdapter(httpClient),
        new OsPostcodeAdapter(osHttpClient),
        new CodePointOpenAdapter(),
        new DoogalPostcodeAdapter(),
        new OnspdAdapter()
    ];
    var adapter = adapters.FirstOrDefault(candidate =>
        candidate.AdapterId.Equals(source.Adapter, StringComparison.OrdinalIgnoreCase))
        ?? throw new NotSupportedException($"No probe adapter is registered for '{source.Adapter}'.");

    long read = 0;
    long valid = 0;
    long invalid = 0;
    var uniquePostcodes = new HashSet<(string Country, string Postcode)>();
    var fields = new Dictionary<string, long>(StringComparer.Ordinal)
    {
        ["City"] = 0,
        ["StateIso"] = 0,
        ["Coordinates"] = 0,
        ["AreaCode"] = 0,
        ["Population"] = 0
    };
    await foreach (var record in adapter.ReadAsync(source, request, CancellationToken.None))
    {
        read++;
        if (!PostalCodeValidator.IsValid(record))
        {
            invalid++;
        }
        else
        {
            valid++;
            uniquePostcodes.Add((record.CountryIso, record.PostalCodeNormalized));
            if (!string.IsNullOrWhiteSpace(record.City)) fields["City"]++;
            if (!string.IsNullOrWhiteSpace(record.StateIso)) fields["StateIso"]++;
            if (record.Latitude.HasValue && record.Longitude.HasValue) fields["Coordinates"]++;
            if (!string.IsNullOrWhiteSpace(record.AreaCode)) fields["AreaCode"]++;
            if (record.Population.HasValue) fields["Population"]++;
        }

        if (read >= limit) break;
    }

    Console.WriteLine($"Probe: {source.Id}");
    Console.WriteLine($"Read: {read:N0}; valid: {valid:N0}; invalid: {invalid:N0}; unique postcodes: {uniquePostcodes.Count:N0}");
    foreach (var field in fields)
        Console.WriteLine($"{field.Key}: {field.Value:N0}/{valid:N0} ({(valid == 0 ? 0 : field.Value * 100d / valid):F2}%)");
    return invalid == 0 && valid > 0 ? 0 : 1;
}

static async Task<int> IngestAsync(IReadOnlyDictionary<string, string> options)
{
    var manifestPath = options.TryGetValue("manifest", out var explicitManifest)
        ? explicitManifest
        : FindManifest(
            GetOption(options, "sources", "sources"),
            RequireOption(options, "source"));
    var source = SourceManifestLoader.Load(manifestPath);
    if (source.Adapter is "codepoint-open" or DoogalPostcodeAdapter.Name or OnspdAdapter.Name)
    {
        source.Settings["archive"] = RequireOption(options, "archive");
    }
    var countries = GetOption(options, "countries", string.Empty)
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    var cacheDirectory = GetOption(options, "cache", Path.Combine("cache", source.Id));
    var forceDownload = GetBooleanOption(options, "force-download");
    var request = new IngestRequest(countries, cacheDirectory, forceDownload);
    if (source.Adapter == "os-ngd-postcodes")
    {
        _ = RequireOption(options, "connection");
        OsPostcodeAdapter.ValidateLicence(
            Environment.GetEnvironmentVariable("OS_DATA_LICENCE_EXPIRES_ON"), DateTime.UtcNow);
    }

    using var httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromMinutes(10)
    };
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/0.1 (+local data ingestion)");
    using var osHttpClient = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromMinutes(20)
    };
    osHttpClient.DefaultRequestHeaders.UserAgent.ParseAdd("PostalCodesIngest/1.0");

    var repository = new SqlServerIngestionRepository(GetConnectionString(options));
    var engine = new IngestionEngine(
        repository,
        [
            new GeoNamesPostalAdapter(httpClient),
            new WikidataPostalAdapter(httpClient),
            new WikipediaPostalTableAdapter(httpClient),
            new DanishPostalAdapter(httpClient),
            new CanadianPostalCsvAdapter(httpClient),
            new SwisstopoPostalAdapter(httpClient),
            new JapanPostAdapter(httpClient),
            new CensusZctaAdapter(httpClient),
            new NamPostAdapter(httpClient),
            new TercetPostalAdapter(httpClient),
            new BosniaWikipediaPostalAdapter(httpClient),
            new FrenchPostalDatasetAdapter(httpClient),
            new OsPostcodeAdapter(osHttpClient),
            new CodePointOpenAdapter(),
            new DoogalPostcodeAdapter(),
            new OnspdAdapter()
        ]);
    var result = await engine.RunAsync(source, request, CancellationToken.None);

    Console.WriteLine($"Run: {result.RunId}");
    Console.WriteLine($"Source: {result.SourceId}");
    Console.WriteLine($"Read: {result.RecordsRead:N0}");
    Console.WriteLine($"Written: {result.RecordsInsertedOrUpdated:N0}");
    Console.WriteLine($"Rejected: {result.RecordsRejected:N0}");
    Console.WriteLine($"Duration: {result.Duration}");
    return 0;
}

static async Task<int> IngestDetailAsync(IReadOnlyDictionary<string, string> options)
{
    var manifestPath = options.TryGetValue("manifest", out var explicitManifest)
        ? explicitManifest
        : FindManifest(
            GetOption(options, "sources", "sources"),
            RequireOption(options, "source"));
    var source = SourceManifestLoader.Load(manifestPath);
    if (source.Adapter is "codepoint-open" or DoogalPostcodeAdapter.Name or OnspdAdapter.Name)
        source.Settings["archive"] = RequireOption(options, "archive");
    if (source.Adapter == MyanmarOsmDetailAdapter.Name
        && options.TryGetValue("archive", out var osmArchive))
    {
        source.Settings["archive"] = osmArchive;
        source.Settings["retrieved-at"] = RequireOption(options, "retrieved-at");
    }
    var countries = GetOption(options, "countries", string.Join(',', source.Countries))
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    var request = new IngestRequest(
        countries,
        GetOption(options, "cache", Path.Combine("cache", "detail", source.Id)),
        GetBooleanOption(options, "force-download"));
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(20) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+detail postcode tier)");
    using var osHttp = new HttpClient(
        new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromMinutes(20)
    };
    var adapters = new ISourceAdapter[]
    {
        new GeoNamesPostalAdapter(http),
        new WikidataPostalAdapter(http),
        new WikipediaPostalTableAdapter(http),
        new CanadianPostalCsvAdapter(http),
        new FrenchPostalDatasetAdapter(http),
        new SwisstopoPostalAdapter(http),
        new JapanPostAdapter(http),
        new CensusZctaAdapter(http),
        new NamPostAdapter(http),
        new TercetPostalAdapter(http),
        new BosniaWikipediaPostalAdapter(http),
        new OsPostcodeAdapter(osHttp),
        new MyanmarOsmDetailAdapter(http),
        new CodePointOpenAdapter(),
        new DoogalPostcodeAdapter(),
        new OnspdAdapter()
    };
    if (!adapters.Any(adapter =>
            adapter.AdapterId.Equals(source.Adapter, StringComparison.OrdinalIgnoreCase)))
        throw new NotSupportedException(
            $"No detail adapter is registered for '{source.Adapter}'.");
    await using var repository =
        new SqlServerDetailIngestionRepository(GetConnectionString(options));
    var result = await new IngestionEngine(repository, adapters)
        .RunAsync(source, request, CancellationToken.None);
    Console.WriteLine(
        $"Detail run: {result.RunId}; source={result.SourceId}; "
        + $"read={result.RecordsRead:N0}; written={result.RecordsInsertedOrUpdated:N0}; "
        + $"rejected={result.RecordsRejected:N0}; duration={result.Duration}");
    return 0;
}

static async Task<int> IngestFrenchReferencesAsync(IReadOnlyDictionary<string, string> options)
{
    using var httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromMinutes(20)
    };
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/0.1 (+French postal and INSEE reference ingestion)");

    var repository = new SqlServerIngestionRepository(GetConnectionString(options));
    var service = new FrenchCommuneIngestionService(httpClient, repository);
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "fr-commune-references")),
        GetBooleanOption(options, "force-download"),
        CancellationToken.None);

    Console.WriteLine($"La Poste rows/communes: {result.LaPosteRows:N0}/{result.LaPosteCommunes:N0}");
    Console.WriteLine($"INSEE COG communes: {result.CogCommunes:N0}");
    Console.WriteLine($"INSEE population rows: {result.PopulationRows:N0}");
    Console.WriteLine($"Merged places written: {result.PlacesWritten:N0}");
    Console.WriteLine($"Official postal associations: {result.PostalAssociations:N0}");
    Console.WriteLine(
        $"Matches: COG={result.CogMatches:N0}, population={result.PopulationMatches:N0}, "
        + $"coordinates={result.CoordinateMatches:N0}");
    return 0;
}

static async Task<int> IngestFrenchAreaCodesAsync(IReadOnlyDictionary<string, string> options)
{
    var service = new FrenchAreaCodeIngestionService(GetConnectionString(options));
    var result = await service.RunAsync(CancellationToken.None);
    Console.WriteLine($"Historical zones: {result.Zones:N0}");
    Console.WriteLine($"Matched observations: {result.MatchedObservations:N0}");
    Console.WriteLine($"Assignments written: {result.AssignmentsWritten:N0}");
    Console.WriteLine($"Multi-zone observations: {result.MultiZoneObservations:N0}");
    return 0;
}

static async Task<int> IngestGermanReferencesAsync(IReadOnlyDictionary<string, string> options)
{
    using var httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromMinutes(20)
    };
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/0.1 (+German municipality reference ingestion)");

    var repository = new SqlServerIngestionRepository(GetConnectionString(options));
    var service = new GermanMunicipalityIngestionService(httpClient, repository);
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "de-municipality-references")),
        GetBooleanOption(options, "force-download"),
        CancellationToken.None);

    Console.WriteLine($"Statistikportal records: {result.StatisticalPortalRecords:N0}");
    Console.WriteLine($"BKG records: {result.BkgRecords:N0}");
    Console.WriteLine($"Municipalities written: {result.PlacesWritten:N0}");
    Console.WriteLine(
        $"Administrative-seat PLZ references: {result.AdministrativeSeatPostalReferences:N0}");
    Console.WriteLine(
        $"Cross-check: missing-portal={result.MissingFromStatisticalPortal:N0}, "
        + $"missing-bkg={result.MissingFromBkg:N0}, "
        + $"population-vintage-mismatches={result.PopulationMismatches:N0}");
    return 0;
}

static async Task<int> IngestGermanAreaCodesAsync(IReadOnlyDictionary<string, string> options)
{
    using var httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromMinutes(20)
    };
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/0.1 (+BNetzA ONB ingestion)");
    var service = new GermanAreaCodeIngestionService(
        httpClient,
        GetConnectionString(options));
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "bnetza-onb")),
        GetBooleanOption(options, "force-download"),
        CancellationToken.None);

    Console.WriteLine($"Source version: {result.SourceVersion}");
    Console.WriteLine($"Active directory area codes: {result.DirectoryAreaCodes:N0}");
    Console.WriteLine($"Boundary area codes: {result.BoundaryAreaCodes:N0}");
    Console.WriteLine($"Definitions written: {result.DefinitionsWritten:N0}");
    Console.WriteLine(
        $"Matched observations: {result.MatchedObservations:N0}; "
        + $"assignments: {result.AssignmentsWritten:N0}; "
        + $"unmatched: {result.UnmatchedObservations:N0}");
    Console.WriteLine(
        $"Cross-check: polygon-codes-missing-directory={result.MissingDirectoryCodes.Count:N0}, "
        + $"active-codes-missing-polygon={result.MissingPolygonCodes.Count:N0}");
    return 0;
}

static async Task<int> IngestIrishTownsAsync(IReadOnlyDictionary<string, string> options)
{
    using var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(20) };
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/0.1 (+CSO town reference ingestion)");
    var service = new IrishTownIngestionService(httpClient, GetConnectionString(options));
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "ie-cso-towns-2022")),
        GetBooleanOption(options, "force-download"),
        CancellationToken.None);
    Console.WriteLine($"Source version: {result.SourceVersion}");
    Console.WriteLine($"Towns written: {result.PlacesWritten:N0}/{result.Towns:N0}; with population: {result.TownsWithPopulation:N0}");
    Console.WriteLine($"GeoNames point matches: {result.PointMatches:N0}; matched observations: {result.MatchedObservations:N0}/{result.PostalObservations:N0}");
    Console.WriteLine("Matches identify a representative point within a CSO town, not a routing-area boundary or population.");
    return 0;
}

static async Task<int> IngestIrishAreaCodesAsync(IReadOnlyDictionary<string, string> options)
{
    var service = new IrishAreaCodeIngestionService(GetConnectionString(options));
    var result = await service.RunAsync(CancellationToken.None);
    Console.WriteLine($"Geographic area codes: {result.Definitions:N0}");
    Console.WriteLine(
        $"Routing-key observations: {result.Observations:N0}; matched: {result.Matched:N0}; "
        + $"unmatched: {result.Unmatched:N0}; ambiguous: {result.Ambiguous:N0}");
    Console.WriteLine("Matches are low-confidence place evidence, not routing-key or telephone boundaries.");
    return 0;
}

static async Task<int> IngestIrishWikipediaAsync(IReadOnlyDictionary<string, string> options)
{
    using var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (Ireland routing-area research; local operator)");
    var service = new IrishWikipediaIngestionService(httpClient, GetConnectionString(options));
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "ie-wikipedia-routing-areas")),
        GetBooleanOption(options, "force-download"),
        CancellationToken.None);
    Console.WriteLine($"Routing towns: {result.Towns:N0}; routing keys: {result.RoutingKeys:N0}; articles: {result.Articles:N0}");
    Console.WriteLine($"Telephone infoboxes: found={result.TelephoneFields:N0}, missing={result.MissingFields:N0}, unsupported={result.UnsupportedFields:N0}");
    Console.WriteLine($"New assignments: {result.Assignments:N0}; ambiguous observations: {result.AmbiguousObservations:N0}; conflicts with existing assignments: {result.ConflictingExistingObservations:N0}");
    Console.WriteLine($"GeoNames routing keys absent from the list: {result.MissingRoutingKeys:N0}");
    Console.WriteLine($"Municipalities: {result.Municipalities:N0}; Eircode infoboxes: {result.EircodeFields:N0}");
    Console.WriteLine($"Ranked cities: {result.CityCandidates:N0}; observations: {result.RankedObservations:N0}; with follow-ups: {result.ObservationsWithFollowUps:N0}");
    Console.WriteLine($"Unique county matches (>90%): {result.CountyMatches:N0}; Wikipedia town populations: {result.WikipediaPopulations:N0}");
    Console.WriteLine($"Snapshot SHA-256: {result.SnapshotSha256}");
    Console.WriteLine("Town and phone matches do not establish routing-area or telephone boundaries.");
    return 0;
}

static async Task<int> IngestUkAreaCodesAsync(IReadOnlyDictionary<string, string> options)
{
    using var httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (operator-licensed UK telephone directory ingestion)");
    var service = new UkTelephoneIngestionService(httpClient, GetConnectionString(options));
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "uk-telephone-directories")),
        GetBooleanOption(options, "force-download"),
        GetBooleanOption(options, "licensed-sources-confirmed"),
        CancellationToken.None);
    Console.WriteLine($"Run: {result.RunId}; snapshot: {result.Snapshot}");
    Console.WriteLine($"Pages: {result.Pages:N0}; source-specific definitions: {result.Definitions:N0}; entries: {result.Entries:N0}; centres: {result.Centres:N0}");
    Console.WriteLine($"Estimates: {result.Assignments:N0}/{result.Observations:N0}; unassigned: {result.Observations - result.Assignments:N0}");
    Console.WriteLine($"Ambiguous (<5 km lead): {result.Ambiguous:N0}; distant (>30 km): {result.Distant:N0}");
    Console.WriteLine("All matches are low-confidence nearest-town estimates, not verified telephone coverage.");
    return 0;
}

static async Task<int> IngestDanishHistoricAreaCodesAsync(
    IReadOnlyDictionary<string, string> options)
{
    var service = new DanishHistoricAreaCodeService(GetConnectionString(options));
    var result = await service.RunAsync(CancellationToken.None);
    Console.WriteLine(
        $"Historic definitions: {result.Definitions:N0}; "
        + $"rough postcode assignments: {result.Assignments:N0}");
    return 0;
}

static async Task<int> IngestNanpaAreaCodesAsync(IReadOnlyDictionary<string, string> options)
{
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+NANPA numbering plan)");
    var service = new NanpaIngestionService(http, GetConnectionString(options));
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "nanpa")),
        GetBooleanOption(options, "force-download"),
        CancellationToken.None);
    Console.WriteLine(
        $"Run: {result.RunId}; definitions: {result.Definitions:N0}; "
        + $"country-wide postcode assignments: {result.Assignments:N0}");
    return 0;
}

static async Task<int> IngestGeoNamesPlacesAsync(IReadOnlyDictionary<string, string> options)
{
    var countries = RequireOption(options, "countries")
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(20) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+GeoNames place population reference)");
    var service = new GeoNamesPlaceIngestionService(http, GetConnectionString(options));
    var result = await service.RunAsync(
        countries,
        GetOption(options, "cache", Path.Combine("cache", "geonames-places")),
        GetBooleanOption(options, "force-download"),
        CancellationToken.None);
    Console.WriteLine(
        $"Run: {result.RunId}; read: {result.RecordsRead:N0}; "
        + $"written: {result.RecordsWritten:N0}");
    return 0;
}

static async Task<int> IngestGeoNamesGlobalAsync(IReadOnlyDictionary<string, string> options)
{
    var requested = GetOption(options, "countries", string.Empty)
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Select(country => country.ToUpperInvariant())
        .ToHashSet(StringComparer.OrdinalIgnoreCase);
    var maximum = long.TryParse(
        GetOption(options, "max-records", "50000"),
        out var parsedMaximum)
        && parsedMaximum > 0
            ? parsedMaximum
            : throw new ArgumentException("--max-records must be a positive integer.");
    var cache = GetOption(
        options, "cache", Path.Combine("cache", "geonames-global-baseline"));
    var report = GetOption(
        options, "report", Path.Combine(
            "artifacts", "geonames-global-ingest-report.csv"));
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+global GeoNames baseline split ingestion)");
    var service = new GeoNamesGlobalBaselineService(
        http, GetConnectionString(options));
    var scans = await service.RunAsync(
        requested,
        maximum,
        cache,
        report,
        GetBooleanOption(options, "force-download"),
        CancellationToken.None);
    await service.FinalizeAsync(scans, CancellationToken.None);
    Console.WriteLine(
        $"Scanned: {scans.Count:N0}; ingested: {scans.Count(scan => scan.Status == "Ingested"):N0}; "
        + $"over limit: {scans.Count(scan => scan.Status == "OverLimit"):N0}; "
        + $"empty: {scans.Count(scan => scan.Status == "EmptyArchive"):N0}; "
        + $"failed: {scans.Count(scan => scan.Status == "Failed"):N0}");
    Console.WriteLine($"Report: {Path.GetFullPath(report)}");
    return 0;
}

static async Task<int> IngestEurostatLauAsync(
    IReadOnlyDictionary<string, string> options)
{
    var countries = RequireOption(options, "countries")
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(20) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+Eurostat LAU municipality references)");
    foreach (var country in countries)
    {
        var service = new EurostatLauIngestionService(
            http,
            GetConnectionString(options));
        var result = await service.RunAsync(
            country,
            GetOption(options, "cache", Path.Combine("cache", "eurostat-lau")),
            GetBooleanOption(options, "force-download"),
            CancellationToken.None);
        Console.WriteLine(
            $"{country.ToUpperInvariant()}: LAU read={result.Read:N0}; "
            + $"written={result.Written:N0}");
    }
    return 0;
}

static async Task<int> IngestLibPhoneGeocodingAsync(
    IReadOnlyDictionary<string, string> options)
{
    var country = RequireOption(options, "country").ToUpperInvariant();
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+libphonenumber geocoding reference)");
    var service = new LibPhoneGeocodingIngestionService(
        http, GetConnectionString(options));
    var result = await service.RunAsync(
        country,
        GetOption(options, "cache", Path.Combine("cache", "libphonenumber")),
        CancellationToken.None);
    Console.WriteLine(
        $"{country}: calling code={result.CallingCode ?? "unavailable"}; "
        + $"definitions={result.Definitions:N0}; assignments={result.Assignments:N0}");
    return 0;
}

static async Task<int> IngestGeoBoundariesStateAsync(
    IReadOnlyDictionary<string, string> options)
{
    var country = RequireOption(options, "country").ToUpperInvariant();
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+geoBoundaries ADM1 StateIso resolution)");
    var service = new GeoBoundariesStateIngestionService(
        http, GetConnectionString(options));
    var result = await service.RunAsync(
        country,
        GetOption(options, "cache", Path.Combine("cache", "geoboundaries")),
        CancellationToken.None);
    Console.WriteLine(
        $"{country}: boundaries={result.Boundaries:N0}; "
        + $"postcode StateIso resolutions={result.Resolutions:N0}");
    return 0;
}

static async Task<int> IngestArgentinaIgnStateAsync(
    IReadOnlyDictionary<string, string> options)
{
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+IGN Argentina province StateIso resolution)");
    var service = new IgnArgentinaStateIngestionService(http, GetConnectionString(options));
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "ign-argentina")),
        CancellationToken.None);
    Console.WriteLine(
        $"AR: boundaries={result.Boundaries:N0}; postcode StateIso resolutions={result.Resolutions:N0}");
    return 0;
}

static async Task<int> IngestUsAreaCodeGeolocationAsync(
    IReadOnlyDictionary<string, string> options)
{
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+US area-code geolocation)");
    var service = new UsAreaCodeGeolocationService(
        http, GetConnectionString(options));
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "us-area-codes")),
        CancellationToken.None);
    Console.WriteLine(
        $"Cities: {result.Cities:N0}; area-code definitions: {result.Definitions:N0}; "
        + $"postcode assignments: {result.Assignments:N0}");
    return 0;
}

static async Task<int> IngestCanadianAreaCodesAsync(
    IReadOnlyDictionary<string, string> options)
{
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+Canadian area-code geolocation)");
    var service = new CanadianAreaCodeService(
        http, GetConnectionString(options));
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "ca-area-codes")),
        CancellationToken.None);
    Console.WriteLine(
        $"Cities: {result.Cities:N0}; area-code definitions: {result.Definitions:N0}; "
        + $"postcode assignments: {result.Assignments:N0}");
    return 0;
}

static async Task<int> IngestStatCanBoundariesAsync(
    IReadOnlyDictionary<string, string> options)
{
    var service = new StatCanBoundaryIngestionService(
        GetConnectionString(options));
    var result = await service.RunAsync(
        GetOption(options, "directory", Path.Combine(
            "cache", "statcan-boundaries")),
        GetBooleanOption(options, "spatial-only"),
        CancellationToken.None);
    Console.WriteLine(
        $"Statistics Canada boundaries read: {result.Read:N0}; "
        + $"written: {result.Written:N0}");
    return 0;
}

static async Task<int> ImproveGlobalQualityAsync(IReadOnlyDictionary<string, string> options)
{
    var countries = GetOption(options, "countries", string.Empty)
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .ToHashSet(StringComparer.OrdinalIgnoreCase);
    var googleMaximumCalls = int.TryParse(
        GetOption(options, "google-max-calls", "0"), out var parsed)
        ? parsed
        : throw new ArgumentException("--google-max-calls must be an integer.");
    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (+global postal quality improvement)");
    var service = new GlobalQualityImprovementService(
        http, GetConnectionString(options));
    var runs = await service.RunAsync(
        countries,
        googleMaximumCalls,
        GetBooleanOption(options, "skip-wikidata"),
        CancellationToken.None);
    foreach (var run in runs)
    {
        Console.WriteLine(
            $"{run.CountryIso}: {run.Status}; wikidata={run.WikidataResolutions:N0}; "
            + $"google candidates={run.GoogleCandidates:N0}; "
            + $"google resolved={run.GoogleResolutions:N0}");
    }
    Console.WriteLine(
        $"Completed: {runs.Count:N0}; failures="
        + $"{runs.Count(run => !run.Status.StartsWith("Completed", StringComparison.Ordinal)):N0}; "
        + $"Google hard cap={GlobalQualityImprovementService.GoogleCallBudget:N0}.");
    return runs.Any(run =>
        !run.Status.StartsWith("Completed", StringComparison.Ordinal)) ? 1 : 0;
}

static async Task<int> RegisterCountryDatabasesAsync(
    IReadOnlyDictionary<string, string> options)
{
    var countries = RequireOption(options, "countries")
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    var router = new SqlServerCountryDatabaseRouter(GetConnectionString(options));
    foreach (var country in countries)
    {
        await router.EnsureCountryDatabaseAsync(
            country, CancellationToken.None);
    }
    await router.RebuildGlobalViewAsync(CancellationToken.None);
    Console.WriteLine($"Registered {countries.Length:N0} country databases.");
    return 0;
}

static async Task<int> ImportReviewedLocalitiesAsync(
    IReadOnlyDictionary<string, string> options)
{
    await ReviewedLocalityImporter.ImportAsync(
        GetConnectionString(options), RequireOption(options, "file"), CancellationToken.None);
    return 0;
}

static async Task<int> ImportReviewedExclusionsAsync(
    IReadOnlyDictionary<string, string> options)
{
    await ReviewedObservationExclusionImporter.ImportAsync(
        GetConnectionString(options), RequireOption(options, "file"), CancellationToken.None);
    return 0;
}

static async Task<int> IngestGbLocalGeoNamesAsync(IReadOnlyDictionary<string, string> options)
{
    await new LocalGbGeoNamesIngestionService(GetConnectionString(options)).RunAsync(
        RequireOption(options, "file"), CancellationToken.None);
    return 0;
}

static async Task<int> IngestGbWikipediaAsync(IReadOnlyDictionary<string, string> options)
{
    using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
    client.DefaultRequestHeaders.UserAgent.ParseAdd("PostalCodesIngest/1.0 (Wikipedia locality references)");
    await new GbWikipediaIngestionService(client, GetConnectionString(options)).RunAsync(
        GetOption(options, "cache", Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PostalCodes", "gb-wikipedia-cache")),
        options.GetValueOrDefault("reuse-cache"), CancellationToken.None);
    return 0;
}

static async Task<int> RankCitiesAsync(IReadOnlyDictionary<string, string> options)
{
    var countries = RequireOption(options, "countries")
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    var service = new SqlServerCityRankingService(GetConnectionString(options));
    foreach (var country in countries)
    {
        var result = await service.RankCountryAsync(country, CancellationToken.None);
        Console.WriteLine(
            $"{result.CountryIso}: ranked={result.ObservationsRanked:N0}, "
            + $"candidates={result.CandidatesWritten:N0}, "
            + $"without-candidates={result.ObservationsWithoutPlaces:N0}");
    }

    return 0;
}

static async Task<int> ResolveGbRoyalMailCitiesAsync(IReadOnlyDictionary<string, string> options)
{
    int? limit = null;
    if (options.TryGetValue("limit", out var limitValue))
    {
        limit = int.TryParse(limitValue, out var parsed)
            ? parsed
            : throw new ArgumentException("The --limit option must be an integer.");
    }
    using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
    client.DefaultRequestHeaders.UserAgent.ParseAdd(
        "PostalCodesIngest/1.0 (Royal Mail postcode-city verification)");
    var service = new RoyalMailCityCorrectionService(
        new RoyalMailPostcodeClient(client),
        GetConnectionString(options));
    var result = await service.RunAsync(
        limit,
        GetBooleanOption(options, "royal-mail-terms-confirmed"),
        options.GetValueOrDefault("loqate-key"),
        GetBooleanOption(options, "retry-failed"),
        CancellationToken.None);
    Console.WriteLine(
        $"Candidates: {result.Candidates:N0}; corrected: {result.Corrected:N0}; "
        + $"not found or inconsistent: {result.NotFound:N0}");
    Console.WriteLine(
        "Processed all selected unresolved candidates.");
    return 0;
}

static async Task<int> ResolveGbGoogleCitiesAsync(IReadOnlyDictionary<string, string> options)
{
    if (!GetBooleanOption(options, "google-storage-terms-confirmed"))
    {
        throw new InvalidOperationException(
            "Confirm your Google agreement permits storing city names with --google-storage-terms-confirmed.");
    }

    int? limit = null;
    if (options.TryGetValue("limit", out var limitValue))
    {
        limit = int.TryParse(limitValue, out var parsed)
            ? parsed
            : throw new ArgumentException("The --limit option must be an integer.");
    }

    var apiKey = OperatingSystem.IsWindows()
        ? Environment.GetEnvironmentVariable("GOOGLE_GEOCODING_API_KEY", EnvironmentVariableTarget.User)
        : Environment.GetEnvironmentVariable("GOOGLE_GEOCODING_API_KEY");
    if (string.IsNullOrWhiteSpace(apiKey))
    {
        throw new InvalidOperationException(
            "Set GOOGLE_GEOCODING_API_KEY in the Windows user environment before running this command.");
    }

    using var httpClient = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(30)
    };
    var service = new GoogleGeocodingCityCorrectionService(
        new GoogleGeocodingClient(httpClient, apiKey), GetConnectionString(options));
    var result = await service.RunAsync(limit, CancellationToken.None);
    Console.WriteLine(
        $"Candidates: {result.Candidates:N0}; corrected: {result.Corrected:N0}; "
        + $"not found or inconsistent: {result.NotFound:N0}");
    return 0;
}

static async Task<int> ResolveGbDoogalCitiesAsync(IReadOnlyDictionary<string, string> options)
{
    int? limit = null;
    if (options.TryGetValue("limit", out var value))
        limit = int.TryParse(value, out var parsed) ? parsed : throw new ArgumentException("The --limit option must be an integer.");
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd("PostalCodesIngest/1.0 (postcode reference)");
    var service = new DoogalCityCorrectionService(new DoogalPostcodeClient(http), GetConnectionString(options));
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "doogal-postcodes", "pages")),
        GetBooleanOption(options, "force-download"), limit, CancellationToken.None);
    Console.WriteLine($"Candidates: {result.Candidates:N0}; corrected: {result.Corrected:N0}; unresolved: {result.NotFound:N0}");
    return 0;
}

static async Task<int> IngestGbDoogalAsync(IReadOnlyDictionary<string, string> options)
{
    var service = new DoogalPostcodeIngestionService(GetConnectionString(options));
    await service.RunAsync(
        GetOption(options, "archive", Path.Combine("cache", "doogal-postcodes", "postcodes.zip")),
        CancellationToken.None);
    return 0;
}

static async Task<int> IngestPostalCodesNetAsync(IReadOnlyDictionary<string, string> options)
{
    var country = GetOption(options, "country", "DE").ToUpperInvariant();
    var slug = country == "DE"
        ? GetOption(options, "country-slug", "germany")
        : RequireOption(options, "country-slug");
    int? limit = null;
    if (options.TryGetValue("limit", out var limitValue))
    {
        limit = int.TryParse(limitValue, out var parsed)
            ? parsed
            : throw new ArgumentException("The --limit option must be an integer.");
    }
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd("PostalCodesIngest/1.0 (postal-code municipality reference)");
    var service = new PostalCodesNetIngestionService(
        new PostalCodesNetClient(http), GetConnectionString(options));
    var started = DateTimeOffset.UtcNow;
    var result = await service.RunAsync(
        country, slug, GetOption(options, "cache", Path.Combine("cache", "postal-codes-net", country)),
        GetBooleanOption(options, "force-download"), limit, CancellationToken.None);
    Console.WriteLine(
        $"Candidates: {result.Candidates:N0}; matched: {result.Matched:N0}; unmatched: {result.Unmatched:N0}; "
        + $"duration: {DateTimeOffset.UtcNow - started}");
    return 0;
}

static async Task<int> ResolveDePlzCitiesAsync(IReadOnlyDictionary<string, string> options)
{
    int? limit = null;
    if (options.TryGetValue("limit", out var limitValue))
    {
        limit = int.TryParse(limitValue, out var parsed)
            ? parsed
            : throw new ArgumentException("The --limit option must be an integer.");
    }
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd("PostalCodesIngest/1.0 (German postcode Ort reference)");
    var service = new PlzPostleitzahlCityCorrectionService(
        new PlzPostleitzahlClient(http), GetConnectionString(options));
    var started = DateTimeOffset.UtcNow;
    var result = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "plz-postleitzahlsuche")),
        GetBooleanOption(options, "force-download"), limit, CancellationToken.None);
    Console.WriteLine(
        $"Candidates: {result.Candidates:N0}; corrected: {result.Corrected:N0}; unmatched: {result.Unmatched:N0}; "
        + $"duration: {DateTimeOffset.UtcNow - started}");
    return 0;
}

static async Task<int> IngestWikipediaEnclavesAsync(IReadOnlyDictionary<string, string> options)
{
    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    http.DefaultRequestHeaders.UserAgent.ParseAdd("PostalCodesIngest/1.0 (Wikipedia enclave reference)");
    var service = new WikipediaEnclaveIngestionService(
        new WikipediaEnclaveClient(http), GetConnectionString(options));
    var started = DateTimeOffset.UtcNow;
    var matched = await service.RunAsync(
        GetOption(options, "cache", Path.Combine("cache", "wikipedia-enclaves")),
        GetBooleanOption(options, "force-download"), CancellationToken.None);
    Console.WriteLine($"Wikipedia enclaves matched: {matched}; duration: {DateTimeOffset.UtcNow - started}");
    return 0;
}

static string FindManifest(string directory, string sourceId)
{
    var manifests = SourceManifestLoader.LoadDirectory(directory);
    if (!manifests.TryGetValue(sourceId, out var source))
    {
        throw new ArgumentException(
            $"Unknown source '{sourceId}'. Available: {string.Join(", ", manifests.Keys)}");
    }

    return Directory.EnumerateFiles(directory, "*.y*ml", SearchOption.AllDirectories)
        .First(path => SourceManifestLoader.Load(path).Id.Equals(
            source.Id, StringComparison.OrdinalIgnoreCase));
}

static string GetConnectionString(IReadOnlyDictionary<string, string> options)
{
    return GetOption(
        options,
        "connection",
        Environment.GetEnvironmentVariable("POSTALCODES_CONNECTION_STRING")
            ?? "Server=.\\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;");
}

static Dictionary<string, string> ParseOptions(string[] arguments)
{
    var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    for (var index = 0; index < arguments.Length; index++)
    {
        var argument = arguments[index];
        if (!argument.StartsWith("--", StringComparison.Ordinal))
        {
            throw new ArgumentException($"Expected --option but found '{argument}'.");
        }

        var separator = argument.IndexOf('=', StringComparison.Ordinal);
        if (separator > 0)
        {
            options[argument[2..separator]] = argument[(separator + 1)..];
            continue;
        }

        var name = argument[2..];
        if (index + 1 < arguments.Length && !arguments[index + 1].StartsWith("--", StringComparison.Ordinal))
        {
            options[name] = arguments[++index];
        }
        else
        {
            options[name] = bool.TrueString;
        }
    }

    return options;
}

static string RequireOption(IReadOnlyDictionary<string, string> options, string name)
{
    return options.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value)
        ? value
        : throw new ArgumentException($"The --{name} option is required.");
}

static string GetOption(
    IReadOnlyDictionary<string, string> options,
    string name,
    string fallback)
{
    return options.TryGetValue(name, out var value) ? value : fallback;
}

static bool GetBooleanOption(IReadOnlyDictionary<string, string> options, string name)
{
    return options.TryGetValue(name, out var value)
        && bool.TryParse(value, out var parsed)
        && parsed;
}

static void PrintHelp()
{
    var name = Assembly.GetEntryAssembly()?.GetName().Name ?? "PostalCodes.Cli";
    Console.WriteLine(
        $"""
         {name}

         Commands:
           migrate [--connection <connection-string>]
           scan-wikipedia-articles --output <directory> [--countries AR,NG]
               [--connection <connection-string>]
           discover-wikipedia-localities --output <directory> [--countries FR,JP]
               [--connection <connection-string>]
           list-sources [--sources <directory>]
           probe-source (--source <id> | --manifest <path>) [--countries US,DE]
               [--limit <record-count>] [--cache <directory>] [--force-download]
               [--archive <local-source-zip>]
           validate-manifest --manifest <path>
           run (--source <id> | --manifest <path>) [--countries US,DE]
               [--connection <connection-string>] [--cache <directory>]
               [--force-download] [--archive <local-source-zip>]
           run-detail (--source <id> | --manifest <path>) [--countries US,DE]
               [--connection <country-database-connection-string>]
               [--cache <directory>] [--force-download] [--archive <local-source-zip>]
               [--retrieved-at <round-trip-timestamp-for-archived-myanmar-osm-json>]
           ingest-fr-references [--connection <connection-string>]
               [--cache <directory>] [--force-download]
           ingest-fr-area-codes [--connection <connection-string>]
           ingest-de-references [--connection <connection-string>]
               [--cache <directory>] [--force-download]
           ingest-de-area-codes [--connection <connection-string>]
               [--cache <directory>] [--force-download]
           ingest-ie-towns [--connection <connection-string>]
               [--cache <directory>] [--force-download]
           ingest-ie-area-codes [--connection <connection-string>]
           ingest-ie-wikipedia [--connection <connection-string>]
               [--cache <directory>] [--force-download]
           ingest-uk-area-codes --licensed-sources-confirmed
               [--connection <connection-string>] [--cache <directory>] [--force-download]
           ingest-dk-historic-area-codes [--connection <connection-string>]
           ingest-nanpa-area-codes [--connection <connection-string>]
               [--cache <directory>] [--force-download]
           ingest-geonames-places --countries US,DE [--connection <connection-string>]
               [--cache <directory>] [--force-download]
           ingest-geonames-global [--countries US,DE] [--max-records 50000]
               [--connection <connection-string>] [--cache <directory>]
               [--report <csv-path>] [--force-download]
           ingest-eurostat-lau --countries DE,DK
               [--connection <country-database-connection-string>]
               [--cache <directory>] [--force-download]
           ingest-libphone-geocoding --country DE
               [--connection <country-database-connection-string>]
               [--cache <directory>]
           ingest-geoboundaries-state --country DE
               [--connection <country-database-connection-string>]
               [--cache <directory>]
           ingest-argentina-ign-state
               [--connection <Argentina-database-connection-string>]
               [--cache <directory>]
           ingest-us-area-code-geolocation
               [--connection <country-database-connection-string>]
               [--cache <directory>]
           ingest-ca-area-code-geolocation
               [--connection <country-database-connection-string>]
               [--cache <directory>]
           ingest-statcan-boundaries [--directory <extracted-boundaries-directory>]
               [--spatial-only]
               [--connection <country-database-connection-string>]
           improve-global-quality [--countries US,CA] [--google-max-calls 12000]
               [--skip-wikidata] [--connection <connection-string>]
           register-country-databases --countries US,CA
               [--connection <control-database-connection-string>]
           import-reviewed-localities --file <reviewed-localities.json>
               [--connection <control-database-connection-string>]
           import-reviewed-exclusions --file <reviewed-observation-exclusions.json>
               [--connection <control-database-connection-string>]
           ingest-gb-wikipedia [--connection <connection-string>]
               [--cache <directory>] [--reuse-cache <existing-Wikipedia-cache>]
           ingest-gb-local-geonames --file <licensed-local-GB-full-file>
               [--connection <connection-string>]
           ingest-postal-codes-net [--country DE] [--country-slug germany]
               [--limit <postcode-count>] [--cache <directory>] [--force-download]
               [--connection <connection-string>]
           rank-cities --countries US,DE [--connection <connection-string>]
           resolve-gb-royalmail-cities --royal-mail-terms-confirmed
               [--limit <candidate-count>] [--retry-failed]
               [--loqate-key <official-page-key>]
               [--connection <connection-string>]
           resolve-gb-google-cities --google-storage-terms-confirmed
               [--limit <candidate-count>]
               [--connection <connection-string>]
           resolve-gb-doogal-cities [--limit <candidate-count>] [--cache <directory>]
               [--force-download] [--connection <connection-string>]
           ingest-gb-doogal [--archive <zip-path>] [--connection <connection-string>]
           resolve-de-plz-cities [--limit <postcode-count>]
               [--cache <directory>] [--force-download] [--connection <connection-string>]
           ingest-wikipedia-enclaves [--cache <directory>] [--force-download]
               [--connection <connection-string>]

         The connection string may be supplied through POSTALCODES_CONNECTION_STRING.
         Google credentials: GOOGLE_GEOCODING_API_KEY in the Windows user environment.
         Default: Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;
         """);
}
