IF SCHEMA_ID(N'ingest') IS NULL EXEC(N'CREATE SCHEMA ingest');
IF SCHEMA_ID(N'geo') IS NULL EXEC(N'CREATE SCHEMA geo');
IF SCHEMA_ID(N'telephony') IS NULL EXEC(N'CREATE SCHEMA telephony');
IF SCHEMA_ID(N'stats') IS NULL EXEC(N'CREATE SCHEMA stats');
GO

IF OBJECT_ID(N'ingest.DataSource', N'U') IS NULL
BEGIN
    CREATE TABLE ingest.DataSource
    (
        SourceId nvarchar(80) NOT NULL CONSTRAINT PK_DataSource PRIMARY KEY,
        [Name] nvarchar(200) NOT NULL,
        Provider nvarchar(200) NULL,
        [Url] nvarchar(2048) NULL,
        Documentation nvarchar(2048) NULL,
        License nvarchar(500) NULL,
        Attribution nvarchar(500) NULL,
        Priority int NOT NULL CONSTRAINT DF_DataSource_Priority DEFAULT (100),
        IsActive bit NOT NULL CONSTRAINT DF_DataSource_IsActive DEFAULT (1),
        CreatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_DataSource_Created DEFAULT (SYSUTCDATETIME()),
        UpdatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_DataSource_Updated DEFAULT (SYSUTCDATETIME())
    );
END;
GO

IF OBJECT_ID(N'ingest.IngestionRun', N'U') IS NULL
BEGIN
    CREATE TABLE ingest.IngestionRun
    (
        RunId uniqueidentifier NOT NULL CONSTRAINT PK_IngestionRun PRIMARY KEY,
        SourceId nvarchar(80) NOT NULL CONSTRAINT FK_IngestionRun_DataSource
            FOREIGN KEY REFERENCES ingest.DataSource(SourceId),
        Status nvarchar(20) NOT NULL,
        StartedAtUtc datetime2(7) NOT NULL,
        CompletedAtUtc datetime2(7) NULL,
        RequestedCountries nvarchar(max) NULL,
        RecordsRead bigint NOT NULL CONSTRAINT DF_IngestionRun_Read DEFAULT (0),
        RecordsWritten bigint NOT NULL CONSTRAINT DF_IngestionRun_Written DEFAULT (0),
        RecordsRejected bigint NOT NULL CONSTRAINT DF_IngestionRun_Rejected DEFAULT (0),
        Error nvarchar(max) NULL
    );
    CREATE INDEX IX_IngestionRun_Source_Started
        ON ingest.IngestionRun(SourceId, StartedAtUtc DESC);
END;
GO

IF OBJECT_ID(N'ingest.CountryDatabase', N'U') IS NULL
BEGIN
    CREATE TABLE ingest.CountryDatabase
    (
        CountryIso char(2) NOT NULL
            CONSTRAINT PK_CountryDatabase PRIMARY KEY,
        DatabaseName sysname NOT NULL
            CONSTRAINT UQ_CountryDatabase_Name UNIQUE,
        IsActive bit NOT NULL CONSTRAINT DF_CountryDatabase_Active DEFAULT (1),
        CreatedAtUtc datetime2(7) NOT NULL
            CONSTRAINT DF_CountryDatabase_Created DEFAULT (SYSUTCDATETIME()),
        UpdatedAtUtc datetime2(7) NOT NULL
            CONSTRAINT DF_CountryDatabase_Updated DEFAULT (SYSUTCDATETIME())
    );
END;
GO

IF OBJECT_ID(N'geo.PostalCodeObservation', N'U') IS NULL
BEGIN
    CREATE TABLE geo.PostalCodeObservation
    (
        ObservationId bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_PostalCodeObservation PRIMARY KEY,
        SourceId nvarchar(80) NOT NULL CONSTRAINT FK_PostalCodeObservation_DataSource
            FOREIGN KEY REFERENCES ingest.DataSource(SourceId),
        SourceRecordKey char(64) NOT NULL,
        IngestionRunId uniqueidentifier NOT NULL CONSTRAINT FK_PostalCodeObservation_Run
            FOREIGN KEY REFERENCES ingest.IngestionRun(RunId),
        SourceUrl nvarchar(2048) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        CountryIso char(2) NOT NULL,
        StateIso nvarchar(20) NULL,
        PostalCode nvarchar(40) NOT NULL,
        PostalCodeNormalized nvarchar(40) NOT NULL,
        City nvarchar(200) NULL,
        SuburbOrAddress nvarchar(500) NULL,
        Latitude decimal(9,6) NULL,
        Longitude decimal(9,6) NULL,
        Hasc nvarchar(80) NULL,
        HascRegionName nvarchar(200) NULL,
        StatKey nvarchar(80) NULL,
        Population bigint NULL,
        TimeZone nvarchar(100) NULL,
        CountryCallingCode nvarchar(10) NULL,
        AreaCode nvarchar(20) NULL,
        Admin1Code nvarchar(80) NULL,
        Admin1Name nvarchar(200) NULL,
        Admin2Code nvarchar(80) NULL,
        Admin2Name nvarchar(200) NULL,
        Admin3Code nvarchar(80) NULL,
        Admin3Name nvarchar(200) NULL,
        CoordinateAccuracy int NULL,
        CoordinateSource nvarchar(100) NULL,
        CoordinateAddressCount int NULL,
        CreatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_PostalCodeObservation_Created
            DEFAULT (SYSUTCDATETIME()),
        UpdatedAtUtc datetime2(7) NOT NULL CONSTRAINT DF_PostalCodeObservation_Updated
            DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_PostalCodeObservation_Source_Record
            UNIQUE (SourceId, SourceRecordKey)
    );

    CREATE INDEX IX_PostalCodeObservation_Lookup
        ON geo.PostalCodeObservation(CountryIso, PostalCodeNormalized)
        INCLUDE (City, Latitude, Longitude, TimeZone);
    CREATE INDEX IX_PostalCodeObservation_Admin
        ON geo.PostalCodeObservation(CountryIso, Admin1Code, Admin2Code, Admin3Code);
END;
GO

IF OBJECT_ID(N'geo.PostalObservationExclusion', N'U') IS NULL
BEGIN
    CREATE TABLE geo.PostalObservationExclusion
    (
        SourceId nvarchar(80) NOT NULL,
        SourceRecordKey char(64) NOT NULL,
        Reason nvarchar(500) NOT NULL,
        EvidenceSourceUrl nvarchar(2048) NOT NULL,
        CONSTRAINT PK_PostalObservationExclusion PRIMARY KEY (SourceId, SourceRecordKey)
    );
END;
GO

IF OBJECT_ID(N'geo.PostalCodeResolution', N'U') IS NULL
BEGIN
    CREATE TABLE geo.PostalCodeResolution
    (
        ResolutionId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_PostalCodeResolution PRIMARY KEY,
        CountryIso char(2) NOT NULL,
        PostalCodeNormalized nvarchar(40) NOT NULL,
        City nvarchar(200) NULL,
        StateIso nvarchar(20) NULL,
        Latitude decimal(9,6) NULL,
        Longitude decimal(9,6) NULL,
        Population bigint NULL,
        PopulationYear int NULL,
        PopulationGeography nvarchar(200) NULL,
        SourceId nvarchar(80) NOT NULL,
        Confidence nvarchar(20) NOT NULL,
        PrecisionScore int NOT NULL,
        Evidence nvarchar(max) NOT NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL
            CONSTRAINT DF_PostalCodeResolution_Created DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_PostalCodeResolution_Source_Key
            UNIQUE (CountryIso, PostalCodeNormalized, SourceId)
    );
    CREATE INDEX IX_PostalCodeResolution_Winner
        ON geo.PostalCodeResolution(CountryIso, PostalCodeNormalized,
            PrecisionScore DESC, RetrievedAtUtc DESC);
END;
GO

IF OBJECT_ID(N'geo.PostalCodeDetail', N'U') IS NULL
BEGIN
    CREATE TABLE geo.PostalCodeDetail
    (
        DetailId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_PostalCodeDetail PRIMARY KEY,
        CountryIso char(2) NOT NULL,
        PostalCodeNormalized nvarchar(40) NOT NULL,
        PostalCode nvarchar(40) NOT NULL,
        City nvarchar(200) NULL,
        StateIso nvarchar(20) NULL,
        SuburbOrAddress nvarchar(500) NULL,
        Latitude decimal(9,6) NULL,
        Longitude decimal(9,6) NULL,
        StatKey nvarchar(80) NULL,
        Population bigint NULL,
        CountryCallingCode nvarchar(10) NULL,
        AreaCode nvarchar(20) NULL,
        Admin1Code nvarchar(80) NULL,
        Admin1Name nvarchar(200) NULL,
        Admin2Code nvarchar(80) NULL,
        Admin2Name nvarchar(200) NULL,
        Admin3Code nvarchar(80) NULL,
        Admin3Name nvarchar(200) NULL,
        CoordinateSource nvarchar(100) NULL,
        SourceId nvarchar(80) NOT NULL,
        SourceRecordKey char(64) NOT NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        UpdatedAtUtc datetime2(7) NOT NULL
            CONSTRAINT DF_PostalCodeDetail_Updated DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_PostalCodeDetail_Source_Record
            UNIQUE (CountryIso, SourceId, SourceRecordKey)
    );
    CREATE INDEX IX_PostalCodeDetail_Base
        ON geo.PostalCodeDetail(CountryIso, PostalCodeNormalized, SourceId)
        INCLUDE (City, StateIso, Latitude, Longitude, SuburbOrAddress);
    CREATE COLUMNSTORE INDEX CX_PostalCodeDetail_Analytics
        ON geo.PostalCodeDetail
            (CountryIso, PostalCodeNormalized, SourceId, City, StateIso,
             Latitude, Longitude, StatKey, Population, RetrievedAtUtc);
END;
GO

IF OBJECT_ID(N'geo.RoyalMailPostcodeCity', N'U') IS NULL
BEGIN
    CREATE TABLE geo.RoyalMailPostcodeCity
    (
        CountryIso char(2) NOT NULL,
        PostalCodeNormalized nvarchar(40) NOT NULL,
        City nvarchar(200) NULL,
        SuburbOrAddress nvarchar(500) NULL,
        AlgorithmVersion int NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL
            CONSTRAINT DF_RoyalMailPostcodeCity_Created DEFAULT (SYSUTCDATETIME()),
        UpdatedAtUtc datetime2(7) NOT NULL
            CONSTRAINT DF_RoyalMailPostcodeCity_Updated DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT PK_RoyalMailPostcodeCity
            PRIMARY KEY (CountryIso, PostalCodeNormalized)
    );
