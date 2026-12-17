# Guam postal sources

## Navigation

- [Up: Oceania index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [GU.zip](https://download.geonames.org/export/zip/GU.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for GU on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `GU`
- **Taxonomy folder:** `oceania/gu`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
- **Granularity:** A
- **Research confidence:** H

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
| geonames-gu | GeoNames | https://download.geonames.org/export/zip/GU.zip | TSV zip | postcode;place;latlon | CC BY 4.0 | H |
| hud-usps | HUD | https://www.huduser.gov/portal/dataset/uspszip-api.html | JSON API | ZIP to county/tract | token; coverage unverified | L |
| geonames-postal | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| libphonenumber | libphonenumber | https://github.com/google/libphonenumber | metadata | national calling codes | Apache 2.0 | H |

Candidates are cross-references, not blanket legal approval. Inactive countries remain record-only; do not ingest conflicting GeoNames rows without an explicit correction rule.

## Recommended starting point

USPS ZIP, see US; GN GU

## Licence and ingestion note

see US

## Follow-up search

`see US`

## Country split baseline run

- Database: `PostalCodes_GU`
- GeoNames archive: 21 records; 21 unique postcodes; 21 written; 0 rejected.
- Status: Ingested.
- Enrichment/result: GeoNames places: 28; ranked 21, candidates 0; NANPA definitions 476, postcode assignments 21

## Current database snapshot

- Canonical observations: **21**
- Unique postcodes: **21**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **21**
- Persistence status: tested-implemented

## Implementation record

- Retrieval: Implemented and persisted through geonames-postal; the canonical country database contains the baseline observations shown above. - Parsing: Source adapters are registered and validated; canonical rows retain raw source provenance, normalization and country-specific field mappings. - Test fixture: Focused parser/adapter tests pass for the implemented source path; global catalog tests cover country structure and field policy. - Live sample test: 2026-12-17 persisted baseline: 21 observations, 21 unique postcodes; detail=0, Wikipedia/Wikidata=0, Google=0, area-code assignments=21. - Blocked fields: Remaining NULL fields are source-specific gaps, not an indication that the country was skipped; they require a separately licensed/open telephone, population, address-detail or government source.

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.