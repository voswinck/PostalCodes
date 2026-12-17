# Malawi postal sources

## Country navigation

- [Previous: Maldives (MV)](../../asia/mv/README.md)
- [Next: Mexico (MX)](../../americas/north/mx/README.md)


## Navigation

- [Up: Africa index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [MW.zip](https://download.geonames.org/export/zip/MW.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for MW on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `MW`
- **Taxonomy folder:** `africa/mw`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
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
| GN-MW | GeoNames | https://download.geonames.org/export/zip/MW.zip | TSV | 491 unique; admin1 C/N/S | CC BY 4.0 | medium |
| X-GNZ | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; admin; latlon | CC BY 4.0 | high |
| X-GNG | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TSV zip | place; latlon; population | CC BY 4.0 | high |
| X-WD | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | medium |
| X-OSM | OpenStreetMap | https://download.geofabrik.de/africa/ | PBF | addr:postcode; place; boundaries | ODbL | low |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

Malawi Post; GN MW

## Licence and ingestion note

GN CC BY

## Follow-up search

`Malawi Post postal codes`

## Current database snapshot

- Canonical observations: **494**
- Unique postcodes: **493**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **3**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **38**
- Ranked leading-city candidates: **3603**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/MW.zip) / [gazetteer](https://download.geonames.org/export/dump/MW.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/MW/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country MW --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MW;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country MW --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MW;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries MW --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries MW --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MW;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries MW --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MW;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries MW --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MW;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_MW`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-global-baseline,geonames-places,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 494 observations and 493 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_MW].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| MW | MW-N | 101100 | Chitipa | -9.927300 | 33.425400 | 235751 | 20011 | +265 | 🟢 |
| MW | MW-N | 101101 | Chitipa | -9.566700 | 33.083300 | 235751 | 20011 | +265 | 🟢 |
| MW | MW-N | 101102 | Chitipa | -9.927300 | 33.425400 | 235751 | 20011 | +265 | 🟢 |
| MW | MW-N | 101103 | Chitipa | -9.927300 | 33.425400 | 235751 | 20011 | +265 | 🟢 |
| MW | MW-N | 101104 | Chitipa | -9.927300 | 33.425400 | 235751 | 20011 | +265 | 🟢 |
| MW | MW-N | 101105 | Chitipa | -9.927300 | 33.425400 | 235751 | 20011 | +265 | 🟢 |
| MW | MW-N | 101106 | Chitipa | -10.112100 | 33.574200 | 235751 | 20011 | +265 | 🟢 |
| MW | MW-N | 101107 | Chitipa | -9.927300 | 33.425400 | 235751 | 20011 | +265 | 🟢 |
| MW | MW-N | 101108 | Chitipa | -10.334900 | 33.625700 | 235751 | 20011 | +265 | 🟢 |
| MW | MW-N | 101109 | Chitipa | -9.927300 | 33.425400 | 235751 | 20011 | +265 | 🟢 |

## Country navigation

- [Previous: Maldives (MV)](../../asia/mv/README.md)
- [Next: Mexico (MX)](../../americas/north/mx/README.md)
