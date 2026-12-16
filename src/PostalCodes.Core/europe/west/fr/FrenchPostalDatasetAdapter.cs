using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

namespace PostalCodes.Core;

public sealed class FrenchPostalDatasetAdapter : ISourceAdapter
{
    private readonly HttpClient _httpClient;

    public FrenchPostalDatasetAdapter(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public string AdapterId => "french-postal-code";

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var countries = request.Countries.Count > 0 ? request.Countries : manifest.Countries;
        var supportedCountries = countries
            .Where(SupportsCountry)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (supportedCountries.Count == 0)
        {
            yield break;
        }

        var sourceUrl = GetSetting(
            manifest,
            "citiesUrl",
            "https://www.data.gouv.fr/api/1/datasets/r/07fc6939-34bd-4f46-a000-8c1f895d47fb");
        var path = await DownloadAsync(
            new Uri(sourceUrl),
            request.CacheDirectory ?? Path.Combine("cache", manifest.Id),
            request.ForceDownload,
            GetPositiveDoubleSetting(manifest, "maxCacheAgeHours", 168),
            cancellationToken);
        var retrievedAt = DateTimeOffset.UtcNow;

        await using var stream = File.OpenRead(path);
        using var reader = new StreamReader(
            stream,
            new UTF8Encoding(false),
            detectEncodingFromByteOrderMarks: true);
        var headers = ParseCsvLine(
            await reader.ReadLineAsync(cancellationToken)
                ?? throw new InvalidDataException("French postal cities CSV is empty."));
        var requiredHeaders = new[]
        {
            "id", "commune_insee_code", "commune_name", "department_code",
            "region_code", "postal_code", "latitude", "longitude",
            "address_count", "coordinate_source", "valid_to"
        };
        var headerMap = headers
            .Select((name, index) => (Name: name.Trim(), Index: index))
            .ToDictionary(x => x.Name, x => x.Index, StringComparer.Ordinal);
        if (requiredHeaders.Any(x => !headerMap.ContainsKey(x)))
        {
            throw new InvalidDataException("French postal cities CSV has unexpected headers.");
        }

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            var columns = ParseCsvLine(line);
            if (!string.IsNullOrWhiteSpace(Get(columns, headerMap, "valid_to")))
            {
                continue;
            }

            var latitudeText = Get(columns, headerMap, "latitude");
            var longitudeText = Get(columns, headerMap, "longitude");
            if (!decimal.TryParse(
                    latitudeText,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var latitude)
                || !decimal.TryParse(
                    longitudeText,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var longitude)
                || !int.TryParse(
                    Get(columns, headerMap, "address_count"),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out var addressCount))
            {
                throw new InvalidDataException(
                    $"Invalid French postal coordinate row: '{line[..Math.Min(line.Length, 120)]}'.");
            }

            var postalCode = Get(columns, headerMap, "postal_code");
            var departmentCode = Get(columns, headerMap, "department_code");
            var countryIso = CountryIso(departmentCode);
            if (supportedCountries.Count > 0
                && !supportedCountries.Contains(countryIso))
            {
                continue;
            }
            var inseeCode = Get(columns, headerMap, "commune_insee_code");
            var coordinateSource = Get(columns, headerMap, "coordinate_source");
            var sourceId = Get(columns, headerMap, "id");
            var sourceKeyHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes($"french-postal-city:{sourceId}")));

            yield return new PostalCodeRecord
            {
                CountryIso = countryIso,
                StateIso = countryIso == "FR" ? departmentCode : null,
                PostalCode = postalCode,
                PostalCodeNormalized = PostalCodeValidator.NormalizePostalCode(postalCode),
                City = Get(columns, headerMap, "commune_name"),
                SuburbOrAddress = EmptyToNull(Get(columns, headerMap, "label")),
                Latitude = latitude,
                Longitude = longitude,
                StatKey = inseeCode,
                Admin1Code = Get(columns, headerMap, "region_code"),
                Admin1Name = null,
                Admin2Code = departmentCode,
                Admin2Name = null,
                CountryCallingCode = CountryCallingCode(countryIso),
                CoordinateAccuracy = coordinateSource switch
                {
                    "ban" => 6,
                    "commune_centre" => 4,
                    "nominatim" => 1,
                    _ => null
                },
                CoordinateSource = coordinateSource,
                CoordinateAddressCount = addressCount,
                SourceRecordKey = sourceKeyHash,
                SourceUrl = new Uri(sourceUrl).ToString(),
                RetrievedAtUtc = retrievedAt
            };
        }
    }

    internal static string CountryIso(string departmentCode) =>
        departmentCode switch
        {
            "971" => "GP",
            "972" => "MQ",
            "973" => "GF",
            "974" => "RE",
            "975" => "PM",
            "976" => "YT",
            "977" => "BL",
            "978" => "MF",
            "986" => "WF",
            "987" => "PF",
            "988" => "NC",
            _ => "FR"
        };

    internal static string? CountryCallingCode(string countryIso) =>
        countryIso switch
        {
            "FR" => "+33",
            "GP" or "BL" or "MF" => "+590",
            "MQ" => "+596",
            "GF" => "+594",
            "RE" or "YT" => "+262",
            "PM" => "+508",
            "WF" => "+681",
            "PF" => "+689",
            "NC" => "+687",
            _ => null
        };

    private static bool SupportsCountry(string countryIso) =>
        countryIso.Equals("FR", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("GP", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("MQ", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("GF", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("RE", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("PM", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("YT", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("BL", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("MF", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("WF", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("PF", StringComparison.OrdinalIgnoreCase)
        || countryIso.Equals("NC", StringComparison.OrdinalIgnoreCase);

    private async Task<string> DownloadAsync(
        Uri sourceUri,
        string cacheDirectory,
        bool forceDownload,
        double maxCacheAgeHours,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(cacheDirectory);
        var path = Path.Combine(cacheDirectory, "cities.csv");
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

    private static string[] ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var field = new StringBuilder();
        var quoted = false;
        for (var index = 0; index < line.Length; index++)
        {
            var character = line[index];
            if (character == '"')
            {
                if (quoted && index + 1 < line.Length && line[index + 1] == '"')
                {
                    field.Append('"');
                    index++;
                }
                else
                {
                    quoted = !quoted;
                }
            }
            else if (character == ',' && !quoted)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else
            {
                field.Append(character);
            }
        }

        if (quoted)
        {
            throw new InvalidDataException("French postal CSV contains unterminated quotes.");
        }

        fields.Add(field.ToString());
        return fields.ToArray();
    }

    private static string Get(
        IReadOnlyList<string> columns,
        IReadOnlyDictionary<string, int> headers,
        string name)
    {
        return columns[headers[name]].Trim();
    }

    private static string? EmptyToNull(string value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }

    private static string GetSetting(SourceManifest manifest, string name, string fallback)
    {
        return manifest.Settings.TryGetValue(name, out var value) ? value : fallback;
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
}
