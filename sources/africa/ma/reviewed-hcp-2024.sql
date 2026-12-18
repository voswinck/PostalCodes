-- HCP 2024 census spreadsheet, row 1551: commune population and geographic code.
-- Source: https://www.hcp.ma/file/242341/
SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_NAME() <> N'PostalCodes_MA'
    THROW 50000, 'Run this reviewed census import only in PostalCodes_MA.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM ingest.DataSource
               WHERE SourceId = N'ma-hcp-2024-reviewed'
                 AND ([Name] <> N'Morocco HCP 2024 reviewed census places'
                      OR ISNULL(Provider, N'') <> N'Haut-Commissariat au Plan'
                      OR ISNULL([Url], N'') <> N'https://www.hcp.ma/file/242341/'
                      OR IsActive <> 1))
        THROW 50000, 'Existing HCP source has conflicting metadata.', 1;

    IF NOT EXISTS (SELECT 1 FROM ingest.DataSource WHERE SourceId = N'ma-hcp-2024-reviewed')
        INSERT ingest.DataSource (SourceId, [Name], Provider, [Url], Documentation, Attribution, Priority)
        VALUES (N'ma-hcp-2024-reviewed', N'Morocco HCP 2024 reviewed census places',
                N'Haut-Commissariat au Plan', N'https://www.hcp.ma/file/242341/',
                N'https://www.hcp.ma/Population-legale-du-Royaume-du-Maroc-repartie-par-regions-provinces-et-prefectures-et-communes-selon-les-resultats-du_a3974.html',
                N'Haut-Commissariat au Plan, RGPH 2024', 100);

    IF EXISTS (SELECT 1 FROM stats.StatisticalPlace
               WHERE SourceId = N'ma-hcp-2024-reviewed' AND StatKey = N'73510201'
                 AND (StatisticalSystem <> N'HCP-geographic-code'
                      OR SourceVersion <> N'7E9D3D402CC2FD0D9C4FC941C4F23C6A5E5DDCBEFBBA80B7540267F8E2728DCA'
                      OR CountryIso <> N'MA' OR [Name] <> N'Al Ouidane'
                      OR NormalizedName <> N'ALOUIDANE'
                      OR StateIso IS NULL OR StateIso <> N'MA-07'
                      OR Population IS NULL OR Population <> 37450
                      OR PopulationYear IS NULL OR PopulationYear <> 2024
                      OR PopulationGeography IS NULL OR PopulationGeography <> N'HCP rural commune census'
                      OR ISNULL(SourceUrl, N'') <> N'https://www.hcp.ma/file/242341/'))
        THROW 50000, 'Existing Al Ouidane statistical place conflicts with the reviewed census.', 1;

    IF NOT EXISTS (SELECT 1 FROM stats.StatisticalPlace
                   WHERE SourceId = N'ma-hcp-2024-reviewed' AND StatKey = N'73510201')
        INSERT stats.StatisticalPlace
            (SourceId, StatisticalSystem, StatKey, SourceVersion, CountryIso, [Name],
             NormalizedName, StateIso, Population, PopulationYear, PopulationGeography,
             IsAdministrativeCenter, RetrievedAtUtc, SourceUrl)
        VALUES
            (N'ma-hcp-2024-reviewed', N'HCP-geographic-code', N'73510201',
             N'7E9D3D402CC2FD0D9C4FC941C4F23C6A5E5DDCBEFBBA80B7540267F8E2728DCA',
             N'MA', N'Al Ouidane', N'ALOUIDANE', N'MA-07', 37450, 2024,
             N'HCP rural commune census', 0, SYSDATETIMEOFFSET(), N'https://www.hcp.ma/file/242341/');

    COMMIT TRANSACTION;
    PRINT N'Reviewed Al Ouidane census place is available.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
