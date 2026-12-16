using System.Globalization;
using Microsoft.Data.SqlClient;
using PostalCodes.Core;

namespace PostalCodes.SqlServer;

public sealed class SqlServerCityRankingService
{
    private const int MaximumCandidatesPerObservation = 10;

    private const string SelectStatisticalPlacesSql =
        """
        SELECT place.StatisticalPlaceId, place.StatisticalSystem, place.StatKey,
               place.CountryIso, place.[Name], place.StateIso, place.Admin1Code,
               place.Admin2Code, place.Hasc, place.Latitude, place.Longitude,
               place.Population, place.PopulationYear, place.PopulationGeography,
               place.SourceId, place.SourceVersion,
               COALESCE
               (
                   (
                       SELECT STRING_AGG(reference.PostalCodeNormalized, N'|')
                       FROM stats.StatisticalPlacePostalCode AS reference
                       WHERE reference.StatisticalPlaceId = place.StatisticalPlaceId
                   ),
                   N''
               ) AS PostalReferences
        FROM stats.StatisticalPlace AS place
        WHERE place.CountryIso = @CountryIso
          AND NOT (place.CountryIso = N'IE'
              AND place.SourceId IN (N'ie-cso-towns-2022', N'ie-wikipedia-routing-areas'));
        """;

    private const string SelectPostalObservationsSql =
        """
        SELECT ObservationId, SourceRecordKey, SourceUrl, RetrievedAtUtc,
               CountryIso, StateIso, PostalCode, PostalCodeNormalized, City,
               SuburbOrAddress, Latitude, Longitude, Hasc, HascRegionName,
               StatKey, Population, TimeZone, CountryCallingCode, AreaCode,
               Admin1Code, Admin1Name, Admin2Code, Admin2Name, Admin3Code,
               Admin3Name, CoordinateAccuracy, CoordinateSource, CoordinateAddressCount
        FROM geo.PostalCodeObservation
        WHERE CountryIso = @CountryIso
          AND NOT (CountryIso = N'IE' AND EXISTS (
              SELECT 1 FROM geo.PostalCityCandidate AS candidate
              WHERE candidate.ObservationId = geo.PostalCodeObservation.ObservationId
                AND candidate.MatchMethod = N'wikipedia-ie-explicit-town-reference'
          ));
        """;

    private readonly string _connectionString;

