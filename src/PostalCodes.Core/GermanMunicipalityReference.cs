namespace PostalCodes.Core;

public sealed record GermanMunicipalityReference
{
    public required string Ars { get; init; }
    public required string Ags { get; init; }
    public required string Name { get; init; }
    public string? AdministrativeSeatName { get; init; }
    public string? AdministrativeSeatPostalCode { get; init; }
    public string? AdministrativeSeatCity { get; init; }
    public string? StateIso { get; init; }
    public string? StateCode { get; init; }
    public string? DistrictCode { get; init; }
    public decimal? Latitude { get; init; }
    public decimal? Longitude { get; init; }
    public long? Population { get; init; }
    public int? PopulationYear { get; init; }
    public decimal? AreaSquareKilometers { get; init; }
    public string? StatisticalPortalSourceVersion { get; init; }
    public string? BkgSourceVersion { get; init; }
}