END;
GO

IF OBJECT_ID(N'geo.PostalCodesNetEnrichment', N'U') IS NULL
BEGIN
    CREATE TABLE geo.PostalCodesNetEnrichment
    (
        CountryIso char(2) NOT NULL,
        PostalCodeNormalized nvarchar(40) NOT NULL,
        City nvarchar(200) NULL,
        Residents bigint NULL,
        DistrictPopulation bigint NULL,
        PopulationYear int NULL,
        PopulationGeography nvarchar(200) NULL,
        Status nvarchar(20) NOT NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        ContentSha256 char(64) NULL,
        CONSTRAINT PK_PostalCodesNetEnrichment
            PRIMARY KEY (CountryIso, PostalCodeNormalized),
        CONSTRAINT CK_PostalCodesNetEnrichment_Residents CHECK (Residents >= 0),
        CONSTRAINT CK_PostalCodesNetEnrichment_DistrictPopulation CHECK (DistrictPopulation >= 0)
    );
END;
GO

IF OBJECT_ID(N'geo.DoogalPostcodeEnrichment', N'U') IS NULL
BEGIN
    CREATE TABLE geo.DoogalPostcodeEnrichment
    (
        PostalCodeNormalized nvarchar(40) NOT NULL CONSTRAINT PK_DoogalPostcodeEnrichment PRIMARY KEY,
        Road nvarchar(500) NULL,
        StatKey nvarchar(80) NULL,
        StatKeyYear int NULL,
        Population bigint NULL,
        CONSTRAINT CK_DoogalPopulation CHECK (Population >= 0)
    );
END;
GO

IF OBJECT_ID(N'geo.DoogalPostcodeSnapshot', N'U') IS NULL
BEGIN
    CREATE TABLE geo.DoogalPostcodeSnapshot
    (
        SnapshotId int NOT NULL CONSTRAINT PK_DoogalPostcodeSnapshot PRIMARY KEY,
        SourceUrl nvarchar(2048) NOT NULL,
        ArchiveSha256 char(64) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        ImportedAtUtc datetime2(7) NOT NULL,
        CONSTRAINT CK_DoogalSnapshotSingleton CHECK (SnapshotId = 1)
    );
END;
GO

IF OBJECT_ID(N'geo.DoogalPostcodeCity', N'U') IS NULL
BEGIN
    CREATE TABLE geo.DoogalPostcodeCity
    (
        PostalCodeNormalized nvarchar(40) NOT NULL CONSTRAINT PK_DoogalPostcodeCity PRIMARY KEY,
        City nvarchar(200) NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        ContentSha256 char(64) NULL
    );
END;
GO

IF COL_LENGTH(N'geo.RoyalMailPostcodeCity', N'SuburbOrAddress') IS NULL
    ALTER TABLE geo.RoyalMailPostcodeCity ADD SuburbOrAddress nvarchar(500) NULL;
GO

IF COL_LENGTH(N'geo.PostalCodesNetEnrichment', N'DistrictPopulation') IS NULL
    ALTER TABLE geo.PostalCodesNetEnrichment ADD DistrictPopulation bigint NULL;
GO
IF NOT EXISTS
(
    SELECT 1 FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID(N'geo.PostalCodesNetEnrichment')
      AND name = N'CK_PostalCodesNetEnrichment_DistrictPopulation'
)
    ALTER TABLE geo.PostalCodesNetEnrichment ADD
        CONSTRAINT CK_PostalCodesNetEnrichment_DistrictPopulation CHECK (DistrictPopulation >= 0);
GO
IF COL_LENGTH(N'geo.RoyalMailPostcodeCity', N'AlgorithmVersion') IS NULL
    ALTER TABLE geo.RoyalMailPostcodeCity ADD AlgorithmVersion int NULL;
GO

IF OBJECT_ID(N'geo.PlzPostleitzahlCity', N'U') IS NULL
BEGIN
    CREATE TABLE geo.PlzPostleitzahlCity
    (
        CountryIso char(2) NOT NULL,
        PostalCodeNormalized nvarchar(40) NOT NULL,
        City nvarchar(200) NULL,
        Status nvarchar(20) NOT NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        ContentSha256 char(64) NULL,
        CONSTRAINT PK_PlzPostleitzahlCity PRIMARY KEY (CountryIso, PostalCodeNormalized)
    );
END;
GO

IF OBJECT_ID(N'geo.WikipediaEnclaveEnrichment', N'U') IS NULL
BEGIN
    CREATE TABLE geo.WikipediaEnclaveEnrichment
    (
        CountryIso char(2) NOT NULL,
        PostalCodeNormalized nvarchar(40) NOT NULL,
        City nvarchar(200) NOT NULL,
        LocalityCountryIso char(2) NOT NULL,
        LocalityStateIso nvarchar(20) NOT NULL,
        LocalPostalCode nvarchar(40) NOT NULL,
        Population bigint NOT NULL,
        PopulationYear int NOT NULL,
        PopulationGeography nvarchar(200) NOT NULL,
        CountryCallingCode nvarchar(20) NOT NULL,
        AreaCode nvarchar(40) NOT NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        ContentSha256 char(64) NOT NULL,
        TelephoneSourceUrl nvarchar(2048) NOT NULL,
        TelephoneRetrievedAtUtc datetimeoffset(7) NOT NULL,
        TelephoneContentSha256 char(64) NOT NULL,
        CONSTRAINT PK_WikipediaEnclaveEnrichment PRIMARY KEY (CountryIso, PostalCodeNormalized),
        CONSTRAINT CK_WikipediaEnclaveEnrichment_Population CHECK (Population >= 0)
    );
END;
GO

IF OBJECT_ID(N'stats.GbWikipediaPlace', N'U') IS NULL
BEGIN
    CREATE TABLE stats.GbWikipediaPlace
    (
        PlaceKey char(64) NOT NULL CONSTRAINT PK_GbWikipediaPlace PRIMARY KEY,
        CountryIso char(2) NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        ArticleTitle nvarchar(200) NOT NULL,
        GssCode char(9) NULL,
        IsoCode nvarchar(20) NULL,
        NationIso nvarchar(20) NULL,
        IsIsoSubdivision bit NOT NULL,
        IsTownReference bit NOT NULL,
        Population bigint NULL,
        PopulationYear int NULL,
        PopulationGeography nvarchar(100) NULL,
        InfoboxEvidence nvarchar(max) NOT NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        IsoDirectoryUrl nvarchar(2048) NULL,
        ContentSha256 char(64) NOT NULL,
        SourceVersion char(64) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        IngestionRunId uniqueidentifier NOT NULL
            CONSTRAINT FK_GbWikipediaPlace_Run REFERENCES ingest.IngestionRun(RunId)
    );
    CREATE INDEX IX_GbWikipediaPlace_Gss
        ON stats.GbWikipediaPlace(CountryIso, GssCode)
        INCLUDE (IsoCode, [Name], SourceUrl, IsIsoSubdivision)
        WHERE GssCode IS NOT NULL;
    CREATE INDEX IX_GbWikipediaPlace_Name
        ON stats.GbWikipediaPlace(CountryIso, [Name])
        INCLUDE (ArticleTitle, GssCode, IsoCode, NationIso, IsTownReference,
                 Population, PopulationYear, PopulationGeography, IsIsoSubdivision);
    CREATE INDEX IX_GbWikipediaPlace_Title
        ON stats.GbWikipediaPlace(CountryIso, ArticleTitle)
        INCLUDE ([Name], GssCode, NationIso, IsTownReference,
                 Population, PopulationYear, PopulationGeography);
END;
GO

IF OBJECT_ID(N'geo.GbLicensedLocalityScope', N'U') IS NULL
BEGIN
    CREATE TABLE geo.GbLicensedLocalityScope
    (
        SourceId nvarchar(80) NOT NULL
            CONSTRAINT FK_GbLicensedLocalityScope_Source REFERENCES ingest.DataSource(SourceId),
        CountryIso char(2) NOT NULL,
        City nvarchar(200) NOT NULL,
        NationIso nvarchar(20) NOT NULL,
        AuthorityCount int NOT NULL,
        CONSTRAINT PK_GbLicensedLocalityScope PRIMARY KEY (SourceId, CountryIso, City, NationIso)
    );
END;
GO

IF OBJECT_ID(N'geo.GbWikipediaPostcodeArea', N'U') IS NULL
BEGIN
    CREATE TABLE geo.GbWikipediaPostcodeArea
    (
        CountryIso char(2) NOT NULL,
        Area varchar(8) NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        ContentSha256 char(64) NOT NULL,
        SourceVersion char(64) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        IngestionRunId uniqueidentifier NOT NULL
            CONSTRAINT FK_GbWikipediaPostcodeArea_Run REFERENCES ingest.IngestionRun(RunId),
        CONSTRAINT PK_GbWikipediaPostcodeArea PRIMARY KEY (CountryIso, Area)
    );
END;
GO

IF OBJECT_ID(N'stats.StatisticalPlace', N'U') IS NULL
BEGIN
    CREATE TABLE stats.StatisticalPlace
    (
        StatisticalPlaceId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_StatisticalPlace PRIMARY KEY,
        SourceId nvarchar(80) NOT NULL CONSTRAINT FK_StatisticalPlace_DataSource
            FOREIGN KEY REFERENCES ingest.DataSource(SourceId),
        StatisticalSystem nvarchar(40) NOT NULL,
        StatKey nvarchar(100) NOT NULL,
        SourceVersion nvarchar(100) NOT NULL,
        CountryIso char(2) NOT NULL,
        [Name] nvarchar(200) NOT NULL,
        NormalizedName nvarchar(200) NOT NULL,
        StateIso nvarchar(20) NULL,
        Admin1Code nvarchar(80) NULL,
        Admin2Code nvarchar(80) NULL,
        Hasc nvarchar(80) NULL,
        Latitude decimal(9,6) NULL,
        Longitude decimal(9,6) NULL,
        Population bigint NULL,
        PopulationYear int NULL,
        PopulationGeography nvarchar(100) NULL,
        IsAdministrativeCenter bit NOT NULL
            CONSTRAINT DF_StatisticalPlace_IsAdministrativeCenter DEFAULT (0),
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        SourceUrl nvarchar(2048) NULL,
        CreatedAtUtc datetime2(7) NOT NULL
            CONSTRAINT DF_StatisticalPlace_Created DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_StatisticalPlace_System_Key_Version
            UNIQUE (SourceId, StatisticalSystem, StatKey, SourceVersion)
    );
    CREATE INDEX IX_StatisticalPlace_Country_Name
        ON stats.StatisticalPlace(CountryIso, NormalizedName)
        INCLUDE (StateIso, Admin1Code, Population);
