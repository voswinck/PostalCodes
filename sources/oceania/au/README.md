# Australia postal sources

## Navigation

- [Up: Oceania index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [AU.zip](https://download.geonames.org/export/zip/AU.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AU on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AU`
- **Taxonomy folder:** `oceania/au`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A (POA)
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
| geonames-au | GeoNames | https://download.geonames.org/export/zip/AU.zip | TSV zip | place;state;latlon | CC BY 4.0 | H |
| g-naf | Geoscape | https://data.gov.au/data/api/3/action/package_show?id=geocoded-national-address-file-g-naf | PSV zip | postcode;locality;state;address coordinates | CC BY 4.0 plus EULA | H |
| abs-poa | Australian Bureau of Statistics | https://www.abs.gov.au/statistics/standards/australian-statistical-geography-standard-asgs-edition-3/jul2021-jun2026/access-and-downloads/digital-boundary-files/POA_2021_AUST_GDA2020_SHP.zip | SHP | postcode area;centroid | CC BY 4.0 terms to verify | M |
| australianpostcodes | Matthew Proctor community mirror | https://raw.githubusercontent.com/matthewproctor/australianpostcodes/master/australian_postcodes.csv | CSV | postcode;locality;state;latlon | licence undeclared | M |
| auspost-paf | Australia Post | https://auspost.com.au/business/marketing-and-communications/access-data-and-insights/address-data/postcode-data | licensed | postcode;place;unit address | restricted | H |
| geonames-postal | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |

Candidates are cross-references, not blanket legal approval. Inactive countries remain record-only; do not ingest conflicting GeoNames rows without an explicit correction rule.

## Recommended starting point

Australia Post PAF is paid. Open fallback: ABS POA digital boundaries (`abs.gov.au`, HTTP 200); GN AU

## Licence and ingestion note

ABS data is CC BY 4.0, to confirm. POA is an approximation of postcodes

## Follow-up search

`ABS postal area POA digital boundary file`

## Country split baseline run

- Database: `PostalCodes_AU`
- GeoNames archive: 18566 records; 3170 unique postcodes; 18559 written; 0 rejected.
- Status: Ingested.
- Enrichment/result: GeoNames places skipped: archive absent or above 10,000-row sample threshold

## Current database snapshot

- Canonical observations: **18559**
- Unique postcodes: **3170**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **2673**
- Google exact-postcode resolutions: **209**
- Telephone-area assignments: **0**
- Persistence status: tested-implemented

## Implementation record

- Retrieval: Implemented and persisted through geonames-postal; the canonical country database contains the baseline observations shown above. - Parsing: Source adapters are registered and validated; canonical rows retain raw source provenance, normalization and country-specific field mappings. - Test fixture: Focused parser/adapter tests pass for the implemented source path; global catalog tests cover country structure and field policy. - Live sample test: 2026-12-17 persisted baseline: 18559 observations, 3170 unique postcodes; detail=0, Wikipedia/Wikidata=2673, Google=209, area-code assignments=0. - Blocked fields: Remaining NULL fields are source-specific gaps, not an indication that the country was skipped; they require a separately licensed/open telephone, population, address-detail or government source.

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.