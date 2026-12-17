using System.Data;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class DanishHistoricAreaCodeService(string connectionString)
{
    public const string SourceUrl =
        "https://en.wikipedia.org/wiki/Telephone_numbers_in_Denmark";
    private const string SourceId = "dk-historic-area-prefixes";
    private const string SourceVersion = "historic-01-09";

    private static readonly (string AreaCode, string Name)[] Definitions =
    [
        ("01", "Central Copenhagen and Amager"),
        ("02", "Greater Copenhagen and North Zealand"),
        ("03", "Zealand outside Copenhagen"),
        ("04", "Southern Jutland"),
        ("05", "South Jutland"),
        ("06", "East Jutland"),
        ("07", "West Jutland"),
        ("08", "North Jutland"),
        ("09", "Funen and surrounding islands")
    ];

    public async Task<(int Definitions, int Assignments)> RunAsync(
        CancellationToken cancellationToken)
    {
        await using var repository = new SqlServerIngestionRepository(connectionString);
        await repository.InitializeAsync(cancellationToken);
        var run = await repository.StartRunAsync(
            new SourceManifest
            {
                Id = SourceId,
                Name = "Danish historic landline geographic prefixes",
                Adapter = SourceId,
                Provider = "Wikipedia contributors",
                Url = SourceUrl,
                Documentation = SourceUrl,
                License = "CC BY-SA 4.0",
                Attribution = "Wikipedia contributors, Telephone numbers in Denmark",
                Priority = 80,
                Countries = ["DK"]
            },
            new IngestRequest(["DK"]),
            cancellationToken);
        try
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(cancellationToken);
            await using var command = new SqlCommand(PublishSql, connection)
            {
                CommandTimeout = 600
            };
            command.Parameters.Add("@RunId", SqlDbType.UniqueIdentifier).Value = run;
            var assignments = Convert.ToInt32(
                await command.ExecuteScalarAsync(cancellationToken));
            await repository.CompleteRunAsync(
                run, Definitions.Length, Definitions.Length + assignments, 0,
                cancellationToken);
            return (Definitions.Length, assignments);
        }
        catch (Exception exception)
        {
            await repository.FailRunAsync(
                run, exception.Message, CancellationToken.None);
            throw;
        }
    }

    private const string PublishSql = """
        SET XACT_ABORT ON;
        SET NOCOUNT ON;
        BEGIN TRANSACTION;
        MERGE telephony.AreaCodeDefinition AS target
        USING (VALUES
            (N'01',N'Central Copenhagen and Amager'),
            (N'02',N'Greater Copenhagen and North Zealand'),
            (N'03',N'Zealand outside Copenhagen'),
            (N'04',N'Southern Jutland'),
            (N'05',N'South Jutland'),
            (N'06',N'East Jutland'),
            (N'07',N'West Jutland'),
            (N'08',N'North Jutland'),
            (N'09',N'Funen and surrounding islands')
        ) AS source(AreaCode, AreaCodeName)
        ON target.SourceId = N'dk-historic-area-prefixes'
           AND target.SourceVersion = N'historic-01-09'
           AND target.CountryIso = N'DK'
           AND target.CountryCallingCode = N'+45'
           AND target.AreaCode = source.AreaCode
        WHEN MATCHED THEN UPDATE SET
            AreaCodeName = source.AreaCodeName,
            SourceUrl = N'https://en.wikipedia.org/wiki/Telephone_numbers_in_Denmark',
            RetrievedAtUtc = SYSUTCDATETIME()
        WHEN NOT MATCHED THEN INSERT
            (SourceId, SourceVersion, CountryIso, CountryCallingCode, AreaCode,
             AreaCodeName, IsGeographic, IsOverlay, SourceUrl, RetrievedAtUtc)
        VALUES
            (N'dk-historic-area-prefixes', N'historic-01-09', N'DK', N'+45',
             source.AreaCode, source.AreaCodeName, 1, 0,
             N'https://en.wikipedia.org/wiki/Telephone_numbers_in_Denmark',
             SYSUTCDATETIME());

        DELETE assignment
        FROM telephony.PostalAreaCodeAssignment AS assignment
        INNER JOIN telephony.AreaCodeDefinition AS definition
          ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
        WHERE definition.SourceId = N'dk-historic-area-prefixes';

        ;WITH classified AS
        (
            SELECT ObservationId, PostalCodeNormalized,
                CASE
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 1000 AND 2999 THEN N'01'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 3000 AND 3699 THEN N'02'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 3700 AND 4999 THEN N'03'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 5000 AND 5999 THEN N'09'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 6000 AND 6499 THEN N'04'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 6500 AND 6999 THEN N'05'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 7000 AND 7999 THEN N'07'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 8000 AND 8999 THEN N'06'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 9000 AND 9999 THEN N'08'
                END AS AreaCode
            FROM geo.PostalCodeObservation
            WHERE CountryIso = N'DK'
        )
        INSERT telephony.PostalAreaCodeAssignment
            (ObservationId, AreaCodeDefinitionId, Method, Confidence, MatchScore,
             CandidateRank, IsPrimary, Evidence)
        SELECT classified.ObservationId, definition.AreaCodeDefinitionId,
               N'historic-postal-region-crosswalk', N'low', 20,
               ROW_NUMBER() OVER
                   (PARTITION BY classified.ObservationId ORDER BY definition.AreaCode),
               1,
               N'{"method":"rough historic Danish postal-region prefix; verify before operational telephone use"}'
        FROM classified
        INNER JOIN telephony.AreaCodeDefinition AS definition
          ON definition.SourceId = N'dk-historic-area-prefixes'
         AND definition.SourceVersion = N'historic-01-09'
         AND definition.CountryIso = N'DK'
         AND definition.AreaCode = classified.AreaCode
        WHERE classified.AreaCode IS NOT NULL;
        DECLARE @Assigned int = @@ROWCOUNT;
        COMMIT TRANSACTION;
        SELECT @Assigned;
        """;
}
