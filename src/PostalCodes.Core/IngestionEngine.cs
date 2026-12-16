using System.Diagnostics;

namespace PostalCodes.Core;

public sealed class IngestionEngine
{
    private const int BatchSize = 2_000;
    private readonly IIngestionRepository _repository;
    private readonly IReadOnlyDictionary<string, ISourceAdapter> _adapters;

    public IngestionEngine(
        IIngestionRepository repository,
        IEnumerable<ISourceAdapter> adapters)
    {
        _repository = repository;
        _adapters = adapters.ToDictionary(x => x.AdapterId, StringComparer.OrdinalIgnoreCase);
    }

    public async Task<IngestionResult> RunAsync(
        SourceManifest source,
        IngestRequest request,
        CancellationToken cancellationToken)
    {
        if (!source.Enabled)
        {
            throw new InvalidOperationException($"Source '{source.Id}' is disabled.");
        }

        if (!_adapters.TryGetValue(source.Adapter, out var adapter))
        {
            throw new NotSupportedException(
                $"No adapter is registered for source '{source.Id}' adapter type '{source.Adapter}'.");
        }

        var stopwatch = Stopwatch.StartNew();
        long recordsRead = 0;
        long recordsWritten = 0;
        long recordsRejected = 0;

        await _repository.InitializeAsync(cancellationToken);
        var runId = await _repository.StartRunAsync(source, request, cancellationToken);

        try
        {
            var batch = new List<PostalCodeRecord>(BatchSize);
            await foreach (var record in adapter.ReadAsync(source, request, cancellationToken))
            {
                recordsRead++;
                if (PostalCodeValidator.IsValid(record))
                {
                    batch.Add(record);
                }
                else
                {
                    recordsRejected++;
                }

                if (batch.Count == BatchSize)
                {
                    recordsWritten += await _repository.UpsertBatchAsync(
                        runId, source, batch, cancellationToken);
                    batch.Clear();
                }
            }

            if (batch.Count > 0)
            {
                recordsWritten += await _repository.UpsertBatchAsync(
                    runId, source, batch, cancellationToken);
            }

            await _repository.CompleteRunAsync(
                runId, recordsRead, recordsWritten, recordsRejected, cancellationToken);
            stopwatch.Stop();

            return new IngestionResult(
                runId,
                source.Id,
                recordsRead,
                recordsWritten,
                recordsRejected,
                stopwatch.Elapsed);
        }
        catch (Exception exception)
        {
            await _repository.FailRunAsync(runId, exception.Message, CancellationToken.None);
            throw;
        }
    }
}
