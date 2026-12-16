using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class LocalGbGeoNamesIngestionService(string connectionString)
{
    public const string SourcePrefix = "geonames-gb-licensed-";

    public async Task RunAsync(string file, CancellationToken token)
    {
        file = Path.GetFullPath(file);
        var fingerprint = await FingerprintAsync(file, token);
        var source = new SourceManifest
        {
            Id = SourcePrefix + fingerprint[..40], Adapter = LocalGbGeoNamesAdapter.Name,
            Name = "GeoNames licensed local GB full postcodes", Provider = "GeoNames",
            Url = new Uri(file).AbsoluteUri + "#sha256=" + fingerprint,
            License = "Operator-supplied licensed local file; no redistribution permission assumed",
            Attribution = "GeoNames; original local file retained in place", Priority = 10,
            Countries = ["GB", "GG", "JE", "IM"], Settings = new() { ["file"] = file }
        };
        var request = new IngestRequest(source.Countries, null, false);
        var adapter = new LocalGbGeoNamesAdapter();
        var scopes = new Dictionary<(string Country, string City, string Nation), HashSet<string>>();
        long validated = 0;
        await foreach (var record in adapter.ReadAsync(source, request, token))
        {
            validated++;
            var key = (record.CountryIso, record.City!.ToUpperInvariant(), record.StateIso ?? "");
            if (!scopes.TryGetValue(key, out var authorities))
                scopes[key] = authorities = new(StringComparer.OrdinalIgnoreCase);
            authorities.Add(record.StatKey ?? record.Admin3Code ?? record.Admin2Name ?? "");
        }
        if (validated == 0) throw new InvalidDataException("The local licensed GeoNames file is empty.");
        if (await FingerprintAsync(file, token) != fingerprint)
            throw new InvalidDataException("The licensed source changed during validation.");
        Console.WriteLine($"Validated {validated:N0} local rows, {scopes.Count:N0} locality/nation scopes; SHA256 {fingerprint}.");

        await using var repository = new SqlServerIngestionRepository(connectionString);
        var result = await new IngestionEngine(repository, [adapter]).RunAsync(source, request, token);
        try
        {
            if (result.RecordsRejected != 0 || result.RecordsRead != validated
                || result.RecordsInsertedOrUpdated != validated || await FingerprintAsync(file, token) != fingerprint)
                throw new InvalidDataException("The licensed snapshot did not match its validated source; publication withheld.");
            var payload = JsonSerializer.Serialize(scopes.Select(scope => new
            {
                CountryIso = scope.Key.Country, City = scope.Key.City,
                NationIso = scope.Key.Nation, AuthorityCount = scope.Value.Count
            }));
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(token);
            await using (var validate = new SqlCommand(
                """
                IF EXISTS
                    (SELECT CountryIso,PostalCodeNormalized FROM geo.PostalCodeObservation
                     WHERE SourceId=@Source GROUP BY CountryIso,PostalCodeNormalized HAVING COUNT_BIG(*)>1)
                    THROW 51000, 'Duplicate licensed normalized postcodes; publication withheld.', 1;
                DELETE FROM geo.GbLicensedLocalityScope WHERE SourceId=@Source;
                INSERT geo.GbLicensedLocalityScope(SourceId,CountryIso,City,NationIso,AuthorityCount)
                SELECT @Source,CountryIso,City,NationIso,AuthorityCount
                FROM OPENJSON(@Scopes) WITH
                    (CountryIso char(2),City nvarchar(200),NationIso nvarchar(20),AuthorityCount int);
                """, connection) { CommandTimeout = 300 })
            {
                validate.Parameters.Add("@Source", SqlDbType.NVarChar, 80).Value = source.Id;
                validate.Parameters.Add("@Scopes", SqlDbType.NVarChar, -1).Value = payload;
                await validate.ExecuteNonQueryAsync(token);
            }
            await PreserveTelephoneAsync(connection, source.Id, token);
            await FillMissingTelephoneAsync(connection, source.Id, token);
            await using var publish = new SqlCommand(
                """
                SET XACT_ABORT ON;
                BEGIN TRANSACTION;
                UPDATE ingest.DataSource SET IsActive=0
                WHERE SourceId LIKE N'geonames-gb-licensed-%' AND SourceId<>@Source;
                UPDATE ingest.DataSource SET IsActive=1 WHERE SourceId=@Source;
                COMMIT;
                """, connection);
            publish.Parameters.Add("@Source", SqlDbType.NVarChar, 80).Value = source.Id;
            await publish.ExecuteNonQueryAsync(token);
            Console.WriteLine($"Published local run {result.RunId}: {result.RecordsInsertedOrUpdated:N0} observations; source {source.Id}; duration {result.Duration}.");
        }
        catch (Exception exception)
        {
            await repository.FailRunAsync(result.RunId, exception.ToString(), CancellationToken.None);
            throw;
        }
    }

    private static async Task<string> FingerprintAsync(string file, CancellationToken token)
    {
        await using var stream = File.OpenRead(file);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream, token));
    }

    private static async Task PreserveTelephoneAsync(SqlConnection connection, string source, CancellationToken token)
    {
        await using var command = new SqlCommand(
            """
            SET NOCOUNT ON;
            DECLARE @Last bigint=(SELECT MIN(ObservationId)-1 FROM geo.PostalCodeObservation WHERE SourceId=@Source);
            DECLARE @Total bigint=0;
            CREATE TABLE #PhoneSourceBatch
                (ObservationId bigint PRIMARY KEY,CountryIso char(2) COLLATE DATABASE_DEFAULT,
                 PostalCodeNormalized nvarchar(40) COLLATE DATABASE_DEFAULT);
            WHILE @Last IS NOT NULL
            BEGIN
            DELETE FROM #PhoneSourceBatch;
            INSERT #PhoneSourceBatch
            SELECT TOP(2000) ObservationId,CountryIso,PostalCodeNormalized
            FROM geo.PostalCodeObservation WITH(INDEX(PK_PostalCodeObservation))
            WHERE ObservationId>@Last AND SourceId=@Source ORDER BY ObservationId;
            IF @@ROWCOUNT=0 BREAK;
            SELECT @Last=MAX(ObservationId) FROM #PhoneSourceBatch;
            INSERT telephony.PostalAreaCodeAssignment
                (ObservationId,AreaCodeDefinitionId,Method,Confidence,MatchScore,CandidateRank,IsPrimary,Evidence)
            SELECT incoming.ObservationId,prior.AreaCodeDefinitionId,N'same-postcode-inherited-estimate',
                   prior.Confidence,prior.MatchScore,prior.CandidateRank,prior.IsPrimary,
                   CONCAT(N'{"originalAssignmentId":',prior.AssignmentId,
                          N',"originalObservationId":',prior.ObservationId,
                          N',"coordinateBasis":"original observation; distance not recomputed for licensed coordinates"}')
            FROM #PhoneSourceBatch AS incoming
            CROSS APPLY
            (
                SELECT TOP(1) assignment.AssignmentId,assignment.ObservationId,
                    assignment.AreaCodeDefinitionId,assignment.Confidence,
                    assignment.MatchScore,assignment.CandidateRank,assignment.IsPrimary
                FROM geo.PostalCodeObservation AS previous
                INNER JOIN ingest.DataSource AS provider ON provider.SourceId=previous.SourceId AND provider.IsActive=1
                INNER JOIN telephony.PostalAreaCodeAssignment AS assignment ON assignment.ObservationId=previous.ObservationId
                INNER JOIN telephony.AreaCodeDefinition AS definition ON definition.AreaCodeDefinitionId=assignment.AreaCodeDefinitionId
                WHERE previous.CountryIso=incoming.CountryIso
                  AND previous.PostalCodeNormalized=incoming.PostalCodeNormalized
                  AND previous.SourceId<>@Source AND definition.CountryIso=incoming.CountryIso
                ORDER BY provider.Priority,assignment.IsPrimary DESC,
                         COALESCE(assignment.MatchScore,0) DESC,assignment.CandidateRank,definition.AreaCode
            ) AS prior
            WHERE NOT EXISTS
                  (SELECT 1 FROM telephony.PostalAreaCodeAssignment AS existing
                   WHERE existing.ObservationId=incoming.ObservationId)
            OPTION(MAXDOP 2);
            SET @Total+=@@ROWCOUNT;
            END;
            SELECT @Total;
            """, connection) { CommandTimeout = 600 };
        command.Parameters.Add("@Source", SqlDbType.NVarChar, 80).Value = source;
        var count = await command.ExecuteScalarAsync(token);
        Console.WriteLine($"Telephone assignments retained from identical country/postcode: {count}.");
    }

    private async Task FillMissingTelephoneAsync(SqlConnection connection, string source, CancellationToken token)
    {
        var entries = new Dictionary<UkTelephonePlace, string>();
        await using (var command = new SqlCommand(
            """
            SELECT entry.EntryKey,definition.CountryIso,definition.AreaCode,entry.PlaceName,
                   entry.Latitude,entry.Longitude
            FROM telephony.UkTelephoneDirectoryEntry AS entry
            INNER JOIN telephony.AreaCodeDefinition AS definition
                ON definition.AreaCodeDefinitionId=entry.AreaCodeDefinitionId
            WHERE entry.UsedForProximity=1 AND definition.SourceVersion=
                (SELECT TOP(1) SourceVersion FROM telephony.AreaCodeDefinition
                 WHERE SourceId=N'uk-phone-wikipedia' ORDER BY RetrievedAtUtc DESC,AreaCodeDefinitionId DESC);
            """, connection) { CommandTimeout = 120 })
        await using (var reader = await command.ExecuteReaderAsync(token))
        {
            while (await reader.ReadAsync(token))
            {
                if (reader.IsDBNull(4) || reader.IsDBNull(5)) continue;
                entries.TryAdd(new(reader.GetString(1), reader.GetString(2), reader.GetString(3),
                    (double)reader.GetDecimal(4), (double)reader.GetDecimal(5)), reader.GetString(0));
            }
        }
        if (entries.Count == 0)
            throw new InvalidOperationException("No existing UK telephone-directory centres; licensed publication withheld to preserve telephone enrichment.");
        var matcher = new UkTelephoneNearestMatcher(entries.Keys);
        await using (var create = new SqlCommand(
            "CREATE TABLE #LicensedPhone(ObservationId bigint PRIMARY KEY,EntryKey char(64) COLLATE DATABASE_DEFAULT,Evidence nvarchar(500));",
            connection)) await create.ExecuteNonQueryAsync(token);
        using var buffer = new DataTable();
        buffer.Columns.Add("ObservationId", typeof(long));
        buffer.Columns.Add("EntryKey", typeof(string));
        buffer.Columns.Add("Evidence", typeof(string));
        long matched = 0;
        await using (var readConnection = new SqlConnection(connectionString))
        {
            await readConnection.OpenAsync(token);
            await using var command = new SqlCommand(
                """
                SELECT ObservationId,CountryIso,PostalCodeNormalized,Latitude,Longitude
                FROM geo.PostalCodeObservation AS observation
                WHERE SourceId=@Source AND Latitude IS NOT NULL AND Longitude IS NOT NULL
                  AND NOT EXISTS
                      (SELECT 1 FROM telephony.PostalAreaCodeAssignment AS assignment
                       WHERE assignment.ObservationId=observation.ObservationId);
                """, readConnection) { CommandTimeout = 300 };
            command.Parameters.Add("@Source", SqlDbType.NVarChar, 80).Value = source;
            await using var reader = await command.ExecuteReaderAsync(token);
            while (await reader.ReadAsync(token))
            {
                var match = matcher.Find(reader.GetString(1), reader.GetString(2),
                    (double)reader.GetDecimal(3), (double)reader.GetDecimal(4));
                if (match is null) continue;
                buffer.Rows.Add(reader.GetInt64(0), entries[match.Place], JsonSerializer.Serialize(new
                {
                    entryKey = entries[match.Place], distanceKm = Math.Round(match.DistanceKm, 3),
                    secondCodeDistanceKm = match.SecondCodeDistanceKm is { } second ? (double?)Math.Round(second, 3) : null,
                    secondAreaCode = match.SecondAreaCode, ambiguous = match.Ambiguous, distant = match.Distant,
                    coordinateBasis = "licensed GeoNames observation"
                }));
                matched++;
                if (buffer.Rows.Count == 2000) await FlushAsync();
            }
        }
        if (buffer.Rows.Count > 0) await FlushAsync();
        await using var publish = new SqlCommand(
            """
            INSERT telephony.PostalAreaCodeAssignment
                (ObservationId,AreaCodeDefinitionId,Method,Confidence,MatchScore,CandidateRank,IsPrimary,Evidence)
            SELECT estimate.ObservationId,entry.AreaCodeDefinitionId,N'nearest-directory-point-estimate',
                   N'low',-1,1,0,estimate.Evidence
            FROM #LicensedPhone AS estimate
            INNER JOIN telephony.UkTelephoneDirectoryEntry AS entry ON entry.EntryKey=estimate.EntryKey
            WHERE NOT EXISTS
                (SELECT 1 FROM telephony.PostalAreaCodeAssignment AS assignment
                 WHERE assignment.ObservationId=estimate.ObservationId);
            """, connection) { CommandTimeout = 300 };
        await publish.ExecuteNonQueryAsync(token);
        Console.WriteLine($"New low-confidence telephone estimates using licensed coordinates: {matched:N0}.");

        async Task FlushAsync()
        {
            using var bulk = new SqlBulkCopy(connection) { DestinationTableName = "#LicensedPhone", BulkCopyTimeout = 120 };
            foreach (DataColumn column in buffer.Columns) bulk.ColumnMappings.Add(column.ColumnName, column.ColumnName);
            await bulk.WriteToServerAsync(buffer, token);
            buffer.Clear();
        }
    }
}
