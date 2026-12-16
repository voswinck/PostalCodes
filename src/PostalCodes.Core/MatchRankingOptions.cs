namespace PostalCodes.Core;

public sealed record MatchRankingOptions
{
    public static MatchRankingOptions Default { get; } = new();

    public decimal StatisticalKeyWeight { get; init; } = 40m;
    public decimal NameWeight { get; init; } = 28m;
    public decimal Admin1Weight { get; init; } = 10m;
    public decimal Admin2Weight { get; init; } = 8m;
    public decimal SpatialWeight { get; init; } = 8m;
    public decimal PopulationWeight { get; init; } = 5m;
    public decimal AdministrativeCenterWeight { get; init; } = 1m;
    public int MinimumNameSimilarity { get; init; } = 72;
    public double MaximumSpatialDistanceKilometers { get; init; } = 100d;
    public decimal PolygonOverlapWeight { get; init; } = 70m;
    public decimal AreaCodeNameWeight { get; init; } = 22m;
    public decimal AreaCodeSubdivisionWeight { get; init; } = 8m;
    public decimal HighConfidenceScore { get; init; } = 70m;
    public decimal MediumConfidenceScore { get; init; } = 25m;
}
