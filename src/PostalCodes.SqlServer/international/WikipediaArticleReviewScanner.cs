using System.Data;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace PostalCodes.SqlServer;

/// <summary>Collects Wikipedia article fields as unverified, review-only evidence.</summary>
public sealed class WikipediaArticleReviewScanner(HttpClient httpClient, string connectionString)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan RequestDelay = TimeSpan.FromSeconds(1);

    public async Task ScanAsync(
        string outputDirectory, IReadOnlyCollection<string> countries, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(outputDirectory);
        var builder = new SqlConnectionStringBuilder(connectionString) { InitialCatalog = "master" };
        var databases = new List<string>();
        await using (var master = new SqlConnection(builder.ConnectionString))
        {
            await master.OpenAsync(cancellationToken);
            // AUTO_CLOSE databases may briefly report RECOVERING; do not silently omit them.
            await using var command = new SqlCommand(
                "SELECT name FROM sys.databases WHERE name LIKE N'PostalCodes[_][A-Z][A-Z]' ORDER BY name",
                master);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
            {
                var name = reader.GetString(0);
                var iso = name[^2..];
                if (countries.Count == 0 || countries.Contains(iso, StringComparer.OrdinalIgnoreCase))
                    databases.Add(name);
            }
        }

        var missing = countries.Where(country => !databases.Any(
            database => database.EndsWith("_" + country, StringComparison.OrdinalIgnoreCase))).ToArray();
        if (missing.Length != 0)
            throw new InvalidOperationException("Country databases not found: " + string.Join(", ", missing));
        if (databases.Count == 0)
            throw new InvalidOperationException("No online country databases were found.");

        var failures = new List<string>();
        foreach (var database in databases)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var iso = database[^2..];
            try
            {
                var destination = Path.Combine(outputDirectory, iso + ".jsonl");
                if (File.Exists(destination))
                {
                    ValidateCompletedFile(destination, iso);
                    Console.WriteLine($"{iso}: existing completed file retained: {destination}");
                    continue;
                }
                builder.InitialCatalog = database;
                var (candidates, rejectedUrls) = await ReadCandidatesAsync(builder.ConnectionString, iso, cancellationToken);
                var temporary = Path.Combine(outputDirectory, $".{iso}.{Guid.NewGuid():N}.partial");
                try
                {
                    await using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.Read))
                    await using (var writer = new StreamWriter(file, new UTF8Encoding(false)))
                    {
                        await writer.WriteLineAsync(JsonSerializer.Serialize(new
                        {
                            type = "scan",
                            country = iso,
                            startedAtUtc = DateTimeOffset.UtcNow,
                            candidateArticles = candidates.Count,
                            rejectedUrlObservations = rejectedUrls,
                            scope = "existing English Wikipedia article links in postal observations",
                            attribution = "Wikipedia contributors; https://en.wikipedia.org/wiki/Wikipedia:Reusing_Wikipedia_content",
                            reviewOnly = true
                        }, JsonOptions));
                        var completed = 0;
                        foreach (var batch in candidates.Chunk(50))
                        {
                            var pages = await FetchPagesAsync(batch.Select(pair => pair.Key).ToArray(), cancellationToken);
                            foreach (var candidate in batch)
                            {
                                var page = pages[candidate.Key];
                                await writer.WriteLineAsync(JsonSerializer.Serialize(new
                                {
                                    type = "article",
                                    country = iso,
                                    sourceUrl = candidate.Key,
                                    page.Title,
                                    page.PageId,
                                    page.RevisionId,
                                    revisionUrl = page.RevisionId is { } revisionId
                                        ? $"https://en.wikipedia.org/w/index.php?oldid={revisionId}" : null,
                                    page.WikidataItem,
                                    page.Latitude,
                                    page.Longitude,
                                    page.Status,
                                    page.Fields,
                                    observations = candidate.Value.Select(observation => new
                                    {
                                        observation.ObservationId,
                                        observation.SourceId,
                                        observation.PostalCode,
                                        observation.City,
                                        observation.StateIso,
                                        observation.Latitude,
                                        observation.Longitude,
                                        observation.StatKey,
                                        observation.Population,
                                        observation.AreaCode,
                                        nameAgreement = NameAgreement(observation.City, page.Title, page.Fields),
                                        distanceKm = DistanceKm(observation.Latitude, observation.Longitude,
                                            page.Latitude, page.Longitude)
                                    }),
                                    reviewOnly = true
                                }, JsonOptions));
                            }
                            completed += batch.Length;
                            if (completed % 500 == 0 || completed == candidates.Count)
                                Console.WriteLine($"{iso}: {completed:N0}/{candidates.Count:N0} article links");
                        }
                        await writer.WriteLineAsync(JsonSerializer.Serialize(new
                        {
                            type = "complete",
                            country = iso,
                            completedAtUtc = DateTimeOffset.UtcNow,
                            articles = candidates.Count
                        }, JsonOptions));
                    }
                    File.Move(temporary, destination);
                    Console.WriteLine($"{iso}: saved {candidates.Count:N0} article links to {destination}; "
                        + $"rejected URL observations: {rejectedUrls:N0}");
                }
                finally
                {
                    if (File.Exists(temporary))
                        File.Delete(temporary);
                }
            }
            catch (Exception exception) when (exception is HttpRequestException or SqlException
                or IOException or JsonException or InvalidOperationException
                || exception is OperationCanceledException && !cancellationToken.IsCancellationRequested)
            {
                failures.Add(iso);
                Console.Error.WriteLine($"{iso}: scan failed: {exception.Message}");
            }
        }
        if (failures.Count > 0)
            throw new InvalidOperationException("Wikipedia scan failed for: " + string.Join(", ", failures));
    }

    internal static void ValidateCompletedFile(string path, string iso)
    {
        var records = 0;
        var expected = -1;
        var complete = false;
        foreach (var line in File.ReadLines(path))
        {
            using var document = JsonDocument.Parse(line);
            var item = document.RootElement;
            var type = item.GetProperty("type").GetString();
            if (item.GetProperty("country").GetString() != iso || complete)
                throw new InvalidDataException($"Invalid completed scan file: {path}");
            switch (type)
            {
                case "scan" when expected == -1 && records == 0:
                    expected = item.GetProperty("candidateArticles").GetInt32();
                    break;
                case "article" when expected >= 0:
                    records++;
                    break;
                case "complete" when expected >= 0:
                    complete = item.GetProperty("articles").GetInt32() == records && records == expected;
                    if (!complete) throw new InvalidDataException($"Invalid completed scan file: {path}");
                    break;
                default:
                    throw new InvalidDataException($"Invalid completed scan file: {path}");
            }
        }
        if (!complete)
            throw new InvalidDataException($"Incomplete scan file: {path}");
    }

    private static async Task<(Dictionary<string, List<Observation>> Candidates, int RejectedUrls)> ReadCandidatesAsync(
        string connectionString, string iso, CancellationToken cancellationToken)
    {
        var results = new Dictionary<string, List<Observation>>(StringComparer.Ordinal);
        var rejectedUrls = 0;
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            SELECT ObservationId, SourceId, SourceUrl, PostalCode, City, StateIso,
                   Latitude, Longitude, StatKey, Population, AreaCode
            FROM geo.PostalCodeObservation
            WHERE CountryIso = @iso AND SourceUrl LIKE N'https://en.wikipedia.org/wiki/%';
            """, connection)
        { CommandTimeout = 300 };
        command.Parameters.Add("@iso", SqlDbType.Char, 2).Value = iso;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var url = reader.GetString(2);
            if (!TryArticleTitle(url, out _))
            {
                rejectedUrls++;
                continue;
            }
            if (!results.TryGetValue(url, out var observations))
                results.Add(url, observations = []);
            observations.Add(new Observation(
                reader.GetInt64(0), reader.GetString(1), reader.GetString(3),
                reader.IsDBNull(4) ? null : reader.GetString(4),
                reader.IsDBNull(5) ? null : reader.GetString(5),
                reader.IsDBNull(6) ? null : reader.GetDecimal(6),
                reader.IsDBNull(7) ? null : reader.GetDecimal(7),
                reader.IsDBNull(8) ? null : reader.GetString(8),
                reader.IsDBNull(9) ? null : reader.GetInt64(9),
                reader.IsDBNull(10) ? null : reader.GetString(10)));
        }
        return (results, rejectedUrls);
    }

    internal static string NameAgreement(string? city, string title, Dictionary<string, string> fields)
    {
        if (string.IsNullOrWhiteSpace(city))
            return "no-observation-name";
        var normalized = NormalizeName(city);
        if (normalized.Length == 0)
            return "no-observation-name";
        var names = new List<string> { Regex.Replace(title, @"\s*\([^()]*\)\s*$", "") };
        foreach (var key in new[] { "name", "official_name", "native_name" })
            if (fields.TryGetValue(key, out var name))
                names.Add(name);
        return names.Any(name => NormalizeName(name) == normalized)
            ? "exact-normalized" : "different-or-unavailable";
    }

    private static string NormalizeName(string name) =>
        string.Concat(name.Normalize(NormalizationForm.FormD)
            .Where(character => char.IsLetterOrDigit(character)
                && CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark))
            .ToUpperInvariant();

    internal static double? DistanceKm(decimal? latitude1, decimal? longitude1, decimal? latitude2, decimal? longitude2)
    {
        if (latitude1 is not (>= -90 and <= 90) || latitude2 is not (>= -90 and <= 90)
            || longitude1 is not (>= -180 and <= 180) || longitude2 is not (>= -180 and <= 180))
            return null;
        const double radians = Math.PI / 180;
        var lat1 = (double)latitude1.Value * radians;
        var lat2 = (double)latitude2.Value * radians;
        var dlat = lat2 - lat1;
        var dlon = (double)(longitude2.Value - longitude1.Value) * radians;
        var a = Math.Pow(Math.Sin(dlat / 2), 2)
            + Math.Cos(lat1) * Math.Cos(lat2) * Math.Pow(Math.Sin(dlon / 2), 2);
        return Math.Round(6371.0088 * 2 * Math.Asin(Math.Sqrt(Math.Clamp(a, 0, 1))), 2);
    }

    internal async Task<Dictionary<string, Article>> FetchPagesAsync(
        string[] urls, CancellationToken cancellationToken) =>
        await FetchPagesAsync(urls, "en", cancellationToken);

    internal async Task<Dictionary<string, Article>> FetchPagesAsync(
        string[] urls, string language, CancellationToken cancellationToken)
    {
        var titles = urls.ToDictionary(url => url, url =>
        {
            if (!TryArticleTitle(url, language, out var title))
                throw new InvalidDataException("Invalid Wikipedia article URL.");
            return title;
        }, StringComparer.Ordinal);
        var query = $"https://{language}.wikipedia.org/w/api.php?action=query&format=json&formatversion=2"
            + "&redirects=1&prop=revisions%7Ccoordinates%7Cpageprops"
            + "&rvprop=ids%7Ccontent&rvslots=main&maxlag=5&titles="
            + Uri.EscapeDataString(string.Join('|', titles.Values));
        if (query.Length > 4000 && urls.Length > 1)
            return await FetchSplitAsync(urls, language, cancellationToken);
        using var document = await GetApiResponseAsync(query, cancellationToken);
        if (document.RootElement.TryGetProperty("continue", out _))
        {
            if (urls.Length == 1)
                throw new InvalidDataException("Wikipedia returned a partial response for one article.");
            return await FetchSplitAsync(urls, language, cancellationToken);
        }
        var root = document.RootElement.GetProperty("query");
        var aliases = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var property in new[] { "normalized", "converted", "redirects" })
            if (root.TryGetProperty(property, out var mappings))
                foreach (var mapping in mappings.EnumerateArray())
                    aliases[mapping.GetProperty("from").GetString()!] = mapping.GetProperty("to").GetString()!;
        var pages = new Dictionary<string, Article>(StringComparer.Ordinal);
        foreach (var page in root.GetProperty("pages").EnumerateArray())
        {
            var title = page.GetProperty("title").GetString()!;
            if (page.TryGetProperty("missing", out _) || page.TryGetProperty("invalid", out _))
            {
                pages[title] = new Article(title, null, null, null, null, null, "missing-or-invalid", []);
                continue;
            }
            if (page.TryGetProperty("ns", out var pageNamespace) && pageNamespace.GetInt32() != 0)
            {
                pages[title] = new Article(title, page.GetProperty("pageid").GetInt64(), null,
                    null, null, null, "non-article-namespace", []);
                continue;
            }
            string? wikidata = null;
            if (page.TryGetProperty("pageprops", out var props)
                && props.TryGetProperty("wikibase_item", out var item))
                wikidata = item.GetString();
            decimal? latitude = null, longitude = null;
            if (page.TryGetProperty("coordinates", out var coordinates) && coordinates.GetArrayLength() > 0)
            {
                latitude = coordinates[0].GetProperty("lat").GetDecimal();
                longitude = coordinates[0].GetProperty("lon").GetDecimal();
            }
            if (!page.TryGetProperty("revisions", out var revisions) || revisions.GetArrayLength() == 0
                || !revisions[0].TryGetProperty("slots", out var slots)
                || !slots.TryGetProperty("main", out var main)
                || !main.TryGetProperty("content", out var contentElement))
            {
                pages[title] = new Article(title, page.GetProperty("pageid").GetInt64(), null,
                    wikidata, latitude, longitude, "revision-unavailable", []);
                continue;
            }
            var revision = revisions[0];
            var content = contentElement.GetString() ?? "";
            pages[title] = new Article(title, page.GetProperty("pageid").GetInt64(),
                revision.GetProperty("revid").GetInt64(), wikidata, latitude, longitude,
                "retrieved-unverified", WikipediaInfoboxFields.Extract(content));
        }
        var result = new Dictionary<string, Article>(StringComparer.Ordinal);
        foreach (var (url, originalTitle) in titles)
        {
            var title = originalTitle;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            while (aliases.TryGetValue(title, out var target) && seen.Add(title))
                title = target;
            result[url] = pages.TryGetValue(title, out var page)
                ? page : new Article(title, null, null, null, null, null, "unmapped-api-response", []);
        }
        return result;
    }

    private async Task<Dictionary<string, Article>> FetchSplitAsync(
        string[] urls, string language, CancellationToken cancellationToken)
    {
        var split = urls.Length / 2;
        var first = await FetchPagesAsync(urls[..split], language, cancellationToken);
        foreach (var (url, article) in await FetchPagesAsync(urls[split..], language, cancellationToken))
            first.Add(url, article);
        return first;
    }

    internal async Task<JsonDocument> GetApiResponseAsync(string query, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            await Task.Delay(RequestDelay, cancellationToken);
            using var request = new HttpRequestMessage(HttpMethod.Get, query);
            HttpResponseMessage response;
            try
            {
                response = await httpClient.SendAsync(request, cancellationToken);
            }
            catch (HttpRequestException) when (attempt < 4)
            {
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt + 1)), cancellationToken);
                continue;
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested && attempt < 4)
            {
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt + 1)), cancellationToken);
                continue;
            }
            using (response)
            {
                if (response.StatusCode is HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable
                    or HttpStatusCode.BadGateway or HttpStatusCode.GatewayTimeout)
                {
                    if (attempt == 4)
                        response.EnsureSuccessStatusCode();
                    var retryAfter = response.Headers.RetryAfter;
                    var delay = retryAfter?.Delta
                        ?? (retryAfter?.Date is { } date ? date - DateTimeOffset.UtcNow : (TimeSpan?)null)
                        ?? TimeSpan.FromSeconds(Math.Pow(2, attempt + 1));
                    if (delay < TimeSpan.Zero) delay = TimeSpan.Zero;
                    await Task.Delay(delay, cancellationToken);
                    continue;
                }
                response.EnsureSuccessStatusCode();
                var document = await JsonDocument.ParseAsync(
                    await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
                if (!document.RootElement.TryGetProperty("error", out var error))
                    return document;
                var code = error.GetProperty("code").GetString();
                var message = error.GetProperty("info").GetString();
                document.Dispose();
                if (code is not ("maxlag" or "ratelimited") || attempt == 4)
                    throw new WikipediaApiException(code, message);
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt + 1)), cancellationToken);
            }
        }
        throw new InvalidOperationException("Wikipedia API retries exhausted.");
    }

    internal static bool TryArticleTitle(string url, out string title) =>
        TryArticleTitle(url, "en", out title);

    internal static bool TryArticleTitle(string url, string language, out string title)
    {
        title = "";
        if (!Regex.IsMatch(language, @"\A[a-z][a-z0-9-]{0,19}\z", RegexOptions.CultureInvariant)
            || !Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps || uri.Host != $"{language}.wikipedia.org"
            || !uri.IsDefaultPort || uri.UserInfo.Length != 0
            || !uri.AbsolutePath.StartsWith("/wiki/", StringComparison.Ordinal)
            || uri.Query.Length != 0 || uri.Fragment.Length != 0)
            return false;
        title = Uri.UnescapeDataString(uri.AbsolutePath[6..]).Replace('_', ' ');
        if (title.Length == 0 || title.Contains('|'))
        {
            title = "";
            return false;
        }
        return true;
    }

    private sealed record Observation(long ObservationId, string SourceId, string PostalCode, string? City,
        string? StateIso, decimal? Latitude, decimal? Longitude, string? StatKey, long? Population, string? AreaCode);
    internal sealed record Article(string Title, long? PageId, long? RevisionId, string? WikidataItem,
        decimal? Latitude, decimal? Longitude, string Status, Dictionary<string, string> Fields);
}

internal sealed class WikipediaApiException(string? code, string? message)
    : InvalidOperationException($"Wikipedia API error {code}: {message}")
{
    internal string? Code { get; } = code;
}

internal static class WikipediaInfoboxFields
{
    private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["code_postal"] = "postal_code",
        ["plz"] = "postal_code",
        ["vorwahl"] = "area_code",
        ["código_postal"] = "postal_code"
    };

    private static readonly HashSet<string> Fields = new(StringComparer.OrdinalIgnoreCase)
    {
        "name", "official_name", "native_name", "settlement_type", "subdivision_name",
        "subdivision_name1", "subdivision_name2", "postal_code", "postal_code_type",
        "postcode", "postalcode", "zip_code", "area_code", "area_codes", "dial_code", "dialing_code"
    };

    internal static Dictionary<string, string> Extract(string content)
    {
        content = Regex.Replace(content, @"<!--.*?-->", "", RegexOptions.Singleline);
        var start = Regex.Match(content, @"\{\{\s*infobox(?:[ _]|(?=\|))",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!start.Success)
            return [];
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var duplicates = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var depth = 1;
        var links = 0;
        var segment = start.Index + 2;
        for (var i = segment; i < content.Length - 1; i++)
        {
            var pair = content.AsSpan(i, 2);
            if (pair.SequenceEqual("{{")) { depth++; i++; continue; }
            if (pair.SequenceEqual("}}"))
            {
                depth--;
                if (depth == 0)
                {
                    Add(content[segment..i], result, duplicates);
                    return result;
                }
                i++;
                continue;
            }
            if (pair.SequenceEqual("[[")) { links++; i++; continue; }
            if (pair.SequenceEqual("]]")) { links--; i++; continue; }
            if (content[i] == '|' && depth == 1 && links == 0)
            {
                Add(content[segment..i], result, duplicates);
                segment = i + 1;
            }
        }
        return [];
    }

    private static void Add(string segment, Dictionary<string, string> result, HashSet<string> duplicates)
    {
        var equals = segment.IndexOf('=');
        if (equals < 0) return;
        var key = segment[..equals].Trim().Replace(' ', '_');
        var value = segment[(equals + 1)..].Trim();
        if (Aliases.TryGetValue(key, out var canonical))
            key = canonical;
        if (!Fields.Contains(key))
            return;
        key = key.ToLowerInvariant();
        if (!duplicates.Add(key))
        {
            result.Remove(key);
            return;
        }
        if (value.Length is 0 or > 120
            || !Regex.IsMatch(value, @"\A[\p{L}\p{M}\p{Nd} .,+()/\-]+\z", RegexOptions.CultureInvariant))
            return;
        result.Add(key, value);
    }
}
