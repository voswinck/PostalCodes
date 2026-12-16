namespace PostalCodes.Core;

public sealed class DoogalPostcodeClient(HttpClient httpClient)
{
    public async Task<DoogalCityLookup> FindAsync(
        string postcode, string cacheDirectory, bool forceDownload, CancellationToken cancellationToken)
    {
        var url = new Uri($"https://www.doogal.co.uk/ShowMap?postcode={Uri.EscapeDataString(postcode)}");
        var page = await new CachedHtmlReferenceClient(httpClient).ReadAsync(
            url, cacheDirectory, forceDownload,
            html => _ = DoogalPostcodeParser.ParsePostTown(html, postcode), cancellationToken);
        var city = page.Html is null ? null : DoogalPostcodeParser.ParsePostTown(page.Html, postcode);
        return new DoogalCityLookup(city, url, page.RetrievedAtUtc, page.ContentSha256);
    }
}

public sealed record DoogalCityLookup(string? City, Uri Url, DateTimeOffset RetrievedAtUtc, string? ContentSha256);
