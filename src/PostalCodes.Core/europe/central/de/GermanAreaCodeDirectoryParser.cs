using System.Text;

namespace PostalCodes.Core;

public static class GermanAreaCodeDirectoryParser
{
    public static IReadOnlyCollection<GermanAreaCodeRecord> Parse(
        Stream stream,
        string sourceVersion)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        using var reader = new StreamReader(
            stream,
            Encoding.GetEncoding(1252),
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);
        var header = reader.ReadLine()
            ?? throw new InvalidDataException("BNetzA area-code CSV is empty.");
        if (!header.StartsWith(
            "Ortsnetzkennzahl;Ortsnetzname;KennzeichenAktiv",
            StringComparison.Ordinal))
        {
            throw new InvalidDataException("Unexpected BNetzA area-code CSV header.");
        }

        var records = new List<GermanAreaCodeRecord>();
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            if (string.IsNullOrWhiteSpace(line)
                || line.Trim('\r', '\n', '\u001A').Length == 0)
            {
                if (line.Contains('\u001A'))
                {
                    break;
                }

                continue;
            }

            var columns = line.Split(';');
            if (columns.Length != 3
                || string.IsNullOrWhiteSpace(columns[0])
                || string.IsNullOrWhiteSpace(columns[1]))
            {
                throw new InvalidDataException(
                    $"Invalid BNetzA area-code row: '{line[..Math.Min(line.Length, 120)]}'.");
            }

            if (columns[2] is not "0" and not "1")
            {
                throw new InvalidDataException(
                    $"Invalid active flag for BNetzA area code '{columns[0]}'.");
            }

            records.Add(new GermanAreaCodeRecord(
                columns[0].Trim(),
                columns[1].Trim(),
                columns[2] == "1",
                sourceVersion));
        }

        return records;
    }
}
