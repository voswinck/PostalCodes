namespace PostalCodes.Core;

public sealed record IrishCityReference(
    string StatisticalSystem, string StatKey, string Name, long? Population,
    bool InfoboxMatched, string Evidence, bool IsPrimaryTown = false, string? PrimaryCountyIso = null);

public sealed record RankedIrishCity(IrishCityReference Place, int Rank, decimal Score, string Confidence);

public static class IrishCityRanker
{
    public static IReadOnlyList<RankedIrishCity> Rank(string? postalCity, IEnumerable<IrishCityReference> references)
    {
        var normalized = GeographicMatcher.NormalizePlaceName(postalCity ?? "");
        return references.Select(reference => new
            {
                Place = reference,
                Score = reference.IsPrimaryTown
                    ? 110m
                    : normalized.Length > 0 && GeographicMatcher.NormalizePlaceName(reference.Name) == normalized
                    ? 100m : reference.InfoboxMatched ? 95m : 90m
            })
            .GroupBy(candidate => (candidate.Place.StatisticalSystem, candidate.Place.StatKey))
            .Select(group => group.OrderByDescending(candidate => candidate.Score)
                .ThenBy(candidate => candidate.Place.Name, StringComparer.Ordinal)
                .ThenBy(candidate => candidate.Place.Evidence, StringComparer.Ordinal).First())
            .OrderByDescending(candidate => candidate.Score)
            .ThenByDescending(candidate => candidate.Place.Population ?? -1)
            .ThenBy(candidate => candidate.Place.Name, StringComparer.Ordinal)
            .Take(10)
            .Select((candidate, index) => new RankedIrishCity(candidate.Place, index + 1, candidate.Score,
                candidate.Place.IsPrimaryTown || candidate.Place.InfoboxMatched ? "medium" : "low"))
            .ToArray();
    }
}
