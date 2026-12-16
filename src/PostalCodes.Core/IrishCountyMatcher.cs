namespace PostalCodes.Core;

public sealed record IrishTownCounty(string ArticleUrl, IReadOnlyList<string> CountyCodes);
public sealed record IrishCountyDecision(string? CountyIso, int TotalTowns, int CountyTowns, string Status);

public static class IrishCountyMatcher
{
    public static IrishCountyDecision Decide(IEnumerable<IrishTownCounty> references, string? primaryPlaceCountyIso = null)
    {
        var towns = references.GroupBy(reference => reference.ArticleUrl, StringComparer.Ordinal)
            .Select(group => group.SelectMany(reference => reference.CountyCodes).Distinct(StringComparer.Ordinal).ToArray())
            .ToArray();
        var candidates = towns.Where(codes => codes.Length == 1 && codes[0].StartsWith("IE-", StringComparison.Ordinal))
            .Select(codes => codes[0])
            .GroupBy(code => code, StringComparer.Ordinal).OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key, StringComparer.Ordinal).ToArray();
        var best = candidates.FirstOrDefault();
        var count = best?.Count() ?? 0;
        var unique = best is not null && count * 10 > towns.Length * 9;
        if (unique)
        {
            return new(best!.Key, towns.Length, count, "unique-above-90-percent");
        }

        if (primaryPlaceCountyIso is not null
            && primaryPlaceCountyIso.StartsWith("IE-", StringComparison.Ordinal))
        {
            var primaryCountyTowns = towns.Count(codes => codes.Contains(primaryPlaceCountyIso, StringComparer.Ordinal));
            return new(primaryPlaceCountyIso, towns.Length, primaryCountyTowns, "primary-place-county");
        }

        return new(null, towns.Length, count, "ambiguous-or-insufficient");
    }
}
