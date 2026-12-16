using System.Data;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class UkTelephoneIngestionService(HttpClient httpClient, string connectionString)
{
    public const string WikipediaUrl = "https://en.wikipedia.org/wiki/List_of_dialling_codes_in_the_United_Kingdom";
    public const string DoogalUrl = "https://www.doogal.co.uk/UKPhoneCodesCSV/";
    private const string RunSource = "uk-telephone-directories";
    private const string Method = "nearest-directory-point-estimate";
    private readonly Dictionary<string, Page> pages = new(StringComparer.Ordinal);
    private readonly List<string> unavailableNdcs = [];

    public async Task<UkTelephoneIngestionResult> RunAsync(
        string cacheDirectory, bool forceDownload, bool licensedSourcesConfirmed,
        CancellationToken cancellationToken)
    {
        if (!licensedSourcesConfirmed)
            throw new InvalidOperationException(
                "Confirm permission for automated Doogal/AreaCodeBase collection and database reuse with --licensed-sources-confirmed.");
        Directory.CreateDirectory(cacheDirectory);
        pages.Clear();
        unavailableNdcs.Clear();
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        var run = await repository.StartRunAsync(new SourceManifest
        {
            Id = RunSource, Name = "UK telephone directories and proximity estimates", Adapter = RunSource,
            Provider = "Doogal; AreaCodeBase; Wikipedia contributors", Url = WikipediaUrl,
            License = "Mixed: operator-confirmed provider licences; Wikipedia CC BY-SA 4.0. Not an open combined dataset.",
            Attribution = "Doogal; AreaCodeBase; Wikipedia contributors"
        }, new IngestRequest(["GB", "GG", "JE", "IM"], cacheDirectory, forceDownload), cancellationToken);
        try
        {
            var entries = await ScrapeAsync(cacheDirectory, forceDownload, cancellationToken);
            var snapshot = Hash("uk-telephone-directory-v1\n" + string.Join("\n", pages.OrderBy(p => p.Key, StringComparer.Ordinal)
                .Select(p => $"{p.Key}|{p.Value.Sha256}")) + "\n404:" + string.Join(",", unavailableNdcs));
            var records = entries.Select(e => new Entry(
                Hash($"{snapshot}|{e.SourceId}|{JsonSerializer.Serialize(e.Place)}|{e.Page.Url}|{e.UseForProximity}"),
                e.SourceId, e.Place.CountryIso, e.Place.AreaCode, e.Place.Name,
                e.Place.Latitude, e.Place.Longitude, e.Page.Url, e.Page.Sha256,
                e.Page.RetrievedAtUtc, e.UseForProximity)).ToArray();
            if (records.Any(e => e.Name.Length > 200))
                throw new InvalidDataException("A UK telephone place name exceeds the database field size.");
            await File.WriteAllTextAsync(Path.Combine(cacheDirectory, $"snapshot-{snapshot}.json"),
                JsonSerializer.Serialize(new
                {
                    Snapshot = snapshot,
                    Pages = pages.Values.Select(p => new { p.Url, p.Sha256, p.RetrievedAtUtc }),
                    UnavailableAreaCodeBaseNdcs = unavailableNdcs,
                    Entries = records
                }),
                cancellationToken);
            var result = await PersistAsync(records, snapshot, cancellationToken);
            await repository.CompleteRunAsync(run, result.Observations, result.Assignments, 0,
                cancellationToken);
            return result with { RunId = run, Snapshot = snapshot, Pages = pages.Count };
        }
        catch (Exception exception)
        {
            await repository.FailRunAsync(run, exception.ToString(), CancellationToken.None);
            throw;
        }
    }

    private async Task<List<ScrapedEntry>> ScrapeAsync(
        string cache, bool force, CancellationToken token)
    {
        var doogalPage = await ReadPageAsync(DoogalUrl, cache, force, token);
        var doogal = UkTelephoneDirectory.ParseDoogalCsv(doogalPage.Text);
        var listPage = await ReadPageAsync(WikipediaUrl, cache, force, token);
        var wiki = UkTelephoneDirectory.ParseWikipedia(listPage.Text);
        var doogalCount = doogal.Select(p => p.AreaCode).Distinct().Count();
        var wikipediaCount = wiki.Select(p => p.AreaCode).Distinct().Count();
        if (doogalCount < 500 || wikipediaCount < 500)
            throw new InvalidDataException(
                $"Incomplete UK telephone directories: Doogal={doogalCount}, Wikipedia={wikipediaCount}; no enrichment published.");
        var doogalCodes = doogal.Select(p => p.AreaCode).ToHashSet(StringComparer.Ordinal);
        Console.WriteLine($"Distinct codes: Doogal={doogalCount}; Wikipedia={wikipediaCount}.");
        Console.WriteLine("Wikipedia-only codes: " + string.Join("; ",
            wiki.Where(p => !doogalCodes.Contains(p.AreaCode)).Select(p => $"{p.AreaCode}: {p.Name}")));

        var entries = new List<ScrapedEntry>();
        var wikiPoints = new List<ScrapedEntry>();
        foreach (var place in wiki)
        {
            entries.Add(new ScrapedEntry("uk-phone-wikipedia", place, listPage, false));
            if (place.ArticleUrl is null || doogalCodes.Contains(place.AreaCode)
                && !doogal.Any(p => p.AreaCode == place.AreaCode
                    && UkTelephoneDirectory.SameLocality(p.Name, place.Name))) continue;
            var page = await ReadPageAsync(place.ArticleUrl, cache, force, token);
            var point = UkTelephoneDirectory.ParseWikipediaCoordinates(page.Text);
            if (point is not { } coordinate) continue;
            var located = place with { Latitude = coordinate.Latitude, Longitude = coordinate.Longitude };
            wikiPoints.Add(new ScrapedEntry("uk-phone-wikipedia", located, page, true));
        }
        entries.AddRange(wikiPoints);
        var discrepancies = 0;
        foreach (var place in doogal)
        {
            var alternatives = wikiPoints.Where(p => p.Place.AreaCode == place.AreaCode).ToArray();
            // Town pages correct demonstrably misplaced directory points without inventing boundaries.
            var discrepant = alternatives.Length > 0 && alternatives.All(p =>
                UkTelephoneDirectory.DistanceKm(place.Latitude!.Value, place.Longitude!.Value,
                    p.Place.Latitude!.Value, p.Place.Longitude!.Value) > 30);
            if (discrepant) discrepancies++;
            entries.Add(new ScrapedEntry("uk-phone-doogal", place, doogalPage, !discrepant));
        }
        Console.WriteLine($"Directory cross-check: {discrepancies} Doogal points excluded (>30 km from all linked Wikipedia towns).");

        // One geographic NDC page per current code, not 121,000 duplicate carrier/number-block pages.
        // Pagination is deliberately not followed: carrier blocks are outside this enrichment's scope.
        var codes = doogal.Select(p => p.AreaCode).Concat(wiki.Select(p => p.AreaCode))
            .Distinct(StringComparer.Ordinal).Where(code => UkTelephoneDirectory.CountryForCode(code) == "GB")
            .Order(StringComparer.Ordinal).ToArray();
        foreach (var code in codes)
        {
            Page page;
            try
            {
                page = await ReadPageAsync($"https://gbr.areacodebase.com/ndc/{code}", cache, force, token);
            }
            catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
            {
                unavailableNdcs.Add(code);
                Console.WriteLine($"AreaCodeBase has no NDC page for {code} (HTTP 404); retained other providers' evidence.");
                continue;
            }
            var places = UkTelephoneDirectory.ParseAreaCodeBase(page.Text, code);
            if (places.Count == 0)
                throw new InvalidDataException($"No geographic records on AreaCodeBase NDC {code}; review before publishing.");
            entries.AddRange(places.Select(p => new ScrapedEntry("uk-phone-areacodebase", p, page, false)));
        }
        if (unavailableNdcs.Count * 5 > codes.Length)
            throw new InvalidDataException("More than 20% of AreaCodeBase NDC pages are missing; review the source.");
        return entries.Distinct().ToList();
    }

    private async Task<Page> ReadPageAsync(string url, string cache, bool force, CancellationToken token)
    {
        if (pages.TryGetValue(url, out var existing)) return existing;
        var path = Path.Combine(cache, Hash(url) + ".txt");
        string text;
        DateTimeOffset retrieved;
        if (File.Exists(path) && !force)
        {
            text = await File.ReadAllTextAsync(path, token);
            retrieved = File.GetLastWriteTimeUtc(path);
        }
        else
        {
            await Task.Delay(TimeSpan.FromMilliseconds(1000), token);
            using var response = await httpClient.GetAsync(url, token);
            response.EnsureSuccessStatusCode();
            text = await response.Content.ReadAsStringAsync(token);
            if (string.IsNullOrWhiteSpace(text)) throw new InvalidDataException($"Empty directory response: {url}");
            retrieved = DateTimeOffset.UtcNow;
            var temporary = path + ".tmp";
            await File.WriteAllTextAsync(temporary, text, token);
            File.Move(temporary, path, true);
        }
        var page = new Page(url, text, Hash(text), retrieved);
        pages.Add(url, page);
        if (pages.Count % 50 == 0) Console.WriteLine($"Directory pages read: {pages.Count:N0}");
        return page;
    }

    private async Task<UkTelephoneIngestionResult> PersistAsync(
        Entry[] entries, string snapshot, CancellationToken token)
    {
        var centres = entries.Where(e => e.UseForProximity).ToArray();
        var keysByPlace = centres.GroupBy(e =>
                new UkTelephonePlace(e.CountryIso, e.AreaCode, e.Name, e.Latitude, e.Longitude))
            .ToDictionary(g => g.Key, g => g.First().Key);
        var matcher = new UkTelephoneNearestMatcher(keysByPlace.Keys);
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(token);
        await ExecuteAsync(connection,
            """
            CREATE TABLE #UkEstimates
            (
                ObservationId bigint NOT NULL PRIMARY KEY, EntryKey char(64) COLLATE DATABASE_DEFAULT NOT NULL,
                Evidence nvarchar(500) NOT NULL
            );
            """, token);
        using var buffer = new DataTable();
        buffer.Columns.Add("ObservationId", typeof(long));
        buffer.Columns.Add("EntryKey", typeof(string));
        buffer.Columns.Add("Evidence", typeof(string));
        long observations = 0, matched = 0, ambiguous = 0, distant = 0;
        await using (var readConnection = new SqlConnection(connectionString))
        {
            await readConnection.OpenAsync(token);
            await using var command = new SqlCommand(
                """
                SELECT ObservationId, CountryIso, PostalCodeNormalized, Latitude, Longitude
                FROM geo.PostalCodeObservation
                WHERE CountryIso IN ('GB','GG','JE','IM');
                """, readConnection) { CommandTimeout = 300 };
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token))
            {
                observations++;
                if (reader.IsDBNull(3) || reader.IsDBNull(4)) continue;
                var match = matcher.Find(reader.GetString(1), reader.GetString(2),
                    (double)reader.GetDecimal(3), (double)reader.GetDecimal(4));
                if (match is null) continue;
                if (match.Ambiguous) ambiguous++;
                if (match.Distant) distant++;
                var evidence = JsonSerializer.Serialize(new
                {
                    entryKey = keysByPlace[match.Place],
                    distanceKm = Math.Round(match.DistanceKm, 3),
                    secondCodeDistanceKm = match.SecondCodeDistanceKm is { } second ? (double?)Math.Round(second, 3) : null,
                    secondAreaCode = match.SecondAreaCode,
                    ambiguous = match.Ambiguous, distant = match.Distant,
                    warning = "Nearest town point, not telephone coverage; no distance cutoff."
                });
                buffer.Rows.Add(reader.GetInt64(0), keysByPlace[match.Place], evidence);
                matched++;
                if (buffer.Rows.Count >= 10000)
                {
                    await BulkAsync(connection, buffer, token);
                    buffer.Clear();
                }
            }
        }
        await BulkAsync(connection, buffer, token);
        if (observations == 0 || matched == 0)
            throw new InvalidOperationException("No coordinate-bearing UK/Crown Dependency postcodes to enrich.");
        Console.WriteLine($"Staged {matched:N0}/{observations:N0} estimates; ambiguous={ambiguous:N0}; >30km={distant:N0}.");
        await using var publish = new SqlCommand(PublishSql, connection) { CommandTimeout = 900 };
        publish.Parameters.Add("@Entries", SqlDbType.NVarChar, -1).Value = JsonSerializer.Serialize(entries);
        publish.Parameters.AddWithValue("@Snapshot", snapshot);
        publish.Parameters.AddWithValue("@Method", Method);
        publish.Parameters.AddWithValue("@Expected", matched);
        await publish.ExecuteNonQueryAsync(token);
        return new UkTelephoneIngestionResult(Guid.Empty, snapshot, 0,
            entries.Select(e => (e.SourceId, e.CountryIso, e.AreaCode)).Distinct().Count(),
            entries.Length, centres.Length, observations, matched, ambiguous, distant);
    }

    private static async Task BulkAsync(SqlConnection connection, DataTable table, CancellationToken token)
    {
        if (table.Rows.Count == 0) return;
        using var bulk = new SqlBulkCopy(connection) { DestinationTableName = "#UkEstimates", BulkCopyTimeout = 300 };
        foreach (DataColumn column in table.Columns) bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
        await bulk.WriteToServerAsync(table, token);
    }

    private static async Task ExecuteAsync(SqlConnection connection, string sql, CancellationToken token)
    {
        await using var command = new SqlCommand(sql, connection) { CommandTimeout = 300 };
        await command.ExecuteNonQueryAsync(token);
    }

    private static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    private sealed record Page(string Url, string Text, string Sha256, DateTimeOffset RetrievedAtUtc);
    private sealed record ScrapedEntry(string SourceId, UkTelephonePlace Place, Page Page, bool UseForProximity);
    private sealed record Entry(
        string Key, string SourceId, string CountryIso, string AreaCode, string Name,
        double? Latitude, double? Longitude, string SourceUrl, string PageSha256,
        DateTimeOffset RetrievedAtUtc, bool UseForProximity);

    private const string PublishSql = """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        SELECT * INTO #UkEntries FROM OPENJSON(@Entries)
        WITH ([Key] char(64), SourceId nvarchar(80), CountryIso char(2), AreaCode nvarchar(20),
              [Name] nvarchar(200), Latitude decimal(9,6), Longitude decimal(9,6),
              SourceUrl nvarchar(2048), PageSha256 char(64), RetrievedAtUtc datetimeoffset(7),
              UseForProximity bit);
        BEGIN TRY
            BEGIN TRANSACTION;
            MERGE ingest.DataSource AS target
            USING (VALUES
              (N'uk-phone-doogal', N'Doogal UK telephone directory',
               N'Doogal', N'https://www.doogal.co.uk/UKPhoneCodes',
               N'Operator-confirmed provider licence; not established as open redistribution'),
              (N'uk-phone-wikipedia', N'Wikipedia UK dialling codes and town coordinates',
               N'Wikipedia contributors', N'https://en.wikipedia.org/wiki/List_of_dialling_codes_in_the_United_Kingdom',
               N'CC BY-SA 4.0; Wikipedia contributors'),
              (N'uk-phone-areacodebase', N'AreaCodeBase UK geographic NDC directory',
               N'AreaCodeBase', N'https://gbr.areacodebase.com/',
               N'Operator-confirmed provider licence; not established as open redistribution')
            ) AS source(SourceId, [Name], Provider, [Url], License)
            ON target.SourceId = source.SourceId
            WHEN MATCHED THEN UPDATE SET
                [Name] = source.[Name], Provider = source.Provider, [Url] = source.[Url],
                Documentation = source.[Url], License = source.License, Attribution = source.Provider,
                UpdatedAtUtc = SYSUTCDATETIME()
            WHEN NOT MATCHED THEN INSERT
                (SourceId, [Name], Provider, [Url], Documentation, License, Attribution, Priority)
            VALUES (source.SourceId, source.[Name], source.Provider, source.[Url], source.[Url],
                    source.License, source.Provider, 60);

            MERGE telephony.AreaCodeDefinition AS target
            USING (SELECT SourceId, CountryIso, AreaCode, MIN([Name]) AS [Name],
                          MIN(SourceUrl) AS SourceUrl, MAX(RetrievedAtUtc) AS RetrievedAtUtc
                   FROM #UkEntries GROUP BY SourceId, CountryIso, AreaCode) AS source
            ON target.SourceId = source.SourceId AND target.SourceVersion = @Snapshot
               AND target.CountryIso = source.CountryIso AND target.CountryCallingCode = N'+44'
               AND target.AreaCode = source.AreaCode
            WHEN MATCHED THEN UPDATE SET AreaCodeName = source.[Name]
            WHEN NOT MATCHED THEN INSERT
                (SourceId, SourceVersion, CountryIso, CountryCallingCode, AreaCode,
                 AreaCodeName, IsGeographic, IsOverlay, SourceUrl, RetrievedAtUtc)
            VALUES (source.SourceId, @Snapshot, source.CountryIso, N'+44', source.AreaCode,
                    source.[Name], 1, 0, source.SourceUrl, source.RetrievedAtUtc);

            INSERT telephony.UkTelephoneDirectoryEntry
                (EntryKey, AreaCodeDefinitionId, PlaceName, Latitude, Longitude, SourceUrl,
                 PageSha256, RetrievedAtUtc, UsedForProximity)
            SELECT e.[Key], d.AreaCodeDefinitionId, e.[Name], e.Latitude, e.Longitude,
                   e.SourceUrl, e.PageSha256, e.RetrievedAtUtc, e.UseForProximity
            FROM #UkEntries AS e
            INNER JOIN telephony.AreaCodeDefinition AS d
                ON d.SourceId = e.SourceId AND d.SourceVersion = @Snapshot
               AND d.CountryIso = e.CountryIso AND d.CountryCallingCode = N'+44' AND d.AreaCode = e.AreaCode
            WHERE NOT EXISTS (SELECT 1 FROM telephony.UkTelephoneDirectoryEntry AS old WHERE old.EntryKey = e.[Key]);

            DELETE a FROM telephony.PostalAreaCodeAssignment AS a
            INNER JOIN telephony.AreaCodeDefinition AS d ON d.AreaCodeDefinitionId = a.AreaCodeDefinitionId
            WHERE d.SourceId IN (N'uk-phone-doogal', N'uk-phone-wikipedia', N'uk-phone-areacodebase')
              AND a.Method = @Method;
            INSERT telephony.PostalAreaCodeAssignment
                (ObservationId, AreaCodeDefinitionId, Method, Confidence, MatchScore,
                 CandidateRank, IsPrimary, OverlapPercent, Evidence)
            SELECT e.ObservationId, p.AreaCodeDefinitionId, @Method, N'low', -1, 1, 0, NULL, e.Evidence
            FROM #UkEstimates AS e
            INNER JOIN telephony.UkTelephoneDirectoryEntry AS p ON p.EntryKey = e.EntryKey;
            IF @@ROWCOUNT <> @Expected
                THROW 50000, 'UK telephone estimate publication count mismatch.', 1;
            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            THROW;
        END CATCH;
        """;
}

public sealed record UkTelephoneIngestionResult(
    Guid RunId, string Snapshot, int Pages, int Definitions, int Entries, int Centres,
    long Observations, long Assignments, long Ambiguous, long Distant);
