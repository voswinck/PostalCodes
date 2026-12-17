# United States postal sources

## Navigation

- [Up: North Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [US.zip](https://download.geonames.org/export/zip/US.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify free archive:** [country download portal](https://www.geoapify.com/data-share/postcodes/) — currently listed for this country; source-specific licence and attribution apply. See the [Geoapify source note](../../../international/geoapify-postal-codes.md).
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `US`
- **Taxonomy folder:** `americas/north/us`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `O`
- **Granularity:** A (ZCTA), U (paid)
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
| census-zcta-gaz | US Census Bureau | https://www2.census.gov/geo/docs/maps-data/data/gazetteer/2025_Gazetteer/2025_Gaz_zcta_national.zip | pipe-txt-zip | P:-; S:-; L:Y; T:-; N:- | public domain | H |
| census-zcta-place-rel | US Census Bureau | https://www2.census.gov/geo/docs/maps-data/data/rel2020/zcta520/tab20_zcta520_place20_natl.txt | pipe-txt | P:Y; S:d; L:-; T:-; N:- | public domain | H |
| acs-api | US Census Bureau | https://api.census.gov/data/2023/acs/acs5?get=B01003_001E&for=zip%20code%20tabulation%20area:* | json | P:-; S:-; L:-; T:-; N:Y | public domain | M |
| hud-usps-crosswalk | HUD | https://www.huduser.gov/hudapi/public/usps | json-api | P:Y; S:Y; L:-; T:-; N:- | HUD terms (check) | M |
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/US.zip | tab-txt-zip | P:Y; S:Y; L:Y; T:-; N:- | CC BY 4.0 | H |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

USPS ZIP (no free full dataset); Census ZCTA boundaries (`census.gov`, HTTP 200); HUD USPS crosswalk; GN US

## Licence and ingestion note

Census data is public domain; USPS data is licensed

## Follow-up search

`Census ZCTA cartographic boundary files`

## GeoNames fallback validation

2026-12-16 live probe: 10,000 records, 10,000 unique postcodes, 0 invalid, 100% city, ISO StateIso, and coordinates. Scope: bounded 10,000-row sample. No telephone area-code or population data are present.

## Country split baseline run

- Database: `PostalCodes_US`
- GeoNames archive: 41490 records; 41488 unique postcodes; 41490 written; 0 rejected.
- Status: Ingested.
- Enrichment/result: GeoNames source plus official US Census ZCTA 2025: 33,653 rows, 0 rejected; population remains place-bound/tie-break only.

## Current database snapshot

- Canonical observations: **75143**
- Unique postcodes: **41499**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Google exact-postcode resolutions: **241**
- Telephone-area assignments: **0**
- Persistence status: tested-implemented

## Implementation record

- Retrieval: Implemented and persisted through census-zcta; the canonical country database contains the baseline observations shown above. - Parsing: Source adapters are registered and validated; canonical rows retain raw source provenance, normalization and country-specific field mappings. - Test fixture: Focused parser/adapter tests pass for the implemented source path; global catalog tests cover country structure and field policy. - Live sample test: 2026-12-17 persisted baseline: 75143 observations, 41499 unique postcodes; detail=0, Wikipedia/Wikidata=0, Google=241, area-code assignments=0. - Blocked fields: Remaining NULL fields are source-specific gaps, not an indication that the country was skipped; they require a separately licensed/open telephone, population, address-detail or government source.

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.