using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace PostalCodes.SqlServer;

/// <summary>Discovers multilingual Wikipedia evidence for existing locality candidates.</summary>
public sealed class WikipediaLocalityDiscoveryScanner(HttpClient httpClient, string connectionString)
{
    private const int DiscoveryVersion = 5;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly WikipediaArticleReviewScanner articles = new(httpClient, connectionString);

    public async Task ScanAsync(
        string outputDirectory, IReadOnlyCollection<string> countries, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(outputDirectory);
        var builder = new SqlConnectionStringBuilder(connectionString) { InitialCatalog = "master" };
        var databases = new List<string>();
        await using (var connection = new SqlConnection(builder.ConnectionString))
        {
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(
                "SELECT name FROM sys.databases WHERE name LIKE N'PostalCodes[_][A-Z][A-Z]' ORDER BY name",
                connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var name = reader.GetString(0);
                if (countries.Count == 0 || countries.Contains(name[^2..], StringComparer.OrdinalIgnoreCase))
                    databases.Add(name);
            }
        }
        var missing = countries.Where(country => !databases.Any(
            database => database.EndsWith("_" + country, StringComparison.OrdinalIgnoreCase))).ToArray();
        if (missing.Length > 0)
            throw new InvalidOperationException("Country databases not found: " + string.Join(", ", missing));
        if (databases.Count == 0)
            throw new InvalidOperationException("No country databases were found.");

        var failures = new List<string>();
        foreach (var database in databases)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var country = database[^2..];
            try
            {
                var languages = LanguagesForCountry(country);
                var directory = Path.Combine(outputDirectory, country);
                Directory.CreateDirectory(directory);
                var batches = new List<string>();
                await WriteManifestAsync(directory, country, languages, 0, batches, false, cancellationToken);
                builder.InitialCatalog = database;
                var candidates = await ReadCandidatesAsync(builder.ConnectionString, country, cancellationToken);
                await WriteManifestAsync(directory, country, languages, candidates.Count, batches, false, cancellationToken);
                foreach (var group in candidates.GroupBy(item => item.Kind)
                    .OrderBy(group => group.Key == "QID" ? 0 : 1).ThenBy(group => group.Key))
                {
                    var entries = group.GroupBy(item => item.Identifier)
                        .OrderBy(item => item.Key, StringComparer.Ordinal)
                        .Select(item => new CandidateGroup(item.Key, item.ToArray())).ToArray();
                    foreach (var batch in entries.Chunk(50))
                    {
                        var input = JsonSerializer.Serialize(
                            new { version = DiscoveryVersion, country, kind = group.Key, languages, batch }, JsonOptions);
                        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input)))[..24];
                        var filename = $"{group.Key}-{hash}.jsonl";
                        batches.Add(filename);
                        var destination = Path.Combine(directory, filename);
                        if (File.Exists(destination))
                        {
                            ValidateBatch(destination, hash);
                            continue;
                        }
                        await WriteBatchAsync(destination, country, group.Key, batch, languages, hash, cancellationToken);
                        Console.WriteLine($"{country}: completed {batches.Count} batches");
                    }
                }
                await WriteManifestAsync(directory, country, languages, candidates.Count, batches, true, cancellationToken);
                Console.WriteLine($"{country}: {candidates.Count} candidate associations in {batches.Count} batches");
            }
            catch (Exception exception) when (exception is HttpRequestException or SqlException
                or IOException or JsonException or InvalidOperationException
                || exception is OperationCanceledException && !cancellationToken.IsCancellationRequested)
            {
                failures.Add(country);
                Console.Error.WriteLine($"{country}: discovery failed: {exception.Message}");
            }
        }
        if (failures.Count > 0)
            throw new InvalidOperationException("Wikipedia discovery failed for: " + string.Join(", ", failures));
    }

    private static async Task WriteManifestAsync(string directory, string country, string[] languages,
        int candidateCount, List<string> batches, bool complete, CancellationToken cancellationToken)
    {
        var manifest = new
        {
            country, version = DiscoveryVersion, generatedAtUtc = DateTimeOffset.UtcNow, complete, languages,
            localeNote = "System locale hints, not a list of official languages.",
            candidateAssociations = candidateCount, batches,
            scope = "Wikipedia and Wikidata observation URLs and primary GeoNames or French INSEE statistical candidates",
            attribution = "Wikipedia contributors; https://en.wikipedia.org/wiki/Wikipedia:Reusing_Wikipedia_content",
            reviewOnly = true
        };
        var manifestPath = Path.Combine(directory, "manifest.json");
        var temporary = manifestPath + "." + Guid.NewGuid().ToString("N") + ".partial";
        try
        {
            await File.WriteAllTextAsync(temporary, JsonSerializer.Serialize(manifest, JsonOptions),
                new UTF8Encoding(false), cancellationToken);
            File.Move(temporary, manifestPath, true);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    private static async Task<List<Candidate>> ReadCandidatesAsync(
        string connectionString, string country, CancellationToken cancellationToken)
    {
        var candidates = new List<Candidate>();
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            SELECT o.ObservationId, o.SourceId, o.SourceUrl, o.PostalCode, o.City, o.StateIso,
                   o.Latitude, o.Longitude, p.SourceId, p.StatKey, p.Name,
                   c.MatchMethod, c.Confidence, o.StatKey, o.Population, o.AreaCode,
                   p.Population, p.PopulationYear, p.PopulationGeography
            FROM geo.PostalCodeObservation o
            LEFT JOIN geo.PostalCityCandidate c ON c.ObservationId = o.ObservationId AND c.IsPrimary = 1
            LEFT JOIN stats.StatisticalPlace p ON p.StatisticalPlaceId = c.StatisticalPlaceId
            WHERE o.CountryIso = @country
              AND (o.SourceUrl LIKE N'%wikidata.org/entity/Q%'
                   OR o.SourceUrl LIKE N'https://%.wikipedia.org/wiki/%'
                   OR p.SourceId IN (N'geonames-places', N'fr-commune-references'))
            ORDER BY o.ObservationId, p.SourceId, p.StatKey;
            """, connection) { CommandTimeout = 300 };
        command.Parameters.Add("@country", SqlDbType.Char, 2).Value = country;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var sourceUrl = reader.IsDBNull(2) ? null : reader.GetString(2);
            var observation = new Observation(
                reader.GetInt64(0), reader.GetString(1), sourceUrl, reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4),
                reader.IsDBNull(5) ? null : reader.GetString(5),
                reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                reader.IsDBNull(7) ? null : reader.GetDecimal(7),
                reader.IsDBNull(8) ? null : reader.GetString(8),
                reader.IsDBNull(9) ? null : reader.GetString(9),
                reader.IsDBNull(10) ? null : reader.GetString(10),
                reader.IsDBNull(11) ? null : reader.GetString(11),
                reader.IsDBNull(12) ? null : reader.GetString(12),
                reader.IsDBNull(13) ? null : reader.GetString(13),
                reader.IsDBNull(14) ? null : reader.GetInt64(14),
                reader.IsDBNull(15) ? null : reader.GetString(15),
                reader.IsDBNull(16) ? null : reader.GetInt64(16),
                reader.IsDBNull(17) ? null : reader.GetInt32(17),
                reader.IsDBNull(18) ? null : reader.GetString(18));
            if (TryEntityId(sourceUrl, out var entity))
                candidates.Add(new Candidate("QID", entity, observation));
            else if (TryWikipediaUrl(sourceUrl, out var language))
                candidates.Add(new Candidate("WIKI-" + language.ToUpperInvariant(), sourceUrl!, observation));
            if (observation.StatisticalSource == "geonames-places"
                && IsIdentifier("P1566", observation.StatKey))
                candidates.Add(new Candidate("P1566", observation.StatKey!, observation));
            else if (country == "FR" && observation.StatisticalSource == "fr-commune-references"
                && IsIdentifier("P374", observation.StatKey))
                candidates.Add(new Candidate("P374", observation.StatKey!, observation));
        }
        return candidates;
    }

    internal static bool TryEntityId(string? url, out string entity)
    {
        entity = "";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || uri.Scheme is not ("http" or "https")
            || uri.Host != "www.wikidata.org" || !uri.IsDefaultPort || uri.UserInfo.Length != 0
            || uri.Query.Length != 0 || uri.Fragment.Length != 0
            || !uri.AbsolutePath.StartsWith("/entity/", StringComparison.Ordinal))
            return false;
        var value = uri.AbsolutePath[8..];
        if (!IsIdentifier("QID", value)) return false;
        entity = value;
        return true;
    }

    internal static bool IsIdentifier(string kind, string? value) => kind switch
    {
        "QID" => value is not null && Regex.IsMatch(value, @"\AQ[1-9][0-9]*\z", RegexOptions.CultureInvariant),
        "P1566" => value is not null && Regex.IsMatch(value, @"\A[1-9][0-9]*\z", RegexOptions.CultureInvariant),
        "P374" => value is not null && Regex.IsMatch(value, @"\A[0-9][0-9AB][0-9P][0-9]{2}\z", RegexOptions.CultureInvariant),
        _ => false
    };

    internal static bool TryWikipediaUrl(string? url, out string language)
    {
        language = "";
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return false;
        var host = Regex.Match(uri.Host, @"\A([a-z][a-z0-9-]{0,19})\.wikipedia\.org\z",
            RegexOptions.CultureInvariant);
        if (!host.Success || !WikipediaArticleReviewScanner.TryArticleTitle(url!, host.Groups[1].Value, out _))
            return false;
        language = host.Groups[1].Value;
        return true;
    }

    internal static string[] LanguagesForCountry(string country)
    {
        var languages = new HashSet<string>(StringComparer.Ordinal) { "en" };
        foreach (var culture in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
        {
            if (new RegionInfo(culture.Name).TwoLetterISORegionName == country
                && Regex.IsMatch(culture.TwoLetterISOLanguageName, @"\A[a-z]{2,3}\z"))
            {
                var language = culture.TwoLetterISOLanguageName switch
                {
                    "nb" => "no",
                    "fil" => "tl",
                    var value => value
                };
                languages.Add(language);
            }
        }
        return languages.OrderBy(language => language, StringComparer.Ordinal).ToArray();
    }

    private async Task WriteBatchAsync(string destination, string country, string kind,
        CandidateGroup[] batch, string[] languages, string hash, CancellationToken cancellationToken)
    {
        var identifiers = batch.Select(item => item.Identifier).ToArray();
        var originalPages = new Dictionary<string, WikipediaArticleReviewScanner.Article>(StringComparer.Ordinal);
        Dictionary<string, List<string>> mapped;
        if (kind == "QID")
            mapped = identifiers.ToDictionary(id => id, id => new List<string> { id }, StringComparer.Ordinal);
        else if (kind.StartsWith("WIKI-", StringComparison.Ordinal))
        {
            var language = kind[5..].ToLowerInvariant();
            originalPages = await articles.FetchPagesAsync(identifiers, language, cancellationToken);
            mapped = identifiers.ToDictionary(id => id, id =>
            {
                var entity = originalPages[id].WikidataItem;
                return IsIdentifier("QID", entity) ? new List<string> { entity! } : [];
            }, StringComparer.Ordinal);
        }
        else
            mapped = await LookupIdentifiersAsync(kind, identifiers, cancellationToken);
        var entityIds = mapped.Values.SelectMany(items => items).Distinct(StringComparer.Ordinal)
            .OrderBy(id => id, StringComparer.Ordinal).ToArray();
        var entities = new Dictionary<string, Entity>(StringComparer.Ordinal);
        foreach (var chunk in entityIds.Chunk(50))
            foreach (var pair in await FetchEntitiesAsync(chunk, languages, cancellationToken))
                entities.Add(pair.Key, pair.Value);

        var pageResults = new Dictionary<string, WikipediaArticleReviewScanner.Article>(StringComparer.Ordinal);
        foreach (var language in languages)
        {
            var urls = entities.Values.SelectMany(entity => entity.Links)
                .Where(link => link.Language == language).Select(link => link.Url)
                .Distinct(StringComparer.Ordinal).OrderBy(url => url, StringComparer.Ordinal).ToArray();
            foreach (var chunk in urls.Chunk(50))
                foreach (var pair in await articles.FetchPagesAsync(chunk, language, cancellationToken))
                    pageResults.Add(pair.Key, pair.Value);
        }
        var temporary = destination + "." + Guid.NewGuid().ToString("N") + ".partial";
        try
        {
            await using (var writer = new StreamWriter(
                new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.Read), new UTF8Encoding(false)))
            {
                await writer.WriteLineAsync(JsonSerializer.Serialize(new
                {
                    type = "batch", version = DiscoveryVersion, country, kind, hash, languages, identifiers = batch.Length,
                    scope = "unverified identifier and locale-sitelink candidates", reviewOnly = true
                }, JsonOptions));
                foreach (var group in batch)
                {
                    var matches = mapped[group.Identifier].Select(id =>
                    {
                        entities.TryGetValue(id, out var entity);
                        return new
                        {
                            wikidataItem = id,
                            wikidataRevision = entity?.Revision,
                            entityStatus = entity?.Status ?? "not-returned",
                            links = entity?.Links.Select(link =>
                            {
                                var page = pageResults[link.Url];
                                return new
                                {
                                    link.Language, link.Url, page.Title, page.PageId, page.RevisionId,
                                    revisionUrl = page.RevisionId is { } revision
                                        ? $"https://{link.Language}.wikipedia.org/w/index.php?oldid={revision}" : null,
                                    articleWikidataItem = page.WikidataItem, page.Latitude, page.Longitude,
                                    entityAgreement = page.WikidataItem is null ? "unavailable"
                                        : page.WikidataItem == id ? "same-id" : "different-id",
                                    page.Status, page.Fields,
                                    observationSignals = group.Candidates.Select(candidate => new
                                    {
                                        candidate.Observation.ObservationId,
                                        cityNameAgreement = WikipediaArticleReviewScanner.NameAgreement(
                                            candidate.Observation.City, page.Title, page.Fields),
                                        statisticalNameAgreement = WikipediaArticleReviewScanner.NameAgreement(
                                            candidate.Observation.StatisticalName, page.Title, page.Fields),
                                        distanceKm = WikipediaArticleReviewScanner.DistanceKm(
                                            candidate.Observation.Latitude, candidate.Observation.Longitude,
                                            page.Latitude, page.Longitude)
                                    })
                                };
                            }).ToArray()
                        };
                    }).ToArray();
                    await writer.WriteLineAsync(JsonSerializer.Serialize(new
                    {
                        type = "candidate", country, kind, identifier = group.Identifier,
                        ambiguous = matches.Length > 1,
                        originalArticle = originalPages.TryGetValue(group.Identifier, out var original)
                            ? new
                            {
                                original.Title, original.PageId, original.RevisionId, original.WikidataItem,
                                original.Latitude, original.Longitude, original.Status, original.Fields,
                                revisionUrl = original.RevisionId is { } revision
                                    ? $"https://{kind[5..].ToLowerInvariant()}.wikipedia.org/w/index.php?oldid={revision}"
                                    : null
                            } : null,
                        matches,
                        observations = group.Candidates.Select(candidate => candidate.Observation),
                        reviewOnly = true
                    }, JsonOptions));
                }
                await writer.WriteLineAsync(JsonSerializer.Serialize(new
                {
                    type = "complete", country, hash, identifiers = batch.Length
                }, JsonOptions));
            }
            File.Move(temporary, destination);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    private async Task<Dictionary<string, List<string>>> LookupIdentifiersAsync(
        string kind, string[] identifiers, CancellationToken cancellationToken)
    {
        if (kind is not ("P1566" or "P374") || identifiers.Any(id => !IsIdentifier(kind, id)))
            throw new InvalidDataException("Invalid statistical identifier batch.");
        var values = string.Join(' ', identifiers.Select(id => $"\"{id}\""));
        var query = $"SELECT ?id ?item WHERE {{ VALUES ?id {{ {values} }} ?item wdt:{kind} ?id . }}";
        var url = "https://query.wikidata.org/sparql?format=json&query=" + Uri.EscapeDataString(query);
        using var document = await articles.GetApiResponseAsync(url, cancellationToken);
        var result = identifiers.ToDictionary(id => id, _ => new List<string>(), StringComparer.Ordinal);
        foreach (var row in document.RootElement.GetProperty("results").GetProperty("bindings").EnumerateArray())
        {
            var id = row.GetProperty("id").GetProperty("value").GetString();
            var item = row.GetProperty("item").GetProperty("value").GetString();
            if (id is null || !result.TryGetValue(id, out var matches) || !TryEntityId(item, out var entity))
                throw new InvalidDataException("Unexpected Wikidata identifier response.");
            if (!matches.Contains(entity, StringComparer.Ordinal)) matches.Add(entity);
        }
        foreach (var matches in result.Values) matches.Sort(StringComparer.Ordinal);
        return result;
    }

    internal async Task<Dictionary<string, Entity>> FetchEntitiesAsync(
        string[] ids, string[] languages, CancellationToken cancellationToken)
    {
        var sites = string.Join('|', languages.Select(language => language + "wiki"));
        var url = "https://www.wikidata.org/w/api.php?action=wbgetentities&format=json&formatversion=2"
            + "&props=info%7Csitelinks&maxlag=5&ids=" + Uri.EscapeDataString(string.Join('|', ids))
            + "&sitefilter=" + Uri.EscapeDataString(sites);
        try
        {
            using var document = await articles.GetApiResponseAsync(url, cancellationToken);
            return ParseEntities(document.RootElement, ids, languages);
        }
        catch (WikipediaApiException exception) when (exception.Code == "no-such-entity")
        {
            if (ids.Length == 1)
                return new Dictionary<string, Entity>(StringComparer.Ordinal)
                {
                    [ids[0]] = new Entity(null, "missing-or-invalid", [])
                };
            var split = ids.Length / 2;
            var result = await FetchEntitiesAsync(ids[..split], languages, cancellationToken);
            foreach (var pair in await FetchEntitiesAsync(ids[split..], languages, cancellationToken))
                result.Add(pair.Key, pair.Value);
            return result;
        }
    }

    internal static Dictionary<string, Entity> ParseEntities(
        JsonElement root, string[] ids, string[] languages)
    {
        var result = new Dictionary<string, Entity>(StringComparer.Ordinal);
        var entities = root.GetProperty("entities");
        foreach (var id in ids)
        {
            if (!entities.TryGetProperty(id, out var entity))
                throw new InvalidDataException($"Wikidata did not return entity {id}.");
            if (entity.TryGetProperty("missing", out _))
            {
                result.Add(id, new Entity(null, "missing-or-invalid", []));
                continue;
            }
            var revision = entity.GetProperty("lastrevid").GetInt64();
            var links = new List<Link>();
            if (entity.TryGetProperty("sitelinks", out var sitelinks))
            {
                foreach (var language in languages)
                {
                    if (!sitelinks.TryGetProperty(language + "wiki", out var link)) continue;
                    var title = link.GetProperty("title").GetString();
                    if (string.IsNullOrWhiteSpace(title))
                        throw new InvalidDataException("Wikidata returned an empty article title.");
                    var url = $"https://{language}.wikipedia.org/wiki/{Uri.EscapeDataString(title.Replace(' ', '_'))}";
                    if (!WikipediaArticleReviewScanner.TryArticleTitle(url, language, out _))
                        throw new InvalidDataException("Wikidata returned an invalid article title.");
                    links.Add(new Link(language, url));
                }
            }
            result.Add(id, new Entity(revision, "retrieved", links.ToArray()));
        }
        return result;
    }

    internal static void ValidateBatch(string path, string expectedHash)
    {
        var count = 0;
        var expected = -1;
        var complete = false;
        foreach (var line in File.ReadLines(path))
        {
            using var document = JsonDocument.Parse(line);
            var item = document.RootElement;
            var type = item.GetProperty("type").GetString();
            if (complete) throw new InvalidDataException($"Invalid discovery batch: {path}");
            if (type == "batch" && expected < 0 && count == 0
                && item.GetProperty("hash").GetString() == expectedHash)
                expected = item.GetProperty("identifiers").GetInt32();
            else if (type == "candidate" && expected >= 0)
                count++;
            else if (type == "complete" && expected >= 0
                && item.GetProperty("hash").GetString() == expectedHash
                && item.GetProperty("identifiers").GetInt32() == count && count == expected)
                complete = true;
            else
                throw new InvalidDataException($"Invalid discovery batch: {path}");
        }
        if (!complete) throw new InvalidDataException($"Incomplete discovery batch: {path}");
    }

    private sealed record Observation(long ObservationId, string SourceId, string? SourceUrl,
        string PostalCode, string? City, string? StateIso, decimal? Latitude, decimal? Longitude,
        string? StatisticalSource, string? StatKey, string? StatisticalName,
        string? MatchMethod, string? Confidence, string? ObservationStatKey, long? ObservationPopulation,
        string? ObservationAreaCode, long? StatisticalPopulation, int? StatisticalPopulationYear,
        string? StatisticalPopulationGeography);
    private sealed record Candidate(string Kind, string Identifier, Observation Observation);
    private sealed record CandidateGroup(string Identifier, Candidate[] Candidates);
    internal sealed record Link(string Language, string Url);
    internal sealed record Entity(long? Revision, string Status, Link[] Links);
}
