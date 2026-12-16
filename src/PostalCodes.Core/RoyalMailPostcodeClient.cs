using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PostalCodes.Core;

public sealed partial class RoyalMailPostcodeClient
{
    public const string FinderUrl = "https://www.royalmail.com/find-a-postcode";

    private static readonly Uri Endpoint =
        new("https://services.postcodeanywhere.co.uk/Capture/Interactive/Find/v1.00/json3ex.ws");

    private readonly HttpClient _httpClient;
    private Session? _session;

    public RoyalMailPostcodeClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task InitializeAsync(CancellationToken cancellationToken) =>
        InitializeAsync(null, cancellationToken);

    public async Task InitializeAsync(
        string? loqateKey,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(loqateKey))
        {
            _session = new Session(
                ValidateLoqateKey(loqateKey),
                Guid.NewGuid().ToString("D"));
            return;
        }

        using var request = new HttpRequestMessage(HttpMethod.Get, FinderUrl);
        request.Headers.TryAddWithoutValidation("Referer", FinderUrl);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Royal Mail postcode finder page request failed with HTTP {(int)response.StatusCode}.");
        }

        var html = await response.Content.ReadAsStringAsync(cancellationToken);
        _session = new Session(
            ExtractLoqateKey(html),
            Guid.NewGuid().ToString("D"));
    }

    public async Task<RoyalMailPostcodeResult?> FindPlaceAsync(
        string postcode,
        CancellationToken cancellationToken)
    {
        var session = _session
            ?? throw new InvalidOperationException("Initialize the Royal Mail postcode client first.");
        var normalized = PostalCodeValidator.NormalizePostalCode(postcode);
        var formatted = normalized.Insert(normalized.Length - 3, " ");
        var initialItems = await FindAsync(
            formatted, string.Empty, session, cancellationToken);
        if (initialItems.Any(item =>
                item.Type.Equals("Address", StringComparison.OrdinalIgnoreCase)))
        {
            return SelectCanonicalPlace(formatted, initialItems);
        }

        var postcodeItem = initialItems
            .Where(item => item.Type.Equals("Postcode", StringComparison.OrdinalIgnoreCase))
            .FirstOrDefault(item => string.Equals(
                PostalCodeValidator.NormalizePostalCode(item.Text),
                normalized,
                StringComparison.OrdinalIgnoreCase));
        if (postcodeItem == null)
        {
            return null;
        }

        var addresses = await FindAsync(
            formatted, postcodeItem.Id, session, cancellationToken);
        return SelectCanonicalPlace(formatted, addresses);
    }

    internal static string ExtractLoqateKey(string html)
    {
        var match = LoqateKeyPattern().Match(html);
        if (!match.Success)
        {
            throw new InvalidDataException(
                "Royal Mail postcode finder page does not contain the expected Loqate configuration key.");
        }

        return ValidateLoqateKey(WebUtility.HtmlDecode(match.Groups["key"].Value));
    }

    private static string ValidateLoqateKey(string key)
    {
        if (!LoqateValuePattern().IsMatch(key))
        {
            throw new ArgumentException(
                "The Loqate key does not match the expected key format.",
                nameof(key));
        }

        return key;
    }

    internal static RoyalMailPostcodeResult? SelectCanonicalPlace(
        string postcode,
        IReadOnlyCollection<FindItem> items)
    {
        var matchingAddresses = items
            .Where(item => item.Type.Equals("Address", StringComparison.OrdinalIgnoreCase))
            .Where(item => DescriptionEndsWithPostcode(item.Description, postcode))
            .ToArray();
        var cities = matchingAddresses
            .Select(item => GetAddressCity(item.Description, postcode))
            .Where(city => !string.IsNullOrWhiteSpace(city))
            .Cast<string>()
            .GroupBy(city => city, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var addressResult = cities.Length switch
        {
            0 => null,
            1 => new RoyalMailPostcodeResult(
                cities[0].Key,
                SelectCommonAddress(matchingAddresses)),
            _ => throw new InvalidDataException(
                $"Royal Mail returned conflicting localities for postcode '{postcode}'.")
        };
        if (addressResult is not null)
        {
            return addressResult;
        }

        var localities = items
            .Where(item => item.Type.Equals("Locality", StringComparison.OrdinalIgnoreCase))
            .Select(item => item.Text.Split(',', 2, StringSplitOptions.TrimEntries)[0])
            .Where(locality => !string.IsNullOrWhiteSpace(locality))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        return localities.Length switch
        {
            0 => null,
            1 => new RoyalMailPostcodeResult(localities[0], null),
            _ => null
        };
    }

    private async Task<IReadOnlyList<FindItem>> FindAsync(
        string text,
        string container,
        Session session,
        CancellationToken cancellationToken)
    {
        var query = string.Join('&', new[]
        {
            ("Key", session.Key),
            ("Text", text),
            ("Container", container),
            ("Origin", "GBR"),
            ("Countries", string.Empty),
            ("Datasets", string.Empty),
            ("Limit", "10"),
            ("Filter", string.Empty),
            ("Language", "en"),
            ("$block", "true"),
            ("$cache", "true"),
            ("SOURCE", "PCA-SCRIPT"),
            ("SESSION", session.Id)
        }.Select(parameter =>
            $"{Uri.EscapeDataString(parameter.Item1)}={Uri.EscapeDataString(parameter.Item2)}"));
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{Endpoint}?{query}");
        request.Headers.TryAddWithoutValidation("Origin", "https://www.royalmail.com");
        request.Headers.Referrer = new Uri(FinderUrl);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Royal Mail postcode lookup failed with HTTP {(int)response.StatusCode}.");
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(
            stream,
            cancellationToken: cancellationToken);
        if (!document.RootElement.TryGetProperty("Items", out var items)
            || items.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidDataException(
                "Royal Mail postcode lookup returned an unexpected response.");
        }

        return items.EnumerateArray()
            .Select(item => new FindItem(
                item.GetProperty("Id").GetString()
                    ?? throw new InvalidDataException("Royal Mail lookup item has no id."),
                item.GetProperty("Type").GetString() ?? string.Empty,
                item.GetProperty("Text").GetString() ?? string.Empty,
                item.GetProperty("Description").GetString() ?? string.Empty))
            .ToArray();
    }

    private static string? GetAddressCity(string description, string postcode)
    {
        var segments = description.Split(',', StringSplitOptions.TrimEntries)
            .Select(segment => segment.Trim())
            .Where(segment => segment.Length > 0)
            .ToArray();
        if (segments.Length < 2)
        {
            return null;
        }

        if (!DescriptionEndsWithPostcode(description, postcode))
        {
            return null;
        }

        return segments[0];
    }

    private static bool DescriptionEndsWithPostcode(string description, string postcode) =>
        description.Split(',', StringSplitOptions.TrimEntries).LastOrDefault() is { } last
        && string.Equals(last, postcode, StringComparison.OrdinalIgnoreCase);

    private static string? SelectCommonAddress(IReadOnlyCollection<FindItem> items)
    {
        var addressLines = items
            .Select(item => item.Text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            .Where(parts => parts.Length > 0)
            .Select(parts => parts[^1]
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            .Where(words => words.Length > 0)
            .ToArray();
        if (addressLines.Length == 0)
        {
            return null;
        }

        var commonWords = addressLines[0].ToList();
        foreach (var line in addressLines.Skip(1))
        {
            while (commonWords.Count > 0)
            {
                var offset = commonWords.Count - 1;
                var lineOffset = line.Length - 1;
                var matching = 0;
                while (offset >= 0 && lineOffset >= 0
                    && commonWords[offset].Equals(line[lineOffset], StringComparison.OrdinalIgnoreCase))
                {
                    matching++;
                    offset--;
                    lineOffset--;
                }

                if (matching == 0)
                {
                    commonWords.Clear();
                    break;
                }

                commonWords.RemoveRange(0, commonWords.Count - matching);
                break;
            }
        }

        return commonWords.Count switch
        {
            0 => null,
            1 when addressLines.Any(line =>
                line.Length != 1
                || !line[0].Equals(commonWords[0], StringComparison.OrdinalIgnoreCase)) => null,
            _ => string.Join(' ', commonWords)
        };
    }

    [GeneratedRegex(
        @"""loqate""\s*:\s*\{\s*""loqate""\s*:\s*\{\s*""key""\s*:\s*""(?<key>[A-Z0-9-]+)""",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
    private static partial Regex LoqateKeyPattern();

    [GeneratedRegex(
        @"^[A-Z0-9]+(?:-[A-Z0-9]+)+$",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase)]
    private static partial Regex LoqateValuePattern();

    private sealed record Session(string Key, string Id);

    internal sealed record FindItem(string Id, string Type, string Text, string Description);
}

public sealed record RoyalMailPostcodeResult(string City, string? SuburbOrAddress);