    public SqlServerCityRankingService(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("A SQL Server connection string is required.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public async Task<CityRankingRunResult> RankCountryAsync(
        string countryIso,
        CancellationToken cancellationToken)
    {
        countryIso = countryIso.Trim().ToUpperInvariant();
        if (countryIso.Length != 2)
        {
            throw new ArgumentException("A two-letter ISO country is required.", nameof(countryIso));
        }

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        var observations = await LoadObservationsAsync(
            connection, countryIso, cancellationToken);
        var places = await LoadPlacesAsync(connection, countryIso, cancellationToken);
        if (places.Count == 0)
        {
            return new CityRankingRunResult(
                countryIso,
                0,
                0,
                observations.Count);
        }

        var placesByNormalizedName = places
            .GroupBy(x => GeographicMatcher.NormalizePlaceName(x.Place.Name))
            .ToDictionary(x => x.Key, x => x.ToArray(), StringComparer.Ordinal);
        var placesByStatKey = places
            .Where(x => !string.IsNullOrWhiteSpace(x.Place.StatKey))
            .GroupBy(x => x.Place.StatKey)
            .ToDictionary(
                x => x.Key,
                x => x.ToArray(),
                StringComparer.OrdinalIgnoreCase);
        var placesByPostalCode = places
            .SelectMany(x => x.Place.CrossReferencePostalCodes.Select(postalCode => new
            {
                PostalCode = postalCode,
                Place = x
            }))
            .GroupBy(x => x.PostalCode)
            .ToDictionary(
                x => x.Key,
                x => x.Select(y => y.Place).ToArray(),
                StringComparer.OrdinalIgnoreCase);
        var placesByPrefix = places
            .Select(x => new
            {
                Prefix = GeographicMatcher.NormalizePlaceName(x.Place.Name) is { Length: >= 3 } name
                    ? name[..3]
                    : string.Empty,
                Value = x
            })
            .Where(x => x.Prefix.Length > 0)
            .GroupBy(x => x.Prefix)
            .ToDictionary(x => x.Key, x => x.Select(y => y.Value).ToArray(), StringComparer.Ordinal);
        var placesByAdmin1 = places
            .Where(x => !string.IsNullOrWhiteSpace(x.Place.Admin1Code))
            .GroupBy(x => x.Place.Admin1Code!)
            .ToDictionary(
                x => x.Key,
                x => x.ToArray(),
                StringComparer.OrdinalIgnoreCase);
        var placesByAdmin2 = places
            .Where(x => !string.IsNullOrWhiteSpace(x.Place.Admin2Code))
            .GroupBy(x => x.Place.Admin2Code!)
            .ToDictionary(
                x => x.Key,
                x => x.ToArray(),
                StringComparer.OrdinalIgnoreCase);
        var placesByState = places
            .Where(x => !string.IsNullOrWhiteSpace(x.Place.StateIso))
            .GroupBy(x => x.Place.StateIso!)
            .ToDictionary(
                x => x.Key,
                x => x.ToArray(),
                StringComparer.OrdinalIgnoreCase);
        var placesByHasc = places
            .Where(x => !string.IsNullOrWhiteSpace(x.Place.Hasc))
            .GroupBy(x => x.Place.Hasc!)
            .ToDictionary(
                x => x.Key,
                x => x.ToArray(),
                StringComparer.OrdinalIgnoreCase);

        long observationsRanked = 0;
        long candidatesWritten = 0;
        long observationsWithoutCandidates = 0;
        var candidateWrites = new List<PostalCityCandidateWrite>();
        foreach (var observation in observations)
        {
            var postalRecord = observation.Record;
            var possiblePlaces = new HashSet<StoredStatisticalPlace>(PlaceIdentityComparer.Instance);
            if (!string.IsNullOrWhiteSpace(postalRecord.City)
                && placesByNormalizedName.TryGetValue(
                    GeographicMatcher.NormalizePlaceName(postalRecord.City),
                    out var exactPlaces))
            {
                possiblePlaces.UnionWith(exactPlaces);
            }

            if (!string.IsNullOrWhiteSpace(postalRecord.StatKey)
                && placesByStatKey.TryGetValue(postalRecord.StatKey, out var keyedPlaces))
            {
                possiblePlaces.UnionWith(keyedPlaces);
            }

            AddPlaces(possiblePlaces, placesByPostalCode, postalRecord.PostalCodeNormalized);

            if (possiblePlaces.Count == 0)
            {
                AddPlaces(possiblePlaces, placesByHasc, postalRecord.Hasc);
                AddPlaces(possiblePlaces, placesByAdmin2, postalRecord.Admin2Code);
                AddPlaces(possiblePlaces, placesByAdmin1, postalRecord.Admin1Code);

                var normalizedPostalCity = GeographicMatcher.NormalizePlaceName(
                    postalRecord.City ?? string.Empty);
                if (normalizedPostalCity.Length >= 3
                    && placesByPrefix.TryGetValue(normalizedPostalCity[..3], out var prefixPlaces))
                {
                    possiblePlaces.UnionWith(prefixPlaces);
                }

                if (possiblePlaces.Count == 0)
                {
                    AddPlaces(possiblePlaces, placesByState, postalRecord.StateIso);
                }
            }

            var ranked = GeographicMatcher.RankPlaces(
                postalRecord,
                possiblePlaces.Select(x => new PlaceMatchInput(
                    postalRecord,
                    x.Place,
                    string.Equals(
                        postalRecord.StatKey,
                        x.Place.StatKey,
                        StringComparison.OrdinalIgnoreCase),
                    x.Place.CrossReferencePostalCodes.Contains(
                        postalRecord.PostalCodeNormalized,
                        StringComparer.OrdinalIgnoreCase))),
                MatchRankingOptions.Default)
                .Take(MaximumCandidatesPerObservation)
                .ToArray();

            candidateWrites.AddRange(ranked.Select(match => CreateCandidateWrite(
                observation.ObservationId,
                possiblePlaces.Single(x => ReferenceEquals(x.Place, match.Place)).StatisticalPlaceId,
                match)));

            observationsRanked++;
            candidatesWritten += ranked.Length;
            if (ranked.Length == 0)
            {
                observationsWithoutCandidates++;
            }
        }

        await ReplaceCandidatesAsync(
            connection,
            countryIso,
            candidateWrites,
            cancellationToken);

        return new CityRankingRunResult(
            countryIso,
            observationsRanked,
            candidatesWritten,
            observationsWithoutCandidates);
    }

    private static void AddPlaces(
        HashSet<StoredStatisticalPlace> target,
        IReadOnlyDictionary<string, StoredStatisticalPlace[]> lookup,
        string? key)
    {
        if (!string.IsNullOrWhiteSpace(key) && lookup.TryGetValue(key, out var places))
        {
            target.UnionWith(places);
        }
    }

    private static async Task<List<StoredStatisticalPlace>> LoadPlacesAsync(
        SqlConnection connection,
        string countryIso,
        CancellationToken cancellationToken)
    {
        var results = new List<StoredStatisticalPlace>();
        await using var command = new SqlCommand(SelectStatisticalPlacesSql, connection);
        command.Parameters.AddWithValue("@CountryIso", countryIso);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new StoredStatisticalPlace(
                reader.GetInt64(0),
                new StatisticalPlaceRecord
                {
                    StatisticalSystem = reader.GetString(1),
                    StatKey = reader.GetString(2),
                    CountryIso = reader.GetString(3),
                    Name = reader.GetString(4),
                    StateIso = reader.IsDBNull(5) ? null : reader.GetString(5),
                    Admin1Code = reader.IsDBNull(6) ? null : reader.GetString(6),
                    Admin2Code = reader.IsDBNull(7) ? null : reader.GetString(7),
                    Hasc = reader.IsDBNull(8) ? null : reader.GetString(8),
                    Latitude = reader.IsDBNull(9) ? null : reader.GetDecimal(9),
                    Longitude = reader.IsDBNull(10) ? null : reader.GetDecimal(10),
                    Population = reader.IsDBNull(11) ? null : reader.GetInt64(11),
                    PopulationYear = reader.IsDBNull(12) ? null : reader.GetInt32(12),
                    PopulationGeography = reader.IsDBNull(13) ? null : reader.GetString(13),
                    SourceId = reader.GetString(14),
                    SourceVersion = reader.GetString(15),
                    CrossReferencePostalCodes = reader.GetString(16)
                        .Split('|', StringSplitOptions.RemoveEmptyEntries)
                }));
        }

