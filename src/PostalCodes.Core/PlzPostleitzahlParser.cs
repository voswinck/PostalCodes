using System.Text.RegularExpressions;
using AngleSharp.Html.Parser;

namespace PostalCodes.Core;

public static class PlzPostleitzahlParser
{
    public static string? ParseCity(string html, string postcode)
    {
        var document = new HtmlParser().ParseDocument(html);
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in document.QuerySelectorAll("div.row-fluid"))
        {
            var cells = row.Children.Where(cell =>
                cell.ClassList.Contains("span3") || cell.ClassList.Contains("span6")).ToArray();
            if (cells.Length != 2)
            {
                continue;
            }
            var label = Clean(cells[0].TextContent).TrimEnd(':');
            if (label is not ("PLZ" or "Ort" or "Land"))
            {
                continue;
            }
            var value = Clean(cells[1].TextContent);
            if (!fields.TryAdd(label, value) && fields[label] != value)
            {
                throw new InvalidDataException($"Conflicting PLZ-PostleitzahlSuche {label} values for {postcode}.");
            }
        }

        if (!fields.TryGetValue("PLZ", out var foundPostcode))
        {
            return null;
        }
        if (foundPostcode != postcode
            || (fields.TryGetValue("Land", out var country) && country != "Deutschland"))
        {
            throw new InvalidDataException($"PLZ-PostleitzahlSuche page does not match German postcode {postcode}.");
        }
        if (!fields.TryGetValue("Ort", out var city)
            || city is "" or "-" or "\u2014" or "N/A")
        {
            return null;
        }
        if (city.Length > 200)
        {
            throw new InvalidDataException($"PLZ-PostleitzahlSuche Ort is too long for {postcode}.");
        }
        return city;
    }

    private static string Clean(string value) => Regex.Replace(value, @"\s+", " ").Trim();
}
