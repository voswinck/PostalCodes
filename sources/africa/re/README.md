# Réunion postal sources

## Country navigation

- [Previous: Paraguay (PY)](../../americas/south/py/README.md)
- [Next: Romania (RO)](../../europe/east/ro/README.md)


## Navigation

- [Up: Africa index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [RE.zip](https://download.geonames.org/export/zip/RE.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for RE on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `RE`
- **Taxonomy folder:** `africa/re`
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
| LAPOSTE-HEXASMAL | La Poste | https://data.laposte.fr/data-fair/api/v1/datasets/laposte-hexasmal/raw | CSV (;) | INSEE,commune,postcode,acheminement,Ligne_5 | Licence Ouverte 2.0 | high |
| GEO-API | geo.api.gouv.fr | https://geo.api.gouv.fr/communes?codePostal=97400&fields=nom | code | centre | codeDepartement | open |
| GN-RE | GeoNames | https://download.geonames.org/export/zip/RE.zip | TSV | 152 rows/151 unique | CC BY 4.0 | medium |
| X-GNZ | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; admin; latlon | CC BY 4.0 | high |
| X-GNG | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TSV zip | place; latlon; population | CC BY 4.0 | high |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

La Poste base, 974xx; GN RE

## Licence and ingestion note

see FR

## Follow-up search

`see FR`

## Current database snapshot

- Canonical observations: **189**
- Unique postcodes: **151**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **2**
- Telephone-area assignments: **0**
- Statistical/reference places: **28**
- Ranked leading-city candidates: **172**
- Legacy country-specific DB objects: **0**
- Persisted sources: french-postal-code,geonames-global-baseline,geonames-places
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/RE.zip) / [gazetteer](https://download.geonames.org/export/dump/RE.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/RE/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country RE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_RE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country RE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_RE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source french-postal-code --countries RE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_RE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\french-postal-code`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries RE --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries RE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_RE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries RE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_RE;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_RE`.

## Implementation record

- Retrieval: Persisted from french-postal-code,geonames-global-baseline,geonames-places; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 189 observations and 151 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_RE].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| RE |  | 97400 | Saint-Denis | -20.895615 | 55.456336 | 935264 | 154765 | +262 | 🟡 |
| RE |  | 97401 CEDEX | Saint-Denis | -20.882300 | 55.450400 | 935264 | 154765 | +262 | 🟡 |
| RE |  | 97402 CEDEX | Saint-Denis | -20.882300 | 55.450400 | 935264 | 154765 | +262 | 🟡 |
| RE |  | 97403 CEDEX | Saint-Denis | -20.882300 | 55.450400 | 935264 | 154765 | +262 | 🟡 |
| RE |  | 97404 CEDEX | Saint-Denis | -20.882300 | 55.450400 | 935264 | 154765 | +262 | 🟡 |
| RE |  | 97405 CEDEX | Saint-Denis | -20.882300 | 55.450400 | 935264 | 154765 | +262 | 🟡 |
| RE |  | 97406 CEDEX 9 | Saint-Denis | -20.882300 | 55.450400 | 935264 | 154765 | +262 | 🟡 |
| RE |  | 97408 CEDEX 9 | Saint-Denis | -20.882300 | 55.450400 | 935264 | 154765 | +262 | 🟡 |
| RE |  | 97409 CEDEX 9 | Saint-Denis | -20.882300 | 55.450400 | 935264 | 154765 | +262 | 🟡 |
| RE |  | 97410 | Saint-Pierre | -21.332729 | 55.482333 | 935214 | 84077 | +262 | 🟡 |

## Country navigation

- [Previous: Paraguay (PY)](../../americas/south/py/README.md)
- [Next: Romania (RO)](../../europe/east/ro/README.md)
