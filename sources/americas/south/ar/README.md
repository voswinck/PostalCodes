# Argentina postal sources

## Navigation

- [Up: South Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [AR.zip](https://download.geonames.org/export/zip/AR.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AR on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AR`
- **Taxonomy folder:** `americas/south/ar`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A (CP), U (CPA)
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
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/AR.zip | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | H |
| georef-ar | Argentina Gov (datos.gob.ar) | https://apis.datos.gob.ar/georef/api/localidades | json-api | P:Y; S:Y; L:Y; T:-; N:- | likely CC BY 4.0 (unverified) | M |
| correo-argentino-cpa | Correo Argentino | https://www.correoargentino.com.ar/formularios/cpa | html | P:l; S:l; L:-; T:-; N:- | restricted | M |
| indec | INDEC | https://www.indec.gob.ar | csv/xls | P:-; S:Y; L:-; T:-; N:Y | unverified | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Correo Argentino (`correoargentino.com.ar`) CPA; GN AR (first 5 positions only)

## Licence and ingestion note

Full CPA data is licensed

## Follow-up search

`Correo Argentino CPA base de datos licencia`

## Current database snapshot

- Canonical observations: **25817**
- Unique postcodes: **5941**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **5557**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **1227**
- Ranked leading-city candidates: **614**
- Persisted sources: geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries AR --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;"`

These commands produced persisted rows or cross-reference records in `PostalCodes_AR`.

## Implementation record

- Retrieval: Persisted from geonames-global-baseline,geonames-places,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 25817 observations and 5941 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.
