using System.IO.Compression;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using DotSpatial.Projections;
using Microsoft.Data.SqlClient;
using NetTopologySuite.Geometries;
using NetTopologySuite.Index.Strtree;
using NetTopologySuite.IO;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class GermanAreaCodeIngestionService
{
    public const string LandingPageUrl =
        "https://www.bundesnetzagentur.de/DE/Fachthemen/Telekommunikation/Nummerierung/ONRufnr/Einteilung_ONB/start.html";

    private const string PrefixArchiveUrl =
        "https://www.bundesnetzagentur.de/DE/Fachthemen/Telekommunikation/Nummerierung/ONRufnr/_DL/Vorwahlverzeichnis_ONB.zip.zip?__blob=publicationFile&v=1";

    private static readonly SourceManifest Source = new()
    {
        Id = "bnetza-onb",
        Name = "Bundesnetzagentur Ortsnetzbereiche",
        Adapter = "bnetza-onb",
        Description = "German telephone area-code directory and official Ortsnetz boundaries.",
        Provider = "Bundesnetzagentur",
        Url = LandingPageUrl,
        Documentation = LandingPageUrl,
        License = "Bundesnetzagentur copyright terms; derived assignments only",
        Attribution = "Bundesnetzagentur",
        Priority = 10,
        Countries = ["DE"]
    };

    private readonly HttpClient _httpClient;
    private readonly string _connectionString;

    public GermanAreaCodeIngestionService(
        HttpClient httpClient,
        string connectionString)
    {
        _httpClient = httpClient;
        _connectionString = connectionString;
    }

    public async Task<GermanAreaCodeIngestionResult> RunAsync(
        string? cacheDirectory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetFullPath(cacheDirectory ?? Path.Combine("cache", Source.Id));
        Directory.CreateDirectory(directory);

        var prefixArchivePath = await DownloadAsync(
            new Uri(PrefixArchiveUrl),
            directory,
            forceDownload,
            cancellationToken);
        var boundaryUrl = await ResolveBoundaryUrlAsync(cancellationToken);
        var boundaryArchivePath = await DownloadAsync(
            boundaryUrl,
            directory,
            forceDownload,
            cancellationToken);
        var sourceVersion = ParseBoundaryVersion(boundaryUrl);

        var directoryRecords = await ParseDirectoryAsync(
            prefixArchivePath,
            sourceVersion,
            cancellationToken);
        var polygons = await ReadPolygonsAsync(
            boundaryArchivePath,
            directory,
            cancellationToken);
        var activeByCode = directoryRecords
            .Where(x => x.IsActive)
            .ToDictionary(x => x.AreaCode, StringComparer.Ordinal);
        var polygonCodes = polygons
            .Select(x => x.AreaCode)
            .ToHashSet(StringComparer.Ordinal);
        if (polygonCodes.Count == 0)
        {
            throw new InvalidDataException("BNetzA boundary shapefile contains no area codes.");
        }

        var missingDirectoryCodes = polygonCodes
            .Except(activeByCode.Keys, StringComparer.Ordinal)
            .ToArray();
        var missingPolygonCodes = activeByCode.Keys
            .Except(polygonCodes, StringComparer.Ordinal)
            .ToArray();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        var definitionsWritten = await UpsertDefinitionsAsync(
            connection,
            directoryRecords.Where(x => x.IsActive),
            sourceVersion,
            cancellationToken);
        var assignments = await MatchPostalObservationsAsync(
            connection,
            polygons,
            sourceVersion,
            cancellationToken);

        return new GermanAreaCodeIngestionResult(
            directoryRecords.Count(x => x.IsActive),
            polygonCodes.Count,
            definitionsWritten,
            assignments.MatchedObservations,
            assignments.AssignmentsWritten,
            assignments.UnmatchedObservations,
            missingDirectoryCodes,
            missingPolygonCodes,
            sourceVersion);
    }

    private async Task<Uri> ResolveBoundaryUrlAsync(CancellationToken cancellationToken)
    {
        var html = await _httpClient.GetStringAsync(LandingPageUrl, cancellationToken);
        var match = Regex.Match(
            html,
            "https://data\\.bundesnetzagentur\\.de/[^\"']*Aktuelle_Grenzen_\\d{8}\\.zip",
            RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            throw new InvalidDataException(
                "Could not find the current BNetzA ONB boundary ZIP on the landing page.");
        }

        return new Uri(WebUtility.HtmlDecode(match.Value));
    }

    private static async Task<IReadOnlyCollection<GermanAreaCodeRecord>> ParseDirectoryAsync(
        string archivePath,
        string sourceVersion,
        CancellationToken cancellationToken)
    {
        using var archive = ZipFile.OpenRead(archivePath);
        var entries = archive.Entries
            .Where(x => x.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        if (entries.Length != 1)
        {
            throw new InvalidDataException(
                $"BNetzA prefix archive contains {entries.Length} CSV files.");
        }

        await using var stream = entries[0].Open();
        return GermanAreaCodeDirectoryParser.Parse(stream, sourceVersion);
    }

    private static async Task<IReadOnlyCollection<GermanAreaPolygon>> ReadPolygonsAsync(
        string archivePath,
        string destinationDirectory,
        CancellationToken cancellationToken)
    {
        var extractedDirectory = Path.Combine(
            destinationDirectory,
            "boundaries-" + Path.GetFileNameWithoutExtension(archivePath));
        Directory.CreateDirectory(extractedDirectory);
        using (var archive = ZipFile.OpenRead(archivePath))
        {
            foreach (var entry in archive.Entries.Where(x => x.Length > 0))
            {
                var path = Path.Combine(extractedDirectory, Path.GetFileName(entry.FullName));
                if (string.Equals(Path.GetExtension(path), ".shp", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Path.GetExtension(path), ".shx", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Path.GetExtension(path), ".dbf", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Path.GetExtension(path), ".prj", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(Path.GetExtension(path), ".cpg", StringComparison.OrdinalIgnoreCase))
                {
                    await using var input = entry.Open();
                    await using var output = File.Create(path);
                    await input.CopyToAsync(output, cancellationToken);
                }
            }
        }

        var shapePath = Directory.EnumerateFiles(extractedDirectory, "*.shp").Single();
        var sourceProjection = ProjectionInfo.FromProj4String(
            "+proj=tmerc +lat_0=0 +lon_0=9 +k=1 +x_0=3500000 +y_0=0 "
            + "+ellps=bessel +towgs84=598.1,73.7,418.2,0.202,0.045,-2.455,6.7 "
            + "+units=m +no_defs");
        var targetProjection = ProjectionInfo.FromProj4String(
            "+proj=longlat +datum=WGS84 +no_defs");

        var result = new List<GermanAreaPolygon>();
        using var reader = new ShapefileDataReader(
            shapePath,
            GeometryFactory.Default,
            System.Text.Encoding.UTF8);
        var areaCodeOrdinal = reader.GetOrdinal("ONB_NUMMER");
        while (reader.Read())
        {
            var areaCode = reader.GetString(areaCodeOrdinal).Trim();
            if (string.IsNullOrWhiteSpace(areaCode))
            {
                throw new InvalidDataException("BNetzA polygon has no ONB_NUMMER.");
            }

            var geometry = reader.Geometry.Copy();
            TransformGeometry(geometry, sourceProjection, targetProjection);
            geometry.GeometryChanged();
            result.Add(new GermanAreaPolygon(areaCode, geometry));
        }

        return result;
    }

    private static void TransformGeometry(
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

        Reproject.ReprojectPoints(values, null, source, target, 0, coordinates.Length);
        for (var index = 0; index < coordinates.Length; index++)
        {
            coordinates[index].X = values[index * 2];
            coordinates[index].Y = values[index * 2 + 1];
        }
    }

    private async Task<int> UpsertDefinitionsAsync(
        SqlConnection connection,
        IEnumerable<GermanAreaCodeRecord> records,
        string sourceVersion,
        CancellationToken cancellationToken)
    {
        var payload = records.Select(x => new
        {
            x.AreaCode,
            x.Name,
            SourceVersion = sourceVersion,
            SourceId = Source.Id,
            SourceUrl = LandingPageUrl,
            RetrievedAtUtc = DateTimeOffset.UtcNow
        });
        var json = JsonSerializer.Serialize(payload);
        await using var command = new SqlCommand(
            """
            SET XACT_ABORT ON;
            SET NOCOUNT ON;

            MERGE ingest.DataSource AS target
            USING (SELECT @SourceId AS SourceId) AS source
              ON target.SourceId = source.SourceId
            WHEN MATCHED THEN UPDATE SET
                [Name] = @SourceName,
                Provider = @Provider,
                [Url] = @Url,
                Documentation = @Documentation,
                License = @License,
                Attribution = @Attribution,
                Priority = @Priority,
                UpdatedAtUtc = SYSUTCDATETIME()
            WHEN NOT MATCHED THEN INSERT
                (SourceId, [Name], Provider, [Url], Documentation, License, Attribution, Priority)
            VALUES
                (@SourceId, @SourceName, @Provider, @Url, @Documentation,
                 @License, @Attribution, @Priority);

            MERGE telephony.AreaCodeDefinition AS target
            USING
            (
                SELECT
                    JSON_VALUE(value, '$.AreaCode') AS AreaCode,
                    JSON_VALUE(value, '$.Name') AS AreaCodeName,
                    JSON_VALUE(value, '$.SourceId') AS SourceId,
                    JSON_VALUE(value, '$.SourceVersion') AS SourceVersion,
                    TRY_CONVERT(datetimeoffset(7), JSON_VALUE(value, '$.RetrievedAtUtc')) AS RetrievedAtUtc,
                    JSON_VALUE(value, '$.SourceUrl') AS SourceUrl
                FROM OPENJSON(@Payload)
            ) AS source
              ON target.SourceId = source.SourceId
             AND target.CountryIso = N'DE'
             AND target.CountryCallingCode = N'+49'
             AND target.SourceVersion = source.SourceVersion
             AND target.AreaCode = source.AreaCode
            WHEN MATCHED THEN UPDATE SET
                AreaCodeName = source.AreaCodeName,
                IsGeographic = 1,
                IsOverlay = 0,
                SourceUrl = source.SourceUrl,
                RetrievedAtUtc = source.RetrievedAtUtc
            WHEN NOT MATCHED THEN INSERT
                (SourceId, SourceVersion, CountryIso, CountryCallingCode,
                 AreaCode, AreaCodeName, IsGeographic, IsOverlay,
                 SourceUrl, RetrievedAtUtc)
            VALUES
                (source.SourceId, source.SourceVersion, N'DE', N'+49',
                 source.AreaCode, source.AreaCodeName, 1, 0,
                 source.SourceUrl, source.RetrievedAtUtc);

            SELECT COUNT(*) FROM OPENJSON(@Payload);
            """,
            connection)
        {
            CommandTimeout = 300
        };
        AddSourceParameters(command);
        command.Parameters.Add("@Payload", System.Data.SqlDbType.NVarChar, -1).Value = json;
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    private async Task<AssignmentResult> MatchPostalObservationsAsync(
        SqlConnection connection,
        IReadOnlyCollection<GermanAreaPolygon> polygons,
        string sourceVersion,
        CancellationToken cancellationToken)
    {
        var spatialIndex = new STRtree<GermanAreaPolygon>();
        foreach (var polygon in polygons)
        {
            spatialIndex.Insert(polygon.Geometry.EnvelopeInternal, polygon);
        }
        spatialIndex.Build();

        var matches = new List<PostalAreaCodeMatch>();
        var unmatched = 0;
        await using (var select = new SqlCommand(
            """
            SELECT ObservationId, Latitude, Longitude
            FROM geo.PostalCodeObservation
            WHERE CountryIso = N'DE'
              AND Latitude IS NOT NULL
              AND Longitude IS NOT NULL;
            """,
            connection))
        await using (var reader = await select.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                var point = GeometryFactory.Default.CreatePoint(new Coordinate(
                    Convert.ToDouble(reader.GetDecimal(2)),
                    Convert.ToDouble(reader.GetDecimal(1))));
                var candidates = spatialIndex.Query(point.EnvelopeInternal)
                    .Where(x => x.Geometry.Covers(point))
                    .GroupBy(x => x.AreaCode, StringComparer.Ordinal)
                    .Select(x => x.Key)
                    .Order(StringComparer.Ordinal)
                    .ToArray();
                if (candidates.Length == 0)
                {
                    unmatched++;
                    continue;
                }

                for (var index = 0; index < candidates.Length; index++)
                {
                    matches.Add(new PostalAreaCodeMatch(
                        reader.GetInt64(0),
                        candidates[index],
                        index + 1,
                        index == 0));
                }
            }
        }

        var json = JsonSerializer.Serialize(matches);
        await using var command = new SqlCommand(
            """
            SET XACT_ABORT ON;
            SET NOCOUNT ON;
            BEGIN TRANSACTION;

            DELETE assignment
            FROM telephony.PostalAreaCodeAssignment AS assignment
            INNER JOIN telephony.AreaCodeDefinition AS definition
                ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
            WHERE definition.SourceId = @SourceId
              AND definition.CountryIso = N'DE'
              AND definition.SourceVersion = @SourceVersion;

            INSERT telephony.PostalAreaCodeAssignment
                (ObservationId, AreaCodeDefinitionId, Method, Confidence, MatchScore,
                 CandidateRank, IsPrimary, OverlapPercent, Evidence)
            SELECT
                JSON_VALUE(value, '$.ObservationId'),
                definition.AreaCodeDefinitionId,
                N'centroid-in-polygon',
                N'high',
                100,
                JSON_VALUE(value, '$.Rank'),
                JSON_VALUE(value, '$.IsPrimary'),
                100,
                N'BNetzA official ONB polygon contains the source postal coordinate'
            FROM OPENJSON(@Payload)
            CROSS APPLY
            (
                SELECT AreaCodeDefinitionId
                FROM telephony.AreaCodeDefinition
                WHERE SourceId = @SourceId
                  AND CountryIso = N'DE'
                  AND CountryCallingCode = N'+49'
                  AND SourceVersion = @SourceVersion
                  AND AreaCode = JSON_VALUE(value, '$.AreaCode')
            ) AS definition;

            COMMIT TRANSACTION;
            SELECT COUNT(*) FROM OPENJSON(@Payload);
            """,
            connection)
        {
            CommandTimeout = 300
        };
        command.Parameters.AddWithValue("@SourceId", Source.Id);
        command.Parameters.AddWithValue("@SourceVersion", sourceVersion);
        command.Parameters.Add("@Payload", System.Data.SqlDbType.NVarChar, -1).Value = json;
        var assignmentsWritten = Convert.ToInt32(
            await command.ExecuteScalarAsync(cancellationToken));
        return new AssignmentResult(
            matches.Select(x => x.ObservationId).Distinct().Count(),
            assignmentsWritten,
            unmatched);
    }

    private void AddSourceParameters(SqlCommand command)
    {
        command.Parameters.AddWithValue("@SourceId", Source.Id);
        command.Parameters.AddWithValue("@SourceName", Source.Name);
        command.Parameters.AddWithValue("@Provider", (object?)Source.Provider ?? DBNull.Value);
        command.Parameters.AddWithValue("@Url", (object?)Source.Url ?? DBNull.Value);
        command.Parameters.AddWithValue("@Documentation", (object?)Source.Documentation ?? DBNull.Value);
        command.Parameters.AddWithValue("@License", (object?)Source.License ?? DBNull.Value);
        command.Parameters.AddWithValue("@Attribution", (object?)Source.Attribution ?? DBNull.Value);
        command.Parameters.AddWithValue("@Priority", Source.Priority);
    }

    private async Task<string> DownloadAsync(
        Uri uri,
        string directory,
        bool forceDownload,
        CancellationToken cancellationToken)
    {
        var path = Path.Combine(directory, Path.GetFileName(uri.LocalPath));
        if (!forceDownload
            && File.Exists(path)
            && File.GetLastWriteTimeUtc(path) > DateTime.UtcNow.AddDays(-7))
        {
            return path;
        }

        var temporaryPath = path + ".partial";
        try
        {
            await using (var input = await _httpClient.GetStreamAsync(uri, cancellationToken))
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

    private static string ParseBoundaryVersion(Uri uri)
    {
        var match = Regex.Match(
            Path.GetFileName(uri.LocalPath),
            "Aktuelle_Grenzen_(\\d{2})(\\d{2})(\\d{4})",
            RegexOptions.IgnoreCase);
        return match.Success
            ? $"{match.Groups[3].Value}-{match.Groups[2].Value}-{match.Groups[1].Value}"
            : Path.GetFileNameWithoutExtension(uri.LocalPath);
    }

    private sealed record GermanAreaPolygon(string AreaCode, Geometry Geometry);

    private sealed record PostalAreaCodeMatch(
        long ObservationId,
        string AreaCode,
        int Rank,
        bool IsPrimary);

    private sealed record AssignmentResult(
        int MatchedObservations,
        int AssignmentsWritten,
        int UnmatchedObservations);
}

public sealed record GermanAreaCodeIngestionResult(
    int DirectoryAreaCodes,
    int BoundaryAreaCodes,
    int DefinitionsWritten,
    int MatchedObservations,
    int AssignmentsWritten,
    int UnmatchedObservations,
    IReadOnlyCollection<string> MissingDirectoryCodes,
    IReadOnlyCollection<string> MissingPolygonCodes,
    string SourceVersion);
