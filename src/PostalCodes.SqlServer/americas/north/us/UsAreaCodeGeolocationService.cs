using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class UsAreaCodeGeolocationService(
    HttpClient httpClient,
    string connectionString)
{
    public const string SourceUrl =
        "https://raw.githubusercontent.com/ravisorg/"
        + "Area-Code-Geolocation-Database/master/us-area-code-cities.csv";
    private const string SourceId = "ravisorg-us-area-code-cities";

    public async Task<(int Cities, int Definitions, int Assignments)> RunAsync(
        string cacheDirectory,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(cacheDirectory);
        var path = Path.Combine(cacheDirectory, "us-area-code-cities.csv");
        using (var response = await httpClient.GetAsync(SourceUrl, cancellationToken))
        {
            response.EnsureSuccessStatusCode();
            var temporary = path + ".partial";
            await using (var output = File.Create(temporary))
                await response.Content.CopyToAsync(output, cancellationToken);
            File.Move(temporary, path, true);
        }
        UsAreaCodeCity[] cities;
        await using (var stream = File.OpenRead(path))
            cities = UsAreaCodeCityParser.Parse(stream).ToArray();
        var byCell = cities
            .GroupBy(city => Cell(city.Latitude, city.Longitude))
            .ToDictionary(
                group => group.Key,
                group => group.ToArray());
        var assignments = await FindAssignmentsAsync(
            byCell, cancellationToken);
        var definitions = cities
            .GroupBy(city => city.AreaCode, StringComparer.Ordinal)
            .Select(group => group
                .OrderByDescending(city => city.StateIso == null ? 0 : 1)
                .ThenBy(city => city.City, StringComparer.Ordinal)
                .First())
            .ToArray();
        await PublishAsync(
            definitions, assignments, cancellationToken);
        return (cities.Length, definitions.Length, assignments.Count);
    }

    private async Task<List<Assignment>> FindAssignmentsAsync(
        IReadOnlyDictionary<(int Latitude, int Longitude), UsAreaCodeCity[]> byCell,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            SELECT observation.ObservationId, observation.StateIso,
                   observation.Latitude, observation.Longitude
            FROM geo.PostalCodeObservation observation
            WHERE observation.CountryIso = N'US'
              AND observation.Latitude IS NOT NULL
              AND observation.Longitude IS NOT NULL;
            """,
            connection)
        {
            CommandTimeout = 600
        };
        var result = new List<Assignment>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var latitude = reader.GetDecimal(2);
            var longitude = reader.GetDecimal(3);
            var stateIso = reader.IsDBNull(1) ? null : reader.GetString(1);
            var nearby = new List<UsAreaCodeCity>();
            var cell = Cell(latitude, longitude);
            for (var lat = -1; lat <= 1; lat++)
            for (var lon = -1; lon <= 1; lon++)
                if (byCell.TryGetValue((cell.Latitude + lat, cell.Longitude + lon),
                        out var values))
                    nearby.AddRange(values);
            var match = nearby
                .Where(city => stateIso is null
                    || city.StateIso is null
                    || city.StateIso.Equals(stateIso, StringComparison.OrdinalIgnoreCase))
                .Select(city => new
                {
                    City = city,
                    Distance = Distance(
                        latitude, longitude, city.Latitude, city.Longitude)
                })
                .Where(candidate => candidate.Distance <= 100)
                .OrderBy(candidate => candidate.Distance)
                .FirstOrDefault();
            if (match is not null)
                result.Add(new Assignment(
                    reader.GetInt64(0), match.City.AreaCode,
                    match.City.City, match.City.StateIso,
                    match.Distance));
        }
        return result;
    }

    private async Task PublishAsync(
        IReadOnlyCollection<UsAreaCodeCity> definitions,
        IReadOnlyCollection<Assignment> assignments,
        CancellationToken cancellationToken)
    {
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        var run = await repository.StartRunAsync(
            new SourceManifest
            {
                Id = SourceId,
                Name = "US area code geolocation cities",
                Adapter = SourceId,
                Provider = "ravisorg Area-Code-Geolocation-Database",
                Url = SourceUrl,
                Documentation = SourceUrl,
                License = "Repository terms require verification; attribution retained",
                Attribution =
                    "ravisorg Area-Code-Geolocation-Database contributors",
                Priority = 60,
                Countries = ["US"]
            },
            new IngestRequest(["US"]),
            cancellationToken);
        try
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(PublishSql, connection)
            {
                CommandTimeout = 900
            };
            command.Parameters.Add("@Definitions", SqlDbType.NVarChar, -1).Value =
                JsonSerializer.Serialize(definitions.Select(definition => new
                {
                    definition.AreaCode,
                    PlaceName = definition.City,
                    definition.StateIso
                }));
            command.Parameters.Add("@Assignments", SqlDbType.NVarChar, -1).Value =
                JsonSerializer.Serialize(assignments);
            await command.ExecuteNonQueryAsync(cancellationToken);
            await repository.CompleteRunAsync(
                run, definitions.Count + assignments.Count,
                definitions.Count + assignments.Count, 0, cancellationToken);
        }
        catch
        {
            await repository.FailRunAsync(
                run, "US area-code geolocation publication failed",
                CancellationToken.None);
            throw;
        }
    }

    private static (int Latitude, int Longitude) Cell(
        decimal latitude, decimal longitude) =>
        ((int)Math.Floor(latitude), (int)Math.Floor(longitude));

    private static double Distance(
        decimal latitude1, decimal longitude1,
        decimal latitude2, decimal longitude2)
    {
        var lat1 = (double)latitude1 * Math.PI / 180d;
        var lat2 = (double)latitude2 * Math.PI / 180d;
        var deltaLat = ((double)latitude2 - (double)latitude1) * Math.PI / 180d;
        var deltaLon = ((double)longitude2 - (double)longitude1) * Math.PI / 180d;
        var a = Math.Sin(deltaLat / 2d) * Math.Sin(deltaLat / 2d)
            + Math.Cos(lat1) * Math.Cos(lat2)
            * Math.Sin(deltaLon / 2d) * Math.Sin(deltaLon / 2d);
        return 6371d * 2d * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1d - a));
    }

    private const string PublishSql = """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        SELECT * INTO #Definitions FROM OPENJSON(@Definitions) WITH
            (AreaCode nvarchar(20), PlaceName nvarchar(200), StateIso nvarchar(20));
        SELECT * INTO #Assignments FROM OPENJSON(@Assignments) WITH
            (ObservationId bigint, AreaCode nvarchar(20), PlaceName nvarchar(200),
             StateIso nvarchar(20), DistanceKilometers float);
        BEGIN TRANSACTION;
        MERGE telephony.AreaCodeDefinition target
        USING #Definitions source
        ON target.SourceId = N'ravisorg-us-area-code-cities'
           AND target.SourceVersion = N'master'
           AND target.CountryIso = N'US'
           AND target.CountryCallingCode = N'+1'
           AND target.AreaCode = source.AreaCode
        WHEN MATCHED THEN UPDATE SET
            AreaCodeName = source.PlaceName, StateIso = source.StateIso,
            RetrievedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED THEN INSERT
            (SourceId, SourceVersion, CountryIso, CountryCallingCode, AreaCode,
             AreaCodeName, StateIso, IsGeographic, IsOverlay, SourceUrl, RetrievedAtUtc)
        VALUES
            (N'ravisorg-us-area-code-cities', N'master', N'US', N'+1',
             source.AreaCode, source.PlaceName, source.StateIso, 1, 0,
             N'https://github.com/ravisorg/Area-Code-Geolocation-Database', SYSUTCDATETIME());

        DELETE assignment
        FROM telephony.PostalAreaCodeAssignment assignment
        INNER JOIN telephony.AreaCodeDefinition definition
          ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
        WHERE definition.SourceId = N'ravisorg-us-area-code-cities';

        INSERT telephony.PostalAreaCodeAssignment
            (ObservationId, AreaCodeDefinitionId, Method, Confidence, MatchScore,
             CandidateRank, IsPrimary, Evidence)
        SELECT assignment.ObservationId, definition.AreaCodeDefinitionId,
               N'nearest-area-code-city', N'medium',
               CAST(CASE WHEN assignment.DistanceKilometers < 5 THEN 70
                         WHEN assignment.DistanceKilometers < 25 THEN 50
                         ELSE 30 END AS decimal(9,4)),
               1, 0,
               CONCAT(N'{"nearestPlace":',
                      N'"', STRING_ESCAPE(assignment.PlaceName, 'json'),
                      N'","distanceKm":', assignment.DistanceKilometers, N'}')
        FROM #Assignments assignment
        INNER JOIN telephony.AreaCodeDefinition definition
          ON definition.SourceId = N'ravisorg-us-area-code-cities'
         AND definition.SourceVersion = N'master'
         AND definition.CountryIso = N'US'
         AND definition.AreaCode = assignment.AreaCode;
        COMMIT TRANSACTION;
        """;

    private sealed record Assignment(
        long ObservationId,
        string AreaCode,
        string PlaceName,
        string? StateIso,
        double DistanceKilometers);
}
