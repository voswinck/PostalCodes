-- Reviewed local ECU-ADM1-780006 Cotopaxi resolutions, not a postcode-prefix crosswalk.
-- ISO reference: https://en.wikipedia.org/wiki/ISO_3166-2:EC
SET XACT_ABORT ON;
SET NOCOUNT ON;
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;

IF DB_NAME() <> N'PostalCodes_EC'
    THROW 50000, 'Run only in PostalCodes_EC.', 1;
IF OBJECT_ID(N'geo.PostalObservationExclusion', N'U') IS NOT NULL
    THROW 50000, 'Observation exclusions exist; rerun the spatial review before correcting.', 1;

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @reviewed TABLE
    (
        PostalCodeNormalized nvarchar(40) PRIMARY KEY,
        ObservationId bigint NOT NULL,
        Latitude decimal(9,6) NOT NULL,
        Longitude decimal(9,6) NOT NULL
    );
    INSERT @reviewed VALUES
        (N'050101', 191, -0.935200, -78.615500),
        (N'050102', 192, -0.935200, -78.615500),
        (N'050103', 193, -0.935200, -78.615500),
        (N'050104', 194, -0.935200, -78.615500),
        (N'050105', 195, -0.935200, -78.615500),
        (N'050106', 196, -0.935200, -78.615500),
        (N'050107', 197, -0.935200, -78.615500),
        (N'050108', 198, -0.935200, -78.615500),
        (N'050109', 199, -0.935200, -78.615500),
        (N'050110', 200, -0.847800, -78.505600),
        (N'050111', 201, -0.888700, -78.706600),
        (N'050112', 202, -0.764100, -78.646100),
        (N'050113', 203, -0.935200, -78.615500),
        (N'050114', 204, -0.714900, -78.757500),
        (N'050115', 205, -0.753800, -78.685100),
        (N'050116', 206, -0.779600, -78.637600),
        (N'050117', 207, -0.783300, -78.583300),
        (N'050118', 208, -0.722900, -78.634000),
        (N'050201', 209, -0.940900, -79.225100),
        (N'050202', 210, -0.940900, -79.225100),
        (N'050203', 211, -0.788700, -79.103000),
        (N'050301', 212, -1.136500, -79.080900),
        (N'050302', 213, -1.143500, -79.027000),
        (N'050303', 214, -1.112500, -79.089200),
        (N'050304', 215, -1.173500, -79.223500),
        (N'050401', 216, -0.957600, -78.696400),
        (N'050402', 217, -0.917800, -78.696500),
        (N'050403', 229, -0.852800, -78.644200),
        (N'050404', 218, -0.957600, -78.696400),
        (N'050405', 219, -0.957600, -78.696400),
        (N'050406', 220, -0.861000, -78.845800),
        (N'050407', 230, -0.840900, -78.775200),
        (N'050408', 221, -0.782800, -78.721900),
        (N'050409', 222, -1.118600, -78.932000),
        (N'050410', 223, -0.946200, -78.993500),
        (N'050411', 224, -0.917900, -79.057200),
        (N'050501', 231, -0.702200, -78.886500),
        (N'050502', 232, -0.755500, -78.868100),
        (N'050503', 233, -0.782700, -78.855100),
        (N'050504', 234, -0.830200, -78.984700),
        (N'050601', 225, -1.042500, -78.595800),
        (N'050602', 226, -1.045500, -78.590600),
        (N'050603', 227, -1.020600, -78.465100),
        (N'050604', 228, -1.066700, -78.700000),
        (N'EC05', 1234, -0.833333, -78.850000),
        (N'EC050150', 1244, -0.933333, -78.616667),
        (N'EC050250', 1306, -0.941667, -79.234722),
        (N'EC050550', 1299, -1.050000, -78.583333);

    ;WITH ranked AS
    (
        SELECT o.PostalCodeNormalized, o.ObservationId, o.Latitude, o.Longitude,
               ROW_NUMBER() OVER
               (PARTITION BY o.CountryIso, o.PostalCodeNormalized
                ORDER BY s.Priority, o.CoordinateAddressCount DESC, o.RetrievedAtUtc DESC,
                         o.City, o.ObservationId) AS rowNumber
        FROM geo.PostalCodeObservation o WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN ingest.DataSource s WITH (HOLDLOCK)
            ON s.SourceId = o.SourceId AND s.IsActive = 1
        WHERE o.CountryIso = N'EC'
    )
    SELECT PostalCodeNormalized, ObservationId, Latitude, Longitude
    INTO #selected
    FROM ranked WHERE rowNumber = 1;

    IF EXISTS
    (
        SELECT 1 FROM @reviewed r
        LEFT JOIN #selected s ON s.PostalCodeNormalized = r.PostalCodeNormalized
            AND s.ObservationId = r.ObservationId AND s.Latitude = r.Latitude
            AND s.Longitude = r.Longitude
        WHERE s.ObservationId IS NULL
    )
        THROW 50000, 'Selected observations or coordinates changed; repeat the spatial review.', 1;

    DECLARE @retrieved datetimeoffset(7) = '2026-12-17T10:11:36.3919738+00:00';
    IF EXISTS
    (
        SELECT 1 FROM @reviewed r
        WHERE (SELECT COUNT_BIG(*) FROM geo.PostalCodeResolution p WITH (UPDLOCK, HOLDLOCK)
               WHERE p.CountryIso = N'EC' AND p.PostalCodeNormalized = r.PostalCodeNormalized
                 AND p.SourceId = N'geoboundaries-adm1'
                 AND p.StateIso IN (N'EC-H', N'EC-X')
                 AND p.SourceUrl = N'https://commons.wikimedia.org/wiki/File:Cantones_de_Ecuador.png'
                 AND p.RetrievedAtUtc = @retrieved AND ISJSON(p.Evidence) = 1) <> 1
    )
        THROW 50000, 'The reviewed boundary run no longer matches.', 1;

    UPDATE p
    SET StateIso = N'EC-X',
        Evidence = JSON_MODIFY(
            JSON_MODIFY(
                JSON_MODIFY(
                    JSON_MODIFY(p.Evidence, '$.originalBoundaryShapeIso', N'EC-H'),
                    '$.boundaryFeatureId', N'780006B34708550650195'),
                '$.reviewedObservationId', r.ObservationId),
            '$.isoCrosswalkReference', N'https://en.wikipedia.org/wiki/ISO_3166-2:EC')
    FROM geo.PostalCodeResolution p
    INNER JOIN @reviewed r ON r.PostalCodeNormalized = p.PostalCodeNormalized
    WHERE p.CountryIso = N'EC' AND p.SourceId = N'geoboundaries-adm1'
      AND p.StateIso = N'EC-H'
      AND p.SourceUrl = N'https://commons.wikimedia.org/wiki/File:Cantones_de_Ecuador.png'
      AND p.RetrievedAtUtc = @retrieved;

    DROP TABLE #selected;
    COMMIT TRANSACTION;
    PRINT N'Reviewed Cotopaxi boundary resolutions are available.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
