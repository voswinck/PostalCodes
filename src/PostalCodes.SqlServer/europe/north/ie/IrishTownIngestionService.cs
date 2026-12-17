using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class IrishTownIngestionService
{
    public const string BoundaryUrl =
        "https://ws.cso.ie/public/api.static/PxStat.Data.GeoMap_API.Read/01bf8f2912f9795a10c35581cba0dff4";
    public const string PopulationUrl =
        "https://services-eu1.arcgis.com/BuS9rtTsYEV5C0xh/arcgis/rest/services/CensusHub2022_T1_1_BUA/FeatureServer/0/query?where=1%3D1&outFields=GUID%2CT1_1AGETT&returnGeometry=false&orderByFields=GUID&resultRecordCount=2000&f=json";

    private static readonly SourceManifest Source = new()
    {
        Id = "ie-cso-towns-2022",
        Name = "CSO Census 2022 built-up areas",
        Adapter = "ie-cso-towns",
        Description = "CSO 2022 town polygons and built-up-area census population.",
        Provider = "Central Statistics Office and Tailte Eireann",
        Url = BoundaryUrl,
        Documentation = "https://visual.cso.ie/?body=entity/ima/cop/2022&boundary=C04160V04929",
        License = "CC BY 4.0",
        Attribution = "Central Statistics Office and Tailte Eireann",
        Priority = 10,
        Countries = ["IE"]
    };

    private readonly HttpClient _httpClient;
    private readonly string _connectionString;

    public IrishTownIngestionService(HttpClient httpClient, string connectionString)
    {
        _httpClient = httpClient;
        _connectionString = connectionString;
    }

    public async Task<IrishTownIngestionResult> RunAsync(
        string? cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetFullPath(cacheDirectory ?? Path.Combine("cache", Source.Id));
        Directory.CreateDirectory(directory);
        var boundaryPath = await DownloadAsync(BoundaryUrl, Path.Combine(directory, "towns-2022.geojson"), forceDownload, cancellationToken);
        var populationPath = await DownloadAsync(PopulationUrl, Path.Combine(directory, "town-population-2022.json"), forceDownload, cancellationToken);
        var boundaryHash = await HashAsync(boundaryPath, cancellationToken);
        var populationHash = await HashAsync(populationPath, cancellationToken);

        await using var boundaryStream = File.OpenRead(boundaryPath);
        var towns = IrishTownReferenceParser.ParseBoundaries(boundaryStream);
        await using var populationStream = File.OpenRead(populationPath);
        var populations = IrishTownReferenceParser.ParsePopulations(populationStream);
        var missing = towns.Where(x => !populations.ContainsKey(x.Code)).Select(x => x.Code).ToArray();
        var extra = populations.Keys.Except(towns.Select(x => x.Code), StringComparer.OrdinalIgnoreCase).ToArray();
        if (missing.Length != 0 || extra.Length != 0)
        {
            throw new InvalidDataException(
                $"CSO boundary/population GUID mismatch: {missing.Length} missing populations, {extra.Length} extra population rows.");
        }

        var version = $"2022-{boundaryHash[..16]}-{populationHash[..16]}";
        var places = towns.Select(town => new StatisticalPlaceRecord
        {
            CountryIso = "IE",
            StatisticalSystem = "CSO",
            StatKey = town.Code,
            Name = town.Name,
            Population = populations[town.Code],
            PopulationYear = populations[town.Code].HasValue ? 2022 : null,
            PopulationGeography = populations[town.Code].HasValue ? "cso-built-up-area" : null,
            SourceId = Source.Id,
            SourceVersion = version
        }).ToArray();

        var repository = new SqlServerIngestionRepository(_connectionString);
        await repository.InitializeAsync(cancellationToken);
        var written = await repository.UpsertStatisticalPlaceBatchAsync(
            Source, places, DateTimeOffset.UtcNow, BoundaryUrl, cancellationToken);

        var payload = JsonSerializer.Serialize(towns.Select(town => new
        {
            town.Code,
            Wkt = town.Geometry.AsText()
        }));
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            SET XACT_ABORT ON;
            SET NOCOUNT ON;
            BEGIN TRANSACTION;

            MERGE stats.IrishTownBoundary AS target
            USING
            (
                SELECT place.StatisticalPlaceId, incoming.Wkt
                FROM OPENJSON(@Payload) WITH (Code nvarchar(100) '$.Code', Wkt nvarchar(max) '$.Wkt') AS incoming
                INNER JOIN stats.StatisticalPlace AS place
                    ON place.SourceId = @SourceId AND place.SourceVersion = @Version
                   AND place.StatisticalSystem = N'CSO' AND place.StatKey = incoming.Code
            ) AS source
            ON target.StatisticalPlaceId = source.StatisticalPlaceId
            WHEN MATCHED THEN UPDATE SET
                Boundary = geometry::STGeomFromText(source.Wkt, 4326),
                BoundaryUrl = @BoundaryUrl, BoundarySha256 = @BoundaryHash,
                PopulationUrl = @PopulationUrl, PopulationSha256 = @PopulationHash
            WHEN NOT MATCHED THEN INSERT
                (StatisticalPlaceId, Boundary, BoundaryUrl, BoundarySha256, PopulationUrl, PopulationSha256)
            VALUES
                (source.StatisticalPlaceId, geometry::STGeomFromText(source.Wkt, 4326),
                 @BoundaryUrl, @BoundaryHash, @PopulationUrl, @PopulationHash);

            DELETE m
            FROM stats.IrishTownPostalPointMatch AS m
            INNER JOIN stats.StatisticalPlace AS p ON p.StatisticalPlaceId = m.StatisticalPlaceId
            WHERE p.SourceId = @SourceId;

            INSERT stats.IrishTownPostalPointMatch (ObservationId, StatisticalPlaceId, MatchMethod)
            SELECT o.ObservationId, p.StatisticalPlaceId, N'geonames-point-in-cso-town'
            FROM geo.PostalCodeObservation AS o
            CROSS JOIN stats.StatisticalPlace AS p
            INNER JOIN stats.IrishTownBoundary AS b ON b.StatisticalPlaceId = p.StatisticalPlaceId
            WHERE o.CountryIso = N'IE'
              AND o.SourceId IN (N'geonames-postal', N'geonames-global-baseline')
              AND LEN(o.PostalCodeNormalized) = 3
              AND o.Latitude IS NOT NULL AND o.Longitude IS NOT NULL
              AND p.SourceId = @SourceId AND p.SourceVersion = @Version
              AND b.Boundary.STIntersects(geometry::Point(o.Longitude, o.Latitude, 4326)) = 1;

            DECLARE @Matches int =
                (SELECT COUNT(*) FROM stats.IrishTownPostalPointMatch AS m
                 INNER JOIN stats.StatisticalPlace AS p ON p.StatisticalPlaceId = m.StatisticalPlaceId
                 WHERE p.SourceId = @SourceId AND p.SourceVersion = @Version);
            DECLARE @MatchedObservations int =
                (SELECT COUNT(DISTINCT m.ObservationId) FROM stats.IrishTownPostalPointMatch AS m
                 INNER JOIN stats.StatisticalPlace AS p ON p.StatisticalPlaceId = m.StatisticalPlaceId
                 WHERE p.SourceId = @SourceId AND p.SourceVersion = @Version);
            DECLARE @Observations int =
                (SELECT COUNT(*) FROM geo.PostalCodeObservation
                 WHERE CountryIso = N'IE'
                   AND SourceId IN (N'geonames-postal', N'geonames-global-baseline')
                   AND LEN(PostalCodeNormalized) = 3);
            COMMIT TRANSACTION;
            SELECT @Matches, @MatchedObservations, @Observations;
            """,
            connection) { CommandTimeout = 300 };
        command.Parameters.Add("@Payload", SqlDbType.NVarChar, -1).Value = payload;
        command.Parameters.AddWithValue("@SourceId", Source.Id);
        command.Parameters.AddWithValue("@Version", version);
        command.Parameters.AddWithValue("@BoundaryUrl", BoundaryUrl);
        command.Parameters.AddWithValue("@BoundaryHash", boundaryHash);
        command.Parameters.AddWithValue("@PopulationUrl", PopulationUrl);
        command.Parameters.AddWithValue("@PopulationHash", populationHash);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidDataException("CSO town ingestion returned no match counts.");
        }

        return new IrishTownIngestionResult(
            towns.Count, written, populations.Values.Count(x => x.HasValue),
            reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), version);
    }

    private async Task<string> DownloadAsync(string url, string path, bool force, CancellationToken cancellationToken)
    {
        if (!force && File.Exists(path) && File.GetLastWriteTimeUtc(path) > DateTime.UtcNow.AddDays(-7))
        {
            return path;
        }

        var temporaryPath = path + ".partial";
        try
        {
            await using (var input = await _httpClient.GetStreamAsync(url, cancellationToken))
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

    private static async Task<string> HashAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, cancellationToken));
    }
}

public sealed record IrishTownIngestionResult(
    int Towns,
    long PlacesWritten,
    int TownsWithPopulation,
    int PointMatches,
    int MatchedObservations,
    int PostalObservations,
    string SourceVersion);
