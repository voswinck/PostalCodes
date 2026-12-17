# South Africa postal sources

## Navigation

- [Up: Africa index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [ZA.zip](https://download.geonames.org/export/zip/ZA.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for ZA on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `ZA`
- **Taxonomy folder:** `africa/za`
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
| SAPO-TXT | SA Post Office | https://www.postoffice.co.za/Questions/postalcodes.txt | quoted CSV | PlaceName,BoxCode,StrCode,Town | not stated (restricted per repo note) | medium |
| SAPO-XLS | SA Post Office | https://www.postoffice.co.za/Questions/postalcodes.xls | XLS | same as TXT | not stated | low |
| GN-ZA | GeoNames | https://download.geonames.org/export/zip/ZA.zip | TSV | 3920 rows/3266 unique | CC BY 4.0 | medium |
| X-GNZ | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; admin; latlon | CC BY 4.0 | high |
| X-GNG | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TSV zip | place; latlon; population | CC BY 4.0 | high |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

SAPO postal code lookup (`postoffice.co.za`); GN ZA

## Licence and ingestion note

GN CC BY; official data restricted

## Follow-up search

`South African Post Office postal code list`

## Current database snapshot

- Canonical observations: **5275**
- Unique postcodes: **3489**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **1355**
- Google exact-postcode resolutions: **215**
- Telephone-area assignments: **0**
- Statistical/reference places: **998**
- Ranked leading-city candidates: **3359**
- Persisted sources: geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries ZA --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries ZA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ZA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries ZA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ZA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries ZA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ZA;Integrated Security=True;TrustServerCertificate=True;"`

These commands produced persisted rows or cross-reference records in `PostalCodes_ZA`.

## Implementation record

- Retrieval: Persisted from geonames-global-baseline,geonames-places,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 5275 observations and 3489 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.
