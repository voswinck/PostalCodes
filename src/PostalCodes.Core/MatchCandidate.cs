namespace PostalCodes.Core;

public sealed record StatisticalPlaceRecord
{
    public required string CountryIso { get; init; }
    public required string StatisticalSystem { get; init; }
    public required string StatKey { get; init; }
    public required string Name { get; init; }
    public string? StateIso { get; init; }
    public string? Admin1Code { get; init; }
    public string? Admin2Code { get; init; }
    public string? Hasc { get; init; }
    public decimal? Latitude { get; init; }
    public decimal? Longitude { get; init; }
    public long? Population { get; init; }
    public int? PopulationYear { get; init; }
    public string? PopulationGeography { get; init; }
    public bool IsAdministrativeCenter { get; init; }
    public required string SourceId { get; init; }
    public string? SourceVersion { get; init; }
    public IReadOnlyCollection<string> CrossReferencePostalCodes { get; init; } = [];
    public string CrossReferenceRelationship { get; init; } = "administrative-seat";
}

public sealed record PlaceMatchInput(
    PostalCodeRecord PostalRecord,
    StatisticalPlaceRecord Place,
    bool AdministrativeKeyMatched = false,
    bool PostalCodeReferenceMatched = false);

public sealed record RankedPlaceMatch
{
    public required StatisticalPlaceRecord Place { get; init; }
    public required string Method { get; init; }
    public required string Confidence { get; init; }
    public required decimal Score { get; init; }
    public required int NameSimilarity { get; init; }
    public double? DistanceKilometers { get; init; }
    public int Rank { get; init; }
}

public sealed record AreaCodeMatchInput(
    string CountryIso,
    string AreaCode,
    string? PlaceName,
    string? StateIso,
    string? Admin1Code = null,
    string? Admin2Code = null,
    decimal? OverlapPercent = null,
    bool IsOverlay = false,
    string? OverlayComplex = null);

public sealed record RankedAreaCodeMatch
{
    public required string AreaCode { get; init; }
    public required string Method { get; init; }
    public required string Confidence { get; init; }
    public required decimal Score { get; init; }
    public int Rank { get; init; }
}
