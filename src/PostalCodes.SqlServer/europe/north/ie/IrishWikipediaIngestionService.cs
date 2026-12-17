using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class IrishWikipediaIngestionService(HttpClient httpClient, string connectionString)
{
    public const string ListUrl = "https://en.wikipedia.org/wiki/List_of_Eircode_routing_areas_in_Ireland";
    public const string MunicipalityListUrl = "https://en.wikipedia.org/wiki/List_of_cities,_boroughs_and_towns_in_the_Republic_of_Ireland";
    public const string CountyIsoUrl = "https://en.wikipedia.org/wiki/ISO_3166-2:IE";
    private const string SourceId = "ie-wikipedia-routing-areas";
    private const string DefinitionVersion = "infobox-current";
    private static readonly IReadOnlyDictionary<string, string> PrimaryTownOverrides =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["F94"] = "Donegal"
        };
    private static readonly (string Key, string Town, string Url, bool RequireAddress)[] ContactSources =
    [
        ("A45", "Oldtown", "https://www.oldtownns.ie/contact-us/", true),
        ("F35", "Ballyhaunis", "https://www.garda.ie/en/contact-us/station-directory/ballyhaunis.html", true),
        ("P14", "Crookstown", "https://www.garda.ie/en/contact-us/station-directory/crookstown.html", true),
        ("P32", "Donoughmore", "https://www.garda.ie/en/contact-us/station-directory/stuake.html", true),
        ("P67", "Mitchelstown", "https://www.garda.ie/en/contact-us/station-directory/mitchelstown.html", true),
        ("T34", "Whitechurch", "https://whitechurchns.ie/contact-us/", false),
        ("T56", "Watergrasshill", "https://www.garda.ie/en/contact-us/station-directory/watergrasshill.html", true),
        ("W34", "Monasterevin", "https://www.garda.ie/en/contact-us/station-directory/monasterevin.html", true)
    ];

    public async Task<IrishWikipediaIngestionResult> RunAsync(
        string? cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetFullPath(cacheDirectory ?? Path.Combine("cache", SourceId));
        Directory.CreateDirectory(directory);
        var listPage = await ReadPageAsync(new Uri(ListUrl), directory, forceDownload, cancellationToken);
        var towns = IrishWikipediaParser.ParseRoutingTowns(listPage.Html).ToList();
        var keyCount = towns.Select(x => x.RoutingKey).Distinct(StringComparer.Ordinal).Count();
        if (keyCount < 100)
        {
            throw new InvalidDataException($"Wikipedia routing list contains only {keyCount} distinct keys.");
        }

        var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        var observations = await ReadObservationsAsync(connection, cancellationToken);
        if (observations.Count == 0)
            throw new InvalidOperationException("No GeoNames Irish routing keys found; ingest IE postal data first.");
        var knownKeys = observations.Values.Select(observation => observation.RoutingKey).ToHashSet(StringComparer.Ordinal);
        if (!knownKeys.SetEquals(towns.Select(town => town.RoutingKey)))
            throw new InvalidDataException("Wikipedia and ingested Irish routing-key sets differ; no data was written.");
        var municipalityPage = await ReadPageAsync(new Uri(MunicipalityListUrl), directory, forceDownload, cancellationToken);
        var municipalities = IrishWikipediaParser.ParseMunicipalities(municipalityPage.Html);
        var countyPage = await ReadPageAsync(new Uri(CountyIsoUrl), directory, forceDownload, cancellationToken);
        var countyCodes = IrishWikipediaParser.ParseCountyIsoCodes(countyPage.Html);
        if (countyCodes.Count != 26) throw new InvalidDataException("Expected 26 traditional Irish counties.");
        var articles = new Dictionary<string, WikipediaPage>(StringComparer.Ordinal);
        var fields = new Dictionary<string, IrishTelephoneField>(StringComparer.Ordinal);
        var eircodeFields = new Dictionary<string, IrishEircodeField>(StringComparer.Ordinal);
        var metadata = new Dictionary<string, IrishTownMetadata>(StringComparer.Ordinal);
        foreach (var articleUrl in towns.Select(town => town.ArticleUrl)
            .Concat(municipalities.Select(town => town.ArticleUrl)).Distinct(StringComparer.Ordinal))
        {
            var uri = new UriBuilder(articleUrl) { Fragment = "" }.Uri;
            var key = uri.AbsoluteUri;
            if (articles.ContainsKey(key))
            {
                continue;
            }

            var page = await ReadPageAsync(uri, directory, forceDownload, cancellationToken);
            articles.Add(key, page);
            fields.Add(key, IrishWikipediaParser.ParseTelephoneField(page.Html));
            eircodeFields.Add(key, IrishWikipediaParser.ParseEircodeField(page.Html, knownKeys));
            metadata.Add(key, IrishWikipediaParser.ParseTownMetadata(page.Html, countyCodes));
            if (metadata[key].PopulationStatus == "found-table-infobox-conflict")
                Console.WriteLine($"Wikipedia population conflict at {key}: dated parish table retained; raw infobox evidence preserved.");
        }
        foreach (var town in municipalities)
            foreach (var routingKey in eircodeFields[town.ArticleUrl].RoutingKeys)
                if (!towns.Any(existing => existing.RoutingKey == routingKey && existing.ArticleUrl == town.ArticleUrl))
                    towns.Add(new(routingKey, town.Name, town.County, town.ArticleUrl));
        towns = towns.DistinctBy(town => (town.RoutingKey, town.Town, town.PostCounty)).ToList();
        var contacts = new Dictionary<(string Key, string Town), (IrishTelephoneField Field, string Evidence)>();
        foreach (var source in ContactSources)
        {
            var page = await ReadPageAsync(new Uri(source.Url), directory, forceDownload, cancellationToken);
            var field = IrishWikipediaParser.ParseTownContact(page.Html, source.Town, source.RequireAddress ? source.Key : null);
            if (field.Status != "found")
                Console.WriteLine($"Telephone contact evidence unavailable: {source.Town}, status={field.Status}, source={source.Url}");
            contacts.Add((source.Key, source.Town), (field, JsonSerializer.Serialize(new
            {
                source.Url, source.Town, RoutingKey = source.Key, field.Raw, field.Codes, field.Status,
                AddressRoutingKeyRequired = source.RequireAddress,
                page.Sha256, page.RetrievedAtUtc, Method = "town-contact-prefix-estimate",
                Coverage = "town-addressed organization contact, not a telephone-area boundary"
            })));
        }

        var found = fields.Values.Count(x => x.Status == "found");
        if (found * 4 < fields.Count)
        {
            throw new InvalidDataException(
                $"Only {found} of {fields.Count} Wikipedia articles have recognized telephone fields; no data was written.");
        }

        var csoTowns = await ReadCsoTownsAsync(connection, cancellationToken);
        var snapshotInput = "ie-town-metadata-v3\n" + listPage.Sha256 + "\n" + municipalityPage.Sha256 + "\n" + countyPage.Sha256 + "\n"
            + JsonSerializer.Serialize(contacts.OrderBy(contact => contact.Key.Key).Select(contact => contact.Value.Evidence)) + "\n"
            + JsonSerializer.Serialize(csoTowns) + "\n" + string.Join("\n", articles
            .OrderBy(x => x.Key, StringComparer.Ordinal)
            .Select(x => $"{x.Key}|{x.Value.Sha256}"));
        var snapshotHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(snapshotInput)));
        var records = towns.Select(town =>
        {
            var key = new UriBuilder(town.ArticleUrl) { Fragment = "" }.Uri.AbsoluteUri;
            var field = fields[key];
            var page = articles[key];
            var townMetadata = metadata[key];
            var municipality = municipalities.FirstOrDefault(entry => entry.ArticleUrl == key);
            var allCountyCodes = townMetadata.CountyCodes
                .Concat(IrishWikipediaParser.FindCountyCodes(town.PostCounty, countyCodes))
                .Concat(IrishWikipediaParser.FindCountyCodes(municipality?.County, countyCodes))
                .Concat(IrishWikipediaParser.FindCountyCodes(municipality?.OtherCounties, countyCodes))
                .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
            var countyEvidence = JsonSerializer.Serialize(new
            {
                town.PostCounty, townMetadata.CountyRaw,
                CoreCounty = municipality?.County, OtherCounties = municipality?.OtherCounties,
                CountyIsoUrl, CountyIsoSha256 = countyPage.Sha256,
                MunicipalityListUrl, MunicipalityListSha256 = municipalityPage.Sha256
            });
            contacts.TryGetValue((town.RoutingKey, town.Town), out var contact);
            return new RoutingTownRecord(
                town.RoutingKey, town.Town, town.PostCounty, town.ArticleUrl,
                field.Raw, JsonSerializer.Serialize(field.Codes), field.Status,
                snapshotHash, listPage.Sha256, listPage.RetrievedAtUtc,
                page.Sha256, page.RetrievedAtUtc,
                eircodeFields[key].Raw, eircodeFields[key].Status,
                JsonSerializer.Serialize(eircodeFields[key].RoutingKeys),
                MunicipalityListUrl, municipalityPage.Sha256,
                municipality is not null, townMetadata.Population, townMetadata.PopulationYear,
                townMetadata.PopulationGeography, townMetadata.PopulationStatus, townMetadata.PopulationEvidence,
                JsonSerializer.Serialize(allCountyCodes), countyEvidence,
                JsonSerializer.Serialize(contact.Field?.Codes ?? []), contact.Evidence);
        }).ToArray();
        if (records.Any(x => x.Town.Length > 200 || x.PostCounty.Length > 200
            || x.ArticleUrl.Length > 2048 || x.TelephoneRaw?.Length > 500
            || x.TelephoneCodesJson.Length > 500 || x.EircodeRaw?.Length > 500
            || x.EircodeMatchesJson.Length > 500))
        {
            throw new InvalidDataException("A Wikipedia routing-town value exceeds the database column size.");
        }

        var townsByKey = records.ToLookup(x => x.RoutingKey, StringComparer.Ordinal);
        var placeByArticle = towns.DistinctBy(town => town.ArticleUrl).ToDictionary(town => town.ArticleUrl, town =>
        {
            var municipality = municipalities.FirstOrDefault(entry => entry.ArticleUrl == town.ArticleUrl);
            var name = municipality?.Name ?? town.Town;
            var aliases = (municipality?.Aliases ?? []).Append(name).Append(town.Town)
                .Select(IrishWikipediaParser.NormalizeCsoTownName).ToHashSet(StringComparer.Ordinal);
            var matches = csoTowns.Where(place => aliases.Contains(IrishWikipediaParser.NormalizeCsoTownName(place.Name))).ToArray();
            var match = matches.Length == 1 ? matches[0] : null;
            var wiki = metadata[town.ArticleUrl];
            return new WikipediaPlace(match is null ? "wikipedia-ie-town" : "CSO-linked-wikipedia",
                match?.StatKey ?? Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(town.ArticleUrl))),
                name, GeographicMatcher.NormalizePlaceName(name), match?.Population ?? wiki.Population,
                match?.Population is not null ? match.PopulationYear : wiki.PopulationYear,
                match?.Population is not null ? match.PopulationGeography : wiki.PopulationGeography, town.ArticleUrl);
        }, StringComparer.Ordinal);
        var places = placeByArticle.Values.DistinctBy(place => (place.StatisticalSystem, place.StatKey)).ToArray();
        var candidates = new List<WikipediaCityCandidate>();
        var primaryCountyByRoutingKey = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var observation in observations.Values)
        {
            var references = townsByKey[observation.RoutingKey].Select(town =>
            {
                var place = placeByArticle[town.ArticleUrl];
                var canonical = places.Single(candidate => candidate.StatisticalSystem == place.StatisticalSystem && candidate.StatKey == place.StatKey);
                var infoboxMatched = eircodeFields[town.ArticleUrl].RoutingKeys.Contains(observation.RoutingKey);
                var municipality = municipalities.FirstOrDefault(entry => entry.ArticleUrl == town.ArticleUrl);
                var metadataForTown = metadata[town.ArticleUrl];
                var primaryCountyIso = GetPrimaryCountyIso(
                    municipality?.County, metadataForTown.CountyRaw, town.PostCounty, countyCodes);
                var isPrimaryTown = PrimaryTownOverrides.TryGetValue(observation.RoutingKey, out var primaryTown)
                    && town.Town.Equals(primaryTown, StringComparison.OrdinalIgnoreCase);
                var evidence = JsonSerializer.Serialize(new
                {
                    RoutingKey = observation.RoutingKey, Town = town.Town, town.ArticleUrl,
                    RoutingListUrl = ListUrl, MunicipalityListUrl, town.MunicipalityListSha256,
                    town.IsMunicipalityListed, town.EircodeRaw, town.EircodeStatus, InfoboxMatched = infoboxMatched,
                    PrimaryTownOverride = isPrimaryTown, PrimaryCountyIso = primaryCountyIso,
                    town.SnapshotSha256, town.ArticleSha256, town.ArticleRetrievedAtUtc,
                    CsoStatKey = place.StatisticalSystem == "CSO-linked-wikipedia" ? place.StatKey : null,
                    place.PopulationYear, place.PopulationGeography,
                    WikipediaMetadata = metadataForTown,
                    CsoPlace = csoTowns.SingleOrDefault(cso => place.StatisticalSystem == "CSO-linked-wikipedia" && cso.StatKey == place.StatKey)
                });
                return new IrishCityReference(place.StatisticalSystem, place.StatKey, canonical.Name, place.Population,
                    infoboxMatched, evidence, isPrimaryTown, primaryCountyIso);
            });
            var ranked = IrishCityRanker.Rank(observation.City, references);
            primaryCountyByRoutingKey[observation.RoutingKey] = ranked
                .Select(candidate => candidate.Place.PrimaryCountyIso)
                .FirstOrDefault(countyIso => countyIso is not null);
            candidates.AddRange(ranked.Select(candidate =>
                new WikipediaCityCandidate(observation.ObservationId, candidate.Place.StatisticalSystem,
                    candidate.Place.StatKey, candidate.Rank, candidate.Score, candidate.Confidence, candidate.Place.Evidence)));
        }
        var routingCounties = records.GroupBy(town => town.RoutingKey).Select(group =>
        {
            var decision = IrishCountyMatcher.Decide(group.Select(town => new IrishTownCounty(town.ArticleUrl,
                JsonSerializer.Deserialize<string[]>(town.TownCountyCodesJson)
                    ?? throw new InvalidDataException("Invalid town county list."))),
                primaryCountyByRoutingKey.GetValueOrDefault(group.Key));
            return new RoutingCountyRecord(group.Key, decision.CountyIso, decision.TotalTowns, decision.CountyTowns,
                decision.Status, snapshotHash, JsonSerializer.Serialize(group.Select(town => new
                {
                    town.Town, town.ArticleUrl, town.TownCountyCodesJson, town.CountyEvidence,
                    PrimaryPlaceCountyIso = primaryCountyByRoutingKey.GetValueOrDefault(group.Key)
                })));
        }).ToArray();
        var assignments = new List<WikipediaAssignment>();
        var ambiguous = 0;
        var conflictingExisting = 0;
        foreach (var observation in observations.Values)
        {
            var related = townsByKey[observation.RoutingKey].ToArray();
            PrimaryTownOverrides.TryGetValue(observation.RoutingKey, out var primaryTown);
            var primaryTownCodes = primaryTown is null
                ? []
                : related.Where(town => town.Town.Equals(primaryTown, StringComparison.OrdinalIgnoreCase))
                    .SelectMany(town =>
                        (JsonSerializer.Deserialize<string[]>(town.TelephoneCodesJson)
                            ?? throw new InvalidDataException("Invalid telephone code list."))
                        .Concat(JsonSerializer.Deserialize<string[]>(town.TelephoneSupplementCodesJson)
                            ?? throw new InvalidDataException("Invalid supplemental telephone code list.")))
                    .ToArray();
            var decision = IrishWikipediaAreaMatcher.Decide(related.SelectMany(x =>
                    JsonSerializer.Deserialize<string[]>(x.TelephoneCodesJson)
                    ?? throw new InvalidDataException("Invalid telephone code list.")).Concat(related.SelectMany(x =>
                    JsonSerializer.Deserialize<string[]>(x.TelephoneSupplementCodesJson)
                    ?? throw new InvalidDataException("Invalid supplemental telephone code list."))),
                observation.ExistingCodes, primaryTownCodes);
            if (decision.Status == "ambiguous")
            {
                ambiguous++;
                continue;
            }

            if (decision.Status == "existing-conflict")
            {
                conflictingExisting++;
                continue;
            }

            if (decision.AreaCode is null)
            {
                continue;
            }

            var sourceEvidence = string.Join("; ", related
                .Where(x => x.TelephoneStatus == "found")
                .Select(x => $"{x.Town}: {x.TelephoneRaw} ({x.ArticleUrl})")
                .Concat(related.Where(x => x.TelephoneSupplementEvidence is not null).Select(x => x.TelephoneSupplementEvidence)));
            var evidence = primaryTown is null
                ? sourceEvidence
                : $"Primary town override {primaryTown} selected area code {decision.AreaCode}; {sourceEvidence}";
            var contactMatched = related.Any(town => (JsonSerializer.Deserialize<string[]>(town.TelephoneSupplementCodesJson)
                ?? throw new InvalidDataException("Invalid supplemental telephone code list.")).Contains(decision.AreaCode));
            assignments.Add(new WikipediaAssignment(observation.ObservationId, decision.AreaCode, evidence,
                contactMatched ? "town-contact-prefix-estimate" : "wikipedia-routing-town-infobox"));
        }

        await WriteAsync(connection, records, assignments, places, candidates, routingCounties, snapshotHash, cancellationToken);
        return new IrishWikipediaIngestionResult(
            towns.Count, keyCount, articles.Count, found,
            fields.Values.Count(x => x.Status == "missing"),
            fields.Values.Count(x => x.Status == "unsupported"),
            assignments.Count, ambiguous, conflictingExisting,
            observations.Values.Count(x => !townsByKey.Contains(x.RoutingKey)),
            snapshotHash, municipalities.Count, eircodeFields.Values.Count(field => field.Status == "found"),
            candidates.Count, candidates.Count(candidate => candidate.Rank == 1),
            candidates.GroupBy(candidate => candidate.ObservationId).Count(group => group.Count() > 1),
            routingCounties.Count(county => county.CountyIso is not null),
            metadata.Values.Count(town => town.Population is not null));
    }

    private static string? GetPrimaryCountyIso(
        string? municipalityCoreCounty,
        string? articleCounty,
        string? routingListCounty,
        IReadOnlyDictionary<string, string> countyCodes)
    {
        foreach (var evidence in new[] { municipalityCoreCounty, articleCounty, routingListCounty })
        {
            var codes = IrishWikipediaParser.FindCountyCodes(evidence, countyCodes)
                .Where(code => code.StartsWith("IE-", StringComparison.Ordinal))
                .Distinct(StringComparer.Ordinal)
                .ToArray();
            if (codes.Length == 1)
            {
                return codes[0];
            }
        }

        return null;
    }

    private static async Task<IReadOnlyList<CsoTown>> ReadCsoTownsAsync(SqlConnection connection, CancellationToken cancellationToken)
    {
        await using var command = new SqlCommand(
            """
            SELECT StatKey, [Name], Population, PopulationYear, PopulationGeography, SourceVersion
            FROM (
                SELECT *, ROW_NUMBER() OVER (PARTITION BY StatKey ORDER BY RetrievedAtUtc DESC, StatisticalPlaceId DESC) AS Latest
                FROM stats.StatisticalPlace WHERE CountryIso = N'IE' AND SourceId = N'ie-cso-towns-2022'
            ) AS places WHERE Latest = 1 ORDER BY StatKey;
            """, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var places = new List<CsoTown>();
        while (await reader.ReadAsync(cancellationToken))
            places.Add(new(reader.GetString(0), reader.GetString(1), reader.IsDBNull(2) ? null : reader.GetInt64(2),
                reader.IsDBNull(3) ? null : reader.GetInt32(3), reader.IsDBNull(4) ? null : reader.GetString(4), reader.GetString(5)));
        return places;
    }

    private static async Task<Dictionary<long, Observation>> ReadObservationsAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        var observations = new Dictionary<long, Observation>();
        await using var command = new SqlCommand(
            """
            SELECT o.ObservationId, o.PostalCodeNormalized, d.AreaCode, o.City
            FROM geo.PostalCodeObservation AS o
            LEFT JOIN telephony.PostalAreaCodeAssignment AS a ON a.ObservationId = o.ObservationId
            LEFT JOIN telephony.AreaCodeDefinition AS d
                ON d.AreaCodeDefinitionId = a.AreaCodeDefinitionId
               AND d.SourceId <> @SourceId
            WHERE o.CountryIso = N'IE'
              AND o.SourceId IN (N'geonames-postal', N'geonames-global-baseline')
              AND LEN(o.PostalCodeNormalized) = 3;
            """,
            connection);
        command.Parameters.AddWithValue("@SourceId", SourceId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var id = reader.GetInt64(0);
            if (!observations.TryGetValue(id, out var observation))
            {
                observation = new Observation(id, reader.GetString(1), new HashSet<string>(StringComparer.Ordinal),
                    reader.IsDBNull(3) ? null : reader.GetString(3));
                observations.Add(id, observation);
            }

            if (!reader.IsDBNull(2))
            {
                observation.ExistingCodes.Add(reader.GetString(2));
            }
        }

        return observations;
    }

    private static async Task WriteAsync(
        SqlConnection connection,
        IReadOnlyCollection<RoutingTownRecord> towns,
        IReadOnlyCollection<WikipediaAssignment> assignments,
        IReadOnlyCollection<WikipediaPlace> places,
        IReadOnlyCollection<WikipediaCityCandidate> candidates,
        IReadOnlyCollection<RoutingCountyRecord> routingCounties,
        string snapshotHash,
        CancellationToken cancellationToken)
    {
        var codes = assignments.Select(x => x.AreaCode).Distinct(StringComparer.Ordinal)
            .Select(code => new { AreaCode = code, Name = $"{IrishTelephoneAreas.PlacesByCode[code][0]} numbering area" });
        await using var command = new SqlCommand(
            """
            SET XACT_ABORT ON;
            SET NOCOUNT ON;
            BEGIN TRY
                BEGIN TRANSACTION;
                MERGE ingest.DataSource AS target
                USING (SELECT @SourceId AS SourceId) AS source
                  ON target.SourceId = source.SourceId
                WHEN MATCHED THEN UPDATE SET
                    [Name] = N'Irish Wikipedia routing towns, ranked cities and cited telephone contacts',
                    Provider = N'Wikipedia contributors; cited public organization directories',
                    [Url] = @ListUrl, Documentation = @ListUrl,
                    License = N'Wikipedia CC BY-SA 4.0; CSO CC BY 4.0; organization contact terms vary',
                    Attribution = N'Wikipedia contributors; CSO/Tailte Eireann; cited Garda and school directories',
                    Priority = 40, UpdatedAtUtc = SYSUTCDATETIME()
                WHEN NOT MATCHED THEN INSERT
                    (SourceId, [Name], Provider, [Url], Documentation, License, Attribution, Priority)
                VALUES
                    (@SourceId, N'Irish Wikipedia routing towns, ranked cities and cited telephone contacts',
                     N'Wikipedia contributors; cited public organization directories', @ListUrl, @ListUrl,
                     N'Wikipedia CC BY-SA 4.0; CSO CC BY 4.0; organization contact terms vary',
                     N'Wikipedia contributors; CSO/Tailte Eireann; cited Garda and school directories', 40);

                MERGE geo.IrishWikipediaRoutingTown AS target
                USING OPENJSON(@Towns)
                    WITH (RoutingKey nvarchar(3), Town nvarchar(200), PostCounty nvarchar(200),
                          ArticleUrl nvarchar(2048), TelephoneRaw nvarchar(500),
                          TelephoneCodesJson nvarchar(500), TelephoneStatus nvarchar(20),
                          SnapshotSha256 char(64), ListSha256 char(64),
                          ListRetrievedAtUtc datetimeoffset(7), ArticleSha256 char(64),
                          ArticleRetrievedAtUtc datetimeoffset(7), EircodeRaw nvarchar(500),
                          EircodeStatus nvarchar(40), EircodeMatchesJson nvarchar(500),
                          MunicipalityListUrl nvarchar(2048), MunicipalityListSha256 char(64),
                          IsMunicipalityListed bit, WikipediaPopulation bigint,
                          WikipediaPopulationYear int, WikipediaPopulationGeography nvarchar(100),
                          WikipediaPopulationStatus nvarchar(40), WikipediaPopulationEvidence nvarchar(max),
                          TownCountyCodesJson nvarchar(500), CountyEvidence nvarchar(max),
                          TelephoneSupplementCodesJson nvarchar(500), TelephoneSupplementEvidence nvarchar(max)) AS source
                  ON target.RoutingKey = source.RoutingKey AND target.Town = source.Town
                 AND target.PostCounty = source.PostCounty
                WHEN MATCHED THEN UPDATE SET
                    ArticleUrl = source.ArticleUrl, TelephoneRaw = source.TelephoneRaw,
                    TelephoneCodesJson = source.TelephoneCodesJson, TelephoneStatus = source.TelephoneStatus,
                    SnapshotSha256 = source.SnapshotSha256, ListSha256 = source.ListSha256,
                    ListRetrievedAtUtc = source.ListRetrievedAtUtc, ArticleSha256 = source.ArticleSha256,
                    ArticleRetrievedAtUtc = source.ArticleRetrievedAtUtc,
                    EircodeRaw = source.EircodeRaw, EircodeStatus = source.EircodeStatus,
                    EircodeMatchesJson = source.EircodeMatchesJson,
                    MunicipalityListUrl = source.MunicipalityListUrl,
                    MunicipalityListSha256 = source.MunicipalityListSha256,
                    IsMunicipalityListed = source.IsMunicipalityListed,
                    WikipediaPopulation = source.WikipediaPopulation,
                    WikipediaPopulationYear = source.WikipediaPopulationYear,
                    WikipediaPopulationGeography = source.WikipediaPopulationGeography,
                    WikipediaPopulationStatus = source.WikipediaPopulationStatus,
                    WikipediaPopulationEvidence = source.WikipediaPopulationEvidence,
                    TownCountyCodesJson = source.TownCountyCodesJson, CountyEvidence = source.CountyEvidence,
                    TelephoneSupplementCodesJson = source.TelephoneSupplementCodesJson,
                    TelephoneSupplementEvidence = source.TelephoneSupplementEvidence
                WHEN NOT MATCHED BY TARGET THEN INSERT
                    (RoutingKey, Town, PostCounty, ArticleUrl, TelephoneRaw, TelephoneCodesJson,
                     TelephoneStatus, SnapshotSha256, ListSha256, ListRetrievedAtUtc,
                     ArticleSha256, ArticleRetrievedAtUtc, EircodeRaw, EircodeStatus, EircodeMatchesJson,
                     MunicipalityListUrl, MunicipalityListSha256, IsMunicipalityListed,
                     WikipediaPopulation, WikipediaPopulationYear, WikipediaPopulationGeography,
                     WikipediaPopulationStatus, WikipediaPopulationEvidence, TownCountyCodesJson, CountyEvidence,
                     TelephoneSupplementCodesJson, TelephoneSupplementEvidence)
                VALUES
                    (source.RoutingKey, source.Town, source.PostCounty, source.ArticleUrl,
                     source.TelephoneRaw, source.TelephoneCodesJson, source.TelephoneStatus,
                     source.SnapshotSha256, source.ListSha256, source.ListRetrievedAtUtc,
                     source.ArticleSha256, source.ArticleRetrievedAtUtc,
                     source.EircodeRaw, source.EircodeStatus, source.EircodeMatchesJson,
                     source.MunicipalityListUrl, source.MunicipalityListSha256, source.IsMunicipalityListed,
                     source.WikipediaPopulation, source.WikipediaPopulationYear, source.WikipediaPopulationGeography,
                     source.WikipediaPopulationStatus, source.WikipediaPopulationEvidence,
                     source.TownCountyCodesJson, source.CountyEvidence,
                     source.TelephoneSupplementCodesJson, source.TelephoneSupplementEvidence)
                WHEN NOT MATCHED BY SOURCE THEN DELETE;

                DELETE FROM geo.IrishWikipediaRoutingCounty;
                INSERT geo.IrishWikipediaRoutingCounty
                    (RoutingKey,CountyIso,TotalTowns,CountyTowns,Status,SnapshotSha256,Evidence)
                SELECT RoutingKey,CountyIso,TotalTowns,CountyTowns,Status,SnapshotSha256,Evidence
                FROM OPENJSON(@RoutingCounties) WITH (
                    RoutingKey nvarchar(3),CountyIso nvarchar(20),TotalTowns int,CountyTowns int,
                    Status nvarchar(40),SnapshotSha256 char(64),Evidence nvarchar(max));
                IF @@ROWCOUNT <> @RoutingCountyCount
                    THROW 50000, 'Irish routing-county count mismatch.', 1;

                IF EXISTS (
                    SELECT 1 FROM geo.PostalCityCandidate AS c
                    JOIN geo.PostalCodeObservation AS o ON o.ObservationId = c.ObservationId
                    WHERE o.CountryIso = N'IE'
                      AND o.SourceId IN (N'geonames-postal', N'geonames-global-baseline')
                      AND c.MatchMethod <> N'wikipedia-ie-explicit-town-reference'
                )
                    THROW 50000, 'Existing Irish city candidates require an explicit merge decision.', 1;

                MERGE stats.StatisticalPlace AS target
                USING OPENJSON(@Places) WITH (
                    StatisticalSystem nvarchar(40), StatKey nvarchar(100), [Name] nvarchar(200),
                    NormalizedName nvarchar(200), Population bigint, PopulationYear int,
                    PopulationGeography nvarchar(100), SourceUrl nvarchar(2048)
                ) AS source
                  ON target.SourceId = @SourceId AND target.SourceVersion = @SnapshotHash
                 AND target.StatisticalSystem = source.StatisticalSystem AND target.StatKey = source.StatKey
                WHEN MATCHED THEN UPDATE SET [Name] = source.[Name], NormalizedName = source.NormalizedName,
                    Population = source.Population, PopulationYear = source.PopulationYear,
                    PopulationGeography = source.PopulationGeography, SourceUrl = source.SourceUrl,
                    RetrievedAtUtc = @RetrievedAtUtc
                WHEN NOT MATCHED THEN INSERT (SourceId, StatisticalSystem, StatKey, SourceVersion,
                    CountryIso, [Name], NormalizedName, Population, PopulationYear, PopulationGeography,
                    RetrievedAtUtc, SourceUrl)
                VALUES (@SourceId, source.StatisticalSystem, source.StatKey, @SnapshotHash, N'IE',
                    source.[Name], source.NormalizedName, source.Population, source.PopulationYear,
                    source.PopulationGeography, @RetrievedAtUtc, source.SourceUrl);

                DELETE c FROM geo.PostalCityCandidate AS c
                JOIN geo.PostalCodeObservation AS o ON o.ObservationId = c.ObservationId
                WHERE o.CountryIso = N'IE' AND c.MatchMethod = N'wikipedia-ie-explicit-town-reference';

                INSERT geo.PostalCityCandidate (ObservationId, StatisticalPlaceId, MatchMethod, Confidence,
                    MatchScore, CandidateRank, IsPrimary, Evidence)
                SELECT c.ObservationId, p.StatisticalPlaceId, N'wikipedia-ie-explicit-town-reference',
                    c.Confidence, c.Score, c.[Rank], CASE WHEN c.[Rank] = 1 THEN 1 ELSE 0 END, c.Evidence
                FROM OPENJSON(@Candidates) WITH (ObservationId bigint, StatisticalSystem nvarchar(40),
                    StatKey nvarchar(100), [Rank] int, Score decimal(9,4), Confidence nvarchar(20),
                    Evidence nvarchar(max)) AS c
                JOIN stats.StatisticalPlace AS p ON p.SourceId = @SourceId AND p.SourceVersion = @SnapshotHash
                    AND p.StatisticalSystem = c.StatisticalSystem AND p.StatKey = c.StatKey;
                IF @@ROWCOUNT <> @CandidateCount
                    THROW 50000, 'Wikipedia Irish city candidate count mismatch.', 1;

                DELETE reference FROM stats.StatisticalPlacePostalCode AS reference
                WHERE reference.SourceId = @SourceId AND reference.Relationship = N'wikipedia-town-routing-reference';
                INSERT stats.StatisticalPlacePostalCode (StatisticalPlaceId, PostalCode, PostalCodeNormalized,
                    Relationship, SourceId, SourceVersion)
                SELECT DISTINCT c.StatisticalPlaceId, o.PostalCodeNormalized, o.PostalCodeNormalized,
                    N'wikipedia-town-routing-reference', @SourceId, @SnapshotHash
                FROM geo.PostalCityCandidate AS c
                JOIN geo.PostalCodeObservation AS o ON o.ObservationId = c.ObservationId
                WHERE o.CountryIso = N'IE' AND c.MatchMethod = N'wikipedia-ie-explicit-town-reference';

                MERGE telephony.AreaCodeDefinition AS target
                USING OPENJSON(@Codes) WITH (AreaCode nvarchar(20), [Name] nvarchar(200)) AS source
                  ON target.SourceId = @SourceId AND target.SourceVersion = @DefinitionVersion
                 AND target.CountryIso = N'IE' AND target.CountryCallingCode = N'+353'
                 AND target.AreaCode = source.AreaCode
                WHEN MATCHED THEN UPDATE SET
                    AreaCodeName = source.[Name], IsGeographic = 1, IsOverlay = 0,
                    SourceUrl = @ListUrl, RetrievedAtUtc = @RetrievedAtUtc
                WHEN NOT MATCHED THEN INSERT
                    (SourceId, SourceVersion, CountryIso, CountryCallingCode,
                     AreaCode, AreaCodeName, IsGeographic, IsOverlay, SourceUrl, RetrievedAtUtc)
                VALUES
                    (@SourceId, @DefinitionVersion, N'IE', N'+353',
                     source.AreaCode, source.[Name], 1, 0, @ListUrl, @RetrievedAtUtc);

                DELETE assignment
                FROM telephony.PostalAreaCodeAssignment AS assignment
                INNER JOIN telephony.AreaCodeDefinition AS definition
                    ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
                WHERE definition.SourceId = @SourceId AND definition.CountryIso = N'IE';

                INSERT telephony.PostalAreaCodeAssignment
                    (ObservationId, AreaCodeDefinitionId, Method, Confidence,
                     MatchScore, CandidateRank, IsPrimary, OverlapPercent, Evidence)
                SELECT candidate.ObservationId, definition.AreaCodeDefinitionId,
                       candidate.Method, N'low', 7, 1, 1, NULL,
                       candidate.Evidence
                FROM OPENJSON(@Assignments)
                    WITH (ObservationId bigint, AreaCode nvarchar(20), Evidence nvarchar(max), Method nvarchar(80)) AS candidate
                INNER JOIN telephony.AreaCodeDefinition AS definition
                    ON definition.SourceId = @SourceId
                   AND definition.SourceVersion = @DefinitionVersion
                   AND definition.CountryIso = N'IE'
                   AND definition.CountryCallingCode = N'+353'
                   AND definition.AreaCode = candidate.AreaCode;
                IF @@ROWCOUNT <> @AssignmentCount
                    THROW 50000, 'Wikipedia area-code assignment count mismatch.', 1;
                COMMIT TRANSACTION;
            END TRY
            BEGIN CATCH
                IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                THROW;
            END CATCH;
            """,
            connection) { CommandTimeout = 300 };
        command.Parameters.AddWithValue("@SourceId", SourceId);
        command.Parameters.AddWithValue("@DefinitionVersion", DefinitionVersion);
        command.Parameters.AddWithValue("@ListUrl", ListUrl);
        command.Parameters.AddWithValue("@RetrievedAtUtc", DateTimeOffset.UtcNow);
        command.Parameters.AddWithValue("@AssignmentCount", assignments.Count);
        command.Parameters.AddWithValue("@CandidateCount", candidates.Count);
        command.Parameters.AddWithValue("@RoutingCountyCount", routingCounties.Count);
        command.Parameters.AddWithValue("@SnapshotHash", snapshotHash);
        command.Parameters.Add("@Places", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(places);
        command.Parameters.Add("@Candidates", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(candidates);
        command.Parameters.Add("@RoutingCounties", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(routingCounties);
        command.Parameters.Add("@Towns", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(towns);
        command.Parameters.Add("@Codes", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(codes);
        command.Parameters.Add("@Assignments", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(assignments);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task<WikipediaPage> ReadPageAsync(
        Uri uri,
        string directory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var fileName = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(uri.AbsoluteUri))) + ".html";
        var path = Path.Combine(directory, fileName);
        if (forceDownload || !File.Exists(path) || File.GetLastWriteTimeUtc(path) <= DateTime.UtcNow.AddDays(-7))
        {
            await Task.Delay(TimeSpan.FromSeconds(1), cancellationToken);
            using var response = await httpClient.GetAsync(uri, cancellationToken);
            response.EnsureSuccessStatusCode();
            var finalUri = response.RequestMessage?.RequestUri;
            if (finalUri is null || finalUri.Scheme != Uri.UriSchemeHttps
                || !finalUri.IsDefaultPort
                || !finalUri.Host.Equals(uri.Host, StringComparison.OrdinalIgnoreCase)
                || uri.Host.Equals("en.wikipedia.org", StringComparison.OrdinalIgnoreCase)
                    && !finalUri.AbsolutePath.StartsWith("/wiki/", StringComparison.Ordinal))
            {
                throw new InvalidDataException($"Unexpected source redirect for {uri}.");
            }

            var html = await response.Content.ReadAsStringAsync(cancellationToken);
            var temporaryPath = path + ".partial";
            try
            {
                await File.WriteAllTextAsync(temporaryPath, html, cancellationToken);
                File.Move(temporaryPath, path, true);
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

        var content = await File.ReadAllTextAsync(path, cancellationToken);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
        return new WikipediaPage(content, hash, new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero));
    }

    private sealed record WikipediaPage(string Html, string Sha256, DateTimeOffset RetrievedAtUtc);
    private sealed record Observation(long ObservationId, string RoutingKey, HashSet<string> ExistingCodes, string? City);
    private sealed record CsoTown(string StatKey, string Name, long? Population, int? PopulationYear,
        string? PopulationGeography, string SourceVersion);
    private sealed record WikipediaPlace(string StatisticalSystem, string StatKey, string Name, string NormalizedName,
        long? Population, int? PopulationYear, string? PopulationGeography, string SourceUrl);
    private sealed record WikipediaCityCandidate(long ObservationId, string StatisticalSystem, string StatKey,
        int Rank, decimal Score, string Confidence, string Evidence);
    private sealed record WikipediaAssignment(long ObservationId, string AreaCode, string Evidence, string Method);
    private sealed record RoutingCountyRecord(string RoutingKey, string? CountyIso, int TotalTowns, int CountyTowns,
        string Status, string SnapshotSha256, string Evidence);
    private sealed record RoutingTownRecord(
        string RoutingKey, string Town, string PostCounty, string ArticleUrl,
        string? TelephoneRaw, string TelephoneCodesJson, string TelephoneStatus,
        string SnapshotSha256, string ListSha256, DateTimeOffset ListRetrievedAtUtc,
        string ArticleSha256, DateTimeOffset ArticleRetrievedAtUtc,
        string? EircodeRaw, string EircodeStatus, string EircodeMatchesJson,
        string MunicipalityListUrl, string MunicipalityListSha256, bool IsMunicipalityListed,
        long? WikipediaPopulation, int? WikipediaPopulationYear, string? WikipediaPopulationGeography,
        string WikipediaPopulationStatus, string WikipediaPopulationEvidence, string TownCountyCodesJson, string CountyEvidence,
        string TelephoneSupplementCodesJson, string? TelephoneSupplementEvidence);
}

public sealed record IrishWikipediaIngestionResult(
    int Towns, int RoutingKeys, int Articles, int TelephoneFields,
    int MissingFields, int UnsupportedFields, int Assignments,
    int AmbiguousObservations, int ConflictingExistingObservations,
    int MissingRoutingKeys, string SnapshotSha256, int Municipalities, int EircodeFields,
    int CityCandidates, int RankedObservations, int ObservationsWithFollowUps, int CountyMatches, int WikipediaPopulations);
