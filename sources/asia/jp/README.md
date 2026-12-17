# Japan postal sources

## Navigation

- [Up: Asia index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [JP.zip](https://download.geonames.org/export/zip/JP.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for JP on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `JP`
- **Taxonomy folder:** `asia/jp`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U, S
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
| JPOST-UTF8 | Japan Post ken_all UTF-8 | https://www.post.japanpost.jp/service/search/zipcode/download/utf/zip/utf_ken_all.zip | csv zip | jis_code;old_zip;zip7;kana;kanji pref/city/town;flags | free download; no explicit licence seen | H |
| JPOST-ROMAN | Japan Post roman | https://www.post.japanpost.jp/service/search/zipcode/download/roman/KEN_ALL_ROME.zip | csv zip | zip;roman pref/city/town | as above | H |
| JPOST-JIGYOSYO | Japan Post business codes | https://www.post.japanpost.jp/service/search/zipcode/download/jigyosyo/index-zip.html | csv zip | business zip | as above | H |
| JPOST-API | Postal code and digital address API | https://www.post.japanpost.jp/service/search/zipcode/download/ | json API | zip;kanji;kana;roman | free; registration | M |
| GN-ZIP | GeoNames JP | https://download.geonames.org/export/zip/JP.zip | tsv | zip;place;lat;lon | CC BY 4.0 | M |
| GN-DUMP | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TXT zip | place; admin; latlon; population | CC BY 4.0 | H |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Japan Post `https://www.post.japanpost.jp/zipcode/download.html` (HTTP 200); GN JP

## Licence and ingestion note

Free CSV, Japan Post terms say free use; verify

## Follow-up search

`郵便番号データダウンロード æ—¥æœ¬éƒµä¾¿`

## Country split baseline run

- Database: `PostalCodes_JP`
- GeoNames archive: 146883 records; 0 unique postcodes; 0 written; 0 rejected.
- Status: OverLimit.
- Enrichment/result: Above 50.000-row full-ingestion threshold.

## Current database snapshot

- Canonical observations: **271033**
- Unique postcodes: **143012**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Google exact-postcode resolutions: **248**
- Telephone-area assignments: **0**
- Persistence status: tested-implemented

## Implementation record

- Retrieval: Implemented and persisted through japan-post; the canonical country database contains the baseline observations shown above. - Parsing: Source adapters are registered and validated; canonical rows retain raw source provenance, normalization and country-specific field mappings. - Test fixture: Focused parser/adapter tests pass for the implemented source path; global catalog tests cover country structure and field policy. - Live sample test: 2026-12-17 persisted baseline: 271033 observations, 143012 unique postcodes; detail=0, Wikipedia/Wikidata=0, Google=248, area-code assignments=0. - Blocked fields: Remaining NULL fields are source-specific gaps, not an indication that the country was skipped; they require a separately licensed/open telephone, population, address-detail or government source.

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.