END;
GO

IF OBJECT_ID(N'stats.StatisticalPlacePostalCode', N'U') IS NULL
BEGIN
    CREATE TABLE stats.StatisticalPlacePostalCode
    (
        StatisticalPlacePostalCodeId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_StatisticalPlacePostalCode PRIMARY KEY,
        StatisticalPlaceId bigint NOT NULL
            CONSTRAINT FK_StatisticalPlacePostalCode_Place
            FOREIGN KEY REFERENCES stats.StatisticalPlace(StatisticalPlaceId),
        PostalCode nvarchar(40) NOT NULL,
        PostalCodeNormalized nvarchar(40) NOT NULL,
        Relationship nvarchar(40) NOT NULL,
        SourceId nvarchar(80) NOT NULL
            CONSTRAINT FK_StatisticalPlacePostalCode_DataSource
            FOREIGN KEY REFERENCES ingest.DataSource(SourceId),
        SourceVersion nvarchar(100) NOT NULL,
        IsAdministrativeSeat bit NOT NULL
            CONSTRAINT DF_StatisticalPlacePostalCode_AdministrativeSeat DEFAULT (0),
        CONSTRAINT UQ_StatisticalPlacePostalCode
            UNIQUE
            (
                StatisticalPlaceId,
                PostalCodeNormalized,
                Relationship,
                SourceId,
                SourceVersion
            )
    );
    CREATE INDEX IX_StatisticalPlacePostalCode_Lookup
        ON stats.StatisticalPlacePostalCode(PostalCodeNormalized)
        INCLUDE (StatisticalPlaceId, Relationship, IsAdministrativeSeat);
END;
GO

IF OBJECT_ID(N'geo.PostalCityCandidate', N'U') IS NULL
BEGIN
    CREATE TABLE geo.PostalCityCandidate
    (
        PostalCityCandidateId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_PostalCityCandidate PRIMARY KEY,
        ObservationId bigint NOT NULL
            CONSTRAINT FK_PostalCityCandidate_Observation
            FOREIGN KEY REFERENCES geo.PostalCodeObservation(ObservationId),
        StatisticalPlaceId bigint NOT NULL
            CONSTRAINT FK_PostalCityCandidate_StatisticalPlace
            FOREIGN KEY REFERENCES stats.StatisticalPlace(StatisticalPlaceId),
        MatchMethod nvarchar(80) NOT NULL,
        Confidence nvarchar(20) NOT NULL,
        MatchScore decimal(9,4) NOT NULL,
        NameSimilarity int NULL,
        DistanceKilometers decimal(12,3) NULL,
        CandidateRank int NOT NULL,
        IsPrimary bit NOT NULL CONSTRAINT DF_PostalCityCandidate_IsPrimary DEFAULT (0),
        Evidence nvarchar(max) NULL,
        CreatedAtUtc datetime2(7) NOT NULL
            CONSTRAINT DF_PostalCityCandidate_Created DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_PostalCityCandidate UNIQUE (ObservationId, StatisticalPlaceId)
    );
    CREATE INDEX IX_PostalCityCandidate_Rank
        ON geo.PostalCityCandidate(ObservationId, CandidateRank);
END;
GO

IF OBJECT_ID(N'stats.StatisticalBoundary', N'U') IS NULL
BEGIN
    CREATE TABLE stats.StatisticalBoundary
    (
        StatisticalBoundaryId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_StatisticalBoundary PRIMARY KEY,
        SourceId nvarchar(80) NOT NULL
            CONSTRAINT FK_StatisticalBoundary_DataSource
            REFERENCES ingest.DataSource(SourceId),
        SourceVersion nvarchar(100) NOT NULL,
        CountryIso char(2) NOT NULL,
        BoundaryType nvarchar(20) NOT NULL,
        BoundaryKey nvarchar(100) NOT NULL,
        [Name] nvarchar(200) NULL,
        StateIso nvarchar(20) NULL,
        Boundary geometry NOT NULL,
        Latitude decimal(9,6) NULL,
        Longitude decimal(9,6) NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        CONSTRAINT UQ_StatisticalBoundary
            UNIQUE (SourceId, SourceVersion, BoundaryType, BoundaryKey)
    );
    CREATE SPATIAL INDEX SX_StatisticalBoundary_Geometry
        ON stats.StatisticalBoundary(Boundary)
        USING GEOMETRY_AUTO_GRID
        WITH (BOUNDING_BOX = (-180, 40, -40, 84));
    CREATE INDEX IX_StatisticalBoundary_Lookup
        ON stats.StatisticalBoundary(CountryIso, BoundaryType, StateIso);
END;
GO

IF OBJECT_ID(N'stats.StatisticalBoundary', N'U') IS NOT NULL
   AND NOT EXISTS
   (
       SELECT 1 FROM sys.indexes
       WHERE object_id = OBJECT_ID(N'stats.StatisticalBoundary')
         AND name = N'SX_StatisticalBoundary_Geometry'
   )
BEGIN
    CREATE SPATIAL INDEX SX_StatisticalBoundary_Geometry
        ON stats.StatisticalBoundary(Boundary)
        USING GEOMETRY_AUTO_GRID
        WITH (BOUNDING_BOX = (-180, 40, -40, 84));
END;
GO

IF OBJECT_ID(N'stats.IrishTownBoundary', N'U') IS NULL
BEGIN
    CREATE TABLE stats.IrishTownBoundary
    (
        StatisticalPlaceId bigint NOT NULL CONSTRAINT PK_IrishTownBoundary PRIMARY KEY
            CONSTRAINT FK_IrishTownBoundary_Place REFERENCES stats.StatisticalPlace(StatisticalPlaceId),
        Boundary geometry NOT NULL,
        BoundaryUrl nvarchar(2048) NOT NULL,
        BoundarySha256 char(64) NOT NULL,
        PopulationUrl nvarchar(2048) NOT NULL,
        PopulationSha256 char(64) NOT NULL
    );
END;
GO

IF OBJECT_ID(N'stats.IrishTownPostalPointMatch', N'U') IS NULL
BEGIN
    CREATE TABLE stats.IrishTownPostalPointMatch
    (
        ObservationId bigint NOT NULL
            CONSTRAINT FK_IrishTownPostalPointMatch_Observation REFERENCES geo.PostalCodeObservation(ObservationId),
        StatisticalPlaceId bigint NOT NULL
            CONSTRAINT FK_IrishTownPostalPointMatch_Place REFERENCES stats.IrishTownBoundary(StatisticalPlaceId),
        MatchMethod nvarchar(80) NOT NULL,
        CONSTRAINT PK_IrishTownPostalPointMatch PRIMARY KEY (ObservationId, StatisticalPlaceId)
    );
END;
GO

IF OBJECT_ID(N'geo.IrishWikipediaRoutingTown', N'U') IS NULL
BEGIN
    CREATE TABLE geo.IrishWikipediaRoutingTown
    (
        RoutingKey nvarchar(3) NOT NULL,
        Town nvarchar(200) NOT NULL,
        PostCounty nvarchar(200) NOT NULL,
        ArticleUrl nvarchar(2048) NOT NULL,
        TelephoneRaw nvarchar(500) NULL,
        TelephoneCodesJson nvarchar(500) NOT NULL,
        TelephoneStatus nvarchar(20) NOT NULL,
        SnapshotSha256 char(64) NOT NULL,
        ListSha256 char(64) NOT NULL,
        ListRetrievedAtUtc datetimeoffset(7) NOT NULL,
        ArticleSha256 char(64) NOT NULL,
        ArticleRetrievedAtUtc datetimeoffset(7) NOT NULL,
        CONSTRAINT PK_IrishWikipediaRoutingTown PRIMARY KEY (RoutingKey, Town, PostCounty)
    );
END;
GO

IF COL_LENGTH(N'geo.IrishWikipediaRoutingTown', N'EircodeRaw') IS NULL
    ALTER TABLE geo.IrishWikipediaRoutingTown ADD
        EircodeRaw nvarchar(500) NULL,
        EircodeStatus nvarchar(40) NULL,
        EircodeMatchesJson nvarchar(500) NULL,
        MunicipalityListUrl nvarchar(2048) NULL,
        MunicipalityListSha256 char(64) NULL,
        IsMunicipalityListed bit NOT NULL
            CONSTRAINT DF_IrishWikipediaRoutingTown_MunicipalityListed DEFAULT (0);
GO

IF COL_LENGTH(N'geo.IrishWikipediaRoutingTown', N'WikipediaPopulation') IS NULL
    ALTER TABLE geo.IrishWikipediaRoutingTown ADD
        WikipediaPopulation bigint NULL,
        WikipediaPopulationYear int NULL,
        WikipediaPopulationGeography nvarchar(100) NULL,
        WikipediaPopulationStatus nvarchar(40) NULL,
        WikipediaPopulationEvidence nvarchar(max) NULL,
        TownCountyCodesJson nvarchar(500) NULL,
        CountyEvidence nvarchar(max) NULL;
GO

IF COL_LENGTH(N'geo.IrishWikipediaRoutingTown', N'TelephoneSupplementCodesJson') IS NULL
    ALTER TABLE geo.IrishWikipediaRoutingTown ADD
        TelephoneSupplementCodesJson nvarchar(500) NULL,
        TelephoneSupplementEvidence nvarchar(max) NULL;
GO

