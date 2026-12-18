using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Utilities;
using NetTopologySuite.Index.Strtree;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class GeoBoundariesStateIngestionService(
    HttpClient httpClient,
    string connectionString)
{
    private const string CountryInfoUrl =
        "https://download.geonames.org/export/dump/countryInfo.txt";
    private const string SourceId = "geoboundaries-adm1";

    public async Task<(int Boundaries, int Resolutions)> RunAsync(
        string countryIso,
        string cacheDirectory,
        CancellationToken cancellationToken)
    {
        countryIso = countryIso.ToUpperInvariant();
        Directory.CreateDirectory(cacheDirectory);
        var countryInfoPath = await DownloadAsync(
            CountryInfoUrl, Path.Combine(cacheDirectory, "countryInfo.txt"),
            cancellationToken);
        var iso3 = await ReadIso3Async(
            countryInfoPath, countryIso, cancellationToken);
        if (iso3 is null) return (0, 0);
        var apiUrl =
            $"https://www.geoboundaries.org/api/current/gbOpen/{iso3}/ADM1/";
        using var metadataResponse = await httpClient.GetAsync(apiUrl, cancellationToken);
        if (metadataResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
            return (0, 0);
        metadataResponse.EnsureSuccessStatusCode();
        using var metadata = JsonDocument.Parse(
            await metadataResponse.Content.ReadAsStringAsync(cancellationToken));
        if (!metadata.RootElement.TryGetProperty(
                "simplifiedGeometryGeoJSON", out var downloadElement)
            || downloadElement.GetString() is not { } downloadUrl)
            return (0, 0);
        var license = metadata.RootElement.TryGetProperty(
            "boundaryLicense", out var licenseElement)
                ? licenseElement.GetString()
                : null;
        var sourcePage = metadata.RootElement.TryGetProperty(
            "boundarySourceURL", out var sourceElement)
                ? sourceElement.GetString()
                : apiUrl;
        var geoJsonPath = Path.Combine(
            cacheDirectory, $"{countryIso}-ADM1-simplified.geojson");
        await DownloadAsync(downloadUrl, geoJsonPath, cancellationToken);
        var boundaries = await ParseBoundariesAsync(
            geoJsonPath, countryIso, cancellationToken);
        if (boundaries.Count == 0) return (0, 0);
        var index = new STRtree<Boundary>();
        foreach (var boundary in boundaries)
            index.Insert(boundary.Geometry.EnvelopeInternal, boundary);
        index.Build();

        var (resolutions, coordinateCount) = await ResolveAsync(
            countryIso, index, cancellationToken);
        if (coordinateCount > 0 && resolutions.Count == 0)
            throw new InvalidDataException(
                $"No {countryIso} observation coordinates matched the boundary dataset.");
        await PublishAsync(
            countryIso, sourcePage ?? apiUrl, license ?? "geoBoundaries terms",
            resolutions, cancellationToken);
        return (boundaries.Count, resolutions.Count);
    }

    private async Task<List<Boundary>> ParseBoundariesAsync(
        string path,
        string countryIso,
        CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        using var document = await JsonDocument.ParseAsync(
            stream, cancellationToken: cancellationToken);
        var factory = GeometryFactory.Default;
        var result = new List<Boundary>();
        foreach (var feature in document.RootElement
                     .GetProperty("features").EnumerateArray())
        {
            var properties = feature.GetProperty("properties");
            var shapeIso = properties.TryGetProperty("shapeISO", out var iso)
                ? iso.GetString()
                : null;
            var shapeName = properties.TryGetProperty("shapeName", out var name)
                ? name.GetString()
                : null;
            var shapeId = properties.TryGetProperty("shapeID", out var id)
                ? id.GetString()
                : null;
            var stateIso = ResolveBoundaryState(countryIso, shapeIso, shapeName, shapeId);
            if (string.IsNullOrWhiteSpace(stateIso))
                continue;
            var geometry = BuildGeometry(
                feature.GetProperty("geometry"), factory);
            if (geometry is not null && !geometry.IsValid)
                geometry = GeometryFixer.Fix(geometry);
            if (geometry is not null && !geometry.IsEmpty)
                result.Add(new Boundary(stateIso, geometry));
        }
        return result;
    }

    internal static string? ResolveBoundaryState(
        string countryIso, string? shapeIso, string? shapeName, string? shapeId)
    {
        // geoBoundaries ARG-ADM1-28365195 swaps two labels and misspells La Rioja.
        if (countryIso == "AR" && string.IsNullOrWhiteSpace(shapeIso))
        {
            var corrected = (shapeId, shapeName) switch
            {
                ("28365195B65402306678747", "Entre Rios") => "AR-B",
                ("28365195B2662660213544", "Buenos Aires") => "AR-E",
                ("28365195B72583408220290", "La Roja") => "AR-F",
                _ => null
            };
            if (corrected is not null) return corrected;
        }

        return Iso3166SubdivisionResolver.Default.Resolve(countryIso, shapeIso, shapeName);
    }

    private static Geometry? BuildGeometry(
        JsonElement geometry,
        GeometryFactory factory)
    {
        var type = geometry.GetProperty("type").GetString();
        var coordinates = geometry.GetProperty("coordinates");
        return type switch
        {
            "Polygon" => BuildPolygon(coordinates, factory),
            "MultiPolygon" => factory.CreateMultiPolygon(
                coordinates.EnumerateArray()
                    .Select(item => BuildPolygon(item, factory))
                    .ToArray()),
            _ => null
        };
    }

    private static Polygon BuildPolygon(
        JsonElement polygonCoordinates,
        GeometryFactory factory)
    {
        var rings = polygonCoordinates.EnumerateArray()
            .Select(BuildCoordinates)
            .ToArray();
        var shell = factory.CreateLinearRing(rings[0]);
        var holes = rings.Skip(1)
            .Select(factory.CreateLinearRing)
            .ToArray();
        return factory.CreatePolygon(shell, holes);
    }

    private static Coordinate[] BuildCoordinates(JsonElement ring) =>
        ring.EnumerateArray()
            .Select(point => new Coordinate(
                point[0].GetDouble(),
                point[1].GetDouble()))
            .ToArray();

    private async Task<(List<StateResolution> Resolutions, int CoordinateCount)> ResolveAsync(
        string countryIso,
        STRtree<Boundary> index,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            WITH ranked AS
            (
                SELECT observation.PostalCodeNormalized,
                       observation.Latitude, observation.Longitude,
                       ROW_NUMBER() OVER
                       (
                           PARTITION BY observation.CountryIso, observation.PostalCodeNormalized
                           ORDER BY source.Priority, observation.CoordinateAddressCount DESC,
                                    observation.RetrievedAtUtc DESC, observation.City,
                                    observation.ObservationId
                       ) AS rowNumber
                FROM geo.PostalCodeObservation AS observation
                INNER JOIN ingest.DataSource AS source
                    ON source.SourceId = observation.SourceId AND source.IsActive = 1
                WHERE observation.CountryIso = @CountryIso
                  AND NOT EXISTS
                  (
                      SELECT 1 FROM geo.PostalObservationExclusion AS exclusion
                      WHERE exclusion.SourceId = observation.SourceId
                        AND exclusion.SourceRecordKey = observation.SourceRecordKey
                  )
            )
            SELECT PostalCodeNormalized, Latitude, Longitude
            FROM ranked
            WHERE rowNumber = 1 AND Latitude IS NOT NULL AND Longitude IS NOT NULL;
            """,
            connection);
        command.Parameters.Add("@CountryIso", SqlDbType.Char, 2).Value = countryIso;
        var result = new List<StateResolution>();
        var coordinateCount = 0;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            coordinateCount++;
            var point = GeometryFactory.Default.CreatePoint(new Coordinate(
                (double)reader.GetDecimal(2),
                (double)reader.GetDecimal(1)));
            var match = index.Query(point.EnvelopeInternal)
                .FirstOrDefault(boundary =>
                    boundary.Geometry.Covers(point));
            if (match is not null)
                result.Add(new StateResolution(
                    reader.GetString(0), match.StateIso));
        }
        return (result, coordinateCount);
    }

    private async Task PublishAsync(
        string countryIso,
        string sourceUrl,
        string license,
        IReadOnlyCollection<StateResolution> resolutions,
        CancellationToken cancellationToken)
    {
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        var source = new SourceManifest
        {
            Id = SourceId,
            Name = "geoBoundaries ADM1 StateIso resolution",
            Adapter = SourceId,
            Provider = "geoBoundaries / official boundary contributors",
            Url = sourceUrl,
            Documentation =
                $"https://www.geoboundaries.org/api/current/gbOpen/{countryIso}/ADM1/",
            License = license,
            Attribution = "geoBoundaries and attributed source organization",
            Priority = 60,
            Countries = [countryIso]
        };
        var run = await repository.StartRunAsync(
            source, new IngestRequest([countryIso]), cancellationToken);
        try
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(PublishSql, connection)
            {
                CommandTimeout = 900
            };
            command.Parameters.Add("@CountryIso", SqlDbType.Char, 2).Value = countryIso;
            command.Parameters.Add("@SourceUrl", SqlDbType.NVarChar, 2048).Value = sourceUrl;
            command.Parameters.Add("@Payload", SqlDbType.NVarChar, -1).Value =
                JsonSerializer.Serialize(resolutions);
            await command.ExecuteNonQueryAsync(cancellationToken);
            await repository.CompleteRunAsync(
                run, resolutions.Count, resolutions.Count, 0, cancellationToken);
        }
        catch
        {
            await repository.FailRunAsync(
                run, "geoBoundaries publication failed",
                CancellationToken.None);
            throw;
        }
    }

    private async Task<string?> ReadIso3Async(
        string path,
        string countryIso,
        CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(path);
        string? line;
        while ((line = await reader.ReadLineAsync(cancellationToken)) is not null)
        {
            if (line.StartsWith('#')) continue;
            var fields = line.Split('\t');
            if (fields.Length > 1 && fields[0].Equals(
                    countryIso, StringComparison.OrdinalIgnoreCase))
                return fields[1].Trim().ToUpperInvariant();
        }
        return null;
    }

    private async Task<string> DownloadAsync(
        string url,
        string path,
        CancellationToken cancellationToken)
    {
        if (File.Exists(path)
            && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path)
                < TimeSpan.FromDays(30))
            return path;
        using var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        var temporary = path + ".partial";
        await using (var output = File.Create(temporary))
            await response.Content.CopyToAsync(output, cancellationToken);
        File.Move(temporary, path, true);
        return path;
    }

    private const string PublishSql = """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        SELECT * INTO #States FROM OPENJSON(@Payload) WITH
            (PostalCodeNormalized nvarchar(40), StateIso nvarchar(20));
        BEGIN TRANSACTION;
        MERGE geo.PostalCodeResolution AS target
        USING #States AS source
        ON target.CountryIso = @CountryIso
           AND target.PostalCodeNormalized = source.PostalCodeNormalized
           AND target.SourceId = N'geoboundaries-adm1'
        WHEN MATCHED THEN UPDATE SET
            StateIso = source.StateIso, Confidence = N'high',
            PrecisionScore = 80,
            Evidence = N'{"method":"geoBoundaries point-in-polygon"}',
            SourceUrl = @SourceUrl, RetrievedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED THEN INSERT
            (CountryIso, PostalCodeNormalized, City, StateIso, Latitude, Longitude,
             SourceId, Confidence, PrecisionScore, Evidence, SourceUrl, RetrievedAtUtc)
        VALUES
            (@CountryIso, source.PostalCodeNormalized, NULL, source.StateIso,
             NULL, NULL, N'geoboundaries-adm1', N'high', 80,
             N'{"method":"geoBoundaries point-in-polygon"}',
             @SourceUrl, SYSUTCDATETIME())
        WHEN NOT MATCHED BY SOURCE
             AND target.CountryIso = @CountryIso
             AND target.SourceId = N'geoboundaries-adm1'
        THEN DELETE;
        COMMIT TRANSACTION;
        """;

    private sealed record Boundary(string StateIso, Geometry Geometry);
    private sealed record StateResolution(
        string PostalCodeNormalized,
        string StateIso);
}
