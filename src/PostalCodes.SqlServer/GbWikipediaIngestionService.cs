using System.Data;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class GbWikipediaIngestionService(HttpClient httpClient, string connectionString)
{
    private readonly Dictionary<string, Page> pages = new(StringComparer.Ordinal);
    private readonly List<string> unavailable = [];

    public async Task RunAsync(string cache, string? reuseCache, CancellationToken token)
    {
        Directory.CreateDirectory(cache);
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(token);
        var run = await repository.StartRunAsync(new SourceManifest
        {
            Id = "gb-wikipedia-localities", Name = "Wikipedia GB postcode areas, post towns and ISO subdivisions",
            Adapter = "gb-wikipedia-localities", Provider = "Wikipedia contributors",
            Url = GbWikipediaLocalities.AreasUrl, Documentation = GbWikipediaLocalities.IsoUrl,
            License = "CC BY-SA 4.0", Attribution = "Wikipedia contributors; article URLs and content hashes retained",
            Priority = 40
        }, new IngestRequest(["GB", "GG", "JE", "IM"], cache, false), token);
        try
        {
            var root = await ReadAsync(GbWikipediaLocalities.AreasUrl, cache, reuseCache, token);
            var (areas, cities) = GbWikipediaLocalities.ParseAreas(root.Text);
            if (areas.Count(area => area.CountryIso == "GB") != 121 || areas.Length != 124)
                throw new InvalidDataException($"Unexpected Wikipedia postcode-area coverage: {areas.Length} areas.");
            var references = new List<(GbWikipediaArticle Article, string Country, bool Town)>();
            references.AddRange(cities.Select(city => (city, city.Name switch
            {
                "Guernsey" => "GG", "Jersey" => "JE", "Isle of Man" => "IM", _ => "GB"
            }, true)));
            foreach (var area in areas)
            {
                var page = await ReadAsync(area.Url, cache, reuseCache, token);
                references.AddRange(GbWikipediaLocalities.ParsePostTowns(page.Text)
                    .Select(article => (article, area.CountryIso, true)));
            }
            var iso = await ReadAsync(GbWikipediaLocalities.IsoUrl, cache, reuseCache, token);
            var subdivisions = GbWikipediaLocalities.ParseIsoSubdivisions(iso.Text);
            if (subdivisions.Length < 200)
                throw new InvalidDataException($"Incomplete ISO subdivision directory: {subdivisions.Length}.");
            references.AddRange(subdivisions.Select(article => (article, "GB", false)));
            var validIsoCodes = subdivisions.Select(article => article.IsoCode).ToHashSet(StringComparer.Ordinal);
            var places = new List<object>();
            foreach (var group in references.GroupBy(reference => (reference.Country, reference.Article.Url)))
            {
                Page page;
                try { page = await ReadAsync(group.Key.Url, cache, reuseCache, token); }
                catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
                {
                    unavailable.Add(group.Key.Url);
                    Console.WriteLine($"Wikipedia article unavailable (404): {group.Key.Url}");
                    continue;
                }
                var codes = group.Select(reference => reference.Article.IsoCode)
                    .Where(code => code is not null).Distinct().ToArray();
                if (codes.Length > 1)
                    throw new InvalidDataException($"Multiple ISO subdivision identities for {group.Key.Url}.");
                var selected = group.OrderByDescending(reference => reference.Town).First();
                var subdivision = group.FirstOrDefault(reference => reference.Article.IsoCode is not null);
                var reference = selected.Article with
                {
                    IsoCode = codes.FirstOrDefault(),
                    NationIso = subdivision.Article?.NationIso ?? selected.Article.NationIso
                };
                var place = GbWikipediaLocalities.ParsePlace(page.Text, reference);
                if (place.IsoWarning is not null) Console.WriteLine(place.IsoWarning);
                if (place.IsoCode is { } rawIso && !validIsoCodes.Contains(rawIso))
                {
                    Console.WriteLine($"Unsupported infobox ISO {rawIso} at {page.Url}; retained raw evidence but omitted the code.");
                    place = place with { IsoCode = null };
                }
                if (place.Name.Length > 200 || place.ArticleTitle.Length > 200)
                    throw new InvalidDataException($"Wikipedia locality name exceeds the database size: {page.Url}");
                places.Add(new
                {
                    PlaceKey = Hash(group.Key.Country + "|" + page.Url),
                    CountryIso = group.Key.Country, place.Name, place.ArticleTitle, place.GssCode,
                    place.IsoCode, place.NationIso, IsIsoSubdivision = codes.Length == 1,
                    IsTownReference = group.Any(item => item.Town), place.Population,
                    place.PopulationYear, place.PopulationGeography, place.InfoboxEvidence,
                    SourceUrl = page.Url, IsoDirectoryUrl = codes.Length == 1 ? GbWikipediaLocalities.IsoUrl : null,
                    ContentSha256 = page.Sha256, page.RetrievedAtUtc
                });
            }
            if (unavailable.Count * 20 > references.Select(reference => reference.Article.Url).Distinct().Count())
                throw new InvalidDataException("More than 5% of linked Wikipedia localities are unavailable.");
            var snapshot = Hash(string.Join("\n", pages.OrderBy(page => page.Key, StringComparer.Ordinal)
                .Select(page => page.Key + "|" + page.Value.Sha256)));
            var areaRecords = areas.Select(area => new
            {
                area.CountryIso, area.Area, area.Name, SourceUrl = area.Url,
                ContentSha256 = pages[area.Url].Sha256, pages[area.Url].RetrievedAtUtc
            }).ToArray();
            var payload = JsonSerializer.Serialize(new { Places = places, Areas = areaRecords });
            await File.WriteAllTextAsync(Path.Combine(cache, "snapshot-" + snapshot + ".json"), payload, token);
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(token);
            await using var command = new SqlCommand(PublishSql, connection) { CommandTimeout = 120 };
            command.Parameters.Add("@Payload", SqlDbType.NVarChar, -1).Value = payload;
            command.Parameters.Add("@Snapshot", SqlDbType.Char, 64).Value = snapshot;
            command.Parameters.Add("@Run", SqlDbType.UniqueIdentifier).Value = run;
            await command.ExecuteNonQueryAsync(token);
            await repository.CompleteRunAsync(run, pages.Count, places.Count + areas.Length, unavailable.Count, token);
            Console.WriteLine($"Wikipedia run {run}: {pages.Count} cached/read pages, {areas.Length} areas, {places.Count} localities; snapshot {snapshot}.");
        }
        catch (Exception exception)
        {
            await repository.FailRunAsync(run, exception.ToString(), CancellationToken.None);
            throw;
        }
    }

    private async Task<Page> ReadAsync(string url, string cache, string? reuseCache, CancellationToken token)
    {
        var filename = Hash(url) + ".txt";
        var path = Path.Combine(cache, filename);
        if (!File.Exists(path) && reuseCache is not null && File.Exists(Path.Combine(reuseCache, filename)))
            path = Path.Combine(reuseCache, filename);
        string text;
        DateTimeOffset retrieved;
        if (File.Exists(path))
        {
            text = await File.ReadAllTextAsync(path, token);
            retrieved = File.GetLastWriteTimeUtc(path);
        }
        else
        {
            await Task.Delay(1000, token);
            using var response = await httpClient.GetAsync(url, token);
            response.EnsureSuccessStatusCode();
            text = await response.Content.ReadAsStringAsync(token);
            retrieved = DateTimeOffset.UtcNow;
            await File.WriteAllTextAsync(path + ".tmp", text, token);
            File.Move(path + ".tmp", path, true);
        }
        if (string.IsNullOrWhiteSpace(text)) throw new InvalidDataException($"Empty Wikipedia page: {url}");
        var page = new Page(url, text, Hash(text), retrieved);
        pages[url] = page with { Text = "" };
        if (pages.Count % 50 == 0) Console.WriteLine($"Wikipedia pages read: {pages.Count}");
        return page;
    }

    private static string Hash(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    private sealed record Page(string Url, string Text, string Sha256, DateTimeOffset RetrievedAtUtc);

    private const string PublishSql = """
        SET NOCOUNT ON;
        SET XACT_ABORT ON;
        BEGIN TRANSACTION;
        DELETE FROM geo.GbWikipediaPostcodeArea;
        DELETE FROM stats.GbWikipediaPlace;
        INSERT stats.GbWikipediaPlace
            (PlaceKey,CountryIso,[Name],ArticleTitle,GssCode,IsoCode,NationIso,
             IsIsoSubdivision,IsTownReference,Population,PopulationYear,PopulationGeography,
             InfoboxEvidence,SourceUrl,IsoDirectoryUrl,ContentSha256,SourceVersion,RetrievedAtUtc,IngestionRunId)
        SELECT PlaceKey,CountryIso,[Name],ArticleTitle,GssCode,IsoCode,NationIso,
             IsIsoSubdivision,IsTownReference,Population,PopulationYear,PopulationGeography,
             InfoboxEvidence,SourceUrl,IsoDirectoryUrl,ContentSha256,@Snapshot,RetrievedAtUtc,@Run
        FROM OPENJSON(@Payload,'$.Places') WITH
        (
            PlaceKey char(64),CountryIso char(2),[Name] nvarchar(200),ArticleTitle nvarchar(200),
            GssCode char(9),IsoCode nvarchar(20),NationIso nvarchar(20),
            IsIsoSubdivision bit,IsTownReference bit,Population bigint,PopulationYear int,
            PopulationGeography nvarchar(100),InfoboxEvidence nvarchar(max),
            SourceUrl nvarchar(2048),IsoDirectoryUrl nvarchar(2048),
            ContentSha256 char(64),RetrievedAtUtc datetimeoffset(7)
        );
        INSERT geo.GbWikipediaPostcodeArea
            (CountryIso,Area,[Name],SourceUrl,ContentSha256,SourceVersion,RetrievedAtUtc,IngestionRunId)
        SELECT CountryIso,Area,[Name],SourceUrl,ContentSha256,@Snapshot,RetrievedAtUtc,@Run
        FROM OPENJSON(@Payload,'$.Areas') WITH
        (
            CountryIso char(2),Area varchar(8),[Name] nvarchar(200),SourceUrl nvarchar(2048),
            ContentSha256 char(64),RetrievedAtUtc datetimeoffset(7)
        );
        COMMIT;
        """;
}