IF OBJECT_ID(N'geo.IrishWikipediaRoutingCounty', N'U') IS NULL
    CREATE TABLE geo.IrishWikipediaRoutingCounty
    (
        RoutingKey nvarchar(3) NOT NULL CONSTRAINT PK_IrishWikipediaRoutingCounty PRIMARY KEY,
        CountyIso nvarchar(20) NULL,
        TotalTowns int NOT NULL,
        CountyTowns int NOT NULL,
        Status nvarchar(40) NOT NULL,
        SnapshotSha256 char(64) NOT NULL,
        Evidence nvarchar(max) NOT NULL
    );
GO

CREATE OR ALTER VIEW geo.vwIrishWikipediaRoutingTown
AS
SELECT observation.ObservationId, town.RoutingKey, town.Town, town.PostCounty,
       town.ArticleUrl, town.TelephoneRaw, code.[value] AS AreaCode,
       town.TelephoneStatus, town.SnapshotSha256, town.ListSha256,
       town.ListRetrievedAtUtc, town.ArticleSha256, town.ArticleRetrievedAtUtc,
       town.EircodeRaw, town.EircodeStatus, town.EircodeMatchesJson,
       town.MunicipalityListUrl, town.MunicipalityListSha256, town.IsMunicipalityListed,
       town.WikipediaPopulation, town.WikipediaPopulationYear, town.WikipediaPopulationGeography,
       town.WikipediaPopulationStatus, town.WikipediaPopulationEvidence,
       town.TownCountyCodesJson, town.CountyEvidence,
       town.TelephoneSupplementCodesJson, town.TelephoneSupplementEvidence
FROM geo.IrishWikipediaRoutingTown AS town
LEFT JOIN geo.PostalCodeObservation AS observation
    ON observation.CountryIso = N'IE' AND observation.SourceId = N'geonames-postal'
   AND observation.PostalCodeNormalized = town.RoutingKey
OUTER APPLY OPENJSON(town.TelephoneCodesJson) AS code;
GO

CREATE OR ALTER VIEW stats.vwIrishTownPostalPointMatch
AS
SELECT observation.PostalCode, observation.City AS PostalPlace,
       observation.Latitude AS PostalLatitude, observation.Longitude AS PostalLongitude,
       place.StatKey, place.[Name] AS Town, place.Population, place.PopulationYear,
       place.PopulationGeography, place.SourceVersion, match.MatchMethod,
       observation.SourceId AS PostalSourceId, boundary.BoundarySha256, boundary.PopulationSha256
FROM stats.IrishTownPostalPointMatch AS match
INNER JOIN geo.PostalCodeObservation AS observation ON observation.ObservationId = match.ObservationId
INNER JOIN stats.StatisticalPlace AS place ON place.StatisticalPlaceId = match.StatisticalPlaceId
INNER JOIN stats.IrishTownBoundary AS boundary ON boundary.StatisticalPlaceId = place.StatisticalPlaceId;
GO

CREATE OR ALTER VIEW stats.vwIrishPostalTownCoverage
AS
SELECT observation.ObservationId, observation.PostalCode, observation.City AS PostalPlace,
       observation.Latitude AS PostalLatitude, observation.Longitude AS PostalLongitude,
       place.StatKey, place.[Name] AS Town, place.Population, place.PopulationYear,
       place.PopulationGeography, place.SourceVersion, match.MatchMethod,
       observation.SourceId AS PostalSourceId
FROM geo.PostalCodeObservation AS observation
LEFT JOIN stats.IrishTownPostalPointMatch AS match ON match.ObservationId = observation.ObservationId
LEFT JOIN stats.StatisticalPlace AS place ON place.StatisticalPlaceId = match.StatisticalPlaceId
WHERE observation.CountryIso = N'IE' AND observation.SourceId = N'geonames-postal'
  AND LEN(observation.PostalCodeNormalized) = 3;
GO

IF OBJECT_ID(N'telephony.AreaCodeDefinition', N'U') IS NULL
BEGIN
    CREATE TABLE telephony.AreaCodeDefinition
    (
        AreaCodeDefinitionId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_AreaCodeDefinition PRIMARY KEY,
        SourceId nvarchar(80) NOT NULL CONSTRAINT FK_AreaCodeDefinition_DataSource
            FOREIGN KEY REFERENCES ingest.DataSource(SourceId),
        SourceVersion nvarchar(100) NOT NULL
            CONSTRAINT DF_AreaCodeDefinition_SourceVersion DEFAULT (N'unversioned'),
        CountryIso char(2) NOT NULL,
        CountryCallingCode nvarchar(10) NOT NULL,
        AreaCode nvarchar(20) NOT NULL,
        AreaCodeName nvarchar(200) NULL,
        StateIso nvarchar(20) NULL,
        TimeZone nvarchar(100) NULL,
        IsGeographic bit NOT NULL,
        IsOverlay bit NOT NULL CONSTRAINT DF_AreaCodeDefinition_IsOverlay DEFAULT (0),
        InServiceSince date NULL,
        SourceUrl nvarchar(2048) NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        CreatedAtUtc datetime2(7) NOT NULL
            CONSTRAINT DF_AreaCodeDefinition_Created DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_AreaCodeDefinition_Source_Country_Area
            UNIQUE (SourceId, SourceVersion, CountryIso, CountryCallingCode, AreaCode)
    );
END;
GO

IF OBJECT_ID(N'telephony.UkTelephoneDirectoryEntry', N'U') IS NULL
BEGIN
    CREATE TABLE telephony.UkTelephoneDirectoryEntry
    (
        EntryKey char(64) NOT NULL CONSTRAINT PK_UkTelephoneDirectoryEntry PRIMARY KEY,
        AreaCodeDefinitionId bigint NOT NULL CONSTRAINT FK_UkTelephoneDirectoryEntry_Definition
            REFERENCES telephony.AreaCodeDefinition(AreaCodeDefinitionId),
        PlaceName nvarchar(200) NOT NULL,
        Latitude decimal(9,6) NULL,
        Longitude decimal(9,6) NULL,
        SourceUrl nvarchar(2048) NOT NULL,
        PageSha256 char(64) NOT NULL,
        RetrievedAtUtc datetimeoffset(7) NOT NULL,
        UsedForProximity bit NOT NULL
    );
END;
GO

IF OBJECT_ID(N'telephony.PostalAreaCodeAssignment', N'U') IS NULL
BEGIN
    CREATE TABLE telephony.PostalAreaCodeAssignment
    (
        AssignmentId bigint IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_PostalAreaCodeAssignment PRIMARY KEY,
        ObservationId bigint NOT NULL CONSTRAINT FK_PostalAreaCodeAssignment_Observation
            FOREIGN KEY REFERENCES geo.PostalCodeObservation(ObservationId),
        AreaCodeDefinitionId bigint NOT NULL
            CONSTRAINT FK_PostalAreaCodeAssignment_Definition
            FOREIGN KEY REFERENCES telephony.AreaCodeDefinition(AreaCodeDefinitionId),
        Method nvarchar(80) NOT NULL,
        Confidence nvarchar(20) NOT NULL,
        MatchScore decimal(9,4) NULL,
        CandidateRank int NULL,
        IsPrimary bit NOT NULL CONSTRAINT DF_PostalAreaCodeAssignment_IsPrimary DEFAULT (0),
        OverlapPercent decimal(7,4) NULL,
        Evidence nvarchar(max) NULL,
        CreatedAtUtc datetime2(7) NOT NULL
            CONSTRAINT DF_PostalAreaCodeAssignment_Created DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_PostalAreaCodeAssignment
            UNIQUE (ObservationId, AreaCodeDefinitionId, Method)
    );
END;
GO

IF COL_LENGTH(N'telephony.PostalAreaCodeAssignment', N'MatchScore') IS NULL
    ALTER TABLE telephony.PostalAreaCodeAssignment ADD MatchScore decimal(9,4) NULL;
IF COL_LENGTH(N'telephony.PostalAreaCodeAssignment', N'CandidateRank') IS NULL
    ALTER TABLE telephony.PostalAreaCodeAssignment ADD CandidateRank int NULL;
GO

CREATE OR ALTER VIEW telephony.vwUkPostalAreaCodeEstimate
AS
SELECT observation.ObservationId, observation.CountryIso, observation.PostalCode,
       definition.CountryCallingCode, definition.AreaCode, entry.PlaceName AS DirectoryPlace,
       assignment.Method, assignment.Confidence,
       TRY_CONVERT(decimal(12,3), JSON_VALUE(assignment.Evidence, '$.distanceKm')) AS DistanceKm,
       TRY_CONVERT(decimal(12,3), JSON_VALUE(assignment.Evidence, '$.secondCodeDistanceKm')) AS SecondCodeDistanceKm,
       JSON_VALUE(assignment.Evidence, '$.secondAreaCode') AS SecondAreaCode,
       JSON_VALUE(assignment.Evidence, '$.ambiguous') AS IsAmbiguous,
       JSON_VALUE(assignment.Evidence, '$.distant') AS IsDistant,
       definition.SourceId, definition.SourceVersion, entry.SourceUrl, entry.PageSha256,
       entry.RetrievedAtUtc, assignment.Evidence
FROM telephony.PostalAreaCodeAssignment AS assignment
INNER JOIN geo.PostalCodeObservation AS observation ON observation.ObservationId = assignment.ObservationId
INNER JOIN telephony.AreaCodeDefinition AS definition ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
INNER JOIN telephony.UkTelephoneDirectoryEntry AS entry
    ON entry.EntryKey = JSON_VALUE(assignment.Evidence, '$.entryKey')
WHERE assignment.Method = N'nearest-directory-point-estimate'
  AND definition.SourceId IN (N'uk-phone-doogal', N'uk-phone-wikipedia');
GO

IF COL_LENGTH(N'geo.PostalCodeObservation', N'CoordinateSource') IS NULL
    ALTER TABLE geo.PostalCodeObservation ADD CoordinateSource nvarchar(100) NULL;
