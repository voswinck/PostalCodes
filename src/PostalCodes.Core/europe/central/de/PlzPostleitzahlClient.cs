namespace PostalCodes.Core;

public sealed class PlzPostleitzahlClient(HttpClient httpClient)
{
    public static Uri GetUrl(string postcode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(postcode);
        if (postcode.Length != 5 || postcode.Any(c => !char.IsAsciiDigit(c)))
        {
            throw new ArgumentException("A five-digit German postcode is required.", nameof(postcode));
        }
        return new Uri($"https://www.plz-postleitzahlsuche.de/plzinfo.cfm?parm={postcode}");
    }

    public async Task<PlzPostleitzahlLookup> FindAsync(
        string postcode,
        string cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var url = GetUrl(postcode);
        var page = await new CachedHtmlReferenceClient(httpClient).ReadAsync(
            url, cacheDirectory, forceDownload,
            _ => { }, cancellationToken);
        string? city = null;
        var status = page.Html is null ? "not-found" : "missing-ort";
        if (page.Html is not null)
        {
            try
            {
                city = PlzPostleitzahlParser.ParseCity(page.Html, postcode);
                if (city is not null) status = "matched";
            }
            catch (InvalidDataException exception)
                when (exception.Message.Contains("Conflicting ", StringComparison.Ordinal))
            {
                status = "ambiguous";
            }
        }
        return new PlzPostleitzahlLookup(
            city, status,
            url, page.RetrievedAtUtc, page.ContentSha256);
    }
}

public sealed record PlzPostleitzahlLookup(
    string? City,
    string Status,
    Uri SourceUrl,
    DateTimeOffset RetrievedAtUtc,
    string? ContentSha256);
