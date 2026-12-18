-- Reviewed postcode claims from the cited Wikipedia article revisions.
-- These are township-level claims, not independently verified postal assignments.
SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_NAME() <> N'PostalCodes_MM'
    THROW 50000, 'Run this import only in PostalCodes_MM.', 1;

DECLARE @SourceId nvarchar(80) = N'mm-wikipedia-townships-reviewed';
DECLARE @Records TABLE
(
    PostalCode nvarchar(40) NOT NULL PRIMARY KEY,
    Township nvarchar(200) NOT NULL,
    SourceUrl nvarchar(2048) NOT NULL,
    SourceRecordKey char(64) NULL
);
INSERT @Records (PostalCode, Township, SourceUrl) VALUES
    (N'11141', N'Pabedan Township', N'https://en.wikipedia.org/w/index.php?title=Pabedan_Township&oldid=1377336008'),
    (N'11142', N'Pabedan Township', N'https://en.wikipedia.org/w/index.php?title=Pabedan_Township&oldid=1377336008'),
    (N'11143', N'Pabedan Township', N'https://en.wikipedia.org/w/index.php?title=Pabedan_Township&oldid=1377336008'),
    (N'11161', N'Botataung Township', N'https://en.wikipedia.org/w/index.php?title=Botataung_Township&oldid=1375151804'),
    (N'11162', N'Botataung Township', N'https://en.wikipedia.org/w/index.php?title=Botataung_Township&oldid=1375151804'),
    (N'11163', N'Botataung Township', N'https://en.wikipedia.org/w/index.php?title=Botataung_Township&oldid=1375151804'),
    (N'11171', N'Pazundaung Township', N'https://en.wikipedia.org/w/index.php?title=Pazundaung_Township&oldid=1377070016'),
    (N'11221', N'Mingala Taungnyunt Township', N'https://en.wikipedia.org/w/index.php?title=Mingala_Taungnyunt_Township&oldid=1376771029'),
    (N'11222', N'Mingala Taungnyunt Township', N'https://en.wikipedia.org/w/index.php?title=Mingala_Taungnyunt_Township&oldid=1376771029');
