using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Utilities;
using NetTopologySuite.Geometries.Prepared;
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

        // ECU-ADM1-780006 assigns Chimborazo's code to the Cotopaxi feature.
        if (countryIso == "EC"
            && shapeId == "780006B34708550650195"
            && shapeIso == "EC-H"
            && shapeName == "Cotopaxi")
            return "EC-X";

        // EST-ADM1-21999144 uses historic county codes instead of current ISO codes.
        if (countryIso == "EE")
        {
            var corrected = (shapeId, shapeIso, shapeName) switch
            {
                ("21999144B47767551937161", "EE-44", "Ida-Viru maakond") => "EE-45",
                ("21999144B65964655866417", "EE-49", "Jõgeva maakond") => "EE-50",
                ("21999144B6110370050072", "EE-51", "Järva maakond") => "EE-52",
                ("21999144B44966158001622", "EE-57", "Lääne maakond") => "EE-56",
                ("21999144B8345617572164", "EE-59", "Lääne-Viru maakond") => "EE-60",
                ("21999144B96472367616426", "EE-65", "Põlva maakond") => "EE-64",
                ("21999144B29728943841955", "EE-67", "Pärnu maakond") => "EE-68",
                ("21999144B63985624838258", "EE-70", "Rapla maakond") => "EE-71",
                ("21999144B18638129154840", "EE-78", "Tartu maakond") => "EE-79",
                ("21999144B24079073744872", "EE-82", "Valga maakond") => "EE-81",
                ("21999144B65356680713058", "EE-86", "Võru maakond") => "EE-87",
                _ => null
            };
            if (corrected is not null) return corrected;
        }

        // POL-ADM1-17162690 uses historic letter codes instead of current ISO codes.
        if (countryIso == "PL")
        {
            var corrected = (shapeId, shapeIso, shapeName) switch
            {
                ("17162690B9130125042960", "PL-DS", "Lower Silesian Voivodeship") => "PL-02",
                ("17162690B37876665907262", "PL-KP", "Kuyavian-Pomeranian Voivodeship") => "PL-04",
                ("17162690B69262761487853", "PL-LU", "Lublin Voivodeship") => "PL-06",
                ("17162690B87710404837799", "PL-LB", "Lubusz Voivodeship") => "PL-08",
                ("17162690B86810837764805", "PL-LD", "Łódź Voivodeship") => "PL-10",
                ("17162690B67655395900928", "PL-MA", "Lesser Poland Voivodeship") => "PL-12",
                ("17162690B84565288021286", "PL-MZ", "Masovian Voivodeship") => "PL-14",
                ("17162690B67719337891950", "PL-OP", "Opole Voivodeship") => "PL-16",
                ("17162690B44985096553766", "PL-PK", "Subcarpathian Voivodeship") => "PL-18",
                ("17162690B23777949290372", "PL-PD", "Podlaskie Voivodeship") => "PL-20",
                ("17162690B77437931625010", "PL-PM", "Pomeranian Voivodeship") => "PL-22",
                ("17162690B16879770934003", "PL-SL", "Silesian Voivodeship") => "PL-24",
                ("17162690B20834640531728", "PL-SK", "Świętokrzyskie Voivodeship") => "PL-26",
                ("17162690B18723007704312", "PL-WN", "Warmian-Masurian Voivodeship") => "PL-28",
                ("17162690B71775569625336", "PL-WP", "Greater Poland Voivodeship") => "PL-30",
                ("17162690B34878575347312", "PL-ZP", "West Pomeranian Voivodeship") => "PL-32",
                _ => null
            };
            if (corrected is not null) return corrected;
        }

        return Iso3166SubdivisionResolver.Default.Resolve(countryIso, shapeIso, shapeName);
    }

    internal static Geometry? BuildGeometry(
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

    internal async Task<(List<StateResolution> Resolutions, int CoordinateCount)> ResolveAsync(
        string countryIso,
        STRtree<Boundary> index,
        CancellationToken cancellationToken,
        bool requireUnambiguous = false)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            WITH ranked AS
            (
                SELECT observation.ObservationId, observation.PostalCodeNormalized,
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
            SELECT PostalCodeNormalized, Latitude, Longitude, ObservationId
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
            var matches = index.Query(point.EnvelopeInternal)
                .Where(boundary => requireUnambiguous
                    ? boundary.Prepared.Covers(point)
                    : boundary.Geometry.Covers(point))
                .Select(boundary => boundary.StateIso)
                .Distinct()
                .Take(requireUnambiguous ? 2 : 1)
                .ToArray();
            if (matches.Length == 1)
                result.Add(new StateResolution(reader.GetString(0), matches[0],
                    reader.GetInt64(3), reader.GetDecimal(1), reader.GetDecimal(2)));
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
        await PublishAsync(countryIso, source, resolutions, cancellationToken);
    }

    internal async Task PublishAsync(
        string countryIso,
        SourceManifest source,
        IReadOnlyCollection<StateResolution> resolutions,
        CancellationToken cancellationToken,
        bool initialize = true)
    {
        await using var repository = new SqlServerIngestionRepository(connectionString);
        if (initialize)
            await repository.InitializeAsync(cancellationToken);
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
            command.Parameters.Add("@SourceUrl", SqlDbType.NVarChar, 2048).Value =
                source.Url ?? throw new InvalidDataException("Boundary source URL is required.");
            command.Parameters.Add("@SourceId", SqlDbType.NVarChar, 80).Value = source.Id;
            command.Parameters.Add("@Payload", SqlDbType.NVarChar, -1).Value =
                JsonSerializer.Serialize(resolutions);
            await command.ExecuteNonQueryAsync(cancellationToken);
            await repository.CompleteRunAsync(
                run, resolutions.Count, resolutions.Count, 0, cancellationToken);
        }
        catch
        {
            await repository.FailRunAsync(
                run, $"{source.Id} publication failed",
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
        using var response = await httpClient.GetAsync(
            url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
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
            (PostalCodeNormalized nvarchar(40), StateIso nvarchar(20),
             ObservationId bigint, Latitude decimal(9,6), Longitude decimal(9,6));
        BEGIN TRANSACTION;
        MERGE geo.PostalCodeResolution AS target
        USING #States AS source
        ON target.CountryIso = @CountryIso
           AND target.PostalCodeNormalized = source.PostalCodeNormalized
           AND target.SourceId = @SourceId
        WHEN MATCHED THEN UPDATE SET
            StateIso = source.StateIso, Confidence = N'high',
            PrecisionScore = 80,
            Evidence = CASE WHEN @SourceId = N'ign-ar-provincia' THEN
                (SELECT N'IGN province point-in-polygon' AS method,
                        source.ObservationId AS observationId, source.Latitude AS latitude,
                        source.Longitude AS longitude FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
                ELSE N'{"method":"geoBoundaries point-in-polygon"}' END,
            SourceUrl = @SourceUrl, RetrievedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED THEN INSERT
            (CountryIso, PostalCodeNormalized, City, StateIso, Latitude, Longitude,
             SourceId, Confidence, PrecisionScore, Evidence, SourceUrl, RetrievedAtUtc)
        VALUES
            (@CountryIso, source.PostalCodeNormalized, NULL, source.StateIso,
             NULL, NULL, @SourceId, N'high', 80,
             CASE WHEN @SourceId = N'ign-ar-provincia' THEN
                (SELECT N'IGN province point-in-polygon' AS method,
                        source.ObservationId AS observationId, source.Latitude AS latitude,
                        source.Longitude AS longitude FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
                ELSE N'{"method":"geoBoundaries point-in-polygon"}' END,
             @SourceUrl, SYSUTCDATETIME())
        WHEN NOT MATCHED BY SOURCE
             AND target.CountryIso = @CountryIso
             AND target.SourceId = @SourceId
        THEN DELETE;
        COMMIT TRANSACTION;
        """;

    internal sealed record Boundary(string StateIso, Geometry Geometry)
    {
        private IPreparedGeometry? prepared;
        public IPreparedGeometry Prepared => prepared ??= PreparedGeometryFactory.Prepare(Geometry);
    }
    internal sealed record StateResolution(
        string PostalCodeNormalized,
        string StateIso,
        long ObservationId,
        decimal Latitude,
        decimal Longitude);
}
