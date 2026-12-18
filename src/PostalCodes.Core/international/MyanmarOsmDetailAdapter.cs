using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PostalCodes.Core;

public sealed class MyanmarOsmDetailAdapter(HttpClient http) : ISourceAdapter
{
    public const string Name = "myanmar-osm-detail";

    private const string Query = """
        [out:json][timeout:900];
        area["ISO3166-1"="MM"]["admin_level"="2"]->.country;
        (node["addr:postcode"](area.country);
         way["addr:postcode"](area.country);
         relation["addr:postcode"](area.country););
        out center;
        """;

    public string AdapterId => Name;

    public async IAsyncEnumerable<PostalCodeRecord> ReadAsync(
        SourceManifest manifest,
        IngestRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (request.Countries.Count != 1
            || !request.Countries.Single().Equals("MM", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("The Myanmar OSM detail source only supports MM.");

        JsonDocument document;
        DateTimeOffset retrievedAtUtc;
        if (manifest.Settings.TryGetValue("archive", out var archive))
        {
            if (!manifest.Settings.TryGetValue("retrieved-at", out var retrievedAt)
                || !DateTimeOffset.TryParseExact(retrievedAt, "O", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out retrievedAtUtc))
                throw new InvalidOperationException(
                    "An archived Overpass response requires its retrieval time in round-trip format.");
            await using var stream = File.OpenRead(archive);
            document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        }
        else
        {
            using var content = new FormUrlEncodedContent(
                new Dictionary<string, string> { ["data"] = Query });
            using var response = await http.PostAsync(
                manifest.Url ?? throw new InvalidOperationException("Overpass URL is required."),
                content, cancellationToken);
            response.EnsureSuccessStatusCode();
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            retrievedAtUtc = DateTimeOffset.UtcNow;
        }

        List<PostalCodeRecord> records;
        using (document)
        {
            records = ParseSnapshot(document.RootElement, retrievedAtUtc);
        }

        foreach (var record in records)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return record;
        }
    }

    private static List<PostalCodeRecord> ParseSnapshot(
        JsonElement root, DateTimeOffset retrievedAtUtc)
    {
        if (root.ValueKind != JsonValueKind.Object
            || root.TryGetProperty("remark", out _)
            || !root.TryGetProperty("osm3s", out var metadata)
            || !metadata.TryGetProperty("timestamp_osm_base", out var timestamp)
            || timestamp.ValueKind != JsonValueKind.String
            || !DateTimeOffset.TryParse(timestamp.GetString(), CultureInfo.InvariantCulture,
                DateTimeStyles.None, out _)
            || !root.TryGetProperty("elements", out var elements)
            || elements.ValueKind != JsonValueKind.Array
            || elements.GetArrayLength() == 0)
            throw new InvalidDataException("Overpass response is incomplete or contains an error.");

        var records = new List<PostalCodeRecord>(elements.GetArrayLength());
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var element in elements.EnumerateArray())
        {
            var type = element.GetProperty("type").GetString();
            if (type is not ("node" or "way" or "relation")
                || !element.GetProperty("id").TryGetInt64(out var id)
                || id <= 0)
                throw new InvalidDataException("Overpass response contains an invalid object identity.");

            var identity = $"{type}/{id.ToString(CultureInfo.InvariantCulture)}";
            if (!keys.Add(identity))
                throw new InvalidDataException($"Overpass response contains duplicate object {identity}.");
            var postalCode = element.GetProperty("tags").GetProperty("addr:postcode").GetString()
                ?? throw new InvalidDataException($"OSM object {identity} has no postcode.");

            decimal? latitude = null;
            decimal? longitude = null;
            if (type == "node")
            {
                latitude = element.GetProperty("lat").GetDecimal();
                longitude = element.GetProperty("lon").GetDecimal();
                if (latitude is < -90m or > 90m || longitude is < -180m or > 180m)
                    throw new InvalidDataException($"OSM object {identity} has invalid coordinates.");
            }

            records.Add(new PostalCodeRecord
            {
                CountryIso = "MM",
                PostalCode = postalCode,
                PostalCodeNormalized = postalCode,
                Latitude = latitude,
                Longitude = longitude,
                CoordinateSource = type == "node" ? "OpenStreetMap node" : null,
                SourceRecordKey = Convert.ToHexString(
                    SHA256.HashData(Encoding.UTF8.GetBytes(identity))),
                SourceUrl = $"https://www.openstreetmap.org/{identity}",
                RetrievedAtUtc = retrievedAtUtc
            });
        }

        return records;
    }
}
