# Singapore postal sources

## Navigation

- [Up: Asia index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [SG.zip](https://download.geonames.org/export/zip/SG.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for SG on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `SG`
- **Taxonomy folder:** `asia/sg`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U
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
| GN-ZIP | GeoNames SG | https://download.geonames.org/export/zip/SG.zip | tsv | postcode;street;lat;lon | CC BY 4.0 | M |
| ONEMAP | OneMap search API | https://www.onemap.gov.sg/apidocs/ | json API | SEARCHVAL;POSTAL;LATITUDE;LONGITUDE | SG Open Data Licence (unverified) | M |
| GN-DUMP | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TXT zip | place; admin; latlon; population | CC BY 4.0 | H |
| WIKIDATA-ISO | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO 3166-2; area code; population | CC0 | M |
| LIBPHONENUMBER | libphonenumber | https://github.com/google/libphonenumber/tree/master/resources/geocoding | metadata | prefix to place | Apache 2.0 | M |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Singapore Post (`singpost.com`); data.gov.sg / OneMap; GN SG

## Licence and ingestion note

data.gov.sg Singapore Open Data Licence, verify; `mti.gov.sg` returned 200

## Follow-up search

`OneMap SG postal code open data`

## Country split baseline run

- Database: `PostalCodes_SG`
- GeoNames archive: 121154 records; 0 unique postcodes; 0 written; 0 rejected.
- Status: OverLimit.
- Enrichment/result: Above 50.000-row full-ingestion threshold.

## Current database snapshot

- Canonical observations: **121154**
- Unique postcodes: **121135**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Google exact-postcode resolutions: **17**
- Telephone-area assignments: **0**
- Persistence status: tested-implemented

## Implementation record

- Retrieval: Implemented through geonames-postal; remote archive fetched successfully
- Parsing: Implemented by GeoNamesPostalAdapter`n- Test fixture: Existing adapter unit tests plus live country archive probe
- Live sample test: 2026-12-16, 10000 records (bounded 10,000-row sample), 9995 unique postcodes, 0 invalid; 100% city, 100% coordinates; StateIso provider value coverage 0/10.000 (0,00%); 0% area code, 0% population
- Blocked fields: Telephone area code and population require independent sources; provider subdivision must be cross-walked to ISO 3166-2

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.