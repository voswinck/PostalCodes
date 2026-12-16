using System.Globalization;
using System.Text;

namespace PostalCodes.Core;

public static class GeographicMatcher
{
    public static IReadOnlyList<RankedPlaceMatch> RankPlaces(
        PostalCodeRecord postal,
        IEnumerable<PlaceMatchInput> candidates,
        MatchRankingOptions? options = null)
    {
        options ??= MatchRankingOptions.Default;

        return candidates
            .Where(x => SameCountry(postal.CountryIso, x.Place.CountryIso))
            .Where(x =>
                x.PostalCodeReferenceMatched
                || !HasContradictoryState(postal, x.Place))
            .Select(x => ScorePlace(postal, x, options))
            .Where(x => x is not null)
            .OrderByDescending(x => x!.Score)
            .ThenByDescending(x => x!.Place.Population ?? -1)
            .ThenByDescending(x => x!.Place.IsAdministrativeCenter)
            .ThenBy(x => x!.Place.Name, StringComparer.OrdinalIgnoreCase)
            .Select((x, index) => x! with { Rank = index + 1 })
            .ToArray();
    }

    public static IReadOnlyList<RankedAreaCodeMatch> RankAreaCodes(
        PostalCodeRecord postal,
        IEnumerable<AreaCodeMatchInput> candidates,
        MatchRankingOptions? options = null)
    {
        options ??= MatchRankingOptions.Default;

        return candidates
            .Where(x => SameCountry(postal.CountryIso, x.CountryIso))
            .Where(x => !HasContradictoryState(postal, x.StateIso, x.Admin1Code))
            .Select(x => ScoreAreaCode(postal, x, options))
            .OrderByDescending(x => x.Score)
            .ThenBy(x => x.AreaCode, StringComparer.Ordinal)
            .Select((x, index) => x with { Rank = index + 1 })
            .ToArray();
    }

    public static string NormalizePlaceName(string value)
    {
        var normalized = value.Trim().Normalize(NormalizationForm.FormD);
        var buffer = new StringBuilder(normalized.Length);
        foreach (var character in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark
                && (char.IsLetterOrDigit(character)))
            {
                buffer.Append(char.ToUpperInvariant(character));
            }
        }

