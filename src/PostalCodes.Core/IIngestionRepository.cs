namespace PostalCodes.Core;

public interface IIngestionRepository : IAsyncDisposable
{
    Task InitializeAsync(CancellationToken cancellationToken);

    Task<Guid> StartRunAsync(SourceManifest source, IngestRequest request, CancellationToken cancellationToken);

    Task<long> UpsertBatchAsync(
        Guid runId,
        SourceManifest source,
        IReadOnlyCollection<PostalCodeRecord> records,
        CancellationToken cancellationToken);

    Task CompleteRunAsync(
        Guid runId,
        long recordsRead,
        long recordsWritten,
        long recordsRejected,
        CancellationToken cancellationToken);

    Task FailRunAsync(Guid runId, string error, CancellationToken cancellationToken);
}
