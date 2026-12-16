namespace PostalCodes.Core;

public interface ISourceAdapter
{
    string AdapterId { get; }

    IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        CancellationToken cancellationToken);
}

public sealed record IngestRequest(
    IReadOnlyCollection<string> Countries,
    string? CacheDirectory = null,
    bool ForceDownload = false);
