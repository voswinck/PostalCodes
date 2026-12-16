namespace PostalCodes.Core;

public sealed record FrenchCommuneReference
{
    public required string InseeCode { get; init; }
    public required string Name { get; init; }
    public string? RegionCode { get; init; }
    public string? DepartmentCode { get; init; }
    public string? ParentInseeCode { get; init; }
    public required IReadOnlyCollection<string> PostalCodes { get; init; }
    public decimal? Latitude { get; init; }
    public decimal? Longitude { get; init; }
    public long? Population { get; init; }
    public int? PopulationYear { get; init; }
    public string PopulationGeography { get; init; } = "municipality";
    public bool HasCogIdentity { get; init; }
}
