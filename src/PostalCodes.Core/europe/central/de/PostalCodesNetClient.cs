namespace PostalCodes.Core;

public sealed class PostalCodesNetClient(HttpClient httpClient)
{
    public static Uri GetUrl(string countrySlug, string postcode)
    {
        if (string.IsNullOrWhiteSpace(countrySlug)
            || countrySlug.Any(c => !char.IsAsciiLetterLower(c) && c != '-')
            || countrySlug.StartsWith('-') || countrySlug.EndsWith('-'))
        {
            throw new ArgumentException("The country slug must contain lowercase letters and internal hyphens.", nameof(countrySlug));
        }
        ArgumentException.ThrowIfNullOrWhiteSpace(postcode);
        return new Uri($"https://postal-codes.net/codes/{countrySlug}/{Uri.EscapeDataString(postcode)}/");
    }

    public async Task<PostalCodesNetLookup> FindAsync(
        string countrySlug,
        string postcode,
        string cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var url = GetUrl(countrySlug, postcode);
        var page = await new CachedHtmlReferenceClient(httpClient).ReadAsync(
            url, cacheDirectory, forceDownload,
            html => { _ = PostalCodesNetParser.Parse(html, url, postcode); }, cancellationToken);
        var place = page.Html is null ? null : PostalCodesNetParser.Parse(page.Html, url, postcode);
        return new PostalCodesNetLookup(
            place, page.Html is null ? "not-found" : place is null ? "missing-stats" : "matched",
            url, page.RetrievedAtUtc, page.ContentSha256);
    }
}

public sealed record PostalCodesNetLookup(
    PostalCodesNetPlace? Place,
    string Status,
    Uri SourceUrl,
    DateTimeOffset RetrievedAtUtc,
    string? ContentSha256);
