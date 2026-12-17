# Liechtenstein postal sources

## Country navigation

- [Previous: Lebanon (LB)](../../../asia/lb/README.md)
- [Next: Sri Lanka (LK)](../../../asia/lk/README.md)


## Navigation

- [Up: Central Europe index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [LI.zip](https://download.geonames.org/export/zip/LI.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for LI on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `LI`
- **Taxonomy folder:** `europe/central/li`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| LI-SWISSTOPO | swisstopo file (FL rows) | same as CH-SWISSTOPO | CSV | place; coords | OGD | M |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |
| G4 | Eurostat GISCO LAU | https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Liechtensteinische Post; share Swiss data (`post.ch` PLZ)

## Licence and ingestion note

see CH

## Follow-up search

`Liechtenstein Postleitzahlen 9485`

## Current database snapshot

- Canonical observations: **40**
- Unique postcodes: **14**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **13**
- Wikidata observations: **14**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **27**
- Ranked leading-city candidates: **81**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,swisstopo-plz,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/LI.zip) / [gazetteer](https://download.geonames.org/export/dump/LI.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/LI/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country LI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country LI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries LI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries LI --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries LI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source swisstopo-plz --countries LI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\swisstopo-plz`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries LI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries LI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LI;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_LI`.

## Implementation record

- Retrieval: Persisted from eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,swisstopo-plz,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 40 observations and 14 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_LI].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| LI | LI-02 | 9485 | Nendeln | 47.200000 | 9.547222 | 3042052 | 1407 | +423 | 🟢 |
| LI | LI-10 | 94859498 | Triesenberg | 47.145000 | 9.553889 | 3042033 | 2643 |  | 🟢 |
| LI | LI-04 | 9486 | Schaan | 47.216667 | 9.566667 | LI_LI00001005 | 6056 | +423 | 🟢 |
| LI | LI-03 | 9487 | Bendern | 47.211111 | 9.507500 | 3042072 | 1664 | +423 | 🟢 |
| LI | LI-08 | 9488 | Schellenberg | 47.228330 | 9.539510 | 3042037 | 1091 | +423 | 🟢 |
| LI | LI-11 | 9490 | Vaduz | 47.140556 | 9.522222 | 3042030 | 5197 | +423 | 🟢 |
| LI | LI-06 | 9491 | Ruggell | 47.245020 | 9.533230 | 3042046 | 2295 | +423 | 🟢 |
| LI | LI-02 | 9492 | Eschen | 47.200000 | 9.516667 | 3042068 | 4459 | +423 | 🟢 |
| LI | LI-04 | 9493 | Mauren | 47.219722 | 9.542778 | 3042055 | 4404 | +423 | 🟢 |
| LI | LI-11 | 9494 | Schaan | 47.166667 | 9.516667 | 3042041 | 5998 | +423 | 🟢 |

## Country navigation

- [Previous: Lebanon (LB)](../../../asia/lb/README.md)
- [Next: Sri Lanka (LK)](../../../asia/lk/README.md)
