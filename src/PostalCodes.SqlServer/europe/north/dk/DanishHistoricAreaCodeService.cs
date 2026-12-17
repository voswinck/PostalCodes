using System.Data;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class DanishHistoricAreaCodeService(string connectionString)
{
    public const string SourceUrl =
        "https://en.wikipedia.org/wiki/Telephone_numbers_in_Denmark";
    private const string SourceId = "dk-historic-area-prefixes";
    private const string SourceVersion = "1989-1999";

    private static readonly (string AreaCode, string Name)[] Definitions =
    [
        ("31", "Central Copenhagen and Amager (formerly 01)"),
        ("42", "Greater Copenhagen and North Zealand (formerly 02)"),
        ("53", "Zealand outside Copenhagen (formerly 03)"),
        ("74", "Southern Jutland (formerly 04)"),
        ("75", "South Jutland (formerly 05)"),
        ("86", "East Jutland (formerly 06)"),
        ("97", "West Jutland (formerly 07)"),
        ("98", "North Jutland (formerly 08)"),
        ("6", "Funen and surrounding islands (formerly 09)")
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
            (N'31',N'Central Copenhagen and Amager (formerly 01)'),
            (N'42',N'Greater Copenhagen and North Zealand (formerly 02)'),
            (N'53',N'Zealand outside Copenhagen (formerly 03)'),
            (N'74',N'Southern Jutland (formerly 04)'),
            (N'75',N'South Jutland (formerly 05)'),
            (N'86',N'East Jutland (formerly 06)'),
            (N'97',N'West Jutland (formerly 07)'),
            (N'98',N'North Jutland (formerly 08)'),
            (N'6',N'Funen and surrounding islands (formerly 09)')
        ) AS source(AreaCode, AreaCodeName)
        ON target.SourceId = N'dk-historic-area-prefixes'
           AND target.SourceVersion = N'1989-1999'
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
            (N'dk-historic-area-prefixes', N'1989-1999', N'DK', N'+45',
             source.AreaCode, source.AreaCodeName, 1, 0,
             N'https://en.wikipedia.org/wiki/Telephone_numbers_in_Denmark',
             SYSUTCDATETIME());

        DELETE assignment
        FROM telephony.PostalAreaCodeAssignment AS assignment
        INNER JOIN telephony.AreaCodeDefinition AS definition
          ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
        WHERE definition.SourceId = N'dk-historic-area-prefixes';
        DELETE FROM telephony.AreaCodeDefinition
        WHERE SourceId = N'dk-historic-area-prefixes'
          AND SourceVersion <> N'1989-1999';

        ;WITH classified AS
        (
            SELECT ObservationId, PostalCodeNormalized,
                CASE
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 1000 AND 2999 THEN N'31'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 3000 AND 3699 THEN N'42'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 3700 AND 4999 THEN N'53'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 5000 AND 5999 THEN N'6'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 6000 AND 6499 THEN N'74'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 6500 AND 6999 THEN N'75'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 7000 AND 7999 THEN N'97'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 8000 AND 8999 THEN N'86'
                    WHEN TRY_CONVERT(int, PostalCodeNormalized) BETWEEN 9000 AND 9999 THEN N'98'
                END AS AreaCode
            FROM geo.PostalCodeObservation
            WHERE CountryIso = N'DK'
              AND LEN(PostalCodeNormalized) = 4
              AND PostalCodeNormalized NOT LIKE N'%[^0-9]%'
        )
        INSERT telephony.PostalAreaCodeAssignment
            (ObservationId, AreaCodeDefinitionId, Method, Confidence, MatchScore,
             CandidateRank, IsPrimary, Evidence)
        SELECT classified.ObservationId, definition.AreaCodeDefinitionId,
               N'historic-postal-region-crosswalk', N'low', 20,
               ROW_NUMBER() OVER
                   (PARTITION BY classified.ObservationId ORDER BY definition.AreaCode),
               1,
               N'{"method":"1989-1999 Danish postal-region area-code crosswalk; former 01-09 prefixes mapped to 31,42,53,74,75,86,97,98,6"}'
        FROM classified
        INNER JOIN telephony.AreaCodeDefinition AS definition
          ON definition.SourceId = N'dk-historic-area-prefixes'
         AND definition.SourceVersion = N'1989-1999'
         AND definition.CountryIso = N'DK'
         AND definition.AreaCode = classified.AreaCode
        WHERE classified.AreaCode IS NOT NULL;
        DECLARE @Assigned int = @@ROWCOUNT;
        COMMIT TRANSACTION;
        SELECT @Assigned;
        """;
}
