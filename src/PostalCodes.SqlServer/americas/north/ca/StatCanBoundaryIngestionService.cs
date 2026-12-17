using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DotSpatial.Projections;
using Microsoft.Data.SqlClient;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Utilities;
using NetTopologySuite.IO;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class StatCanBoundaryIngestionService(string connectionString)
{
    public const string SourceId = "statcan-2021-boundaries";

    public async Task<StatCanBoundaryIngestionResult> RunAsync(
        string directory,
        bool spatialOnly,
        CancellationToken cancellationToken)
    {
        var layers = new[]
        {
            new Layer("lfsa000b21a_e", "FSA", "CFSAUID", "PRUID"),
            new Layer("lpr_000b21a_e", "PR", "PRUID", "PRUID", "PRNAME"),
            new Layer("lcsd000b21a_e", "CSD", "CSDUID", "PRUID", "CSDNAME"),
            new Layer("lpc_000b21a_e", "PC", "PCUID", "PCPUID", "PCNAME"),
            new Layer("lda_000b21a_e", "DA", "DAUID", "PRUID")
        };
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        var source = Source(
            "Statistics Canada 2021 cartographic boundaries",
            "https://www12.statcan.gc.ca/census-recensement/2021/geo/sip-pis/"
            + "boundary-limites/index2021-eng.cfm?year=21");
        var run = await repository.StartRunAsync(
            source, new IngestRequest(["CA"], directory), cancellationToken);
        long read = 0;
        long written = 0;
        try
        {
            if (!spatialOnly)
            {
                foreach (var layer in layers)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var shapePath = Directory.EnumerateFiles(
                            Path.Combine(directory, layer.BaseName),
                            "*.shp", SearchOption.AllDirectories)
                        .Single();
                    var records = await ReadLayerAsync(
                        layer, shapePath, cancellationToken);
                    read += records.Count;
                    written += await PersistLayerAsync(
                        source, records, cancellationToken);
                }
            }
            await CreateSpatialMatchesAsync(cancellationToken);
            await repository.CompleteRunAsync(
                run, read, written, 0, cancellationToken);
            return new StatCanBoundaryIngestionResult(read, written);
        }
        catch
        {
            await repository.FailRunAsync(
                run, "Statistics Canada boundary ingestion failed",
                CancellationToken.None);
            throw;
        }
    }

    private static async Task<List<BoundaryRecord>> ReadLayerAsync(
        Layer layer,
        string shapePath,
        CancellationToken cancellationToken)
    {
        var sourceProjection = ProjectionInfo.FromProj4String(
            "+proj=lcc +lat_1=49 +lat_2=77 +lat_0=63.390675 "
            + "+lon_0=-91.86666666666666 +x_0=6200000 +y_0=3000000 "
            + "+datum=NAD83 +units=m +no_defs");
        var targetProjection = ProjectionInfo.FromProj4String(
            "+proj=longlat +datum=WGS84 +no_defs");
        var byKey = new Dictionary<string, (BoundaryRecord Record, Geometry Geometry)>(
            StringComparer.Ordinal);
        using var reader = new ShapefileDataReader(
            shapePath, GeometryFactory.Default, Encoding.UTF8);
        var keyOrdinal = reader.GetOrdinal(layer.KeyField);
        var stateOrdinal = reader.GetOrdinal(layer.StateField);
        var nameOrdinal = layer.NameField is null
            ? -1
            : reader.GetOrdinal(layer.NameField);
        while (reader.Read())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var key = reader.GetValue(keyOrdinal)?.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(key)) continue;
            var stateCode = reader.GetValue(stateOrdinal)?
                .ToString()?.Trim();
            if (layer.Code == "PC"
                && !string.IsNullOrWhiteSpace(stateCode)
                && stateCode.Length >= 2)
                stateCode = stateCode[..2];
            var name = nameOrdinal >= 0
                ? reader.GetValue(nameOrdinal)?.ToString()?.Trim()
                : null;
            var geometry = reader.Geometry.Copy();
            Transform(geometry, sourceProjection, targetProjection);
            geometry.GeometryChanged();
            if (!geometry.IsValid)
                geometry = GeometryFixer.Fix(geometry);
            if (geometry.IsEmpty) continue;
            var stateIso = ProvinceIso(stateCode);
            var centroid = geometry.Centroid;
            var record = new BoundaryRecord(
                layer.Code,
                key,
                name,
                stateIso,
                geometry.AsText(),
                Convert.ToDecimal(centroid.X),
                Convert.ToDecimal(centroid.Y));
            if (byKey.TryGetValue(key, out var existing))
            {
                continue;
            }
            else
            {
                byKey.Add(key, (record, geometry));
            }
        }
        return byKey.Values.Select(value => value.Record).ToList();
    }

    private async Task<long> PersistLayerAsync(
        SourceManifest source,
        IReadOnlyCollection<BoundaryRecord> records,
        CancellationToken cancellationToken)
    {
        long written = 0;
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        foreach (var batch in records.Chunk(1_000))
        {
            var batchId = "StatCanBoundary_" + Guid.NewGuid().ToString("N");
            var create = $"""
                CREATE TABLE #{batchId}
                (
                    BoundaryType nvarchar(20) NOT NULL,
                    BoundaryKey nvarchar(100) NOT NULL,
                    [Name] nvarchar(200) NULL,
                    StateIso nvarchar(20) NULL,
                    Wkt nvarchar(max) NOT NULL,
                    Longitude decimal(9,6) NULL,
                    Latitude decimal(9,6) NULL
                );
                """;
            await using (var createCommand = new SqlCommand(create, connection))
                await createCommand.ExecuteNonQueryAsync(cancellationToken);
            var table = new DataTable();
            table.Columns.Add("BoundaryType", typeof(string));
            table.Columns.Add("BoundaryKey", typeof(string));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("StateIso", typeof(string));
            table.Columns.Add("Wkt", typeof(string));
            table.Columns.Add("Longitude", typeof(decimal));
            table.Columns.Add("Latitude", typeof(decimal));
            foreach (var record in batch)
                table.Rows.Add(
                    record.BoundaryType,
                    record.BoundaryKey,
                    (object?)record.Name ?? DBNull.Value,
                    (object?)record.StateIso ?? DBNull.Value,
                    record.Wkt,
                    record.Longitude,
                    record.Latitude);
            using (var bulk = new SqlBulkCopy(connection))
            {
                bulk.DestinationTableName = "#" + batchId;
                bulk.BatchSize = 500;
                bulk.BulkCopyTimeout = 1_800;
                await bulk.WriteToServerAsync(table, cancellationToken);
            }
            await using (var command = new SqlCommand(
                PersistSql.Replace("#Boundaries", "#" + batchId), connection))
            {
                command.CommandTimeout = 1_800;
                command.Parameters.Add("@SourceId", SqlDbType.NVarChar, 80)
                    .Value = source.Id;
                written += Convert.ToInt32(
                    await command.ExecuteScalarAsync(cancellationToken));
            }
        }
        return written;
    }

    private async Task CreateSpatialMatchesAsync(
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(SpatialMatchSql, connection)
        {
            CommandTimeout = 3_600
        };
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static SourceManifest Source(string name, string url) => new()
    {
        Id = SourceId,
        Name = name,
        Adapter = SourceId,
        Provider = "Statistics Canada",
        Url = url,
        Documentation = url,
        License = "Open Government Licence - Canada",
        Attribution = "Statistics Canada, 2021 Census boundary files",
        Priority = 5,
        Countries = ["CA"]
    };

    private static string? ProvinceIso(string? code) => code switch
    {
        "10" => "CA-NL",
        "11" => "CA-PE",
        "12" => "CA-NS",
        "13" => "CA-NB",
        "24" => "CA-QC",
        "35" => "CA-ON",
        "46" => "CA-MB",
        "47" => "CA-SK",
        "48" => "CA-AB",
        "59" => "CA-BC",
        "60" => "CA-YT",
        "61" => "CA-NT",
        "62" => "CA-NU",
        _ => null
    };

    private static void Transform(
        Geometry geometry,
        ProjectionInfo source,
        ProjectionInfo target)
    {
        var coordinates = geometry.Coordinates;
        var values = new double[coordinates.Length * 2];
        for (var index = 0; index < coordinates.Length; index++)
        {
            values[index * 2] = coordinates[index].X;
            values[index * 2 + 1] = coordinates[index].Y;
        }
        Reproject.ReprojectPoints(
            values, null, source, target, 0, coordinates.Length);
        for (var index = 0; index < coordinates.Length; index++)
        {
            coordinates[index].X = values[index * 2];
            coordinates[index].Y = values[index * 2 + 1];
        }
    }

    private const string PersistSql = """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        BEGIN TRANSACTION;
        MERGE stats.StatisticalBoundary target
        USING #Boundaries source
        ON target.SourceId = @SourceId
           AND target.SourceVersion = N'2021'
           AND target.BoundaryType = source.BoundaryType
           AND target.BoundaryKey = source.BoundaryKey
        WHEN MATCHED THEN UPDATE SET
            [Name] = source.[Name], StateIso = source.StateIso,
            Boundary = geometry::STGeomFromText(source.Wkt, 4326),
            Latitude = source.Latitude, Longitude = source.Longitude,
            RetrievedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED THEN INSERT
            (SourceId, SourceVersion, CountryIso, BoundaryType, BoundaryKey,
             [Name], StateIso, Boundary, Latitude, Longitude, SourceUrl,
             RetrievedAtUtc)
        VALUES
            (@SourceId, N'2021', N'CA', source.BoundaryType, source.BoundaryKey,
             source.[Name], source.StateIso,
             geometry::STGeomFromText(source.Wkt, 4326),
             source.Latitude, source.Longitude,
             N'https://www12.statcan.gc.ca/census-recensement/2021/geo/sip-pis/boundary-limites/',
             SYSUTCDATETIME());
        DECLARE @Written int = @@ROWCOUNT;
        COMMIT;
        SELECT @Written;
        """;

    private const string SpatialMatchSql = """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        MERGE geo.PostalCodeResolution target
        USING
        (
            SELECT observation.PostalCodeNormalized, boundary.StateIso,
                   ROW_NUMBER() OVER
                   (
                       PARTITION BY observation.PostalCodeNormalized
                       ORDER BY CASE boundary.BoundaryType
                                    WHEN N'FSA' THEN 1
                                    WHEN N'CSD' THEN 2
                                    WHEN N'PC' THEN 3
                                    ELSE 4
                                END
                   ) RankValue
            FROM geo.PostalCodeObservation observation
            INNER JOIN stats.StatisticalBoundary boundary
              ON boundary.CountryIso = N'CA'
              AND boundary.BoundaryType IN (N'FSA', N'CSD', N'PC', N'PR')
             AND boundary.Boundary.STContains(
                    geometry::Point(
                        observation.Longitude, observation.Latitude, 4326)) = 1
             AND boundary.StateIso IS NOT NULL
            WHERE observation.Latitude IS NOT NULL
              AND observation.Longitude IS NOT NULL
        ) source
        ON target.CountryIso = N'CA'
           AND target.PostalCodeNormalized = source.PostalCodeNormalized
           AND target.SourceId = N'statcan-2021-boundaries'
           AND source.RankValue = 1
        WHEN MATCHED THEN UPDATE SET
            StateIso = source.StateIso, Confidence = N'high',
            PrecisionScore = 95,
            Evidence = N'{"method":"Statistics Canada 2021 CBF point-in-polygon"}',
            SourceUrl = N'https://www12.statcan.gc.ca/census-recensement/2021/geo/sip-pis/boundary-limites/',
            RetrievedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED BY TARGET AND source.RankValue = 1 THEN INSERT
            (CountryIso, PostalCodeNormalized, City, StateIso, Latitude, Longitude,
             SourceId, Confidence, PrecisionScore, Evidence, SourceUrl, RetrievedAtUtc)
        VALUES
            (N'CA', source.PostalCodeNormalized, NULL, source.StateIso,
             NULL, NULL, N'statcan-2021-boundaries', N'high', 95,
             N'{"method":"Statistics Canada 2021 CBF point-in-polygon"}',
             N'https://www12.statcan.gc.ca/census-recensement/2021/geo/sip-pis/boundary-limites/',
             SYSUTCDATETIME());

        MERGE stats.StatisticalPlace target
        USING
        (
            SELECT DISTINCT boundary.BoundaryType, boundary.BoundaryKey,
                            boundary.[Name], boundary.StateIso,
                            boundary.Latitude, boundary.Longitude
            FROM stats.StatisticalBoundary boundary
            WHERE boundary.SourceId = N'statcan-2021-boundaries'
              AND boundary.BoundaryType IN (N'CSD', N'PC')
              AND NULLIF(boundary.[Name], N'') IS NOT NULL
        ) source
        ON target.SourceId = N'statcan-2021-boundaries'
           AND target.StatisticalSystem = N'statcan-' + LOWER(source.BoundaryType)
           AND target.StatKey = source.BoundaryKey
           AND target.SourceVersion = N'2021'
        WHEN MATCHED THEN UPDATE SET
            [Name] = source.[Name], NormalizedName = source.[Name],
            StateIso = source.StateIso,
            Latitude = source.Latitude, Longitude = source.Longitude,
            RetrievedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED THEN INSERT
            (SourceId, StatisticalSystem, StatKey, SourceVersion, CountryIso,
             [Name], NormalizedName, StateIso, Latitude, Longitude,
             IsAdministrativeCenter, RetrievedAtUtc, SourceUrl)
        VALUES
            (N'statcan-2021-boundaries',
             N'statcan-' + LOWER(source.BoundaryType),
             source.BoundaryKey, N'2021', N'CA', source.[Name], source.[Name],
             source.StateIso, source.Latitude, source.Longitude,
             CASE WHEN source.BoundaryType = N'CSD' THEN 1 ELSE 0 END,
             SYSUTCDATETIME(),
             N'https://www12.statcan.gc.ca/census-recensement/2021/geo/sip-pis/boundary-limites/');
        """;

    private sealed record Layer(
        string BaseName,
        string Code,
        string KeyField,
        string StateField,
        string? NameField = null);

    public sealed record BoundaryRecord(
        string BoundaryType,
        string BoundaryKey,
        string? Name,
        string? StateIso,
        string Wkt,
        decimal Longitude,
        decimal Latitude);
}

public sealed record StatCanBoundaryIngestionResult(long Read, long Written);
