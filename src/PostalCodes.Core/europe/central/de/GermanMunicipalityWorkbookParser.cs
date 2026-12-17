using System.Globalization;
using System.Text;
using ExcelDataReader;

namespace PostalCodes.Core;

public static class GermanMunicipalityWorkbookParser
{
    public static IReadOnlyCollection<GermanMunicipalityReference> ParseStatisticalPortal(
        Stream workbook)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        using var reader = ExcelReaderFactory.CreateReader(workbook);
        return ParseStatisticalPortal(reader);
    }

    public static IReadOnlyCollection<GermanMunicipalityReference> ParseBkg(
        Stream workbook)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        using var reader = ExcelReaderFactory.CreateReader(workbook);
        return ParseBkg(reader);
    }

    public static IReadOnlyCollection<GermanMunicipalityReference> Merge(
        IReadOnlyCollection<GermanMunicipalityReference> statisticalPortal,
        IReadOnlyCollection<GermanMunicipalityReference> bkg)
    {
        var portalByAgs = statisticalPortal.ToDictionary(x => x.Ags, StringComparer.Ordinal);
        var bkgByAgs = bkg.ToDictionary(x => x.Ags, StringComparer.Ordinal);

        return portalByAgs.Keys
            .Union(bkgByAgs.Keys, StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .Select(ags =>
            {
                portalByAgs.TryGetValue(ags, out var portal);
                bkgByAgs.TryGetValue(ags, out var geometry);
                var name = geometry?.Name ?? portal?.Name
                    ?? throw new InvalidDataException($"Municipality {ags} has no name.");

                return new GermanMunicipalityReference
                {
                    Ars = geometry?.Ars ?? portal?.Ars ?? ags,
                    Ags = ags,
                    Name = name,
                    AdministrativeSeatName = portal?.AdministrativeSeatName,
                    AdministrativeSeatPostalCode = portal?.AdministrativeSeatPostalCode,
                    AdministrativeSeatCity = portal?.AdministrativeSeatCity,
                    StateIso = StateIsoFromCode(ags[..2]),
                    StateCode = ags[..2],
                    DistrictCode = ags[..5],
                    Latitude = geometry?.Latitude,
                    Longitude = geometry?.Longitude,
                    Population = geometry?.Population ?? portal?.Population,
                    PopulationYear = geometry?.PopulationYear ?? portal?.PopulationYear,
                    AreaSquareKilometers = geometry?.AreaSquareKilometers ?? portal?.AreaSquareKilometers,
                    StatisticalPortalSourceVersion = portal?.StatisticalPortalSourceVersion,
                    BkgSourceVersion = geometry?.BkgSourceVersion
                };
            })
            .ToArray();
    }

    private static IReadOnlyCollection<GermanMunicipalityReference> ParseStatisticalPortal(
        IExcelDataReader reader)
    {
        var targetSheetFound = false;
        var result = new Dictionary<string, GermanMunicipalityReference>(StringComparer.Ordinal);
        do
        {
            if (!string.Equals(reader.Name, "Anschriften_31_01_2026", StringComparison.Ordinal))
            {
                continue;
            }

            targetSheetFound = true;
            var headers = ReadUntilHeaders(
                reader,
                ["Satzart", "Amtlicher Gemeindeschlüssel (AGS)", "Gemeinde/Stadt"]);
            while (reader.Read())
            {
                var values = ReadRow(reader);
                if (Get(values, headers, "Satzart") != "60")
                {
                    continue;
                }

                var ags = Get(values, headers, "Amtlicher Gemeindeschlüssel (AGS)");
                if (ags.Length != 8)
                {
                    throw new InvalidDataException(
                        $"Invalid AGS '{ags}' in Anschriften_31_01_2026.");
                }

                var ars = Get(values, headers, "Amtlicher Regionalschlüssel (ARS)");
                result[ags] = new GermanMunicipalityReference
                {
                    Ars = ars,
                    Ags = ags,
                    Name = Get(values, headers, "Gemeinde/Stadt"),
                    AdministrativeSeatName = EmptyToNull(Get(values, headers, "Verwaltungssitz")),
                    AdministrativeSeatPostalCode = NormalizePostalCode(
                        Get(values, headers, "PLZ")),
                    AdministrativeSeatCity = EmptyToNull(Get(values, headers, "Ort")),
                    StateCode = ags[..2],
                    DistrictCode = ags[..5],
                    Population = ParseLong(values, headers, "insgesamt"),
                    PopulationYear = 2024,
                    AreaSquareKilometers = ParseDecimal(values, headers, "in km2"),
                    StatisticalPortalSourceVersion = "2026-01-31"
                };
            }
        } while (reader.NextResult());

        if (!targetSheetFound)
        {
            throw new InvalidDataException(
                "Workbook does not contain sheet 'Anschriften_31_01_2026'.");
        }

        return result.Values.ToArray();
    }

    private static IReadOnlyCollection<GermanMunicipalityReference> ParseBkg(
        IExcelDataReader reader)
    {
        var attributes = new Dictionary<string, BkgAttributeRow>(StringComparer.Ordinal);
        var points = new Dictionary<string, BkgPointRow>(StringComparer.Ordinal);
        do
        {
            if (string.Equals(reader.Name, "VGTB_ATT_VG", StringComparison.Ordinal))
            {
                var headers = ReadHeaders(reader);
                while (reader.Read())
                {
                    var values = ReadRow(reader);
                    var ags = Get(values, headers, "AGS");
                    if (string.IsNullOrWhiteSpace(ags))
                    {
                        continue;
                    }

                    attributes[ags] = new BkgAttributeRow(
                        Get(values, headers, "ARS"),
                        ags,
                        Get(values, headers, "GEN"),
                        ParseLong(values, headers, "EWZ"),
                        ParseDecimal(values, headers, "KFL"));
                }
            }
            else if (string.Equals(reader.Name, "VG250_PK", StringComparison.Ordinal))
            {
                var headers = ReadHeaders(reader);
                while (reader.Read())
                {
                    var values = ReadRow(reader);
                    var ags = Get(values, headers, "AGS");
                    if (string.IsNullOrWhiteSpace(ags))
                    {
                        continue;
                    }

                    points[ags] = new BkgPointRow(
                        Get(values, headers, "GEN"),
                        ParseDecimal(values, headers, "LAT_DEZ"),
                        ParseDecimal(values, headers, "LON_DEZ"));
                }
            }
        } while (reader.NextResult());

        if (attributes.Count == 0 || points.Count == 0)
        {
            throw new InvalidDataException(
                "BKG workbook is missing VGTB_ATT_VG attributes or VG250_PK points.");
        }

        return attributes
            .Where(x => x.Key.Length == 8)
            .Select(x =>
            {
                points.TryGetValue(x.Key, out var point);
                return new GermanMunicipalityReference
                {
                    Ars = x.Value.Ars,
                    Ags = x.Key,
                    Name = point?.Name ?? x.Value.Name,
                    StateCode = x.Key[..2],
                    DistrictCode = x.Key[..5],
                    Latitude = point?.Latitude,
                    Longitude = point?.Longitude,
                    Population = x.Value.Population,
                    PopulationYear = 2025,
                    AreaSquareKilometers = x.Value.AreaSquareKilometers,
                    BkgSourceVersion = "2025-12-31"
                };
            })
            .ToArray();
    }

    private static Dictionary<string, int> ReadUntilHeaders(
        IExcelDataReader reader,
        IReadOnlyCollection<string> requiredHeaders)
    {
        while (reader.Read())
        {
            var values = ReadRow(reader);
            var headers = HeaderMap(values);
            if (requiredHeaders.All(headers.ContainsKey))
            {
                return headers;
            }
        }

        throw new InvalidDataException(
            $"Required worksheet headers were not found: {string.Join(", ", requiredHeaders)}.");
    }

    private static Dictionary<string, int> ReadHeaders(IExcelDataReader reader)
    {
        if (!reader.Read())
        {
            throw new InvalidDataException("Worksheet has no header row.");
        }

        return HeaderMap(ReadRow(reader));
    }

    private static Dictionary<string, int> HeaderMap(IReadOnlyList<string> values)
    {
        var headers = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var index = 0; index < values.Count; index++)
        {
            var header = values[index].Trim();
            if (header.Length > 0 && !headers.ContainsKey(header))
            {
                headers[header] = index;
            }
        }

        return headers;
    }

    private static IReadOnlyList<string> ReadRow(IExcelDataReader reader)
    {
        var values = new string[reader.FieldCount];
        for (var index = 0; index < reader.FieldCount; index++)
        {
            values[index] = reader.IsDBNull(index)
                ? string.Empty
                : Convert.ToString(
                    reader.GetValue(index),
                    CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
        }

        return values;
    }

    private static string Get(
        IReadOnlyList<string> values,
        IReadOnlyDictionary<string, int> headers,
        string header)
    {
        return headers.TryGetValue(header, out var index) && index < values.Count
            ? values[index]
            : string.Empty;
    }

    private static long? ParseLong(
        IReadOnlyList<string> values,
        IReadOnlyDictionary<string, int> headers,
        string header)
    {
        var value = Get(values, headers, header);
        return long.TryParse(
            value,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var parsed)
            ? parsed
            : null;
    }

    private static decimal? ParseDecimal(
        IReadOnlyList<string> values,
        IReadOnlyDictionary<string, int> headers,
        string header)
    {
        var value = Get(values, headers, header);
        return decimal.TryParse(
            value,
            NumberStyles.Number | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture,
            out var parsed)
            ? parsed
            : null;
    }

    private static string? NormalizePostalCode(string value)
    {
        var trimmed = value.Trim();
        if (trimmed.Length == 0)
        {
            return null;
        }

        if (decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out var numeric))
        {
            return ((long)numeric).ToString("D5", CultureInfo.InvariantCulture);
        }

        return trimmed;
    }

    private static string? EmptyToNull(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static string? StateIsoFromCode(string code)
    {
        return code switch
        {
            "01" => "DE-SH",
            "02" => "DE-HH",
            "03" => "DE-NI",
            "04" => "DE-HB",
            "05" => "DE-NW",
            "06" => "DE-HE",
            "07" => "DE-RP",
            "08" => "DE-BW",
            "09" => "DE-BY",
            "10" => "DE-SL",
            "11" => "DE-BE",
            "12" => "DE-BB",
            "13" => "DE-MV",
            "14" => "DE-SN",
            "15" => "DE-ST",
            "16" => "DE-TH",
            _ => null
        };
    }

    private sealed record BkgAttributeRow(
        string Ars,
        string Ags,
        string Name,
        long? Population,
        decimal? AreaSquareKilometers);

    private sealed record BkgPointRow(
        string Name,
        decimal? Latitude,
        decimal? Longitude);
}