IF COL_LENGTH(N'geo.PostalCodeObservation', N'CoordinateAddressCount') IS NULL
    ALTER TABLE geo.PostalCodeObservation ADD CoordinateAddressCount int NULL;
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'geo.PostalCodeObservation')
      AND name = N'IX_PostalCodeObservation_Country_PostalCode'
)
    CREATE INDEX IX_PostalCodeObservation_Country_PostalCode
        ON geo.PostalCodeObservation(CountryIso, PostalCode)
        INCLUDE (PostalCodeNormalized);
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'geo.PostalCodeObservation')
      AND name = N'IX_PostalCodeObservation_Winner'
)
    CREATE INDEX IX_PostalCodeObservation_Winner
        ON geo.PostalCodeObservation(CountryIso, PostalCodeNormalized)
        INCLUDE (SourceId, CoordinateAddressCount, RetrievedAtUtc, City);
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'geo.PostalCodeObservation')
      AND name = N'IX_PostalCodeObservation_Source_Country_Postcode'
)
    CREATE INDEX IX_PostalCodeObservation_Source_Country_Postcode
        ON geo.PostalCodeObservation(SourceId, CountryIso, PostalCodeNormalized)
        INCLUDE (ObservationId, City, StateIso, Latitude, Longitude, RetrievedAtUtc);
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'geo.PostalCodeObservation')
      AND name = N'IX_PostalCodeObservation_SourceResolution'
)
    CREATE INDEX IX_PostalCodeObservation_SourceResolution
        ON geo.PostalCodeObservation
            (CountryIso, PostalCodeNormalized, City, Admin1Code, Admin2Code, Admin3Code)
        INCLUDE (SourceId, RetrievedAtUtc);
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'geo.PostalCityCandidate')
      AND name = N'IX_PostalCityCandidate_Projection'
)
    CREATE INDEX IX_PostalCityCandidate_Projection
        ON geo.PostalCityCandidate(ObservationId, IsPrimary DESC, CandidateRank)
        INCLUDE
        (
            StatisticalPlaceId, Confidence, MatchScore, MatchMethod,
            NameSimilarity, DistanceKilometers
        );
GO

IF EXISTS
(
    SELECT 1 FROM sys.indexes AS i
    INNER JOIN sys.index_columns AS ic
        ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    WHERE i.object_id = OBJECT_ID(N'geo.PostalCityCandidate')
      AND i.name = N'IX_PostalCityCandidate_Projection'
      AND ic.key_ordinal = 2 AND ic.is_descending_key = 0
)
    CREATE INDEX IX_PostalCityCandidate_Projection
        ON geo.PostalCityCandidate(ObservationId, IsPrimary DESC, CandidateRank)
        INCLUDE
        (
            StatisticalPlaceId, Confidence, MatchScore, MatchMethod,
            NameSimilarity, DistanceKilometers
        )
        WITH (DROP_EXISTING = ON, MAXDOP = 2);
GO

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'telephony.PostalAreaCodeAssignment')
      AND name = N'IX_PostalAreaCodeAssignment_Projection'
)
    CREATE INDEX IX_PostalAreaCodeAssignment_Projection
        ON telephony.PostalAreaCodeAssignment
            (ObservationId, IsPrimary DESC, MatchScore DESC, CandidateRank)
        INCLUDE (AreaCodeDefinitionId, Confidence);
GO

IF EXISTS
(
    SELECT 1 FROM sys.indexes AS i
    INNER JOIN sys.index_columns AS ic
        ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    INNER JOIN sys.columns AS c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    WHERE i.object_id = OBJECT_ID(N'telephony.PostalAreaCodeAssignment')
      AND i.name = N'IX_PostalAreaCodeAssignment_Projection'
      AND ((ic.key_ordinal = 2 AND ic.is_descending_key = 0)
        OR (ic.key_ordinal = 3 AND c.name <> N'MatchScore'))
)
    CREATE INDEX IX_PostalAreaCodeAssignment_Projection
        ON telephony.PostalAreaCodeAssignment
            (ObservationId, IsPrimary DESC, MatchScore DESC, CandidateRank)
        INCLUDE (AreaCodeDefinitionId, Confidence)
        WITH (DROP_EXISTING = ON, MAXDOP = 2);
GO

IF OBJECT_ID(N'geo.vwPostalCityRanking', N'V') IS NULL
    EXEC(N'CREATE VIEW geo.vwPostalCityRanking AS SELECT 1 AS Placeholder;');
GO

ALTER VIEW geo.vwPostalCityRanking
AS
SELECT
    observation.CountryIso,
    observation.PostalCode,
    observation.PostalCodeNormalized,
    candidate.ObservationId,
    candidate.CandidateRank,
    candidate.IsPrimary,
    place.[Name] AS City,
    place.StatisticalSystem,
    place.StatKey,
    place.Population,
    place.PopulationYear,
    place.PopulationGeography,
    candidate.MatchMethod,
    candidate.Confidence,
    candidate.MatchScore,
    candidate.NameSimilarity,
    candidate.DistanceKilometers,
    candidate.Evidence
FROM geo.PostalCityCandidate AS candidate
INNER JOIN geo.PostalCodeObservation AS observation
    ON observation.ObservationId = candidate.ObservationId
INNER JOIN stats.StatisticalPlace AS place
    ON place.StatisticalPlaceId = candidate.StatisticalPlaceId;
GO

CREATE OR ALTER VIEW geo.vwGbLocalityEnrichment
AS
WITH native AS
(
    SELECT observation.ObservationId, observation.CountryIso, observation.PostalCode,
        observation.PostalCodeNormalized, observation.City, observation.StateIso,
        observation.StatKey, observation.SourceId, observation.SourceUrl,
        observation.Admin1Code, observation.Admin2Code, observation.Admin2Name,
        CASE WHEN observation.CountryIso = 'GB' THEN
            COALESCE(observation.StatKey,
                CASE WHEN observation.SourceId = N'codepoint-open'
                     AND observation.Admin2Code LIKE '[EWSN][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'
                     THEN observation.Admin2Code END)
        END AS AuthorityGss,
        CASE WHEN observation.SourceId = N'codepoint-open' THEN observation.Admin1Code END AS CountyGss,
        CASE WHEN PATINDEX('%[0-9]%', observation.PostalCodeNormalized) > 1
             THEN LEFT(observation.PostalCodeNormalized, PATINDEX('%[0-9]%', observation.PostalCodeNormalized) - 1)
        END AS PostcodeArea
    FROM geo.PostalCodeObservation AS observation
    WHERE observation.CountryIso IN ('GB','GG','JE','IM')
)
SELECT observation.ObservationId, observation.CountryIso, observation.PostalCode,
    observation.City AS SourceLocality, area.[Name] AS PostcodeAreaLabel,
    CASE WHEN observation.City IS NOT NULL THEN N'source-locality'
         WHEN area.[Name] IS NOT NULL THEN N'postcode-area-label (coarse)'
         ELSE N'unresolved' END AS CityMatchMethod,
    COALESCE(authority.IsoCode, countyCode.IsoCode, countyName.IsoCode) AS SpecificIsoCode,
    CASE WHEN authority.IsoCode IS NOT NULL THEN N'exact-authority-gss'
         WHEN countyCode.IsoCode IS NOT NULL THEN N'exact-county-gss'
         WHEN countyName.IsoCode IS NOT NULL THEN N'ISO-subdivision-county-name'
         ELSE N'national-subdivision-only' END AS IsoMatchMethod,
    COALESCE(authority.SourceUrl, countyCode.SourceUrl, countyName.SourceUrl) AS IsoSourceUrl,
    observation.AuthorityGss,
    town.Population AS WikipediaPopulation, town.PopulationYear, town.PopulationGeography,
    town.SourceUrl AS PopulationSourceUrl,
    CASE WHEN town.Population IS NOT NULL AND town.GssCode IS NOT NULL THEN N'exact-locality-name-and-gss'
         WHEN town.Population IS NOT NULL THEN N'exact-unambiguous-locality-name-and-nation'
    END AS PopulationMatchMethod,
    area.SourceUrl AS PostcodeAreaSourceUrl,
    observation.SourceId, observation.SourceUrl
FROM native AS observation
LEFT JOIN geo.GbLicensedLocalityScope AS scope
    ON scope.SourceId = observation.SourceId AND scope.CountryIso = observation.CountryIso
   AND scope.City = observation.City AND scope.NationIso = COALESCE(observation.StateIso, N'')
LEFT JOIN geo.GbWikipediaPostcodeArea AS area
    ON area.CountryIso = observation.CountryIso AND area.Area = observation.PostcodeArea
OUTER APPLY
(
    SELECT TOP (1) place.IsoCode, place.SourceUrl
    FROM stats.GbWikipediaPlace AS place
    WHERE observation.CountryIso = 'GB' AND place.CountryIso = 'GB'
      AND place.GssCode = observation.AuthorityGss AND place.IsoCode IS NOT NULL
      AND NOT EXISTS
          (SELECT 1 FROM stats.GbWikipediaPlace AS conflict
           WHERE conflict.CountryIso = place.CountryIso AND conflict.GssCode = place.GssCode
             AND conflict.IsoCode <> place.IsoCode
             AND conflict.IsIsoSubdivision >= place.IsIsoSubdivision)
    ORDER BY place.IsIsoSubdivision DESC, place.SourceUrl
) AS authority
OUTER APPLY
(
    SELECT TOP (1) place.IsoCode, place.SourceUrl
    FROM stats.GbWikipediaPlace AS place
    WHERE observation.CountryIso = 'GB' AND place.CountryIso = 'GB'
      AND place.GssCode = observation.CountyGss AND place.IsIsoSubdivision = 1
      AND place.IsoCode IS NOT NULL
    ORDER BY place.SourceUrl
) AS countyCode
OUTER APPLY
(
    SELECT TOP (1) place.IsoCode, place.SourceUrl
    FROM stats.GbWikipediaPlace AS place
    WHERE observation.CountryIso = 'GB' AND place.CountryIso = 'GB'
      AND place.[Name] = observation.Admin2Name AND place.NationIso = observation.StateIso
      AND place.IsIsoSubdivision = 1 AND place.IsoCode IS NOT NULL
    ORDER BY place.SourceUrl
) AS countyName
OUTER APPLY
(
    -- Population belongs to the linked locality/authority, never to the postcode area.
    SELECT TOP (1) place.Population, place.PopulationYear,
        place.PopulationGeography, place.SourceUrl, place.GssCode
    FROM stats.GbWikipediaPlace AS place
    WHERE place.CountryIso = observation.CountryIso
      AND (place.[Name] = observation.City OR place.ArticleTitle = observation.City)
      AND place.IsTownReference = 1 AND place.PopulationYear IS NOT NULL
      AND place.Population IS NOT NULL
      AND (place.NationIso IS NULL OR place.NationIso = observation.StateIso)
      AND (place.GssCode = observation.AuthorityGss
           OR (place.GssCode IS NULL AND scope.AuthorityCount = 1
               AND (place.NationIso = observation.StateIso OR observation.CountryIso <> 'GB')))
    ORDER BY CASE WHEN place.GssCode = observation.AuthorityGss THEN 0 ELSE 1 END,
             place.PopulationYear DESC, place.SourceUrl
) AS town;
GO

