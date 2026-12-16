using System.Text.Json;

namespace PostalCodes.Core;

public sealed record GoogleGlobalGeocodeResult(
    string City,
    string? StateName,
    string? StateIso,
    decimal? Latitude,
    decimal? Longitude,
    string Precision,
    int PrecisionScore,
    string SourceResultId);

public sealed class GoogleGlobalGeocodingClient(
    HttpClient httpClient,
    string apiKey,
    Iso3166SubdivisionResolver isoResolver)
{
    private const string Endpoint = "https://maps.googleapis.com/maps/api/geocode/json";

    public async Task<GoogleGlobalGeocodeResult?> ResolveAsync(
        string countryIso,
        string postalCode,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        var normalized = PostalCodeValidator.NormalizePostalCode(postalCode);
        var region = countryIso.ToUpperInvariant();
        var url = $"{Endpoint}?components="
            + Uri.EscapeDataString($"country:{region}|postal_code:{normalized}")
            + $"&language=en&key={Uri.EscapeDataString(apiKey.Trim())}";
        using var response = await httpClient.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException(
                $"Google Geocoding returned HTTP {(int)response.StatusCode} for {region}.");
        using var document = await JsonDocument.ParseAsync(
            await response.Content.ReadAsStreamAsync(cancellationToken),
            cancellationToken: cancellationToken);
        var status = document.RootElement.GetProperty("status").GetString();
        if (status == "ZERO_RESULTS") return null;
        if (status != "OK")
            throw new InvalidOperationException(
                status == "REQUEST_DENIED"
                    ? "Google Geocoding denied the request. Check billing, API enablement and key restrictions."
                    : $"Google Geocoding returned status {status}.");

        var matches = new List<GoogleGlobalGeocodeResult>();
        foreach (var result in document.RootElement.GetProperty("results").EnumerateArray())
        {
            if (result.TryGetProperty("partial_match", out var partial) && partial.GetBoolean())
                continue;
            var components = result.GetProperty("address_components")
                .EnumerateArray().ToArray();
            var country = FirstLongName(components, "country");
            var countryCode = FirstShortName(components, "country");
            if (!string.Equals(countryCode, region, StringComparison.OrdinalIgnoreCase))
                continue;
            var resultPostal = FirstLongName(components, "postal_code");
            if (string.IsNullOrWhiteSpace(resultPostal)
                || PostalCodeValidator.NormalizePostalCode(resultPostal) != normalized)
                continue;
            var city = FirstLongName(components, "postal_town")
                ?? FirstLongName(components, "locality")
                ?? FirstLongName(components, "administrative_area_level_2");
            if (string.IsNullOrWhiteSpace(city) || city.Length > 200) continue;
            var state = FirstLongName(components, "administrative_area_level_1")
                ?? FirstShortName(components, "administrative_area_level_1");
            var stateIso = isoResolver.Resolve(region, state, state);
            decimal? latitude = null;
            decimal? longitude = null;
            if (result.TryGetProperty("geometry", out var geometry)
                && geometry.TryGetProperty("location", out var location))
            {
                latitude = location.GetProperty("lat").GetDecimal();
                longitude = location.GetProperty("lng").GetDecimal();
            }
            var types = result.GetProperty("types")
                .EnumerateArray()
                .Select(value => value.GetString())
                .Where(value => value is not null)
                .ToHashSet(StringComparer.Ordinal);
            var score = types.Contains("postal_code") ? 100
                : types.Contains("postal_code_suffix") ? 95
                : types.Contains("street_address") ? 90
                : 80;
            matches.Add(new GoogleGlobalGeocodeResult(
                city.Trim(), state, stateIso, latitude, longitude,
                string.Join(",", types.Order(StringComparer.Ordinal)), score,
                result.GetProperty("place_id").GetString() ?? $"{region}:{normalized}"));
        }

        var unique = matches
            .GroupBy(match => (
                match.City,
                match.StateIso,
                match.Latitude,
                match.Longitude))
            .Select(group => group.First())
            .ToArray();
        return unique.Length == 1
            ? unique[0]
            : unique.OrderByDescending(match => match.PrecisionScore)
                .ThenBy(match => match.City, StringComparer.Ordinal)
                .FirstOrDefault(match =>
                    unique.Count(other =>
                        other.PrecisionScore == match.PrecisionScore) == 1);
    }

    private static string? FirstLongName(
        JsonElement[] components, string type)
    {
        foreach (var component in components)
        {
            if (HasType(component, type))
                return component.GetProperty("long_name").GetString();
        }
        return null;
    }

    private static string? FirstShortName(
        JsonElement[] components, string type)
    {
        foreach (var component in components)
        {
            if (HasType(component, type))
                return component.GetProperty("short_name").GetString();
        }
        return null;
    }

    private static bool HasType(JsonElement component, string type) =>
        component.TryGetProperty("types", out var types)
        && types.EnumerateArray()
            .Any(value => value.GetString() == type);
}
