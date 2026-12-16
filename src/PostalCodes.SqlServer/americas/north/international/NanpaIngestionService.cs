using System.Data;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class NanpaIngestionService(HttpClient httpClient, string connectionString)
{
    public const string ReportUrl = "https://reports.nanpa.com/public/npa_report.csv";
    private const string SourceId = "nanpa-npa";
    private const string Method = "nanpa-country-wide";

    public async Task<(Guid RunId, int Definitions, int Assignments)> RunAsync(
        string cacheDirectory, bool forceDownload, CancellationToken cancellationToken)
    {
        var path = await DownloadAsync(cacheDirectory, forceDownload, cancellationToken);
        NanpaAreaCode[] records;
        await using (var stream = File.OpenRead(path))
            records = NanpaAreaCodeParser.Parse(stream).Where(record => record.InService).ToArray();
        if (records.Length < 300)
            throw new InvalidDataException($"NANPA report is incomplete: only {records.Length} in-service codes.");
        var retrieved = new DateTimeOffset(File.GetLastWriteTimeUtc(path), TimeSpan.Zero);
        var version = Convert.ToHexString(
            System.Security.Cryptography.SHA256.HashData(await File.ReadAllBytesAsync(path, cancellationToken)));
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        var run = await repository.StartRunAsync(new SourceManifest
        {
            Id = SourceId, Name = "NANPA numbering plan areas", Adapter = SourceId,
            Provider = "NANPA", Url = ReportUrl, Documentation = ReportUrl,
            License = "NANPA terms require verification before redistribution",
            Attribution = "North American Numbering Plan Administrator", Priority = 60
        }, new IngestRequest(["US", "CA"], cacheDirectory, forceDownload), cancellationToken);
        try
        {
            var payload = JsonSerializer.Serialize(records.Select(record => new
            {
                record.AreaCode, record.CountryIso, record.Location, record.CountryName,
                record.Overlay, SourceUrl = ReportUrl, RetrievedAtUtc = retrieved
            }));
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(PublishSql, connection)
            {
                CommandTimeout = 900
            };
            command.Parameters.Add("@Version", SqlDbType.Char, 64).Value = version;
            command.Parameters.Add("@Payload", SqlDbType.NVarChar, -1).Value = payload;
            command.Parameters.Add("@RunId", SqlDbType.UniqueIdentifier).Value = run;
            var assignments = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
            await repository.CompleteRunAsync(run, records.Length, records.Length, 0, cancellationToken);
            return (run, records.Length, assignments);
        }
        catch (Exception exception)
        {
            await repository.FailRunAsync(run, exception.Message, CancellationToken.None);
            throw;
        }
    }

    private async Task<string> DownloadAsync(
        string cacheDirectory, bool forceDownload, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(cacheDirectory);
        var path = Path.Combine(cacheDirectory, "npa_report.csv");
        if (File.Exists(path) && !forceDownload
            && DateTimeOffset.UtcNow - File.GetLastWriteTimeUtc(path) < TimeSpan.FromDays(1))
            return path;
        using var response = await httpClient.GetAsync(ReportUrl, cancellationToken);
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
        SELECT * INTO #Nanpa FROM OPENJSON(@Payload) WITH
        (
            AreaCode nvarchar(20), CountryIso char(2), [Location] nvarchar(200),
            CountryName nvarchar(200), Overlay bit, SourceUrl nvarchar(2048),
            RetrievedAtUtc datetimeoffset
        );
        BEGIN TRANSACTION;
        MERGE telephony.AreaCodeDefinition AS target
        USING #Nanpa AS source
        ON target.SourceId = N'nanpa-npa' AND target.SourceVersion = @Version
           AND target.CountryIso = source.CountryIso
           AND target.CountryCallingCode = N'+1' AND target.AreaCode = source.AreaCode
        WHEN MATCHED THEN UPDATE SET
            AreaCodeName = source.[Location], IsOverlay = source.Overlay,
            SourceUrl = source.SourceUrl, RetrievedAtUtc = source.RetrievedAtUtc
        WHEN NOT MATCHED THEN INSERT
            (SourceId, SourceVersion, CountryIso, CountryCallingCode, AreaCode,
             AreaCodeName, IsGeographic, IsOverlay, SourceUrl, RetrievedAtUtc)
        VALUES
            (N'nanpa-npa', @Version, source.CountryIso, N'+1', source.AreaCode,
             source.[Location], 1, source.Overlay, source.SourceUrl, source.RetrievedAtUtc);

        DELETE assignment
        FROM telephony.PostalAreaCodeAssignment AS assignment
        INNER JOIN telephony.AreaCodeDefinition AS definition
            ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
        WHERE definition.SourceId = N'nanpa-npa' AND assignment.Method = 'nanpa-country-wide';

        INSERT telephony.PostalAreaCodeAssignment
            (ObservationId, AreaCodeDefinitionId, Method, Confidence, MatchScore,
             CandidateRank, IsPrimary, OverlapPercent, Evidence)
        SELECT observation.ObservationId, definition.AreaCodeDefinitionId, N'nanpa-country-wide',
               N'high', 60,
               ROW_NUMBER() OVER
                   (PARTITION BY observation.ObservationId ORDER BY definition.AreaCode),
               0, NULL,
               N'{"method":"NANPA NPA applies country-wide; overlays retained separately"}'
        FROM geo.PostalCodeObservation AS observation
        INNER JOIN telephony.AreaCodeDefinition AS definition
            ON definition.CountryIso = observation.CountryIso
           AND definition.SourceId = N'nanpa-npa'
           AND definition.SourceVersion = @Version
        WHERE observation.CountryIso NOT IN (N'US', N'CA')
          AND observation.CountryIso IN
              (N'AI',N'AG',N'BS',N'BB',N'BM',N'VG',N'KY',N'DM',N'DO',
               N'GD',N'JM',N'KN',N'LC',N'MS',N'VC',N'TC',N'TT',
               N'AS',N'GU',N'MP',N'PR',N'VI');
        DECLARE @Assigned int = @@ROWCOUNT;
        COMMIT TRANSACTION;
        SELECT @Assigned;
        """;
}
