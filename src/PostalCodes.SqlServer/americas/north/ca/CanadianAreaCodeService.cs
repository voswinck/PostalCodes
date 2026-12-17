using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class CanadianAreaCodeService(
    HttpClient httpClient,
    string connectionString)
{
    public const string SourceUrl =
        "https://raw.githubusercontent.com/dedolist/open-data/"
        + "master/data/business/area-codes-canada/data.csv";
    private const string SourceId = "dedolist-ca-area-codes";

    public async Task<(int Cities, int Definitions, int Assignments)> RunAsync(
        string cacheDirectory,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(cacheDirectory);
        var path = Path.Combine(cacheDirectory, "area-codes-canada.csv");
        using (var response = await httpClient.GetAsync(SourceUrl, cancellationToken))
        {
            response.EnsureSuccessStatusCode();
            var temporary = path + ".partial";
            await using (var output = File.Create(temporary))
                await response.Content.CopyToAsync(output, cancellationToken);
            File.Move(temporary, path, true);
        }
        CanadianAreaCity[] cities;
        await using (var stream = File.OpenRead(path))
            cities = CanadianPostalCsvParser.ParseAreaCodes(stream).ToArray();
        var byCell = cities
            .GroupBy(city => Cell(city.Latitude, city.Longitude))
            .ToDictionary(
                group => group.Key,
                group => group.ToArray());
        var assignments = await FindAssignmentsAsync(byCell, cancellationToken);
        var definitions = cities
            .GroupBy(city => city.AreaCode, StringComparer.Ordinal)
            .Select(group => group
                .OrderBy(city => city.City, StringComparer.Ordinal)
                .First())
            .ToArray();
        await PublishAsync(definitions, assignments, cancellationToken);
        return (cities.Length, definitions.Length, assignments.Count);
    }

    private async Task<List<Assignment>> FindAssignmentsAsync(
        IReadOnlyDictionary<(int Latitude, int Longitude), CanadianAreaCity[]> byCell,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            SELECT ObservationId, StateIso, Latitude, Longitude
            FROM geo.PostalCodeObservation
            WHERE CountryIso = N'CA'
              AND Latitude IS NOT NULL
              AND Longitude IS NOT NULL;
            """,
            connection);
        var result = new List<Assignment>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var latitude = reader.GetDecimal(2);
            var longitude = reader.GetDecimal(3);
            var stateIso = reader.IsDBNull(1) ? null : reader.GetString(1);
            var nearby = new List<CanadianAreaCity>();
            var cell = Cell(latitude, longitude);
            for (var lat = -2; lat <= 2; lat++)
            for (var lon = -2; lon <= 2; lon++)
                if (byCell.TryGetValue((cell.Latitude + lat, cell.Longitude + lon),
                        out var values))
                    nearby.AddRange(values);
            var match = nearby
                .Where(city => stateIso is null
                    || ProvinceIso(city.Province).Equals(
                        stateIso, StringComparison.OrdinalIgnoreCase))
                .Select(city => new
                {
                    City = city,
                    Distance = Distance(
                        latitude, longitude, city.Latitude, city.Longitude)
                })
                .Where(candidate => candidate.Distance <= 150)
                .OrderBy(candidate => candidate.Distance)
                .FirstOrDefault();
            if (match is not null)
                result.Add(new Assignment(
                    reader.GetInt64(0), match.City.AreaCode,
                    match.City.City, ProvinceIso(match.City.Province),
                    match.Distance));
        }
        return result;
    }

    private async Task PublishAsync(
        IReadOnlyCollection<CanadianAreaCity> definitions,
        IReadOnlyCollection<Assignment> assignments,
        CancellationToken cancellationToken)
    {
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        var run = await repository.StartRunAsync(
            new SourceManifest
            {
                Id = SourceId,
                Name = "Canadian area-code geolocation cities",
                Adapter = SourceId,
                Provider = "dedolist/open-data",
                Url = SourceUrl,
                Documentation =
                    "https://github.com/dedolist/open-data/tree/master/"
                    + "data/business/area-codes-canada",
                License = "Repository terms; provenance retained",
                Attribution = "dedolist/open-data contributors",
                Priority = 60,
                Countries = ["CA"]
            },
            new IngestRequest(["CA"]),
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
                    definition.City,
                    StateIso = ProvinceIso(definition.Province)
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
                run, "Canadian area-code publication failed",
                CancellationToken.None);
            throw;
        }
    }

    private static string ProvinceIso(string province) => province switch
    {
        "Alberta" => "CA-AB",
        "British Columbia" => "CA-BC",
        "Manitoba" => "CA-MB",
        "New Brunswick" => "CA-NB",
        "Newfoundland and Labrador" => "CA-NL",
        "Nova Scotia" => "CA-NS",
        "Ontario" => "CA-ON",
        "Prince Edward Island" => "CA-PE",
        "Quebec" => "CA-QC",
        "Saskatchewan" => "CA-SK",
        "Northwest Territories" => "CA-NT",
        "Nunavut" => "CA-NU",
        "Yukon" => "CA-YT",
        _ => "CA-" + province
    };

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
            (AreaCode nvarchar(20), City nvarchar(200), StateIso nvarchar(20));
        SELECT * INTO #Assignments FROM OPENJSON(@Assignments) WITH
            (ObservationId bigint, AreaCode nvarchar(20), City nvarchar(200),
             StateIso nvarchar(20), DistanceKilometers float);
        BEGIN TRANSACTION;
        MERGE telephony.AreaCodeDefinition target
        USING #Definitions source
        ON target.SourceId = N'dedolist-ca-area-codes'
           AND target.SourceVersion = N'master'
           AND target.CountryIso = N'CA'
           AND target.CountryCallingCode = N'+1'
           AND target.AreaCode = source.AreaCode
        WHEN MATCHED THEN UPDATE SET
            AreaCodeName = source.City, StateIso = source.StateIso,
            RetrievedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED THEN INSERT
            (SourceId, SourceVersion, CountryIso, CountryCallingCode, AreaCode,
             AreaCodeName, StateIso, IsGeographic, IsOverlay, SourceUrl, RetrievedAtUtc)
        VALUES
            (N'dedolist-ca-area-codes', N'master', N'CA', N'+1',
             source.AreaCode, source.City, source.StateIso, 1, 0,
             N'https://github.com/dedolist/open-data/tree/master/data/business/area-codes-canada',
             SYSUTCDATETIME());

        DELETE assignment
        FROM telephony.PostalAreaCodeAssignment assignment
        INNER JOIN telephony.AreaCodeDefinition definition
          ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
        WHERE definition.SourceId = N'dedolist-ca-area-codes';

        INSERT telephony.PostalAreaCodeAssignment
            (ObservationId, AreaCodeDefinitionId, Method, Confidence, MatchScore,
             CandidateRank, IsPrimary, Evidence)
        SELECT assignment.ObservationId, definition.AreaCodeDefinitionId,
               N'nearest-area-code-city', N'medium',
               CAST(CASE WHEN assignment.DistanceKilometers < 5 THEN 70
                         WHEN assignment.DistanceKilometers < 50 THEN 50
                         ELSE 30 END AS decimal(9,4)),
               1, 0,
               CONCAT(N'{"nearestPlace":"',
                      STRING_ESCAPE(assignment.City, 'json'),
                      N'","distanceKm":', assignment.DistanceKilometers, N'}')
        FROM #Assignments assignment
        INNER JOIN telephony.AreaCodeDefinition definition
          ON definition.SourceId = N'dedolist-ca-area-codes'
         AND definition.SourceVersion = N'master'
         AND definition.CountryIso = N'CA'
         AND definition.AreaCode = assignment.AreaCode;
        COMMIT TRANSACTION;
        """;

    private sealed record Assignment(
        long ObservationId,
        string AreaCode,
        string City,
        string StateIso,
        double DistanceKilometers);
}