UPDATE @Records SET SourceRecordKey =
    CONVERT(char(64), HASHBYTES('SHA2_256', CONCAT(PostalCode, N'|', SourceUrl)), 2);

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM ingest.DataSource WHERE SourceId = @SourceId
               AND ([Name] <> N'Myanmar reviewed Wikipedia township postcodes'
                    OR ISNULL(Provider, N'') <> N'Wikipedia contributors'
                    OR ISNULL([Url], N'') <> N'https://en.wikipedia.org/'
                    OR ISNULL(License, N'') <> N'CC BY-SA 4.0; attribution and share-alike apply'
                    OR ISNULL(Attribution, N'') <> N'Wikipedia contributors; see linked article revisions'
                    OR IsActive <> 1))
        THROW 50000, 'Existing reviewed Wikipedia source metadata conflicts.', 1;
    IF NOT EXISTS (SELECT 1 FROM ingest.DataSource WHERE SourceId = @SourceId)
        INSERT ingest.DataSource (SourceId, [Name], Provider, [Url], Documentation, License, Attribution, Priority)
        VALUES (@SourceId, N'Myanmar reviewed Wikipedia township postcodes',
                N'Wikipedia contributors', N'https://en.wikipedia.org/',
                N'https://en.wikipedia.org/wiki/Wikipedia:Copyrights',
                N'CC BY-SA 4.0; attribution and share-alike apply',
                N'Wikipedia contributors; see linked article revisions', 100);

    DECLARE @PlaceId bigint;
    IF (SELECT COUNT(*) FROM stats.StatisticalPlace
        WHERE SourceId = N'geonames-places' AND CountryIso = N'MM'
          AND StatKey = N'1298824' AND [Name] = N'Yangon') <> 1
        THROW 50000, 'The Yangon GeoNames statistical place is missing or ambiguous.', 1;
    SELECT @PlaceId = StatisticalPlaceId FROM stats.StatisticalPlace
    WHERE SourceId = N'geonames-places' AND CountryIso = N'MM'
      AND StatKey = N'1298824' AND [Name] = N'Yangon';

    IF EXISTS
    (
        SELECT 1 FROM @Records r
        JOIN geo.PostalCodeObservation o
          ON o.SourceId = @SourceId AND o.SourceRecordKey = r.SourceRecordKey
        WHERE o.CountryIso <> N'MM' OR o.PostalCode <> r.PostalCode
           OR o.PostalCodeNormalized <> r.PostalCode OR ISNULL(o.City, N'') <> r.Township
           OR o.SourceUrl <> r.SourceUrl OR ISNULL(o.StateIso, N'') <> N'MM-06'
           OR o.Latitude IS NOT NULL OR o.Longitude IS NOT NULL
           OR o.Population IS NOT NULL OR o.SuburbOrAddress IS NOT NULL
           OR o.StatKey IS NOT NULL
    )
        THROW 50000, 'Existing reviewed Wikipedia observation conflicts.', 1;

    DECLARE @NewCount int =
    (
        SELECT COUNT(*) FROM @Records r
        WHERE NOT EXISTS (SELECT 1 FROM geo.PostalCodeObservation o
                          WHERE o.SourceId = @SourceId
                            AND o.SourceRecordKey = r.SourceRecordKey)
    );
    IF @NewCount > 0
    BEGIN
        DECLARE @RunId uniqueidentifier = NEWID();
        INSERT ingest.IngestionRun
            (RunId, SourceId, Status, StartedAtUtc, RequestedCountries)
        VALUES (@RunId, @SourceId, N'Running', SYSUTCDATETIME(), N'MM');

        INSERT geo.PostalCodeObservation
            (SourceId, SourceRecordKey, IngestionRunId, SourceUrl, RetrievedAtUtc,
             CountryIso, StateIso, PostalCode, PostalCodeNormalized, City)
        SELECT @SourceId, r.SourceRecordKey, @RunId, r.SourceUrl, SYSDATETIMEOFFSET(),
               N'MM', N'MM-06', r.PostalCode, r.PostalCode, r.Township
        FROM @Records r
        WHERE NOT EXISTS (SELECT 1 FROM geo.PostalCodeObservation o
                          WHERE o.SourceId = @SourceId
                            AND o.SourceRecordKey = r.SourceRecordKey);

        UPDATE ingest.IngestionRun SET Status = N'Completed',
            CompletedAtUtc = SYSUTCDATETIME(), RecordsRead = @NewCount,
            RecordsWritten = @NewCount, RecordsRejected = 0
        WHERE RunId = @RunId;
    END;

    IF EXISTS
    (
        SELECT 1 FROM @Records r
        JOIN geo.PostalCodeObservation o
          ON o.SourceId = @SourceId AND o.SourceRecordKey = r.SourceRecordKey
        JOIN geo.PostalCityCandidate c ON c.ObservationId = o.ObservationId
        WHERE c.StatisticalPlaceId <> @PlaceId
           OR c.MatchMethod <> N'reviewed-entity-locality'
           OR c.CandidateRank <> 1 OR c.IsPrimary <> 1
           OR ISJSON(c.Evidence) <> 1
           OR ISNULL(JSON_VALUE(c.Evidence, '$.StateIso'), N'') <> N'MM-06'
    )
        THROW 50000, 'Existing reviewed Wikipedia candidate conflicts.', 1;

    INSERT geo.PostalCityCandidate
        (ObservationId, StatisticalPlaceId, MatchMethod, Confidence, MatchScore,
         CandidateRank, IsPrimary, Evidence)
    SELECT o.ObservationId, @PlaceId, N'reviewed-entity-locality', N'high', 100, 1, 1,
           (SELECT r.SourceUrl AS LocalityReference, N'MM-06' AS StateIso,
                   N'https://en.wikipedia.org/wiki/Yangon_Region' AS StateReference,
                   N'Article identifies township as part of Yangon; postcode requires postal-authority confirmation.' AS Evidence
            FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)
    FROM @Records r
    JOIN geo.PostalCodeObservation o
      ON o.SourceId = @SourceId AND o.SourceRecordKey = r.SourceRecordKey
    WHERE NOT EXISTS (SELECT 1 FROM geo.PostalCityCandidate c
                      WHERE c.ObservationId = o.ObservationId);

    COMMIT TRANSACTION;
    PRINT N'Reviewed Yangon Wikipedia postcode claims are available.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
