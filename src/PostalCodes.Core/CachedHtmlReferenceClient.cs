using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace PostalCodes.Core;

internal sealed class CachedHtmlReferenceClient(HttpClient httpClient)
{
    public async Task<CachedHtmlReferencePage> ReadAsync(
        Uri url,
        string cacheDirectory,
        bool forceDownload,
        Action<string> validate,
        CancellationToken cancellationToken)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(url.AbsoluteUri)));
        Directory.CreateDirectory(cacheDirectory);
        var path = Path.Combine(cacheDirectory, hash + ".html");
        string html;
        if (!forceDownload && File.Exists(path))
        {
            html = await File.ReadAllTextAsync(path, cancellationToken);
            validate(html);
        }
        else
        {
            var downloaded = await DownloadAsync(url, cancellationToken);
            if (downloaded is null)
            {
                return new CachedHtmlReferencePage(null, DateTimeOffset.UtcNow, null);
            }
            html = downloaded;
            validate(html);
            var temporary = path + ".tmp";
            try
            {
                await File.WriteAllTextAsync(temporary, html, cancellationToken);
                File.Move(temporary, path, overwrite: true);
            }
            finally
            {
                if (File.Exists(temporary))
                {
                    File.Delete(temporary);
                }
            }
        }

        return new CachedHtmlReferencePage(
            html, new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero),
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(html))));
    }

    private async Task<string?> DownloadAsync(Uri url, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 3; attempt++)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(250), cancellationToken);
            using var response = await httpClient.GetAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            if ((response.StatusCode == HttpStatusCode.TooManyRequests || (int)response.StatusCode >= 500)
                && attempt < 2)
            {
                var delay = response.Headers.RetryAfter?.Delta
                    ?? TimeSpan.FromSeconds(attempt + 1);
                if (delay > TimeSpan.FromMinutes(1))
                {
                    throw new HttpRequestException($"{url.Host} requested a retry delay longer than one minute.");
                }
                await Task.Delay(delay, cancellationToken);
                continue;
            }
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync(cancellationToken);
        }
        throw new HttpRequestException($"{url.Host} retries exhausted.");
    }
}

internal sealed record CachedHtmlReferencePage(
    string? Html,
    DateTimeOffset RetrievedAtUtc,
    string? ContentSha256);
