# Algeria postal sources

## Navigation

- [Up: Africa index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [DZ.zip](https://download.geonames.org/export/zip/DZ.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for DZ on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `DZ`
- **Taxonomy folder:** `africa/dz`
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
| GN-DZ | GeoNames | https://download.geonames.org/export/zip/DZ.zip | TSV | 15951 rows/3162 unique; admin1 wilaya 01-58 | CC BY 4.0 | medium |
| X-GNZ | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; admin; latlon | CC BY 4.0 | high |
| X-GNG | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TSV zip | place; latlon; population | CC BY 4.0 | high |
| X-WD | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | medium |
| X-OSM | OpenStreetMap | https://download.geofabrik.de/africa/ | PBF | addr:postcode; place; boundaries | ODbL | low |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

Algérie Poste; GN DZ

## Licence and ingestion note

GN CC BY

## Follow-up search

`Algérie Poste code postal liste`

## Country split baseline run

- Database: `PostalCodes_DZ`
- GeoNames archive: 15951 records; 3162 unique postcodes; 15951 written; 0 rejected.
- Status: Ingested.
- Enrichment/result: GeoNames places skipped: archive absent or above 10,000-row sample threshold

## Current database snapshot

- Canonical observations: **15951**
- Unique postcodes: **3162**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **347**
- Google exact-postcode resolutions: **13**
- Telephone-area assignments: **0**
- Persistence status: tested-implemented

## Implementation record

- Retrieval: Implemented and persisted through geonames-postal; the canonical country database contains the baseline observations shown above. - Parsing: Source adapters are registered and validated; canonical rows retain raw source provenance, normalization and country-specific field mappings. - Test fixture: Focused parser/adapter tests pass for the implemented source path; global catalog tests cover country structure and field policy. - Live sample test: 2026-12-17 persisted baseline: 15951 observations, 3162 unique postcodes; detail=0, Wikipedia/Wikidata=347, Google=13, area-code assignments=0. - Blocked fields: Remaining NULL fields are source-specific gaps, not an indication that the country was skipped; they require a separately licensed/open telephone, population, address-detail or government source.

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.