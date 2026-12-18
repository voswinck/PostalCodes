-- One-time correction of the reviewed local EST-ADM1-21999144 boundary run.
-- Reference: https://en.wikipedia.org/wiki/ISO_3166-2:EE
SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_NAME() <> N'PostalCodes_EE'
    THROW 50000, 'Run this reviewed state correction only in PostalCodes_EE.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @crosswalk TABLE
    (
        ProviderCode nvarchar(20) PRIMARY KEY,
        IsoCode nvarchar(20) NOT NULL UNIQUE,
        ExpectedCount bigint NOT NULL
    );
    INSERT @crosswalk VALUES
        (N'EE-44', N'EE-45', 292), (N'EE-49', N'EE-50', 254),
        (N'EE-51', N'EE-52', 215), (N'EE-57', N'EE-56', 285),
        (N'EE-59', N'EE-60', 421), (N'EE-65', N'EE-64', 282),
        (N'EE-67', N'EE-68', 388), (N'EE-70', N'EE-71', 335),
        (N'EE-78', N'EE-79', 423), (N'EE-82', N'EE-81', 181),
        (N'EE-86', N'EE-87', 576);

    DECLARE @retrieved datetimeoffset(7) = '2026-12-17T10:11:45.0758369+00:00';
    IF EXISTS
    (
        SELECT 1
        FROM @crosswalk c
        WHERE (SELECT COUNT_BIG(*) FROM geo.PostalCodeResolution r WITH (UPDLOCK, HOLDLOCK)
               WHERE r.CountryIso = N'EE' AND r.SourceId = N'geoboundaries-adm1'
                 AND r.StateIso IN (c.ProviderCode, c.IsoCode)
                 AND r.SourceUrl = N'https://wambachers-osm.website/boundaries/'
                 AND r.RetrievedAtUtc = @retrieved AND ISJSON(r.Evidence) = 1)
              <> c.ExpectedCount
    )
        THROW 50000, 'The reviewed Estonian boundary run no longer matches its expected rows.', 1;

    UPDATE r
    SET StateIso = c.IsoCode,
        Evidence = JSON_MODIFY(
            JSON_MODIFY(
                JSON_MODIFY(r.Evidence, '$.originalBoundaryShapeIso', c.ProviderCode),
                '$.boundaryDataset', N'EST-ADM1-21999144'),
            '$.isoCrosswalkReference', N'https://en.wikipedia.org/wiki/ISO_3166-2:EE')
    FROM geo.PostalCodeResolution r
    INNER JOIN @crosswalk c ON c.ProviderCode = r.StateIso
    WHERE r.CountryIso = N'EE' AND r.SourceId = N'geoboundaries-adm1'
      AND r.SourceUrl = N'https://wambachers-osm.website/boundaries/'
      AND r.RetrievedAtUtc = @retrieved;

    COMMIT TRANSACTION;
    PRINT N'Reviewed Estonia ISO crosswalk is available.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
