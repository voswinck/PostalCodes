using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using PostalCodes.SqlServer;

internal static class ReviewedLocalityImporter
{
    public static async Task ImportAsync(
        string connectionString, string path, CancellationToken cancellationToken)
    {
        await using var file = File.OpenRead(path);
        var entries = await JsonSerializer.DeserializeAsync<ReviewedLocality[]>(
            file, new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
            cancellationToken) ?? throw new InvalidDataException("Review file is empty.");
        if (entries.Length == 0)
            throw new InvalidDataException("Review file contains no localities.");

        foreach (var entry in entries)
            entry.Validate();
        if (entries.GroupBy(entry => (entry.Country, entry.PostalCode, entry.SourceId,
                entry.SourceCity, entry.SourceUrl)).Any(group => group.Count() > 1))
            throw new InvalidDataException("Review file contains duplicate observations.");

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
                    await using var command = new SqlCommand(ImportSql, connection, transaction)
                    {
                        CommandTimeout = 120
                    };
                    Add(command, "@Country", 2, entry.Country);
                    Add(command, "@PostalCode", 40, entry.PostalCode);
                    Add(command, "@SourceId", 80, entry.SourceId);
                    Add(command, "@SourceCity", 200, entry.SourceCity);
                    Add(command, "@SourceUrl", 2048, entry.SourceUrl);
                    Add(command, "@Locality", 200, entry.Locality);
                    Add(command, "@StatisticalSourceId", 80, entry.StatisticalSourceId);
                    Add(command, "@StatKey", 100, entry.StatKey);
                    Add(command, "@Evidence", -1, JsonSerializer.Serialize(entry));
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }
                await transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }

            Console.WriteLine($"{group.Key}: imported {group.Count()} reviewed locality matches.");
        }
    }

    private static void Add(SqlCommand command, string name, int size, string value) =>
        command.Parameters.Add(name, SqlDbType.NVarChar, size).Value = value;

    private sealed record ReviewedLocality(
        string Country, string PostalCode, string SourceId, string SourceCity,
        string SourceUrl, string Locality, string StatisticalSourceId, string StatKey,
        string LocalityReference, string Evidence, string? StateIso, string? StateReference,
        string? DisplayLocality, bool SuppressState, bool UseObservationPopulation,
        bool SuppressSourceCityAsAddress)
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
                || string.IsNullOrWhiteSpace(Locality)
                || Locality.Length > 200
                || string.IsNullOrWhiteSpace(StatisticalSourceId)
                || StatisticalSourceId.Length > 80
                || string.IsNullOrWhiteSpace(StatKey)
                || StatKey.Length > 100
                || string.IsNullOrWhiteSpace(Evidence)
                || (DisplayLocality is not null
                    && (string.IsNullOrWhiteSpace(DisplayLocality) || DisplayLocality.Length > 200))
                || !Uri.TryCreate(SourceUrl, UriKind.Absolute, out var source)
                || source.Scheme is not ("http" or "https")
                || SourceUrl.Length > 2048
                || !Uri.TryCreate(LocalityReference, UriKind.Absolute, out var reference)
                || reference.Scheme is not ("http" or "https")
                || (StateIso is not null
                    && (SuppressState
                        || !StateIso.StartsWith(Country + "-", StringComparison.Ordinal)
                        || StateIso.Length is < 4 or > 6
                        || !StateIso[3..].All(character =>
                            character is >= 'A' and <= 'Z' or >= '0' and <= '9')))
                || ((StateIso is not null || SuppressState)
                    && (!Uri.TryCreate(StateReference, UriKind.Absolute, out var stateReference)
                        || stateReference.Scheme is not ("http" or "https")))
                || (StateIso is null && !SuppressState && StateReference is not null)
                || (UseObservationPopulation
                    && !string.Equals(SourceCity, DisplayLocality ?? Locality, StringComparison.Ordinal)))
                throw new InvalidDataException("Reviewed locality has missing or invalid fields.");
        }
    }

    private const string ImportSql = """
        SET NOCOUNT ON;
        SET XACT_ABORT ON;
        DECLARE @observationId bigint, @placeId bigint;
        IF (SELECT COUNT_BIG(*) FROM geo.PostalCodeObservation o
            JOIN ingest.DataSource s ON s.SourceId = o.SourceId AND s.IsActive = 1
            WHERE o.CountryIso = @Country AND o.PostalCodeNormalized = @PostalCode
              AND o.SourceId = @SourceId AND o.City = @SourceCity
              AND o.SourceUrl = @SourceUrl) <> 1
            THROW 50000, 'Reviewed observation is missing or ambiguous.', 1;
        SELECT @observationId = o.ObservationId
        FROM geo.PostalCodeObservation o
        JOIN ingest.DataSource s ON s.SourceId = o.SourceId AND s.IsActive = 1
        WHERE o.CountryIso = @Country AND o.PostalCodeNormalized = @PostalCode
          AND o.SourceId = @SourceId AND o.City = @SourceCity AND o.SourceUrl = @SourceUrl;

        IF JSON_VALUE(@Evidence, '$.UseObservationPopulation') = N'true'
           AND NOT EXISTS (SELECT 1 FROM geo.PostalCodeObservation
                           WHERE ObservationId = @observationId AND Population IS NOT NULL)
            THROW 50000, 'Reviewed observation has no population.', 1;

        IF (SELECT COUNT_BIG(*) FROM stats.StatisticalPlace
            WHERE CountryIso = @Country AND SourceId = @StatisticalSourceId
              AND StatKey = @StatKey AND Name = @Locality) <> 1
            THROW 50000, 'Reviewed statistical locality is missing or ambiguous.', 1;
        SELECT @placeId = StatisticalPlaceId FROM stats.StatisticalPlace
        WHERE CountryIso = @Country AND SourceId = @StatisticalSourceId
          AND StatKey = @StatKey AND Name = @Locality;

        IF EXISTS (SELECT 1 FROM geo.PostalCityCandidate
                   WHERE ObservationId = @observationId
                     AND MatchMethod = N'reviewed-entity-locality'
                     AND StatisticalPlaceId <> @placeId)
            THROW 50000, 'A conflicting reviewed locality already exists.', 1;
        UPDATE geo.PostalCityCandidate SET IsPrimary = 0
        WHERE ObservationId = @observationId AND StatisticalPlaceId <> @placeId;
        UPDATE geo.PostalCityCandidate
        SET MatchMethod = N'reviewed-entity-locality', Confidence = N'high',
            MatchScore = 100, CandidateRank = 1, IsPrimary = 1, Evidence = @Evidence
        WHERE ObservationId = @observationId AND StatisticalPlaceId = @placeId;
        IF @@ROWCOUNT = 0
            INSERT geo.PostalCityCandidate
                (ObservationId, StatisticalPlaceId, MatchMethod, Confidence, MatchScore,
                 CandidateRank, IsPrimary, Evidence)
            VALUES (@observationId, @placeId, N'reviewed-entity-locality', N'high',
                    100, 1, 1, @Evidence);

        ;WITH ordered AS
        (
            SELECT PostalCityCandidateId,
                   CONVERT(int, ROW_NUMBER() OVER
                       (ORDER BY CASE WHEN StatisticalPlaceId = @placeId THEN 0 ELSE 1 END,
                                 CandidateRank, PostalCityCandidateId)) AS NewRank
            FROM geo.PostalCityCandidate
            WHERE ObservationId = @observationId
        )
        UPDATE candidate SET CandidateRank = ordered.NewRank
        FROM geo.PostalCityCandidate AS candidate
        JOIN ordered ON ordered.PostalCityCandidateId = candidate.PostalCityCandidateId
        WHERE candidate.CandidateRank <> ordered.NewRank;
        """;
}
