# India postal sources

## Navigation

- [Up: Asia index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [IN.zip](https://download.geonames.org/export/zip/IN.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for IN on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `IN`
- **Taxonomy folder:** `asia/in`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S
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
| GN-ZIP | GeoNames IN | https://download.geonames.org/export/zip/IN.zip | tsv | pincode;office;state;district;lat;lon | CC BY 4.0 | H |
| DATAGOVIN-AIPD | All India Pincode Directory (India Post) | https://data.gov.in/ | csv/json API | circlename;regionname;divisionname;officename;pincode;district;statename;latitude;longitude | GODL-India (unverified) | H |
| POSTALPINCODE | api.postalpincode.in | https://api.postalpincode.in/pincode/110001 | json | Name;Circle;District;Division;Region;State;Pincode | unclear | L |
| GN-DUMP | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TXT zip | place; admin; latlon; population | CC BY 4.0 | H |
| WIKIDATA-ISO | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO 3166-2; area code; population | CC0 | M |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

India Post PIN directory on `data.gov.in` (All India Pincode Directory); GN IN

## Licence and ingestion note

OGD India licence (GODL-India), to confirm

## Follow-up search

`data.gov.in all India pincode directory`

## Country split baseline run

- Database: `PostalCodes_IN`
- GeoNames archive: 155570 records; 0 unique postcodes; 0 written; 0 rejected.
- Status: OverLimit.
- Enrichment/result: Above 50.000-row full-ingestion threshold.

## Current database snapshot

- Canonical observations: **155558**
- Unique postcodes: **19238**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Google exact-postcode resolutions: **240**
- Telephone-area assignments: **0**
- Persistence status: tested-implemented

## Implementation record

- Retrieval: Implemented and persisted through geonames-postal; the canonical country database contains the baseline observations shown above. - Parsing: Source adapters are registered and validated; canonical rows retain raw source provenance, normalization and country-specific field mappings. - Test fixture: Focused parser/adapter tests pass for the implemented source path; global catalog tests cover country structure and field policy. - Live sample test: 2026-12-17 persisted baseline: 155558 observations, 19238 unique postcodes; detail=0, Wikipedia/Wikidata=0, Google=240, area-code assignments=0. - Blocked fields: Remaining NULL fields are source-specific gaps, not an indication that the country was skipped; they require a separately licensed/open telephone, population, address-detail or government source.

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.