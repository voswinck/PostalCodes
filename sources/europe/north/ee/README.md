# Estonia postal sources

## Navigation

- [Up: North Europe index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| EE-ADS | Maa-amet ADS | https://xgis.maaamet.ee/adsavalik/ | CSV/API | place; coords; county | open | M |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |
| G4 | Eurostat GISCO LAU | https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Omniva/Eesti Post (`omniva.ee`) and Maa-amet ADS (`xgis.maaamet.ee`) address system

## Licence and ingestion note

Maa-amet data is open

## Follow-up search

`Maa-amet aadressiandmete süsteem sihtnumber`

## Country split baseline run

- Database: `PostalCodes_EE`
- GeoNames archive: 5398 records; 5293 unique postcodes; 5398 written; 0 rejected.
- Status: Ingested.
- Enrichment/result: GeoNames places skipped: archive absent or above 10,000-row sample threshold

## Current database snapshot

- Canonical observations: **5398**
- Unique postcodes: **5293**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **1814**
- Google exact-postcode resolutions: **59**
- Telephone-area assignments: **0**
- Persistence status: tested-implemented

## Implementation record

- Retrieval: Implemented and persisted through geonames-global-baseline; the canonical country database contains the baseline observations shown above. - Parsing: Source adapters are registered and validated; canonical rows retain raw source provenance, normalization and country-specific field mappings. - Test fixture: Focused parser/adapter tests pass for the implemented source path; global catalog tests cover country structure and field policy. - Live sample test: 2026-12-17 persisted baseline: 5398 observations, 5293 unique postcodes; detail=0, Wikipedia/Wikidata=1814, Google=59, area-code assignments=0. - Blocked fields: Remaining NULL fields are source-specific gaps, not an indication that the country was skipped; they require a separately licensed/open telephone, population, address-detail or government source.

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.