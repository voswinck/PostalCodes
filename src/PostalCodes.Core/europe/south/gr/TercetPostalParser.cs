using System.Text;

namespace PostalCodes.Core;

public sealed record TercetPostalRecord(string Nuts3, string PostalCode);

public static class TercetPostalParser
{
    public static IEnumerable<TercetPostalRecord> Parse(Stream stream)
    {
        using var reader = new StreamReader(
            stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var header = reader.ReadLine()
            ?? throw new InvalidDataException("TERCET postal file is empty.");
        if (!header.Equals("NUTS3;CODE", StringComparison.Ordinal))
            throw new InvalidDataException("TERCET postal file has an unexpected header.");
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var fields = line.Split(';')
                .Select(value => value.Trim().Trim('\''))
                .ToArray();
            if (fields.Length != 2
                || !System.Text.RegularExpressions.Regex.IsMatch(
                    fields[0], @"^[A-Z]{2}\d{3}$",
                    System.Text.RegularExpressions.RegexOptions.CultureInvariant)
                || !System.Text.RegularExpressions.Regex.IsMatch(
                    fields[1], @"^\d{5}$",
                    System.Text.RegularExpressions.RegexOptions.CultureInvariant))
                throw new InvalidDataException("Invalid TERCET postal record.");
            yield return new TercetPostalRecord(fields[0], fields[1]);
        }
    }
}