        return results;
    }

    private static async Task<List<StoredPostalObservation>> LoadObservationsAsync(
        SqlConnection connection,
        string countryIso,
        CancellationToken cancellationToken)
    {
        var results = new List<StoredPostalObservation>();
        await using var command = new SqlCommand(SelectPostalObservationsSql, connection);
        command.Parameters.AddWithValue("@CountryIso", countryIso);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new StoredPostalObservation(
                reader.GetInt64(0),
                new PostalCodeRecord
                {
                    SourceRecordKey = reader.GetString(1),
                    SourceUrl = reader.GetString(2),
                    RetrievedAtUtc = reader.GetDateTimeOffset(3),
                    CountryIso = reader.GetString(4),
                    StateIso = reader.IsDBNull(5) ? null : reader.GetString(5),
                    PostalCode = reader.GetString(6),
                    PostalCodeNormalized = reader.GetString(7),
                    City = reader.IsDBNull(8) ? null : reader.GetString(8),
                    SuburbOrAddress = reader.IsDBNull(9) ? null : reader.GetString(9),
                    Latitude = reader.IsDBNull(10) ? null : reader.GetDecimal(10),
                    Longitude = reader.IsDBNull(11) ? null : reader.GetDecimal(11),
                    Hasc = reader.IsDBNull(12) ? null : reader.GetString(12),
                    HascRegionName = reader.IsDBNull(13) ? null : reader.GetString(13),
                    StatKey = reader.IsDBNull(14) ? null : reader.GetString(14),
                    Population = reader.IsDBNull(15) ? null : reader.GetInt64(15),
                    TimeZone = reader.IsDBNull(16) ? null : reader.GetString(16),
                    CountryCallingCode = reader.IsDBNull(17) ? null : reader.GetString(17),
                    AreaCode = reader.IsDBNull(18) ? null : reader.GetString(18),
                    Admin1Code = reader.IsDBNull(19) ? null : reader.GetString(19),
                    Admin1Name = reader.IsDBNull(20) ? null : reader.GetString(20),
                    Admin2Code = reader.IsDBNull(21) ? null : reader.GetString(21),
                    Admin2Name = reader.IsDBNull(22) ? null : reader.GetString(22),
                    Admin3Code = reader.IsDBNull(23) ? null : reader.GetString(23),
                    Admin3Name = reader.IsDBNull(24) ? null : reader.GetString(24),
                    CoordinateAccuracy = reader.IsDBNull(25) ? null : reader.GetInt32(25),
                    CoordinateSource = reader.IsDBNull(26) ? null : reader.GetString(26),
                    CoordinateAddressCount = reader.IsDBNull(27) ? null : reader.GetInt32(27)
                }));
        }

        return results;
    }

    private static PostalCityCandidateWrite CreateCandidateWrite(
        long observationId,
        long statisticalPlaceId,
        RankedPlaceMatch match)
    {
        var distanceEvidence = match.DistanceKilometers?.ToString(
            "0.###",
            CultureInfo.InvariantCulture) ?? "unknown";
        return new PostalCityCandidateWrite(
            observationId,
            statisticalPlaceId,
            match.Method,
            match.Confidence,
            match.Score,
            match.NameSimilarity,
            match.DistanceKilometers.HasValue
                ? Convert.ToDecimal(match.DistanceKilometers.Value, CultureInfo.InvariantCulture)
                : null,
            match.Rank,
            match.Rank == 1 && match.Confidence is "high" or "medium",
            $"score={match.Score}; nameSimilarity={match.NameSimilarity}; distanceKm={distanceEvidence}");
    }

    private static async Task ReplaceCandidatesAsync(
        SqlConnection connection,
        string countryIso,
        IReadOnlyCollection<PostalCityCandidateWrite> writes,
        CancellationToken cancellationToken)
    {
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await using (var delete = new SqlCommand(
                """
                DELETE candidate
                FROM geo.PostalCityCandidate AS candidate
                INNER JOIN geo.PostalCodeObservation AS observation
                    ON observation.ObservationId = candidate.ObservationId
                WHERE observation.CountryIso = @CountryIso
                  AND NOT (observation.CountryIso = N'IE'
                      AND candidate.MatchMethod = N'wikipedia-ie-explicit-town-reference');
                """,
                connection,
                (SqlTransaction)transaction) { CommandTimeout = 0 })
            {
                delete.Parameters.AddWithValue("@CountryIso", countryIso);
                await delete.ExecuteNonQueryAsync(cancellationToken);
            }

            foreach (var batch in writes.Chunk(2_000))
            {
                await using var insert = new SqlCommand(
                    """
                    INSERT geo.PostalCityCandidate
                        (ObservationId, StatisticalPlaceId, MatchMethod, Confidence,
                         MatchScore, NameSimilarity, DistanceKilometers, CandidateRank,
                         IsPrimary, Evidence)
                    SELECT
                        JSON_VALUE(value, '$.ObservationId'),
                        JSON_VALUE(value, '$.StatisticalPlaceId'),
                        JSON_VALUE(value, '$.Method'),
                        JSON_VALUE(value, '$.Confidence'),
                        JSON_VALUE(value, '$.Score'),
                        JSON_VALUE(value, '$.NameSimilarity'),
                        JSON_VALUE(value, '$.DistanceKilometers'),
                        JSON_VALUE(value, '$.Rank'),
                        JSON_VALUE(value, '$.IsPrimary'),
                        JSON_VALUE(value, '$.Evidence')
                    FROM OPENJSON(@Payload);
                    """,
                    connection,
                    (SqlTransaction)transaction)
                {
                    CommandTimeout = 0
                };
                insert.Parameters.Add(
                    "@Payload",
                    System.Data.SqlDbType.NVarChar,
                    -1).Value = System.Text.Json.JsonSerializer.Serialize(batch);
                await insert.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private sealed record StoredPostalObservation(long ObservationId, PostalCodeRecord Record)
        : IEquatable<StoredPostalObservation>
    {
        public static implicit operator PostalCodeRecord(StoredPostalObservation value)
        {
            return value.Record;
        }
    }

    private sealed record StoredStatisticalPlace(
        long StatisticalPlaceId,
        StatisticalPlaceRecord Place);

    private sealed record PostalCityCandidateWrite(
        long ObservationId,
        long StatisticalPlaceId,
        string Method,
        string Confidence,
        decimal Score,
        int NameSimilarity,
        decimal? DistanceKilometers,
        int Rank,
        bool IsPrimary,
        string Evidence);

    private sealed class PlaceIdentityComparer : IEqualityComparer<StoredStatisticalPlace>
    {
        public static PlaceIdentityComparer Instance { get; } = new();

        public bool Equals(StoredStatisticalPlace? x, StoredStatisticalPlace? y)
        {
            return x?.StatisticalPlaceId == y?.StatisticalPlaceId;
        }

        public int GetHashCode(StoredStatisticalPlace obj)
        {
            return obj.StatisticalPlaceId.GetHashCode();
        }
    }
}

public sealed record CityRankingRunResult(
    string CountryIso,
    long ObservationsRanked,
    long CandidatesWritten,
    long ObservationsWithoutPlaces);
