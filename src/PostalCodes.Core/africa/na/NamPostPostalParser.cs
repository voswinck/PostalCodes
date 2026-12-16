using AngleSharp.Html.Parser;

namespace PostalCodes.Core;

public sealed record NamPostPostalRecord(string Region, string Place, string PostalCode);

public static class NamPostPostalParser
{
    public static IEnumerable<NamPostPostalRecord> Parse(string html)
    {
        var document = new HtmlParser().ParseDocument(html);
        var count = 0;
        foreach (var table in document.QuerySelectorAll("table"))
        {
            var region = table.QuerySelector("th")?.TextContent.Trim()
                .Replace(" REGION", "", StringComparison.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(region)) continue;
            foreach (var row in table.QuerySelectorAll("tr"))
            {
                var cells = row.QuerySelectorAll("td");
                if (cells.Length != 2) continue;
                var place = cells[0].TextContent.Trim();
                var postalCode = cells[1].TextContent.Trim();
                if (place.Length == 0 || postalCode.Length != 5
                    || postalCode.Any(character => !char.IsAsciiDigit(character)))
                    throw new InvalidDataException(
                        $"Invalid NamPost row in region '{region}'.");
                count++;
                yield return new NamPostPostalRecord(region, place, postalCode);
            }
        }

        if (count == 0)
            throw new InvalidDataException("NamPost page contains no postal-code tables.");
    }
}