IF OBJECT_ID(N'geo.vwPostalCode', N'V') IS NULL
    EXEC(N'CREATE VIEW geo.vwPostalCode AS SELECT 1 AS Placeholder;');
GO

ALTER VIEW geo.vwPostalCode
AS
WITH validPostalObservations AS
(
    SELECT observation.*
    FROM geo.PostalCodeObservation AS observation
    WHERE NOT EXISTS
    (
        SELECT 1 FROM geo.PostalObservationExclusion AS exclusion
        WHERE exclusion.SourceId = observation.SourceId
          AND exclusion.SourceRecordKey = observation.SourceRecordKey
    )
),
postalKeys AS
(
    -- Normalize Luxembourg's optional source country prefix into its four-digit key.
    SELECT CountryIso,
        CASE WHEN CountryIso = N'LU'
                  AND PostalCodeNormalized LIKE N'L[0-9][0-9][0-9][0-9]'
             THEN SUBSTRING(PostalCodeNormalized, 2, 4)
             ELSE PostalCodeNormalized
        END AS PostalCodeNormalized
    FROM validPostalObservations
    WHERE
        (CountryIso NOT IN
            (N'FR', N'MC', N'GP', N'MQ', N'GF', N'RE', N'PM',
             N'YT', N'BL', N'MF', N'WF', N'PF', N'NC')
         OR PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9][0-9]')
      AND (CountryIso <> N'CA' OR PostalCodeNormalized LIKE
           N'[ABCEGHJKLMNPRSTVXY][0-9][ABCEGHJKLMNPRSTVWXYZ][0-9][ABCEGHJKLMNPRSTVWXYZ][0-9]')
      AND (CountryIso <> N'LU' OR
           PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9]'
           OR PostalCodeNormalized LIKE N'L[0-9][0-9][0-9][0-9]')
      AND (CountryIso <> N'MD' OR
           PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9]'
           OR PostalCodeNormalized LIKE N'MD[0-9][0-9][0-9][0-9]')
      AND (CountryIso <> N'NL' OR
           PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9]'
           OR PostalCodeNormalized LIKE
              N'[0-9][0-9][0-9][0-9][A-Z][A-Z]')
     AND (CountryIso NOT IN (N'DK', N'NO') OR PostalCodeNormalized LIKE
           N'[0-9][0-9][0-9][0-9]')
     AND (CountryIso NOT IN (N'AL', N'AM') OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE
           N'[0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'MA' OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE
           N'[0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'AD' OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE
           N'AD[0-9][0-9][0-9]')
     AND (CountryIso <> N'EC' OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE
           N'[0-9][0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'MM'
          OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE N'[0-9][0-9][0-9][0-9][0-9]'
          OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE N'[0-9][0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso NOT IN (N'BG', N'ZA', N'CH', N'AU', N'HU', N'ET', N'CV')
          OR PostalCodeNormalized LIKE
          N'[0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'MG' OR PostalCodeNormalized LIKE
          N'[0-9][0-9][0-9]')
     AND (CountryIso <> N'PT' OR PostalCodeNormalized LIKE
          N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'JP' OR PostalCodeNormalized LIKE
          N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'SG' OR PostalCodeNormalized LIKE
          N'[0-9][0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso NOT IN
          (N'RO', N'IN', N'RU', N'CO', N'BY', N'CN', N'KZ', N'PY')
          OR PostalCodeNormalized LIKE
          N'[0-9][0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso NOT IN
          (N'KR', N'MX', N'PL', N'SE', N'ID', N'EE',
           N'IT', N'SK', N'TR', N'MY', N'FI', N'DZ', N'BT')
          OR PostalCodeNormalized LIKE
          N'[0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'ID' OR PostalCodeNormalized LIKE
          N'[1-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'NG'
          OR PostalCodeNormalized LIKE N'[1-9][0-9][0-9][0-9][0-9][0-9]'
          OR PostalCodeNormalized COLLATE Latin1_General_100_BIN2 LIKE
             N'[A-Z][A-Z][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9][A-Z0-9]')
     AND (CountryIso NOT IN (N'UA', N'ES', N'DE')
          OR PostalCodeNormalized LIKE
          N'[0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'BR' OR PostalCodeNormalized LIKE
          N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'US' OR
          PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9][0-9]'
          OR PostalCodeNormalized LIKE
          N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]')
     AND (CountryIso <> N'AR' OR
          PostalCodeNormalized LIKE N'[0-9][0-9][0-9][0-9]'
          OR PostalCodeNormalized LIKE N'[A-Z][0-9][0-9][0-9][0-9]'
          OR PostalCodeNormalized LIKE
          N'[A-Z][0-9][0-9][0-9][0-9][A-Z][A-Z][A-Z]')
    GROUP BY CountryIso,
        CASE WHEN CountryIso = N'LU'
                  AND PostalCodeNormalized LIKE N'L[0-9][0-9][0-9][0-9]'
             THEN SUBSTRING(PostalCodeNormalized, 2, 4)
             ELSE PostalCodeNormalized
        END
),
observations AS
(
    SELECT
        observation.ObservationId,
        -- Expose the key's country so filters apply before the TOP (1) winner lookup.
        postalKey.CountryIso,
        observation.StateIso,
        observation.Admin2Code,
        observation.PostalCode,
        observation.PostalCodeNormalized,
        observation.City,
        observation.SuburbOrAddress,
        observation.Latitude,
        observation.Longitude,
        observation.Hasc,
        observation.HascRegionName,
        observation.StatKey,
        observation.Population,
        observation.TimeZone,
        observation.CountryCallingCode,
        observation.AreaCode,
        observation.CoordinateAccuracy,
        observation.CoordinateSource,
        observation.CoordinateAddressCount,
        observation.SourceId,
        observation.SourceUrl,
        observation.RetrievedAtUtc,
        CASE WHEN observation.SourceId LIKE N'geonames-gb-licensed-%' THEN 1 ELSE 0 END AS IsLicensedGb
    FROM postalKeys AS postalKey
    -- Resolve each postcode once before fetching the winning observation.
    CROSS APPLY
    (
        SELECT TOP (1) alternative.ObservationId
        FROM validPostalObservations AS alternative
        INNER JOIN ingest.DataSource AS source ON source.SourceId = alternative.SourceId
        OUTER APPLY
        (
            SELECT TOP (1) c.MatchScore
            FROM geo.PostalCityCandidate AS c
            WHERE c.ObservationId = alternative.ObservationId
            ORDER BY c.IsPrimary DESC, c.CandidateRank ASC
        ) AS candidate
        WHERE alternative.CountryIso = postalKey.CountryIso
          AND (alternative.PostalCodeNormalized = postalKey.PostalCodeNormalized
               OR (postalKey.CountryIso = N'LU'
                   AND alternative.PostalCodeNormalized =
                       CONCAT(N'L', postalKey.PostalCodeNormalized)))
          AND source.IsActive = 1
        ORDER BY source.Priority ASC,
                 COALESCE(candidate.MatchScore, -1) DESC,
                 alternative.CoordinateAddressCount DESC,
                 alternative.RetrievedAtUtc DESC,
                 alternative.City ASC,
                 alternative.ObservationId ASC
    ) AS winner
    INNER JOIN validPostalObservations AS observation
        ON observation.ObservationId = winner.ObservationId
)
SELECT
    observation.ObservationId,
    observation.CountryIso,
    CASE WHEN city.SuppressState = N'true' THEN NULL
        WHEN city.ReviewedStateIso IS NOT NULL THEN city.ReviewedStateIso
        WHEN observation.CountryIso = 'AR' THEN
            COALESCE(ignState.StateIso, resolution.StateIso, postalState.StateIso, observation.StateIso)
        WHEN observation.CountryIso = 'FR' THEN
        CAST(CASE
            WHEN LEFT(observation.PostalCodeNormalized, 2) = N'20'
                 AND COALESCE(city.Admin2Code, observation.Admin2Code) IN (N'2A', N'2B')
                THEN CONCAT(N'FR-', COALESCE(city.Admin2Code, observation.Admin2Code))
            WHEN LEFT(observation.PostalCodeNormalized, 3) IN (N'971', N'972', N'973', N'974', N'976')
                THEN CONCAT(N'FR-', LEFT(observation.PostalCodeNormalized, 3))
            WHEN LEFT(observation.PostalCodeNormalized, 3) = N'975' THEN N'FR-PM'
            WHEN LEFT(observation.PostalCodeNormalized, 3) = N'977' THEN N'FR-BL'
            WHEN LEFT(observation.PostalCodeNormalized, 3) = N'978' THEN N'FR-MF'
            WHEN LEFT(observation.PostalCodeNormalized, 3) = N'984' THEN N'FR-TF'
            WHEN LEFT(observation.PostalCodeNormalized, 3) = N'986' THEN N'FR-WF'
            WHEN LEFT(observation.PostalCodeNormalized, 3) = N'987' THEN N'FR-PF'
            WHEN LEFT(observation.PostalCodeNormalized, 3) = N'988' THEN N'FR-NC'
            WHEN LEFT(observation.PostalCodeNormalized, 3) = N'989' THEN N'FR-CP'
            WHEN LEFT(observation.PostalCodeNormalized, 2) LIKE N'[0-9][0-9]'
                 AND LEFT(observation.PostalCodeNormalized, 2) BETWEEN N'01' AND N'95'
                 AND LEFT(observation.PostalCodeNormalized, 2) <> N'20'
                THEN CONCAT(N'FR-', LEFT(observation.PostalCodeNormalized, 2))
        END AS nvarchar(20))
        WHEN observation.CountryIso = 'DE' THEN
            CASE WHEN observation.PostalCodeNormalized = N'87491' THEN N'DE-BY'
                 WHEN observation.StateIso IS NULL THEN NULL
                 WHEN observation.StateIso LIKE N'DE-%' THEN observation.StateIso
                 ELSE CONCAT(N'DE-', observation.StateIso)
            END
        ELSE COALESCE(gb.SpecificIsoCode, ieCounty.CountyIso,
            resolution.StateIso, postalState.StateIso, observation.StateIso)
    END AS StateIso,
    CAST(CASE WHEN observation.CountryIso = N'LU'
              THEN CASE WHEN LEFT(observation.PostalCodeNormalized, 1) = N'L'
                        THEN SUBSTRING(observation.PostalCodeNormalized, 2, 4)
                        ELSE observation.PostalCodeNormalized
                   END
              ELSE observation.PostalCode
         END AS nvarchar(40)) AS PostalCode,
    CASE
        WHEN city.MatchMethod = N'reviewed-entity-locality' THEN city.City
        WHEN observation.CountryIso = N'PT'
         AND NULLIF(LTRIM(RTRIM(observation.City)), N'') IS NOT NULL
        THEN observation.City
        WHEN observation.CountryIso IN
            (N'FR', N'MC', N'GP', N'MQ', N'GF', N'RE', N'PM',
             N'YT', N'BL', N'MF', N'WF', N'PF', N'NC')
         AND observation.City LIKE N'%CEDEX%'
        THEN observation.City
        ELSE COALESCE(enclave.City, postalNet.City, plz.City, royalMail.City, doogalCity.City,
            city.City, resolution.City, postalCity.City, observation.City, gb.PostcodeAreaLabel)
    END AS City,
    COALESCE(royalMail.SuburbOrAddress, observation.SuburbOrAddress, doogal.Road,
        CASE WHEN city.MatchMethod = N'reviewed-entity-locality'
                  AND COALESCE(city.SuppressSourceCityAsAddress, N'false') <> N'true'
                  AND observation.City <> city.City
             THEN observation.City END) AS [Suburb/Address],
    COALESCE(resolution.Latitude, postalCoordinates.Latitude, observation.Latitude) AS Latitude,
    COALESCE(resolution.Longitude, postalCoordinates.Longitude, observation.Longitude) AS Longitude,
    observation.Hasc,
    observation.HascRegionName,
    CASE WHEN city.MatchMethod = N'reviewed-entity-locality' THEN city.StatKey
         ELSE COALESCE(ukStat.StatKey, doogal.StatKey, city.StatKey, observation.StatKey, gb.AuthorityGss) END AS StatKey,
    CASE WHEN city.UseObservationPopulation = N'true' THEN observation.Population
         WHEN city.MatchMethod = N'reviewed-entity-locality' THEN city.Population
         ELSE COALESCE(enclave.Population, city.Population, observation.Population, gb.WikipediaPopulation,
             postalNet.Residents, postalNet.DistrictPopulation, doogal.Population) END AS Population,
    CASE WHEN city.UseObservationPopulation = N'true' THEN NULL
         WHEN city.MatchMethod = N'reviewed-entity-locality' THEN city.PopulationYear
         WHEN enclave.Population IS NOT NULL THEN enclave.PopulationYear
         WHEN city.Population IS NULL AND observation.Population IS NULL
              AND gb.WikipediaPopulation IS NULL
              AND COALESCE(postalNet.Residents, postalNet.DistrictPopulation) IS NOT NULL
         THEN postalNet.PopulationYear
         WHEN city.Population IS NULL AND observation.Population IS NULL
              AND gb.WikipediaPopulation IS NULL
              AND postalNet.Residents IS NULL AND postalNet.DistrictPopulation IS NULL
              AND doogal.Population IS NOT NULL THEN 2011
         WHEN city.Population IS NULL AND observation.Population IS NULL
         THEN COALESCE(city.PopulationYear, gb.PopulationYear)
         ELSE city.PopulationYear END AS PopulationYear,
    CASE WHEN city.UseObservationPopulation = N'true' THEN N'reviewed locality (source observation)'
         WHEN city.MatchMethod = N'reviewed-entity-locality' THEN city.PopulationGeography
         WHEN enclave.Population IS NOT NULL THEN enclave.PopulationGeography
         WHEN city.Population IS NULL AND observation.Population IS NULL
              AND gb.WikipediaPopulation IS NULL
              AND COALESCE(postalNet.Residents, postalNet.DistrictPopulation) IS NOT NULL
         THEN postalNet.PopulationGeography
         WHEN city.Population IS NULL AND observation.Population IS NULL
              AND gb.WikipediaPopulation IS NULL
              AND postalNet.Residents IS NULL AND postalNet.DistrictPopulation IS NULL
              AND doogal.Population IS NOT NULL THEN N'postcode (2011 census)'
         WHEN city.Population IS NULL AND observation.Population IS NULL
         THEN COALESCE(city.PopulationGeography, gb.PopulationGeography)
         ELSE city.PopulationGeography END AS PopulationGeography,
    observation.TimeZone,
    CASE
        WHEN city.MatchMethod = N'reviewed-entity-locality' THEN city.City
        WHEN observation.CountryIso = N'PT'
         AND NULLIF(LTRIM(RTRIM(observation.City)), N'') IS NOT NULL
        THEN observation.City
        WHEN observation.CountryIso IN
            (N'FR', N'MC', N'GP', N'MQ', N'GF', N'RE', N'PM',
             N'YT', N'BL', N'MF', N'WF', N'PF', N'NC')
         AND observation.City LIKE N'%CEDEX%'
        THEN observation.City
        ELSE COALESCE(enclave.City, postalNet.City, plz.City, royalMail.City, doogalCity.City,
            city.City, resolution.City, postalCity.City, observation.City, gb.PostcodeAreaLabel)
    END AS LeadingCity,
    followUp.FollowUpCities,
    COALESCE(enclave.CountryCallingCode, area.CountryCallingCode, observation.CountryCallingCode) AS CountryCallingCode,
    CASE
        WHEN enclave.CountryCallingCode IS NOT NULL
            THEN CONCAT(enclave.CountryCallingCode, ' ', enclave.AreaCode)
        WHEN COALESCE(area.CountryCallingCode, observation.CountryCallingCode) IS NOT NULL
             AND COALESCE(area.AreaCode, observation.AreaCode) IS NOT NULL
            THEN CONCAT(
                COALESCE(area.CountryCallingCode, observation.CountryCallingCode),
                ' ',
                COALESCE(area.AreaCode, observation.AreaCode))
        ELSE COALESCE(
            area.AreaCode,
            observation.AreaCode,
            observation.CountryCallingCode,
            area.CountryCallingCode)
    END AS InternationalAreaCode,
    COALESCE(enclave.AreaCode, area.AreaCode, observation.AreaCode) AS AreaCode,
    observation.CoordinateAccuracy,
    COALESCE(resolution.SourceId, postalCoordinates.CoordinateSource,
        observation.CoordinateSource) AS CoordinateSource,
    observation.CoordinateAddressCount,
    observation.SourceId,
    COALESCE(enclave.SourceUrl, postalNet.SourceUrl, plz.SourceUrl, royalMail.SourceUrl, doogalCity.SourceUrl, observation.SourceUrl) AS SourceUrl,
    COALESCE(enclave.RetrievedAtUtc, postalNet.RetrievedAtUtc, plz.RetrievedAtUtc, royalMail.RetrievedAtUtc, doogalCity.RetrievedAtUtc, observation.RetrievedAtUtc) AS RetrievedAtUtc,
    CASE WHEN city.MatchMethod = N'reviewed-entity-locality' THEN NULL
         WHEN doogal.StatKey IS NOT NULL
              AND (ukStat.StatKey IS NULL OR doogal.StatKey <> ukStat.StatKey)
         THEN doogal.StatKeyYear END AS StatKeyYear,
    CASE WHEN city.MatchMethod = N'reviewed-entity-locality' THEN city.SourceUrl
         WHEN ukStat.StatKey IS NOT NULL THEN ukStat.SourceUrl
         WHEN doogal.StatKey IS NOT NULL THEN snapshot.SourceUrl END AS StatKeySourceUrl,
    CASE WHEN royalMail.SuburbOrAddress IS NULL AND observation.SuburbOrAddress IS NULL AND doogal.Road IS NULL
              AND city.MatchMethod = N'reviewed-entity-locality'
              AND COALESCE(city.SuppressSourceCityAsAddress, N'false') <> N'true'
              AND observation.City <> city.City THEN observation.SourceUrl
         WHEN royalMail.SuburbOrAddress IS NULL AND observation.SuburbOrAddress IS NULL
              AND doogal.Road IS NOT NULL THEN snapshot.SourceUrl END AS AddressSourceUrl,
    CASE WHEN city.UseObservationPopulation = N'true' THEN observation.SourceUrl
         WHEN city.MatchMethod = N'reviewed-entity-locality' THEN city.SourceUrl
         WHEN enclave.Population IS NULL AND city.Population IS NULL AND observation.Population IS NULL
              AND gb.WikipediaPopulation IS NULL AND postalNet.Residents IS NULL
              AND postalNet.DistrictPopulation IS NULL AND doogal.Population IS NOT NULL
         THEN snapshot.SourceUrl END AS PopulationSourceUrl