        return buffer.ToString();
    }

    public static int NameSimilarity(string? left, string? right)
    {
        var first = NormalizePlaceName(left ?? string.Empty);
        var second = NormalizePlaceName(right ?? string.Empty);
        if (first.Length == 0 || second.Length == 0)
        {
            return 0;
        }

        if (first == second)
        {
            return 100;
        }

        var distance = LevenshteinDistance(first, second);
        var maximum = Math.Max(first.Length, second.Length);
        return Math.Clamp((int)Math.Round((1d - (double)distance / maximum) * 100), 0, 100);
    }

    internal static double? DistanceKilometers(
        decimal? firstLatitude,
        decimal? firstLongitude,
        decimal? secondLatitude,
        decimal? secondLongitude)
    {
        if (!firstLatitude.HasValue || !firstLongitude.HasValue
            || !secondLatitude.HasValue || !secondLongitude.HasValue)
        {
            return null;
        }

        const double earthRadiusKilometers = 6371.0088;
        var latitude1 = DegreesToRadians((double)firstLatitude.Value);
        var longitude1 = DegreesToRadians((double)firstLongitude.Value);
        var latitude2 = DegreesToRadians((double)secondLatitude.Value);
        var longitude2 = DegreesToRadians((double)secondLongitude.Value);
        var latitudeDelta = latitude2 - latitude1;
        var longitudeDelta = longitude2 - longitude1;
        var haversine = Math.Pow(Math.Sin(latitudeDelta / 2), 2)
            + Math.Cos(latitude1) * Math.Cos(latitude2) * Math.Pow(Math.Sin(longitudeDelta / 2), 2);
        return earthRadiusKilometers * 2 * Math.Atan2(Math.Sqrt(haversine), Math.Sqrt(1 - haversine));
    }

    private static RankedPlaceMatch? ScorePlace(
        PostalCodeRecord postal,
        PlaceMatchInput candidate,
        MatchRankingOptions options)
    {
        var nameSimilarity = NameSimilarity(postal.City, candidate.Place.Name);
        var distance = DistanceKilometers(
            postal.Latitude,
            postal.Longitude,
            candidate.Place.Latitude,
            candidate.Place.Longitude);

        var administrativeMatch = SameCode(postal.Admin1Code, candidate.Place.Admin1Code);
        var subordinateAdministrativeMatch =
            SameCode(postal.Admin2Code, candidate.Place.Admin2Code);
        var statisticalKeyMatch = candidate.AdministrativeKeyMatched
            || SameCode(postal.StatKey, candidate.Place.StatKey);
        var postalCodeReferenceMatch = candidate.PostalCodeReferenceMatched;
        var populationScore = PopulationScore(candidate.Place.Population);
        var distanceScore = DistanceScore(distance);

        var score =
            (statisticalKeyMatch || postalCodeReferenceMatch ? options.StatisticalKeyWeight : 0m)
            + decimal.Divide(nameSimilarity, 100) * options.NameWeight
            + (administrativeMatch ? options.Admin1Weight : 0m)
            + (subordinateAdministrativeMatch ? options.Admin2Weight : 0m)
            + distanceScore * options.SpatialWeight
            + populationScore * options.PopulationWeight
            + (candidate.Place.IsAdministrativeCenter ? options.AdministrativeCenterWeight : 0m);

        if (!statisticalKeyMatch
            && !postalCodeReferenceMatch
            && nameSimilarity < options.MinimumNameSimilarity
            && !administrativeMatch
            && distance > options.MaximumSpatialDistanceKilometers)
        {
            return null;
        }

        var method = statisticalKeyMatch
            ? "statistical-key"
            : postalCodeReferenceMatch
                ? "postal-cross-reference"
            : nameSimilarity == 100
                ? "normalized-name"
                : administrativeMatch && subordinateAdministrativeMatch
                    ? "administrative-and-population"
                    : "multi-signal";

        return new RankedPlaceMatch
        {
            Place = candidate.Place,
            Method = method,
            Confidence = Confidence(score, options),
            Score = Math.Round(score, 4),
            NameSimilarity = nameSimilarity,
            DistanceKilometers = distance
        };
    }

    private static RankedAreaCodeMatch ScoreAreaCode(
        PostalCodeRecord postal,
        AreaCodeMatchInput candidate,
        MatchRankingOptions options)
    {
        var nameSimilarity = NameSimilarity(postal.City, candidate.PlaceName);
        var subdivisionMatch =
            SameCode(postal.StateIso, candidate.StateIso)
            || SameCode(postal.Admin2Code, candidate.Admin2Code)
            || SameCode(postal.Admin1Code, candidate.Admin1Code);
        var overlap = candidate.OverlapPercent is >= 0m and <= 100m
            ? candidate.OverlapPercent.Value / 100m
            : 0m;

        var score = overlap * options.PolygonOverlapWeight
            + decimal.Divide(nameSimilarity, 100) * options.AreaCodeNameWeight
            + (subdivisionMatch ? options.AreaCodeSubdivisionWeight : 0m);

        var method = overlap > 0m
            ? "polygon-overlap"
            : nameSimilarity == 100
                ? "normalized-place-name"
                : subdivisionMatch
                    ? "administrative-subdivision"
                    : "candidate-without-local-evidence";

        if (candidate.IsOverlay)
        {
            method += "-overlay";
        }

        return new RankedAreaCodeMatch
        {
            AreaCode = candidate.AreaCode,
            Method = method,
            Confidence = Confidence(score, options),
            Score = Math.Round(score, 4)
        };
    }

    private static bool HasContradictoryState(
        PostalCodeRecord postal,
        StatisticalPlaceRecord place)
    {
        return HasContradictoryState(postal, place.StateIso, place.Admin1Code);
    }

    private static bool HasContradictoryState(
        PostalCodeRecord postal,
        string? stateIso,
        string? admin1Code)
    {
        var postalState = postal.StateIso ?? postal.Admin1Code;
        return !string.IsNullOrWhiteSpace(postalState)
            && !string.IsNullOrWhiteSpace(stateIso ?? admin1Code)
            && !SameCode(postalState, stateIso)
            && !SameCode(postalState, admin1Code);
    }

    private static bool SameCountry(string? left, string? right)
    {
        return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
    }

    private static bool SameCode(string? left, string? right)
    {
        return !string.IsNullOrWhiteSpace(left)
            && !string.IsNullOrWhiteSpace(right)
            && string.Equals(left.Trim(), right.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private static decimal PopulationScore(long? population)
    {
        if (population is null or <= 0)
        {
            return 0m;
        }

        return (decimal)Math.Min(1d, Math.Log10(population.Value + 1d) / 8d);
    }

    private static decimal DistanceScore(double? distanceKilometers)
    {
        if (distanceKilometers is null)
        {
            return 0m;
        }

        return (decimal)Math.Exp(-distanceKilometers.Value / 25d);
    }

    private static string Confidence(decimal score, MatchRankingOptions options)
    {
        return score >= options.HighConfidenceScore
            ? "high"
            : score >= options.MediumConfidenceScore
                ? "medium"
                : "low";
    }

    private static int LevenshteinDistance(string left, string right)
    {
        var previous = Enumerable.Range(0, right.Length + 1).ToArray();
        var current = new int[right.Length + 1];

        for (var row = 1; row <= left.Length; row++)
        {
            current[0] = row;
            for (var column = 1; column <= right.Length; column++)
            {
                var substitution = left[row - 1] == right[column - 1]
                    ? 0
                    : 1;
                current[column] = Math.Min(
                    Math.Min(current[column - 1] + 1, previous[column] + 1),
                    previous[column - 1] + substitution);
            }

            (previous, current) = (current, previous);
        }

        return previous[right.Length];
    }

    private static double DegreesToRadians(double value)
    {
        return value * Math.PI / 180d;
    }
}
