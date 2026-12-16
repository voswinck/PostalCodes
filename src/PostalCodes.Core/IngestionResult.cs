namespace PostalCodes.Core;

public sealed record IngestionResult(
    Guid RunId,
    string SourceId,
    long RecordsRead,
    long RecordsInsertedOrUpdated,
    long RecordsRejected,
    TimeSpan Duration);
