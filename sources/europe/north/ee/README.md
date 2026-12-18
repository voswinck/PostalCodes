# Estonia postal sources

## Country navigation

- [Previous: Ecuador (EC)](../../../americas/south/ec/README.md)
- [Next: Egypt (EG)](../../../africa/eg/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [EE.zip](https://download.geonames.org/export/zip/EE.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for EE on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `EE`
- **Taxonomy folder:** `europe/north/ee`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
- **Granularity:** U (ADS)
- **Research confidence:** M

## Resolution strategy

### Leading city/place name

Use an official delivery-place/locality source first. For multiple place names on one unique postcode, rank by exact postcode association, administrative identity, normalized-name evidence and spatial distance; use population only as the final disambiguator.

### Best-fit ISO-3166-2 StateIso

Map authoritative national subdivision/administrative codes to ISO 3166-2 through an explicit, versioned crosswalk. Never infer the ISO code from a postal prefix or provider subdivision label alone.

### Latitude and longitude

Prefer official postcode-unit centroids or delivery-point/area centroids. Retain coordinate accuracy, method, CRS and dataset version. Area centroids must not be presented as address points.

### Telephone area codes

Use authoritative geographic numbering-area boundaries or place-code directories. Store postcode-to-area assignments separately because postal and telephone geographies can overlap.

### Population and ambiguous place names

Population is not mandatory for normal postcode fields. Use it only when the same unique postcode has more than one plausible place name, and keep population geography and reference year. A city population is not a postcode population.

## Verified source candidates

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  EE-ADS | [Maa-amet ADS](https://xgis.maaamet.ee/adsavalik/) | CSV/API | place; coords; county | open | M  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |
|  G4 | [Eurostat GISCO LAU](https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units) | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Omniva/Eesti Post (`omniva.ee`) and Maa-amet ADS (`xgis.maaamet.ee`) address system

## Licence and ingestion note

Maa-amet data is open

## Follow-up search

`Maa-amet aadressiandmete süsteem sihtnumber`

## Current database snapshot

- Postal-code source observations: **7317**
- Unique observed postal-code keys: **5398**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **1814**
- Wikidata observations: **1919**
- Google exact-postcode resolutions: **59**
- Telephone-area assignments: **0**
- Statistical/reference places: **1197**
- Ranked leading-city candidates: **43391**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/EE.zip) / [gazetteer](https://download.geonames.org/export/dump/EE.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/EE/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Current postal-code format validation

- The retained normalized format is **five numeric digits** ([format reference](https://en.wikipedia.org/wiki/List_of_postal_codes)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### County code crosswalk

- The reviewed [geoBoundaries Estonia ADM1 dataset](https://www.geoboundaries.org/api/current/gbOpen/EST/ADM1/) `EST-ADM1-21999144` uses eleven former county codes. [ISO 3166-2:EE](https://en.wikipedia.org/wiki/ISO_3166-2:EE) records their replacement in 2020. The importer maps only the reviewed feature IDs, original codes and names.
- [reviewed-boundary-state.sql](reviewed-boundary-state.sql) corrects the precisely identified local 17 December 2026 boundary run and retains its former codes as resolution evidence. The reviewed simplified geometry SHA-256 is `3BF43DE1D0694AE3E58682135489F732924F71572EC84D0A0D2D27CA9F0D45D3`; the code crosswalk does not revalidate the underlying point-in-polygon association.
- The local transaction compared all 5,380 canonical rows and changed only the county code on 3,640 rows; 3,652 boundary-source resolutions were crosswalked. Valid municipality codes and other fields were unchanged.
- Run `sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_EE -E -C -b -i sources\europe\north\ee\reviewed-boundary-state.sql` from the repository root; the script rejects a different source run or row count.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country EE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country EE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries EE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries EE --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries EE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries EE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries EE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EE;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_EE`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 7317 observations and 5398 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_EE].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| EE | EE-37 | 10001 | Lasnamäe | 59.430000 | 24.794500 | 590775 | 115008 | +372 | 🟢 |
| EE | EE-37 | 10111 | Põhja-Tallinn | 59.444535 | 24.759534 | 8435741 | 63240 |  | 🟢 |
| EE | EE-37 | 10112 | Lasnamäe | 59.410476 | 24.802532 | 590775 | 115008 | +372 | 🟢 |
| EE | EE-37 | 10113 | Kesklinn | 59.429800 | 24.767500 | 795155 | 67766 | +372 | 🟢 |
| EE | EE-37 | 10114 | Kesklinn | 59.430800 | 24.754500 | 795155 | 67766 | +372 | 🟢 |
| EE | EE-37 | 10115 | Lasnamäe | 59.429449 | 24.780940 | 590775 | 115008 |  | 🟢 |
| EE | EE-37 | 10116 | Kesklinn | 59.430500 | 24.750100 | 795155 | 67766 | +372 | 🟢 |
| EE | EE-37 | 10117 | Kesklinn | 59.436300 | 24.760500 | 795155 | 67766 | +372 | 🟢 |
| EE | EE-37 | 10118 | Kesklinn | 59.428600 | 24.750300 | 795155 | 67766 | +372 | 🟢 |
| EE | EE-37 | 10119 | Kesklinn | 59.430400 | 24.742800 | 795155 | 67766 | +372 | 🟢 |

## Country navigation

- [Previous: Ecuador (EC)](../../../americas/south/ec/README.md)
- [Next: Egypt (EG)](../../../africa/eg/README.md)
