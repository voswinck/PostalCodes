using System.Net;
using System.Text.Json;

namespace PostalCodes.Core;

public sealed class GoogleGeocodingClient(HttpClient httpClient, string apiKey)
{
    public const string EndpointUrl = "https://maps.googleapis.com/maps/api/geocode/json";

    public async Task<string?> FindCityAsync(string postcode, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);
        var normalized = PostalCodeValidator.NormalizePostalCode(postcode);
        if (normalized.Length is < 5 or > 7)
        {
            throw new ArgumentException("A full UK postcode is required.", nameof(postcode));
        }

        var formatted = normalized.Insert(normalized.Length - 3, " ");
        var url = $"{EndpointUrl}?address={Uri.EscapeDataString(formatted + ", UK")}"
            + $"&components={Uri.EscapeDataString("country:GB|postal_code:" + formatted)}"
            + $"&language=en&key={Uri.EscapeDataString(apiKey.Trim())}";

        for (var attempt = 0; attempt < 3; attempt++)
        {
            using var response = await SendAsync(url, cancellationToken);
            if (response.StatusCode == HttpStatusCode.TooManyRequests || (int)response.StatusCode >= 500)
            {
                if (attempt < 2)
                {
                    await Task.Delay(TimeSpan.FromSeconds(attempt + 1), cancellationToken);
                    continue;
                }
            }
            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Google Geocoding returned HTTP {(int)response.StatusCode}.");
            }

            using var json = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(cancellationToken),
                cancellationToken: cancellationToken);
            var root = json.RootElement;
            var status = root.GetProperty("status").GetString();
            if (status == "ZERO_RESULTS")
            {
                return null;
            }
            if (status is "UNKNOWN_ERROR" or "OVER_QUERY_LIMIT" && attempt < 2)
            {
                await Task.Delay(TimeSpan.FromSeconds(attempt + 1), cancellationToken);
                continue;
            }
            if (status != "OK")
            {
                // Do not expose provider error text or request URLs containing the key.
                throw new InvalidOperationException(status switch
                {
                    "REQUEST_DENIED" => "Google Geocoding denied the request. Check API enablement, billing and key restrictions.",
                    "OVER_DAILY_LIMIT" or "OVER_QUERY_LIMIT" => "Google Geocoding quota or billing limit reached.",
                    "INVALID_REQUEST" => "Google Geocoding rejected the request parameters.",
                    _ => "Google Geocoding returned an unsuccessful status."
                });
            }

            var cities = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var result in root.GetProperty("results").EnumerateArray())
            {
                if (result.TryGetProperty("partial_match", out var partial) && partial.GetBoolean())
                {
                    continue;
                }

                var components = result.GetProperty("address_components").EnumerateArray().ToArray();
                if (!components.Any(c => HasType(c, "country") && c.GetProperty("short_name").GetString() == "GB")
                    || !components.Any(c => HasType(c, "postal_code")
                        && PostalCodeValidator.NormalizePostalCode(c.GetProperty("long_name").GetString()!) == normalized))
                {
                    continue;
                }

                var towns = components.Where(c => HasType(c, "postal_town")).ToArray();
                if (towns.Length == 0)
                {
                    towns = components.Where(c => HasType(c, "locality")).ToArray();
                }
                foreach (var town in towns)
                {
                    var city = town.GetProperty("long_name").GetString()?.Trim();
                    if (city is null || !GbCityName.IsUsable(city) || city.Length > 200)
                    {
                        throw new InvalidDataException("Google Geocoding returned an invalid city name.");
                    }
                    cities.Add(city);
                }
            }
            return cities.Count == 1 ? cities.Single() : null;
        }

        throw new InvalidOperationException("Google Geocoding retries exhausted.");
    }

    private async Task<HttpResponseMessage> SendAsync(string url, CancellationToken cancellationToken)
    {
        try
        {
            return await httpClient.GetAsync(url, cancellationToken);
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException("Google Geocoding HTTP request failed.");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException("Google Geocoding request timed out.");
        }
    }

    private static bool HasType(JsonElement component, string type) =>
        component.GetProperty("types").EnumerateArray().Any(t => t.GetString() == type);
}
