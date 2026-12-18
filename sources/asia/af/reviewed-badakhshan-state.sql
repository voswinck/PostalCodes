-- Reviewed geoBoundaries Badakhshan shape 12653393B46637216309148 uses
-- AF-BDN, whereas ISO 3166-2:AF identifies Badakhshan as AF-BDS.
-- Source: https://en.wikipedia.org/wiki/ISO_3166-2:AF
SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_NAME() <> N'PostalCodes_AF'
    THROW 50000, 'Run this reviewed state correction only in PostalCodes_AF.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @expected TABLE
    (
        PostalCodeNormalized nvarchar(40) PRIMARY KEY,
        Latitude decimal(9,6) NOT NULL,
        Longitude decimal(9,6) NOT NULL
    );
    INSERT @expected VALUES
        (N'3456', 36.872500, 70.468611),
        (N'3459', 37.752200, 70.387500),
        (N'3462', 36.940278, 70.725556),
        (N'3471', 36.561150, 70.807470),
        (N'3473', 36.706389, 71.573056);

    IF EXISTS
    (
        SELECT e.PostalCodeNormalized
        FROM @expected e
        WHERE (SELECT COUNT_BIG(*) FROM geo.PostalCodeObservation o
               WHERE o.CountryIso = N'AF' AND o.PostalCodeNormalized = e.PostalCodeNormalized
                 AND o.Latitude = e.Latitude AND o.Longitude = e.Longitude
                 AND o.SourceId = N'wikidata-postal') <> 1
           OR (SELECT COUNT_BIG(*) FROM geo.PostalCodeResolution r WITH (UPDLOCK, HOLDLOCK)
               WHERE r.CountryIso = N'AF' AND r.PostalCodeNormalized = e.PostalCodeNormalized
                 AND r.SourceId = N'geoboundaries-adm1'
                 AND r.StateIso IN (N'AF-BDN', N'AF-BDS')
                 AND ISJSON(r.Evidence) = 1) <> 1
    )
        THROW 50000, 'Expected Badakhshan observations or boundary resolutions changed.', 1;

    UPDATE r
    SET StateIso = N'AF-BDS',
        Evidence = JSON_MODIFY(
            JSON_MODIFY(
                JSON_MODIFY(r.Evidence, '$.originalBoundaryShapeIso', N'AF-BDN'),
                '$.boundaryShapeId', N'12653393B46637216309148'),
            '$.isoCrosswalkReference', N'https://en.wikipedia.org/wiki/ISO_3166-2:AF')
    FROM geo.PostalCodeResolution r
    INNER JOIN @expected e ON e.PostalCodeNormalized = r.PostalCodeNormalized
    WHERE r.CountryIso = N'AF' AND r.SourceId = N'geoboundaries-adm1'
      AND r.StateIso = N'AF-BDN';

    COMMIT TRANSACTION;
    PRINT N'Reviewed Badakhshan ISO crosswalk is available.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
