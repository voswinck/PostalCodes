using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Utilities;
using NetTopologySuite.Index.Strtree;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class IgnArgentinaStateIngestionService(HttpClient httpClient, string connectionString)
{
    private const string SourceId = "ign-ar-provincia";
    private const string SourcePage = "https://www.ign.gob.ar/NuestrasActividades/InformacionGeoespacial/CapasSIG";
    private const string WfsUrl =
        "https://wms.ign.gob.ar/geoserver/ign/ows?service=WFS&version=1.0.0&request=GetFeature&typeName=ign%3Aprovincia&outputFormat=application%2Fjson&srsName=EPSG%3A4326";

    private static readonly IReadOnlyDictionary<string, string> ProvinceCodes =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["02"] = "AR-C", ["06"] = "AR-B", ["10"] = "AR-K", ["14"] = "AR-X",
            ["18"] = "AR-W", ["22"] = "AR-H", ["26"] = "AR-U", ["30"] = "AR-E",
            ["34"] = "AR-P", ["38"] = "AR-Y", ["42"] = "AR-L", ["46"] = "AR-F",
            ["50"] = "AR-M", ["54"] = "AR-N", ["58"] = "AR-Q", ["62"] = "AR-R",
            ["66"] = "AR-A", ["70"] = "AR-J", ["74"] = "AR-D", ["78"] = "AR-Z",
            ["82"] = "AR-S", ["86"] = "AR-G", ["90"] = "AR-T", ["94"] = "AR-V"
        };

    public async Task<(int Boundaries, int Resolutions)> RunAsync(
        string cacheDirectory, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(cacheDirectory);
        var index = new STRtree<GeoBoundariesStateIngestionService.Boundary>();
        foreach (var code in ProvinceCodes.Keys)
        {
            var path = Path.Combine(cacheDirectory, $"AR-IGN-provincia-{code}.geojson");
            var downloaded = false;
            if (!File.Exists(path)
                || DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) >= TimeSpan.FromDays(30))
            {
                var url = WfsUrl + "&CQL_FILTER=" + Uri.EscapeDataString($"in1='{code}'");
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(TimeSpan.FromMinutes(5));
                using var response = await httpClient.GetAsync(
                    url, HttpCompletionOption.ResponseHeadersRead, timeout.Token);
                response.EnsureSuccessStatusCode();
                var temporary = path + ".partial";
                await using (var output = File.Create(temporary))
                    await response.Content.CopyToAsync(output, timeout.Token);
                downloaded = true;
            }

            GeoBoundariesStateIngestionService.Boundary boundary;
            await using (var stream = File.OpenRead(downloaded ? path + ".partial" : path))
                boundary = await ParseProvinceAsync(stream, code, cancellationToken);
            if (downloaded)
                File.Move(path + ".partial", path, true);
            index.Insert(boundary.Geometry.EnvelopeInternal, boundary);
        }
        index.Build();

        var shared = new GeoBoundariesStateIngestionService(httpClient, connectionString);
        var (resolutions, coordinateCount) = await shared.ResolveAsync(
            "AR", index, cancellationToken, requireUnambiguous: true);
        if (coordinateCount == 0 || resolutions.Count == 0)
            throw new InvalidDataException(
                "No eligible Argentina observation coordinates matched the IGN provinces.");

        await EnsureViewAsync(cancellationToken);
        var source = new SourceManifest
        {
            Id = SourceId,
            Name = "IGN Argentina province StateIso resolution",
            Adapter = SourceId,
            Provider = "Instituto Geográfico Nacional (Argentina)",
            Url = WfsUrl,
            Documentation = SourcePage,
            License = "IGN WFS access and reuse statement, Ley 27.275",
            Attribution = "Instituto Geográfico Nacional (Argentina)",
            Priority = 50,
            Countries = ["AR"]
        };
        await shared.PublishAsync("AR", source, resolutions, cancellationToken, initialize: false);
        return (ProvinceCodes.Count, resolutions.Count);
    }

    private async Task EnsureViewAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            "SELECT OBJECT_DEFINITION(OBJECT_ID(N'geo.vwPostalCode', N'V'));", connection);
        var definition = await command.ExecuteScalarAsync(cancellationToken) as string
            ?? throw new InvalidDataException("The country postal view is missing or inaccessible.");
        if (definition.Contains("AS boundaryState", StringComparison.Ordinal))
        {
            if (definition.Contains("ign-ar-provincia", StringComparison.Ordinal))
                return;
            await using var upgrade = new SqlCommand(UpgradeGenericView(definition), connection)
            {
                CommandTimeout = 600
            };
            await upgrade.ExecuteNonQueryAsync(cancellationToken);
        }
        else if (!definition.Contains("AS ignState", StringComparison.Ordinal))
        {
            await using var upgrade = new SqlCommand(UpgradeSchemaView(definition), connection)
            {
                CommandTimeout = 600
            };
            await upgrade.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    internal static string UpgradeSchemaView(string definition)
    {
        definition = definition.Replace("\r\n", "\n", StringComparison.Ordinal);
        definition = ReplaceOnce(definition, "WHEN observation.CountryIso = 'FR' THEN",
            """
            WHEN observation.CountryIso = 'AR' THEN
                COALESCE(ignState.StateIso, resolution.StateIso, postalState.StateIso, observation.StateIso)
            WHEN observation.CountryIso = 'FR' THEN
            """);
        definition = ReplaceOnce(definition,
            "AND candidate.PostalCodeNormalized = observation.PostalCodeNormalized\n      AND NOT EXISTS",
            """
            AND candidate.PostalCodeNormalized = observation.PostalCodeNormalized
                  AND candidate.SourceId <> N'ign-ar-provincia'
                  AND NOT EXISTS
            """);
        definition = ReplaceOnce(definition, ") AS resolution\nOUTER APPLY\n(",
            """
            ) AS resolution
            OUTER APPLY
            (
                SELECT TOP (1) boundary.StateIso
                FROM geo.PostalCodeResolution AS boundary
                INNER JOIN ingest.DataSource AS boundarySource
                    ON boundarySource.SourceId = boundary.SourceId AND boundarySource.IsActive = 1
                WHERE observation.CountryIso = N'AR'
                  AND boundary.CountryIso = observation.CountryIso
                  AND boundary.PostalCodeNormalized = observation.PostalCodeNormalized
                  AND boundary.SourceId = N'ign-ar-provincia'
                  AND TRY_CONVERT(bigint, JSON_VALUE(boundary.Evidence, '$.observationId')) = observation.ObservationId
                  AND TRY_CONVERT(decimal(9,6), JSON_VALUE(boundary.Evidence, '$.latitude')) = observation.Latitude
                  AND TRY_CONVERT(decimal(9,6), JSON_VALUE(boundary.Evidence, '$.longitude')) = observation.Longitude
                  AND NULLIF(LTRIM(RTRIM(boundary.StateIso)), N'') IS NOT NULL
                ORDER BY boundary.RetrievedAtUtc DESC
            ) AS ignState
            OUTER APPLY
            (
            """);
        return AlterView(definition);
    }

    internal static string UpgradeGenericView(string definition)
    {
        definition = definition.Replace("\r\n", "\n", StringComparison.Ordinal);
        definition = ReplaceOnce(definition,
            "AND candidate.PostalCodeNormalized = observation.PostalCodeNormalized",
            """
            AND candidate.PostalCodeNormalized = observation.PostalCodeNormalized
                              AND candidate.SourceId <> N'ign-ar-provincia'
            """);
        definition = ReplaceOnce(definition,
            "AND boundary.SourceId = N'geoboundaries-adm1'",
            """
            AND (boundary.SourceId = N'geoboundaries-adm1'
                 OR (boundary.SourceId = N'ign-ar-provincia'
                     AND observation.KeyCountryIso = N'AR'
                     AND EXISTS (SELECT 1 FROM ingest.DataSource AS boundarySource
                                 WHERE boundarySource.SourceId = boundary.SourceId
                                   AND boundarySource.IsActive = 1)
                     AND TRY_CONVERT(bigint, JSON_VALUE(boundary.Evidence, '$.observationId'))
                         = observation.ObservationId
                     AND TRY_CONVERT(decimal(9,6), JSON_VALUE(boundary.Evidence, '$.latitude'))
                         = observation.Latitude
                     AND TRY_CONVERT(decimal(9,6), JSON_VALUE(boundary.Evidence, '$.longitude'))
                         = observation.Longitude))
            """);
        definition = ReplaceOnce(definition, "ORDER BY boundary.RetrievedAtUtc DESC",
            """
            ORDER BY CASE WHEN boundary.SourceId = N'ign-ar-provincia' THEN 0 ELSE 1 END,
                     boundary.RetrievedAtUtc DESC
            """);
        return AlterView(definition);
    }

    private static string AlterView(string definition)
    {
        var header = new Regex(@"\A\s*CREATE\s+VIEW\s+geo\.vwPostalCode\b",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!header.IsMatch(definition))
            throw new InvalidDataException("The schema-managed postal view has an unexpected definition.");
        return header.Replace(definition, "ALTER VIEW geo.vwPostalCode", 1);
    }

    private static string ReplaceOnce(string value, string oldValue, string newValue)
    {
        var first = value.IndexOf(oldValue, StringComparison.Ordinal);
        if (first < 0 || value.IndexOf(oldValue, first + oldValue.Length, StringComparison.Ordinal) >= 0)
            throw new InvalidDataException("The schema-managed postal view has an unexpected definition.");
        return value.Replace(oldValue, newValue, StringComparison.Ordinal);
    }

    internal static async Task<GeoBoundariesStateIngestionService.Boundary> ParseProvinceAsync(
        Stream stream, string expectedCode, CancellationToken cancellationToken)
    {
        if (!ProvinceCodes.TryGetValue(expectedCode, out var stateIso))
            throw new InvalidDataException($"Unknown IGN province {expectedCode}.");
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
        var root = document.RootElement;
        if (root.GetProperty("type").GetString() != "FeatureCollection"
            || root.GetProperty("crs").GetProperty("properties").GetProperty("name").GetString()
                != "urn:ogc:def:crs:EPSG::4326")
            throw new InvalidDataException($"IGN province {expectedCode} has an unexpected format or CRS.");
        var features = root.GetProperty("features");
        if (features.GetArrayLength() != 1
            || features[0].GetProperty("properties").GetProperty("in1").GetString() != expectedCode)
            throw new InvalidDataException($"IGN province {expectedCode} is missing, duplicated, or mismatched.");
        var geometry = GeoBoundariesStateIngestionService.BuildGeometry(
            features[0].GetProperty("geometry"), GeometryFactory.Default);
        if (geometry is null || geometry.IsEmpty)
            throw new InvalidDataException($"IGN province {expectedCode} has no polygon.");
        if (!geometry.IsValid)
            geometry = GeometryFixer.Fix(geometry);
        if (geometry.IsEmpty)
            throw new InvalidDataException($"IGN province {expectedCode} could not be repaired.");
        return new GeoBoundariesStateIngestionService.Boundary(stateIso, geometry);
    }
}
