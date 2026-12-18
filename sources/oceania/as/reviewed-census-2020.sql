-- U.S. Census Bureau 2020 American Samoa village population table.
-- Source: https://www2.census.gov/programs-surveys/decennial/2020/data/island-areas/american-samoa/population-and-housing-unit-counts/american-samoa-phc-table02.csv
SET XACT_ABORT ON;
SET NOCOUNT ON;

IF DB_NAME() <> N'PostalCodes_AS'
    THROW 50000, 'Run this reviewed census import only in PostalCodes_AS.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM stats.StatisticalPlace
                   WHERE SourceId = N'geonames-places' AND StatisticalSystem = N'geonames-place'
                     AND StatKey = N'5881576' AND CountryIso = N'AS' AND [Name] = N'Pago Pago')
        THROW 50000, 'The reviewed GeoNames place for Pago Pago is missing.', 1;

    IF EXISTS (SELECT 1 FROM ingest.DataSource
               WHERE SourceId = N'as-us-census-2020-reviewed'
                 AND ([Name] <> N'American Samoa 2020 reviewed village census'
                      OR ISNULL(Provider, N'') <> N'U.S. Census Bureau'
                      OR ISNULL([Url], N'') <> N'https://www.census.gov/data/tables/2020/dec/2020-american-samoa.html'
                      OR IsActive <> 1))
        THROW 50000, 'Existing census source has conflicting metadata.', 1;

    IF NOT EXISTS (SELECT 1 FROM ingest.DataSource WHERE SourceId = N'as-us-census-2020-reviewed')
        INSERT ingest.DataSource (SourceId, [Name], Provider, [Url], Documentation, Attribution, Priority)
        VALUES (N'as-us-census-2020-reviewed', N'American Samoa 2020 reviewed village census',
                N'U.S. Census Bureau', N'https://www.census.gov/data/tables/2020/dec/2020-american-samoa.html',
                N'https://www.census.gov/data/tables/2020/dec/2020-american-samoa.html',
                N'U.S. Census Bureau, 2020 Census of American Samoa, Table 2', 100);

    IF EXISTS (SELECT 1 FROM stats.StatisticalPlace
               WHERE SourceId = N'as-us-census-2020-reviewed' AND StatKey = N'5881576'
                 AND (StatisticalSystem <> N'geonames-place-crosswalk'
                      OR SourceVersion <> N'A02A4CE246EADF3AC5022D77DD66CC93F9EB7B4B6AC488CEE1F55CF806CAC9C4'
                      OR CountryIso <> N'AS' OR [Name] <> N'Pago Pago'
                      OR NormalizedName <> N'PAGOPAGO'
                      OR Population IS NULL OR Population <> 3000
                      OR PopulationYear IS NULL OR PopulationYear <> 2020
                      OR PopulationGeography IS NULL OR PopulationGeography <> N'U.S. Census village'
                      OR ISNULL(SourceUrl, N'') <> N'https://www2.census.gov/programs-surveys/decennial/2020/data/island-areas/american-samoa/population-and-housing-unit-counts/american-samoa-phc-table02.csv'))
        THROW 50000, 'Existing Pago Pago statistical place conflicts with the reviewed census.', 1;

    IF NOT EXISTS (SELECT 1 FROM stats.StatisticalPlace
                   WHERE SourceId = N'as-us-census-2020-reviewed' AND StatKey = N'5881576')
        INSERT stats.StatisticalPlace
            (SourceId, StatisticalSystem, StatKey, SourceVersion, CountryIso, [Name],
             NormalizedName, Population, PopulationYear, PopulationGeography,
             IsAdministrativeCenter, RetrievedAtUtc, SourceUrl)
        VALUES
            (N'as-us-census-2020-reviewed', N'geonames-place-crosswalk', N'5881576',
             N'A02A4CE246EADF3AC5022D77DD66CC93F9EB7B4B6AC488CEE1F55CF806CAC9C4',
             N'AS', N'Pago Pago', N'PAGOPAGO', 3000, 2020,
             N'U.S. Census village', 0, SYSDATETIMEOFFSET(),
             N'https://www2.census.gov/programs-surveys/decennial/2020/data/island-areas/american-samoa/population-and-housing-unit-counts/american-samoa-phc-table02.csv');

    COMMIT TRANSACTION;
    PRINT N'Reviewed Pago Pago census place is available.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
