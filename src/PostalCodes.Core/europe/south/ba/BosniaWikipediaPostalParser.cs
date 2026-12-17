using System.Text.RegularExpressions;

namespace PostalCodes.Core;

public sealed record BosniaWikipediaPostalRecord(
    string PostalCode, string Place, string Operator);

public static partial class BosniaWikipediaPostalParser
{
    public static IEnumerable<BosniaWikipediaPostalRecord> Parse(string wikitext)
    {
        var count = 0;
        foreach (var match in PostalLine().Matches(wikitext).Cast<Match>())
        {
            var place = match.Groups["place"].Value;
            var link = LinkPlace().Match(place);
            if (link.Success)
            {
                place = link.Groups["title"].Value;
                if (place.Contains('|', StringComparison.Ordinal))
                    place = place[(place.IndexOf('|') + 1)..];
            }
            else
            {
                var template = IllPlace().Match(place);
                if (template.Success)
                    place = template.Groups["title"].Value;
            }
            place = place
                .Replace("]]", "", StringComparison.Ordinal)
                .Replace("[[", "", StringComparison.Ordinal)
                .Trim();
            if (place.Length == 0 || place.Length > 200)
                throw new InvalidDataException(
                    "Invalid place in Bosnia Wikipedia postal list.");
            count++;
            yield return new BosniaWikipediaPostalRecord(
                match.Groups["postcode"].Value,
                place,
                match.Groups["operator"].Value);
        }
        if (count == 0)
            throw new InvalidDataException(
                "Bosnia Wikipedia postal list contains no postcode records.");
    }

    [GeneratedRegex(
        @"(?m)^\*\s+(?<postcode>7\d{4}|8\d{4})\s+–\s+(?<place>.*?),\s+(?<operator>BH Pošta|Pošte Srpske|HP Mostar)\s*$",
        RegexOptions.CultureInvariant)]
    private static partial Regex PostalLine();

    [GeneratedRegex(
        @"\[\[(?<title>[^\]]+)\]\]",
        RegexOptions.CultureInvariant)]
    private static partial Regex LinkPlace();

    [GeneratedRegex(
        @"\{\{ill\|(?<title>[^|}]+)\|",
        RegexOptions.CultureInvariant)]
    private static partial Regex IllPlace();
}
