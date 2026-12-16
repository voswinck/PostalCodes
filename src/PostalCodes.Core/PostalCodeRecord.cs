namespace PostalCodes.Core;

public sealed record PostalCodeRecord
{
    public required string CountryIso { get; init; }
    public string? StateIso { get; init; }
    public required string PostalCode { get; init; }
    public required string PostalCodeNormalized { get; init; }
    public string? City { get; init; }
    public string? SuburbOrAddress { get; init; }
    public decimal? Latitude { get; init; }
    public decimal? Longitude { get; init; }
    public string? Hasc { get; init; }
    public string? HascRegionName { get; init; }
    public string? StatKey { get; init; }
    public long? Population { get; init; }
    public string? TimeZone { get; init; }
    public string? CountryCallingCode { get; init; }
    public string? AreaCode { get; init; }
    public string? Admin1Code { get; init; }
    public string? Admin1Name { get; init; }
    public string? Admin2Code { get; init; }
    public string? Admin2Name { get; init; }
    public string? Admin3Code { get; init; }
    public string? Admin3Name { get; init; }
    public int? CoordinateAccuracy { get; init; }
    public string? CoordinateSource { get; init; }
    public int? CoordinateAddressCount { get; init; }
    public required string SourceRecordKey { get; init; }
    public required string SourceUrl { get; init; }
    public DateTimeOffset RetrievedAtUtc { get; init; }
}
