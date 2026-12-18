using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class LibPhoneGeocodingIngestionService(
    HttpClient httpClient,
    string connectionString)
{
    private const string CountryInfoUrl =
        "https://download.geonames.org/export/dump/countryInfo.txt";
    private const string GeocodingBaseUrl =
        "https://raw.githubusercontent.com/google/libphonenumber/"
        + "master/resources/geocoding/en/";
    private const string SourceId = "libphonenumber-geocoding";

    public async Task<(string? CallingCode, int Definitions, int Assignments)>
        RunAsync(
            string countryIso,
            string cacheDirectory,
            CancellationToken cancellationToken)
    {
        countryIso = countryIso.ToUpperInvariant();
        Directory.CreateDirectory(cacheDirectory);
        var infoPath = await DownloadRequiredAsync(
            CountryInfoUrl,
            Path.Combine(cacheDirectory, "countryInfo.txt"),
            cancellationToken);
        string? callingCode;
        await using (var stream = File.OpenRead(infoPath))
            callingCode = LibPhoneGeocodingParser.CallingCode(
                stream, countryIso);
        if (callingCode is null)
            return (null, 0, 0);

        var geocodingPath = Path.Combine(
            cacheDirectory, $"{callingCode}.txt");
        try
        {
            await DownloadRequiredAsync(
                GeocodingBaseUrl + callingCode + ".txt",
                geocodingPath,
                cancellationToken,
                ignoreCache: false);
        }
        catch (HttpRequestException exception)
            when (exception.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return (callingCode, 0, 0);
        }
        LibPhoneAreaRecord[] records;
        await using (var stream = File.OpenRead(geocodingPath))
            records = LibPhoneGeocodingParser.Parse(stream, callingCode).ToArray();
        if (records.Length == 0)
            return (callingCode, 0, 0);

        var byPlace = records
            .GroupBy(
                record => GeographicMatcher.NormalizePlaceName(record.PlaceName),
                StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.ToArray(),
                StringComparer.Ordinal);
        var assignments = await FindAssignmentsAsync(
            countryIso, callingCode, byPlace, cancellationToken);
        var definitions = records
            .GroupBy(record => record.AreaCode, StringComparer.Ordinal)
            .Select(group => group.OrderBy(
                record => record.PlaceName.Length).First())
            .ToArray();
        await PublishAsync(
            countryIso, callingCode, definitions, assignments, cancellationToken);
        return (callingCode, definitions.Length, assignments.Count);
    }

    private async Task<List<PhoneAssignment>> FindAssignmentsAsync(
        string countryIso,
        string callingCode,
        IReadOnlyDictionary<string, LibPhoneAreaRecord[]> byPlace,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            """
            SELECT observation.ObservationId, observation.City,
                   candidatePlace.[Name], candidate.IsPrimary,
                   candidate.CandidateRank
            FROM geo.PostalCodeObservation AS observation
            LEFT JOIN geo.PostalCityCandidate AS candidate
              ON candidate.ObservationId = observation.ObservationId
            LEFT JOIN stats.StatisticalPlace AS candidatePlace
              ON candidatePlace.StatisticalPlaceId = candidate.StatisticalPlaceId
            WHERE observation.CountryIso = @CountryIso;
            """,
            connection);
        command.Parameters.Add("@CountryIso", SqlDbType.Char, 2).Value = countryIso;
        var names = new Dictionary<long, List<(string Name, bool Primary, bool Source, int Rank)>>();
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                var id = reader.GetInt64(0);
                if (!names.TryGetValue(id, out var values))
                {
                    values = [];
                    names.Add(id, values);
                    if (!reader.IsDBNull(1))
                        values.Add((reader.GetString(1), false, true, 9999));
                }
                if (!reader.IsDBNull(2))
                    values.Add((
                        reader.GetString(2),
                        reader.GetBoolean(3),
                        false,
                        reader.GetInt32(4)));
            }
        }

        var result = new List<PhoneAssignment>();
        foreach (var (observationId, values) in names)
        {
            var match = FindMatchingPlace(values, byPlace);
            if (match is not null)
                result.Add(new PhoneAssignment(
                    observationId, match.Value.Record.AreaCode, callingCode,
                    match.Value.Name));
        }
        return result;
    }

    internal static (string Name, LibPhoneAreaRecord Record)? FindMatchingPlace(
        IReadOnlyCollection<(string Name, bool Primary, bool Source, int Rank)> values,
        IReadOnlyDictionary<string, LibPhoneAreaRecord[]> byPlace)
    {
        var hasPrimary = values.Any(value => value.Primary);
        var match = values
            .Where(value => hasPrimary ? value.Primary : value.Source)
            .Select(value =>
            {
                var normalized = GeographicMatcher.NormalizePlaceName(value.Name);
                return (Value: value, Record: byPlace.TryGetValue(normalized, out var records)
                    ? records.OrderBy(record => record.AreaCode.Length).First()
                    : null);
            })
            .Where(candidate => candidate.Record is not null)
            .OrderByDescending(candidate => candidate.Value.Primary)
            .ThenBy(candidate => candidate.Value.Rank)
            .FirstOrDefault();
        return match.Record is null ? null : (match.Value.Name, match.Record);
    }

    private async Task PublishAsync(
        string countryIso,
        string callingCode,
        IReadOnlyCollection<LibPhoneAreaRecord> records,
        IReadOnlyCollection<PhoneAssignment> assignments,
        CancellationToken cancellationToken)
    {
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        var run = await repository.StartRunAsync(
            new SourceManifest
            {
                Id = SourceId,
                Name = "libphonenumber geocoding reference",
                Adapter = SourceId,
                Provider = "libphonenumber",
                Url = GeocodingBaseUrl,
                Documentation = "https://github.com/google/libphonenumber",
                License = "Apache-2.0",
                Attribution = "Google libphonenumber contributors",
                Priority = 70,
                Countries = [countryIso]
            },
            new IngestRequest([countryIso]),
            cancellationToken);
        try
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(PublishSql, connection)
            {
                CommandTimeout = 900
            };
            command.Parameters.Add("@CountryIso", SqlDbType.Char, 2).Value = countryIso;
            command.Parameters.Add("@CallingCode", SqlDbType.NVarChar, 10).Value =
                "+" + callingCode;
            command.Parameters.Add("@Definitions", SqlDbType.NVarChar, -1).Value =
                JsonSerializer.Serialize(records.Select(record => new
                {
                    record.AreaCode,
                    record.PlaceName
                }));
            command.Parameters.Add("@Assignments", SqlDbType.NVarChar, -1).Value =
                JsonSerializer.Serialize(assignments);
            await command.ExecuteNonQueryAsync(cancellationToken);
            await repository.CompleteRunAsync(
                run, records.Count + assignments.Count,
                records.Count + assignments.Count, 0, cancellationToken);
        }
        catch
        {
            await repository.FailRunAsync(
                run, "libphonenumber publication failed", CancellationToken.None);
            throw;
        }
    }

    private async Task<string> DownloadRequiredAsync(
        string url,
        string path,
        CancellationToken cancellationToken,
        bool ignoreCache = true)
    {
        if (File.Exists(path)
            && (!ignoreCache
                && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path)
                    < TimeSpan.FromDays(7)))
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
        SELECT * INTO #Definitions FROM OPENJSON(@Definitions) WITH
            (AreaCode nvarchar(20), PlaceName nvarchar(200));
        SELECT * INTO #Assignments FROM OPENJSON(@Assignments) WITH
            (ObservationId bigint, AreaCode nvarchar(20), CallingCode nvarchar(10),
             PlaceName nvarchar(200));
        BEGIN TRANSACTION;
        MERGE telephony.AreaCodeDefinition AS target
        USING #Definitions AS source
        ON target.SourceId = N'libphonenumber-geocoding'
           AND target.SourceVersion = N'master'
           AND target.CountryIso = @CountryIso
           AND target.CountryCallingCode = @CallingCode
           AND target.AreaCode = source.AreaCode
        WHEN MATCHED THEN UPDATE SET
            AreaCodeName = source.PlaceName,
            RetrievedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED THEN INSERT
            (SourceId, SourceVersion, CountryIso, CountryCallingCode, AreaCode,
             AreaCodeName, IsGeographic, IsOverlay, SourceUrl, RetrievedAtUtc)
        VALUES
            (N'libphonenumber-geocoding', N'master', @CountryIso, @CallingCode,
             source.AreaCode, source.PlaceName, 1, 0,
             N'https://github.com/google/libphonenumber', SYSUTCDATETIME());

        DELETE assignment
        FROM telephony.PostalAreaCodeAssignment assignment
        INNER JOIN telephony.AreaCodeDefinition definition
          ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
        WHERE definition.SourceId = N'libphonenumber-geocoding'
          AND definition.CountryIso = @CountryIso;

        INSERT telephony.PostalAreaCodeAssignment
            (ObservationId, AreaCodeDefinitionId, Method, Confidence, MatchScore,
             CandidateRank, IsPrimary, Evidence)
        SELECT assignment.ObservationId, definition.AreaCodeDefinitionId,
               N'libphonenumber-name-match', N'low', 25, 1, 0,
               CONCAT(N'{"matchedPlace":"',
                      STRING_ESCAPE(assignment.PlaceName, 'json'), N'"}')
        FROM #Assignments assignment
        INNER JOIN telephony.AreaCodeDefinition definition
          ON definition.SourceId = N'libphonenumber-geocoding'
         AND definition.SourceVersion = N'master'
         AND definition.CountryIso = @CountryIso
         AND definition.AreaCode = assignment.AreaCode;
        COMMIT TRANSACTION;
        """;

    private sealed record PhoneAssignment(
        long ObservationId,
        string AreaCode,
        string CallingCode,
        string PlaceName);
}
