using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.SqlServer;

internal static class ReviewedObservationExclusionImporter
{
    public static async Task ImportAsync(
        string connectionString, string path, CancellationToken cancellationToken)
    {
        await using var file = File.OpenRead(path);
        var entries = await JsonSerializer.DeserializeAsync<Exclusion[]>(
            file, new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
            cancellationToken) ?? throw new InvalidDataException("Exclusion file is empty.");
        if (entries.Length == 0)
            throw new InvalidDataException("Exclusion file contains no observations.");

        foreach (var entry in entries)
            entry.Validate();
        if (entries.GroupBy(entry => (entry.Country, entry.PostalCode, entry.SourceId,
                entry.SourceCity, entry.SourceUrl)).Any(group => group.Count() > 1))
            throw new InvalidDataException("Exclusion file contains duplicate observations.");

        foreach (var group in entries.GroupBy(entry => entry.Country))
        {
            var builder = new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = SqlServerCountryDatabaseRouter.DatabaseNameForCountry(group.Key)
            };
            await using var connection = new SqlConnection(builder.ConnectionString);
            await connection.OpenAsync(cancellationToken);
            await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(
                IsolationLevel.Serializable, cancellationToken);
            try
            {
                foreach (var entry in group)
                {
                    await using var command = new SqlCommand(ImportSql, connection, transaction);
                    Add(command, "@Country", 2, entry.Country);
                    Add(command, "@PostalCode", 40, entry.PostalCode);
                    Add(command, "@SourceId", 80, entry.SourceId);
                    Add(command, "@SourceCity", 200, entry.SourceCity);
                    Add(command, "@SourceUrl", 2048, entry.SourceUrl);
                    Add(command, "@Reason", 500, entry.Reason);
                    Add(command, "@EvidenceSourceUrl", 2048, entry.EvidenceSourceUrl);
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }

            Console.WriteLine($"{group.Key}: imported {group.Count()} reviewed observation exclusions.");
        }
    }

    private static void Add(SqlCommand command, string name, int size, string value) =>
        command.Parameters.Add(name, SqlDbType.NVarChar, size).Value = value;

    private sealed record Exclusion(
        string Country, string PostalCode, string SourceId, string SourceCity,
        string SourceUrl, string Reason, string EvidenceSourceUrl)
    {
        public void Validate()
        {
            if (Country is null || Country.Length != 2
                || !Country.All(character => character is >= 'A' and <= 'Z')
                || string.IsNullOrWhiteSpace(PostalCode)
                || PostalCode.Length > 40
                || string.IsNullOrWhiteSpace(SourceId)
                || SourceId.Length > 80
                || string.IsNullOrWhiteSpace(SourceCity)
                || SourceCity.Length > 200
                || string.IsNullOrWhiteSpace(Reason) || Reason.Length > 500
                || !Uri.TryCreate(SourceUrl, UriKind.Absolute, out var source)
                || source.Scheme is not ("http" or "https")
                || SourceUrl.Length > 2048
                || !Uri.TryCreate(EvidenceSourceUrl, UriKind.Absolute, out var evidence)
                || evidence.Scheme is not ("http" or "https")
                || EvidenceSourceUrl.Length > 2048)
                throw new InvalidDataException("Reviewed exclusion has missing or invalid fields.");
        }
    }

    private const string ImportSql = """
        SET NOCOUNT ON;
        SET XACT_ABORT ON;
        DECLARE @recordKey char(64);
        IF (SELECT COUNT_BIG(*) FROM geo.PostalCodeObservation o
            JOIN ingest.DataSource s ON s.SourceId = o.SourceId AND s.IsActive = 1
            WHERE o.CountryIso = @Country AND o.PostalCodeNormalized = @PostalCode
              AND o.SourceId = @SourceId AND o.City = @SourceCity
              AND o.SourceUrl = @SourceUrl) <> 1
            THROW 50000, 'Excluded observation is missing or ambiguous.', 1;
        SELECT @recordKey = o.SourceRecordKey
        FROM geo.PostalCodeObservation o
        JOIN ingest.DataSource s ON s.SourceId = o.SourceId AND s.IsActive = 1
        WHERE o.CountryIso = @Country AND o.PostalCodeNormalized = @PostalCode
          AND o.SourceId = @SourceId AND o.City = @SourceCity AND o.SourceUrl = @SourceUrl;

        UPDATE geo.PostalObservationExclusion
        SET Reason = @Reason, EvidenceSourceUrl = @EvidenceSourceUrl
        WHERE SourceId = @SourceId AND SourceRecordKey = @recordKey;
        IF @@ROWCOUNT = 0
            INSERT geo.PostalObservationExclusion
                (SourceId, SourceRecordKey, Reason, EvidenceSourceUrl)
            VALUES (@SourceId, @recordKey, @Reason, @EvidenceSourceUrl);
        """;
}
