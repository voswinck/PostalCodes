using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;

namespace PostalCodes.Core;

public sealed class OsPostcodeAdapter(HttpClient httpClient) : ISourceAdapter
{
    public string AdapterId => "os-ngd-postcodes";

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        ValidateLicence(Environment.GetEnvironmentVariable("OS_DATA_LICENCE_EXPIRES_ON"), DateTime.UtcNow);
        var apiKey = Environment.GetEnvironmentVariable("OS_DOWNLOADS_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Set OS_DOWNLOADS_API_KEY in the environment; do not put credentials in manifests.");
        }

        if (!manifest.Settings.TryGetValue("region", out var region) || region is not ("GB" or "NI"))
        {
            throw new InvalidDataException("OS manifest requires region GB or NI.");
        }

        if (request.Countries.Any(country => !country.Equals("GB", StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException("Both OS GB and NI postcode sources use ISO country GB.");
        }

        var packageId = Environment.GetEnvironmentVariable(
            region == "GB" ? "OS_GB_POSTCODES_PACKAGE_ID" : "OS_NI_POSTCODES_PACKAGE_ID");
        if (string.IsNullOrWhiteSpace(packageId))
        {
            throw new InvalidOperationException($"Set OS_{region}_POSTCODES_PACKAGE_ID for a full CSV Postcode Unit Point package.");
        }

        var versionUrl = new Uri($"https://api.os.uk/downloads/v1/dataPackages/{Uri.EscapeDataString(packageId)}/versions/latest");
        using var response = await GetAsync(versionUrl, apiKey, cancellationToken);
        using var json = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        var root = json.RootElement;
        var format = root.TryGetProperty("format", out var formatValue)
            ? formatValue.GetString()
            : root.GetProperty("productFormat").GetString();
        if (root.GetProperty("supplyType").GetString() != "FULL"
            || !string.Equals(format, "CSV", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException("OS importer requires a FULL CSV supply, not change-only updates or GeoPackage.");
        }

        var version = root.GetProperty("id").GetString()
            ?? throw new InvalidDataException("OS package version has no id.");
        var directory = Path.GetFullPath(request.CacheDirectory ?? Path.Combine("cache", manifest.Id));
        Directory.CreateDirectory(directory);
        var paths = new List<string>();
        foreach (var download in root.GetProperty("downloads").EnumerateArray())
        {
            var fileName = download.GetProperty("fileName").GetString();
            if (fileName is null || !fileName.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var uri = new Uri(download.GetProperty("url").GetString()
                ?? throw new InvalidDataException("OS package download has no URL."));
            if (!IsApiUrl(uri) || !uri.AbsolutePath.StartsWith("/downloads/v1/dataPackages/", StringComparison.Ordinal))
            {
                throw new InvalidDataException("OS package returned an unexpected download URL.");
            }

            var hash = Convert.ToHexString(SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes($"{packageId}|{version}|{fileName}")));
            var path = Path.Combine(directory, hash + ".zip");
            if (request.ForceDownload || !File.Exists(path))
            {
                await DownloadAsync(uri, apiKey, path, cancellationToken);
            }

            await VerifyDownloadAsync(path, download, cancellationToken);
            paths.Add(path);
        }

        if (paths.Count == 0)
        {
            throw new InvalidDataException("OS full CSV package contains no ZIP downloads.");
        }

        var sourceUrl = $"https://api.os.uk/downloads/v1/dataPackages/{Uri.EscapeDataString(packageId)}/versions/{Uri.EscapeDataString(version)}";
        var retrievedAtUtc = DateTimeOffset.UtcNow;
        // Validate every file before yielding any rows to the repository.
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var path in paths)
        {
            foreach (var record in ReadArchive(path, region, sourceUrl, retrievedAtUtc))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!keys.Add(record.PostalCodeNormalized))
                {
                    throw new InvalidDataException("OS full supply contains duplicate current postcode units.");
                }
            }
        }

        if (keys.Count == 0)
        {
            throw new InvalidDataException("OS full supply contains no current postcode units.");
        }

        foreach (var path in paths)
        {
            foreach (var record in ReadArchive(path, region, sourceUrl, retrievedAtUtc))
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return record;
            }
        }
    }

    public static void ValidateLicence(string? expiry, DateTime utcNow)
    {
        if (!DateOnly.TryParseExact(expiry, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date)
            || date < DateOnly.FromDateTime(utcNow))
        {
            throw new InvalidOperationException(
                "Set OS_DATA_LICENCE_EXPIRES_ON (yyyy-MM-dd) to the confirmed, unexpired entitlement date. Exploration data is not for production or redistribution.");
        }
    }

    private static IEnumerable<PostalCodeRecord> ReadArchive(
        string path, string region, string sourceUrl, DateTimeOffset retrievedAtUtc)
    {
        using var archive = ZipFile.OpenRead(path);
        var entries = archive.Entries.Where(entry =>
            entry.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase)
            && entry.Name.Contains("postcodeunitpoint", StringComparison.OrdinalIgnoreCase)
            && !entry.Name.Contains("related", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (entries.Length == 0)
        {
            throw new InvalidDataException("OS archive contains no postcodeunitpoint CSV. Order only the Postcode Unit Point feature type.");
        }

        foreach (var entry in entries)
        {
            using var stream = entry.Open();
            foreach (var record in OsPostcodeCsvParser.Parse(stream, region, sourceUrl, retrievedAtUtc))
            {
                yield return record;
            }
        }
    }

    private async Task DownloadAsync(Uri uri, string apiKey, string path, CancellationToken cancellationToken)
    {
        var temporaryPath = path + ".partial";
        try
        {
            using var response = await GetAsync(uri, apiKey, cancellationToken);
            await using (var input = await response.Content.ReadAsStreamAsync(cancellationToken))
            await using (var output = File.Create(temporaryPath))
            {
                await input.CopyToAsync(output, cancellationToken);
            }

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

    private async Task<HttpResponseMessage> GetAsync(Uri uri, string apiKey, CancellationToken cancellationToken)
    {
        for (var redirects = 0; redirects < 5; redirects++)
        {
            if (uri.Scheme != Uri.UriSchemeHttps || !uri.IsDefaultPort || !string.IsNullOrEmpty(uri.UserInfo))
            {
                throw new InvalidDataException("OS download requires a public HTTPS URL.");
            }

            if (!IsApiUrl(uri)
                && !uri.Host.EndsWith(".amazonaws.com", StringComparison.OrdinalIgnoreCase)
                && !uri.Host.EndsWith(".os.uk", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("Unexpected OS download redirect host; review the provider endpoint before extending the allowlist.");
            }

            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            if (IsApiUrl(uri))
            {
                request.Headers.Add("key", apiKey);
            }

            HttpResponseMessage response;
            try
            {
                response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            }
            catch (HttpRequestException)
            {
                // Signed storage URLs must not appear in persisted ingestion errors.
                throw new HttpRequestException("OS Downloads connection failed; check network connectivity and provider availability.");
            }
            if (response.StatusCode is HttpStatusCode.TemporaryRedirect or HttpStatusCode.Redirect
                or HttpStatusCode.MovedPermanently or HttpStatusCode.SeeOther or HttpStatusCode.PermanentRedirect)
            {
                var location = response.Headers.Location;
                response.Dispose();
                uri = location is not null ? new Uri(uri, location)
                    : throw new InvalidDataException("OS redirect lacks a Location header.");
                continue;
            }

            if (!response.IsSuccessStatusCode)
            {
                var status = (int)response.StatusCode;
                response.Dispose();
                throw new HttpRequestException($"OS Downloads request failed with HTTP {status}; verify access and entitlement.");
            }

            return response;
        }

        throw new InvalidDataException("OS download exceeded the redirect limit.");
    }

    private static bool IsApiUrl(Uri uri) =>
        uri.Scheme == Uri.UriSchemeHttps && uri.IsDefaultPort
        && uri.Host.Equals("api.os.uk", StringComparison.OrdinalIgnoreCase);

    private static async Task VerifyDownloadAsync(string path, JsonElement download, CancellationToken cancellationToken)
    {
        if (download.TryGetProperty("size", out var size)
            && size.ValueKind == JsonValueKind.Number && new FileInfo(path).Length != size.GetInt64())
        {
            throw new InvalidDataException("OS download size mismatch; refresh with --force-download.");
        }

        if (download.TryGetProperty("md5", out var md5)
            && md5.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(md5.GetString()))
        {
            await using var stream = File.OpenRead(path);
            var actual = Convert.ToHexString(await MD5.HashDataAsync(stream, cancellationToken));
            if (!actual.Equals(md5.GetString(), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException("OS download checksum mismatch; refresh with --force-download.");
            }
        }
    }
}