FROM observations AS observation
OUTER APPLY
(
    SELECT TOP (1) candidate.City, candidate.StateIso,
        candidate.Latitude, candidate.Longitude, candidate.SourceId
    FROM geo.PostalCodeResolution AS candidate
    WHERE candidate.CountryIso = observation.CountryIso
      AND candidate.PostalCodeNormalized = observation.PostalCodeNormalized
      AND candidate.SourceId <> N'ign-ar-provincia'
      AND NOT EXISTS
      (
          SELECT 1
          FROM geo.PostalObservationExclusion AS exclusion
          INNER JOIN geo.PostalCodeObservation AS excludedObservation
              ON excludedObservation.SourceId = exclusion.SourceId
             AND excludedObservation.SourceRecordKey = exclusion.SourceRecordKey
          WHERE excludedObservation.CountryIso = candidate.CountryIso
            AND excludedObservation.PostalCodeNormalized = candidate.PostalCodeNormalized
            AND excludedObservation.SourceId = candidate.SourceId
            AND excludedObservation.SourceUrl = candidate.SourceUrl
      )
    ORDER BY candidate.PrecisionScore DESC,
             CASE candidate.Confidence
                 WHEN 'high' THEN 3 WHEN 'medium' THEN 2 WHEN 'low' THEN 1 ELSE 0
             END DESC,
             candidate.RetrievedAtUtc DESC,
             candidate.ResolutionId DESC
) AS resolution
OUTER APPLY
(
    SELECT TOP (1) boundary.StateIso
    FROM geo.PostalCodeResolution AS boundary
    INNER JOIN ingest.DataSource AS boundarySource
        ON boundarySource.SourceId = boundary.SourceId AND boundarySource.IsActive = 1
    WHERE observation.CountryIso = N'AR'
      AND boundary.CountryIso = observation.CountryIso
      AND boundary.PostalCodeNormalized = observation.PostalCodeNormalized
      AND boundary.SourceId = N'ign-ar-provincia'
      AND TRY_CONVERT(bigint, JSON_VALUE(boundary.Evidence, '$.observationId')) = observation.ObservationId
      AND TRY_CONVERT(decimal(9,6), JSON_VALUE(boundary.Evidence, '$.latitude')) = observation.Latitude
      AND TRY_CONVERT(decimal(9,6), JSON_VALUE(boundary.Evidence, '$.longitude')) = observation.Longitude
      AND NULLIF(LTRIM(RTRIM(boundary.StateIso)), N'') IS NOT NULL
    ORDER BY boundary.RetrievedAtUtc DESC
) AS ignState
OUTER APPLY
(
    SELECT TOP (1) alternative.City
    FROM validPostalObservations AS alternative
    INNER JOIN ingest.DataSource AS source ON source.SourceId = alternative.SourceId
    WHERE alternative.CountryIso = observation.CountryIso
      AND alternative.PostalCodeNormalized = observation.PostalCodeNormalized
      AND alternative.City IS NOT NULL
      AND source.IsActive = 1
    ORDER BY source.Priority ASC, alternative.RetrievedAtUtc DESC, alternative.ObservationId ASC
) AS postalCity
OUTER APPLY
(
    SELECT TOP (1) alternative.StateIso
    FROM validPostalObservations AS alternative
    INNER JOIN ingest.DataSource AS source ON source.SourceId = alternative.SourceId
    WHERE alternative.CountryIso = observation.CountryIso
      AND alternative.PostalCodeNormalized = observation.PostalCodeNormalized
      AND alternative.StateIso IS NOT NULL
      AND source.IsActive = 1
    ORDER BY source.Priority ASC, alternative.RetrievedAtUtc DESC, alternative.ObservationId ASC
) AS postalState
OUTER APPLY
(
    SELECT TOP (1) alternative.Latitude, alternative.Longitude, alternative.CoordinateSource
    FROM validPostalObservations AS alternative
    INNER JOIN ingest.DataSource AS source ON source.SourceId = alternative.SourceId
    WHERE alternative.CountryIso = observation.CountryIso
      AND alternative.PostalCodeNormalized = observation.PostalCodeNormalized
      AND alternative.Latitude IS NOT NULL
      AND alternative.Longitude IS NOT NULL
      AND source.IsActive = 1
    ORDER BY source.Priority ASC, alternative.RetrievedAtUtc DESC, alternative.ObservationId ASC
) AS postalCoordinates
LEFT JOIN geo.WikipediaEnclaveEnrichment AS enclave
    ON enclave.CountryIso = observation.CountryIso
   AND enclave.PostalCodeNormalized = observation.PostalCodeNormalized
