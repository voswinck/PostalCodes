using System.Globalization;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace PostalCodes.Core;

public sealed class GeoNamesPostalAdapter : ISourceAdapter
{
    private readonly HttpClient _httpClient;

    public GeoNamesPostalAdapter(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private static double GetPositiveDoubleSetting(
        SourceManifest manifest,
        string name,
        double fallback)
    {
        if (!manifest.Settings.TryGetValue(name, out var raw)
            || !double.TryParse(
                raw,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var value)
            || value <= 0)
        {
            return fallback;
        }

        return value;
    }

    public string AdapterId => "geonames-postal";

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var countries = ResolveCountries(manifest, request);
        var baseUrl = GetSetting(manifest, "baseUrl", "https://download.geonames.org/export/zip/");
        var fullCodeCountries = ParseSet(GetSetting(manifest, "fullCodeCountries", "CA,GB,NL"));
        var excludedCountries = ParseSet(string.Join(',', manifest.ExcludeCountries));
        var maxCacheAgeHours = GetPositiveDoubleSetting(manifest, "maxCacheAgeHours", 24);
        var timestamp = DateTimeOffset.UtcNow;
        var countryCallingCodes = await LoadCountryCallingCodesAsync(
            manifest,
            request,
            cancellationToken);

        foreach (var country in countries)
        {
            var isAllCountriesArchive = country == "ALL";
            var fileName = isAllCountriesArchive
                ? "allCountries.zip"
                : fullCodeCountries.Contains(country)
                ? $"{country}_full.csv.zip"
                : $"{country}.zip";
            var downloadUri = new Uri(new Uri(baseUrl.TrimEnd('/') + "/"), fileName);
            var archivePath = await DownloadAsync(
                downloadUri,
                request.CacheDirectory,
                request.ForceDownload,
                maxCacheAgeHours,
                cancellationToken);

            await using var stream = File.OpenRead(archivePath);
            using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
            var entry = archive.Entries
                .Where(x => !x.Name.StartsWith("readme", StringComparison.OrdinalIgnoreCase))
                .Where(x =>
                    x.Name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
                    || x.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.Length)
                .FirstOrDefault();

            if (entry is null)
            {
                throw new InvalidDataException($"Archive '{archivePath}' contains no postal-code data file.");
            }

            await using var entryStream = entry.Open();
            using var reader = new StreamReader(entryStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            while (await reader.ReadLineAsync(cancellationToken) is { } line)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                countryCallingCodes.TryGetValue(
                    line.Split('\t', 2)[0],
                    out var countryCallingCode);
                if (!TryParse(
                    line,
                    downloadUri,
                    timestamp,
                    out var record,
                    countryCallingCode))
                {
                    throw new InvalidDataException(
                        $"Invalid GeoNames postal-code row in {country}: '{line[..Math.Min(line.Length, 120)]}'.");
                }

                if (excludedCountries.Contains(record.CountryIso)
                    || isAllCountriesArchive && fullCodeCountries.Contains(record.CountryIso))
                {
                    continue;
                }

                yield return record with
                {
                    StateIso = Iso3166SubdivisionResolver.Default.Resolve(
                        record.CountryIso, record.Admin1Code, record.Admin1Name)
                };
            }
        }
    }

