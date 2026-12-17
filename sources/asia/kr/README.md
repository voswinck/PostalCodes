# South Korea postal sources

## Navigation

- [Up: Asia index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [KR.zip](https://download.geonames.org/export/zip/KR.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for KR on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `KR`
- **Taxonomy folder:** `asia/kr`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U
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
| EPOST-DB | Korea Post zipcode_DB.zip | https://www.epost.go.kr/search/areacd/zipcode_DB.zip | txt zip | zone number;sido;sigungu;road;lot | not stated on page; business use allowed | H |
| EPOST-CHG | Korea Post changes DB | https://www.epost.go.kr/search/areacd/areacd_chgaddr_DB.zip | txt zip | changed addresses | as above | H |
| JUSO-API | Road-name address API | https://business.juso.go.kr/addrlink/main.do | json API | zipNo;roadAddr;siNm;sggNm | KOGL (unverified) | M |
| GN-ZIP | GeoNames KR | https://download.geonames.org/export/zip/KR.zip | tsv | zip;place;admin1;lat;lon | CC BY 4.0 | H |
| GN-DUMP | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TXT zip | place; admin; latlon; population | CC BY 4.0 | H |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Korea Post (`epost.go.kr`, HTTP 200) road-name zip code DB; juso.go.kr; GN KR

## Licence and ingestion note

Korea Post provides a free zip-code database download with terms; verify

## Follow-up search

`우편번호 DB 다운로드 우체국 도로명주소`

## Current database snapshot

- Canonical observations: **35843**
- Unique postcodes: **34279**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **260**
- Google exact-postcode resolutions: **245**
- Telephone-area assignments: **0**
- Statistical/reference places: **159**
- Ranked leading-city candidates: **249183**
- Persisted sources: geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries KR --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries KR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries KR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries KR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KR;Integrated Security=True;TrustServerCertificate=True;"`

These commands produced persisted rows or cross-reference records in `PostalCodes_KR`.

## Implementation record

- Retrieval: Persisted from geonames-global-baseline,geonames-places,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 35843 observations and 34279 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.