LEFT JOIN geo.PostalCodesNetEnrichment AS postalNet
    ON postalNet.CountryIso = observation.CountryIso
   AND postalNet.PostalCodeNormalized = observation.PostalCodeNormalized
   AND postalNet.City IS NOT NULL
   AND (postalNet.Residents IS NOT NULL OR postalNet.DistrictPopulation IS NOT NULL)
LEFT JOIN geo.DoogalPostcodeEnrichment AS doogal
    ON observation.CountryIso = N'GB'
   AND doogal.PostalCodeNormalized = observation.PostalCodeNormalized
LEFT JOIN geo.DoogalPostcodeSnapshot AS snapshot
    ON observation.CountryIso = N'GB' AND snapshot.SnapshotId = 1
OUTER APPLY
(
    SELECT TOP (1) reference.StatKey, reference.SourceUrl
    FROM validPostalObservations AS reference
    WHERE reference.CountryIso = observation.CountryIso
      AND reference.PostalCodeNormalized = observation.PostalCodeNormalized
      AND reference.SourceId IN (N'doogal-postcodes', N'onspd-uk')
      AND reference.StatKey IS NOT NULL
    ORDER BY CASE reference.SourceId WHEN N'doogal-postcodes' THEN 0 ELSE 1 END,
             reference.RetrievedAtUtc DESC, reference.ObservationId DESC
) AS ukStat
LEFT JOIN geo.DoogalPostcodeCity AS doogalCity
    ON observation.CountryIso = N'GB'
   AND doogalCity.PostalCodeNormalized = observation.PostalCodeNormalized
   AND doogalCity.City IS NOT NULL
OUTER APPLY
(
    SELECT TOP (1) correction.City, correction.SuburbOrAddress,
        correction.SourceUrl, correction.RetrievedAtUtc
    FROM geo.RoyalMailPostcodeCity AS correction
    WHERE correction.CountryIso = observation.CountryIso
      AND correction.PostalCodeNormalized = observation.PostalCodeNormalized
      AND correction.City IS NOT NULL
      AND (observation.CountryIso <> N'GB'
           OR (correction.City NOT LIKE N'%,%' AND correction.City NOT LIKE N'%/%'
               AND LOWER(RTRIM(correction.City)) NOT LIKE N'% ward'))
) AS royalMail
OUTER APPLY
(
    SELECT TOP (1) reference.SpecificIsoCode, reference.PostcodeAreaLabel,
        reference.AuthorityGss, reference.WikipediaPopulation,
        reference.PopulationYear, reference.PopulationGeography
    FROM geo.vwGbLocalityEnrichment AS reference
    WHERE reference.ObservationId = observation.ObservationId
    ORDER BY reference.ObservationId
) AS gb
OUTER APPLY
(
    SELECT TOP (1) reference.CountyIso
    FROM geo.IrishWikipediaRoutingCounty AS reference
    WHERE observation.CountryIso = 'IE'
      AND reference.RoutingKey = observation.PostalCodeNormalized
      AND reference.Status IN (N'unique-above-90-percent', N'primary-place-county')
) AS ieCounty
OUTER APPLY
(
    SELECT
        TOP (1) COALESCE(CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
                              THEN JSON_VALUE(candidate.Evidence, '$.DisplayLocality') END,
                         place.[Name]) AS City,
        CASE WHEN place.StatisticalSystem = N'wikipedia-ie-town' THEN NULL ELSE place.StatKey END AS StatKey,
        candidate.MatchMethod,
        CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
             THEN JSON_VALUE(candidate.Evidence, '$.StateIso') END AS ReviewedStateIso,
        CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
             THEN JSON_VALUE(candidate.Evidence, '$.SuppressState') END AS SuppressState,
        CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
             THEN JSON_VALUE(candidate.Evidence, '$.UseObservationPopulation') END AS UseObservationPopulation,
        CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
             THEN JSON_VALUE(candidate.Evidence, '$.SuppressSourceCityAsAddress') END AS SuppressSourceCityAsAddress,
        place.Population,
        place.PopulationYear, place.PopulationGeography, place.Admin2Code, place.SourceUrl
    FROM geo.PostalCityCandidate AS candidate
    INNER JOIN stats.StatisticalPlace AS place
        ON place.StatisticalPlaceId = candidate.StatisticalPlaceId
    WHERE candidate.ObservationId = observation.ObservationId
      AND candidate.IsPrimary = 1
      AND observation.IsLicensedGb = 0
    ORDER BY CASE WHEN candidate.MatchMethod = N'reviewed-entity-locality'
                  THEN 0 ELSE 1 END,
             candidate.IsPrimary DESC, candidate.CandidateRank ASC
) AS city
OUTER APPLY
(
    SELECT
        STRING_AGG
        (
            CAST(CONCAT(candidate.[Name], N' (rank ', candidate.CandidateRank,
                 N', ', candidate.Confidence,
                 CASE WHEN candidate.Population IS NULL THEN N''
                      ELSE CONCAT(N', pop ', candidate.Population) END,
                 N')') AS nvarchar(max)),
            N' | '
        ) WITHIN GROUP (ORDER BY candidate.CandidateRank) AS FollowUpCities
    FROM
    (
        SELECT TOP (10)
            place.[Name], place.StatKey, place.Population, place.PopulationYear,
            place.PopulationGeography, candidate.CandidateRank, candidate.Confidence,
            ROW_NUMBER() OVER
            (
                ORDER BY candidate.IsPrimary DESC, candidate.CandidateRank ASC
            ) AS CityRank
        FROM geo.PostalCityCandidate AS candidate
        INNER JOIN stats.StatisticalPlace AS place
            ON place.StatisticalPlaceId = candidate.StatisticalPlaceId
        WHERE candidate.ObservationId = observation.ObservationId
          AND observation.IsLicensedGb = 0
        ORDER BY candidate.IsPrimary DESC, candidate.CandidateRank ASC
    ) AS candidate
    WHERE candidate.CityRank > 1 AND observation.IsLicensedGb = 0
) AS followUp
OUTER APPLY
(
    SELECT TOP (1) definition.AreaCode, definition.CountryCallingCode
    FROM telephony.PostalAreaCodeAssignment AS assignment
    INNER JOIN telephony.AreaCodeDefinition AS definition
        ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
    WHERE assignment.ObservationId = observation.ObservationId
    ORDER BY assignment.IsPrimary DESC,
             COALESCE(assignment.MatchScore, 0) DESC,
             assignment.CandidateRank ASC,
             CASE assignment.Confidence
                 WHEN 'high' THEN 3 WHEN 'medium' THEN 2 WHEN 'low' THEN 1 ELSE 0
             END DESC,
             definition.AreaCode
) AS area
LEFT JOIN geo.PlzPostleitzahlCity AS plz
    ON observation.CountryIso = 'DE'
   AND plz.CountryIso = observation.CountryIso
   AND plz.PostalCodeNormalized = observation.PostalCodeNormalized
   AND plz.City IS NOT NULL
   AND city.Population IS NULL AND observation.Population IS NULL
   AND gb.WikipediaPopulation IS NULL
   AND postalNet.Residents IS NULL AND postalNet.DistrictPopulation IS NULL;