    internal static bool TryParse(
        string line,
        Uri sourceUrl,
        DateTimeOffset retrievedAtUtc,
        out PostalCodeRecord record,
        string? countryCallingCode = null)
    {
        record = null!;
        var columns = line.Split('\t');
        if (columns.Length is not 11 and not 12)
        {
            return false;
        }

        if (!TryParseDecimal(columns[9], out var latitude)
            || !TryParseDecimal(columns[10], out var longitude))
        {
            return false;
        }

        int? accuracy = null;
        if (columns.Length == 12 && !string.IsNullOrWhiteSpace(columns[11]))
        {
            if (!int.TryParse(
                columns[11],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var parsedAccuracy))
            {
                return false;
            }

            accuracy = parsedAccuracy;
        }

        var countryIso = columns[0].Trim().ToUpperInvariant();
        var postalCode = columns[1].Trim();
        var city = EmptyToNull(columns[2]);
        if (IsFrenchPostalCountry(countryIso)
            && TryMoveCedexToCity(postalCode, city, out var frenchPostalCode, out var frenchCity))
        {
            postalCode = frenchPostalCode;
            city = frenchCity;
        }
        var normalizedPostalCode = PostalCodeValidator.NormalizePostalCode(postalCode);
        var sourceKey = string.Join('|', columns[..9]);
        var sourceKeyHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sourceKey)));

        record = new PostalCodeRecord
        {
            CountryIso = countryIso,
            StateIso = EmptyToNull(columns[4]),
            PostalCode = postalCode,
            PostalCodeNormalized = normalizedPostalCode,
            City = city,
            Latitude = latitude,
            Longitude = longitude,
            Admin1Code = EmptyToNull(columns[4]),
            Admin1Name = EmptyToNull(columns[3]),
            Admin2Code = EmptyToNull(columns[6]),
            Admin2Name = EmptyToNull(columns[5]),
            Admin3Code = EmptyToNull(columns[8]),
            Admin3Name = EmptyToNull(columns[7]),
            CoordinateAccuracy = accuracy,
            CountryCallingCode = countryCallingCode,
            SourceRecordKey = sourceKeyHash,
            SourceUrl = sourceUrl.ToString(),
            RetrievedAtUtc = retrievedAtUtc
        };
        return true;
    }

    private static bool IsFrenchPostalCountry(string countryIso) =>
        countryIso is "FR" or "MC" or "GP" or "MQ" or "GF" or "RE" or "PM"
            or "YT" or "BL" or "MF" or "WF" or "PF" or "NC";

    private static bool TryMoveCedexToCity(
        string sourcePostalCode,
        string? city,
        out string postalCode,
        out string? normalizedCity)
    {
        postalCode = sourcePostalCode;
        normalizedCity = city;
        var cedexIndex = sourcePostalCode.IndexOf(
            "CEDEX", StringComparison.OrdinalIgnoreCase);
        if (cedexIndex < 0)
            return false;

        var baseCode = sourcePostalCode[..cedexIndex].Trim();
        var cedexNumber = sourcePostalCode[(cedexIndex + "CEDEX".Length)..].Trim();
        if (baseCode.Length != 5
            || baseCode.Any(character => !char.IsAsciiDigit(character))
            || cedexNumber.Any(character => !char.IsAsciiDigit(character)))
        {
            return false;
        }

        postalCode = baseCode;
        var cedexLabel = cedexNumber.Length == 0
            ? "CEDEX"
            : $"CEDEX {cedexNumber}";
        normalizedCity = string.IsNullOrWhiteSpace(city)
            ? cedexLabel
            : $"{city} {cedexLabel}";
        return true;
    }

    private async Task<IReadOnlyDictionary<string, string>> LoadCountryCallingCodesAsync(
        SourceManifest manifest,
        IngestRequest request,
        CancellationToken cancellationToken)
    {
        if (!manifest.Settings.TryGetValue("countryInfoUrl", out var countryInfoUrl)
            || string.IsNullOrWhiteSpace(countryInfoUrl))
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }

        var path = await DownloadAsync(
            new Uri(countryInfoUrl),
            request.CacheDirectory,
            request.ForceDownload,
            GetPositiveDoubleSetting(manifest, "maxCacheAgeHours", 24),
            cancellationToken);
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        using var reader = new StreamReader(path, Encoding.UTF8);
        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            if (line.StartsWith('#') || string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var columns = line.Split('\t');
            if (columns.Length > 12 && !string.IsNullOrWhiteSpace(columns[12]))
            {
                result[columns[0].Trim()] = NormalizeCountryCallingCode(columns[12]);
            }
        }

        return result;
    }

    internal static string NormalizeCountryCallingCode(string sourceValue)
    {
        var digits = sourceValue
            .Trim()
            .SkipWhile(character => character == '+')
            .TakeWhile(char.IsAsciiDigit)
            .ToArray();
        return digits.Length == 0 ? sourceValue.Trim() : $"+{new string(digits)}";
    }

    private async Task<string> DownloadAsync(
        Uri sourceUri,
        string? cacheDirectory,
        bool forceDownload,
        double maxCacheAgeHours,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetFullPath(cacheDirectory ?? Path.Combine("cache", "geonames"));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, Path.GetFileName(sourceUri.LocalPath));

        if (!forceDownload
            && File.Exists(path)
            && File.GetLastWriteTimeUtc(path) > DateTime.UtcNow.AddHours(-maxCacheAgeHours))
        {
            return path;
        }

        var temporaryPath = path + ".partial";
        try
        {
            await using (var input = await _httpClient.GetStreamAsync(sourceUri, cancellationToken))
            await using (var output = File.Create(temporaryPath))
            {
                await input.CopyToAsync(output, cancellationToken);
            }

            File.Move(temporaryPath, path, true);
            return path;
        }
        catch
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }

            throw;
        }
    }

    private static IReadOnlyCollection<string> ResolveCountries(
        SourceManifest manifest,
        IngestRequest request)
    {
        var configured = request.Countries.Count > 0 ? request.Countries : manifest.Countries;
        var excluded = ParseSet(string.Join(',', manifest.ExcludeCountries));
        var fullCodeCountries = ParseSet(GetSetting(manifest, "fullCodeCountries", "CA,GB,NL"));
        if (configured.Count == 0 || configured.Contains("ALL", StringComparer.OrdinalIgnoreCase))
        {
            return new[] { "ALL" }
                .Concat(fullCodeCountries.Where(country => !excluded.Contains(country)))
                .ToArray();
        }

        var normalizedCountries = configured
            .Select(x => x.Trim().ToUpperInvariant())
            .ToArray();
        var invalid = normalizedCountries.FirstOrDefault(
            x => x.Length != 2 || !x.All(char.IsLetter));
        if (invalid is not null)
        {
            throw new ArgumentException(
                $"Invalid ISO country '{invalid}' in --countries. Use two-letter codes or ALL.",
                nameof(request));
        }

        return normalizedCountries
            .Distinct(StringComparer.Ordinal)
            .Where(x => !excluded.Contains(x))
            .ToArray();
    }

    private static HashSet<string> ParseSet(string value)
    {
        return value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => x.ToUpperInvariant())
            .ToHashSet(StringComparer.Ordinal);
    }

    private static string GetSetting(SourceManifest manifest, string name, string fallback)
    {
        return manifest.Settings.TryGetValue(name, out var value) ? value : fallback;
    }

    private static bool TryParseDecimal(string value, out decimal result)
    {
        return decimal.TryParse(
            value,
            NumberStyles.Number | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out result);
    }

    private static string? EmptyToNull(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
