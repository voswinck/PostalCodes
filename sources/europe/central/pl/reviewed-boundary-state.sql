-- One-time correction of the reviewed local POL-ADM1-17162690 boundary run.
-- Legacy letter codes are mapped to current ISO 3166-2:PL voivodeship codes.
-- Reference: https://en.wikipedia.org/wiki/ISO_3166-2:PL
SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_NAME() <> N'PostalCodes_PL'
    THROW 50000, 'Run this reviewed state correction only in PostalCodes_PL.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @crosswalk TABLE
    (
        ProviderCode nvarchar(20) PRIMARY KEY,
        IsoCode nvarchar(20) NOT NULL UNIQUE,
        ExpectedCount bigint NOT NULL
    );
    INSERT @crosswalk VALUES
        (N'PL-DS', N'PL-02', 1618), (N'PL-KP', N'PL-04', 916),
        (N'PL-LU', N'PL-06', 859),  (N'PL-LB', N'PL-08', 460),
        (N'PL-LD', N'PL-10', 1867), (N'PL-MA', N'PL-12', 1569),
        (N'PL-MZ', N'PL-14', 4382), (N'PL-OP', N'PL-16', 419),
        (N'PL-PK', N'PL-18', 503),  (N'PL-PD', N'PL-20', 750),
        (N'PL-PM', N'PL-22', 1508), (N'PL-SL', N'PL-24', 1163),
        (N'PL-SK', N'PL-26', 652),  (N'PL-WN', N'PL-28', 809),
        (N'PL-WP', N'PL-30', 1582), (N'PL-ZP', N'PL-32', 1781);

    DECLARE @retrieved datetimeoffset(7) = '2026-12-17T10:31:42.4768232+00:00';
    IF EXISTS
    (
        SELECT 1
        FROM @crosswalk c
        WHERE (SELECT COUNT_BIG(*) FROM geo.PostalCodeResolution r WITH (UPDLOCK, HOLDLOCK)
               WHERE r.CountryIso = N'PL' AND r.SourceId = N'geoboundaries-adm1'
                 AND r.StateIso IN (c.ProviderCode, c.IsoCode)
                 AND r.SourceUrl = N'https://wambachers-osm.website/boundaries/'
                 AND r.RetrievedAtUtc = @retrieved AND ISJSON(r.Evidence) = 1)
              <> c.ExpectedCount
    )
        THROW 50000, 'The reviewed Polish boundary run no longer matches its expected rows.', 1;

    UPDATE r
    SET StateIso = c.IsoCode,
        Evidence = JSON_MODIFY(
            JSON_MODIFY(
                JSON_MODIFY(r.Evidence, '$.originalBoundaryShapeIso', c.ProviderCode),
                '$.boundaryDataset', N'POL-ADM1-17162690'),
            '$.isoCrosswalkReference', N'https://en.wikipedia.org/wiki/ISO_3166-2:PL')
    FROM geo.PostalCodeResolution r
    INNER JOIN @crosswalk c ON c.ProviderCode = r.StateIso
    WHERE r.CountryIso = N'PL' AND r.SourceId = N'geoboundaries-adm1'
      AND r.SourceUrl = N'https://wambachers-osm.website/boundaries/'
      AND r.RetrievedAtUtc = @retrieved;

    COMMIT TRANSACTION;
    PRINT N'Reviewed Poland ISO crosswalk is available.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
