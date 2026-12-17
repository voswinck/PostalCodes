# Mayotte postal sources

## Country navigation

- [Previous: Kosovo (XK)](../../europe/south/xk/README.md)
- [Next: South Africa (ZA)](../za/README.md)


## Navigation

- [Up: Africa index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [YT.zip](https://download.geonames.org/export/zip/YT.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for YT on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `YT`
- **Taxonomy folder:** `africa/yt`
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
| LAPOSTE-HEXASMAL | La Poste | https://data.laposte.fr/data-fair/api/v1/datasets/laposte-hexasmal/raw | CSV (;) | 976 prefix: 23 rows/11 codes | Licence Ouverte 2.0 | high |
| GEO-API | geo.api.gouv.fr | https://geo.api.gouv.fr/communes?codePostal=97600 | JSON | Koungou 97610, Mamoudzou 97611, population | open | high |
| GN-YT | GeoNames | https://download.geonames.org/export/zip/YT.zip | TSV | 21 rows/11 unique | CC BY 4.0 | medium |
| X-GNZ | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; admin; latlon | CC BY 4.0 | high |
| X-GNG | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TSV zip | place; latlon; population | CC BY 4.0 | high |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

La Poste base, 976xx; GN YT

## Licence and ingestion note

see FR

## Follow-up search

`see FR`

## Current database snapshot

- Canonical observations: **39**
- Unique postcodes: **11**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **6**
- Telephone-area assignments: **0**
- Statistical/reference places: **72**
- Ranked leading-city candidates: **20**
- Legacy country-specific DB objects: **0**
- Persisted sources: french-postal-code,geonames-global-baseline,geonames-places
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/YT.zip) / [gazetteer](https://download.geonames.org/export/dump/YT.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/YT/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country YT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_YT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country YT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_YT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source french-postal-code --countries YT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_YT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\french-postal-code`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries YT --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries YT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_YT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries YT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_YT;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_YT`.

## Implementation record

- Retrieval: Persisted from french-postal-code,geonames-global-baseline,geonames-places; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 39 observations and 11 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_YT].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| YT |  | 97600 | Mamoudzou | -12.779684 | 45.196253 | 921815 | 54831 | +262 | 🟡 |
| YT |  | 97605 | Mamoudzou | -12.797302 | 45.196253 | 921815 | 54831 | +262 | 🟡 |
| YT |  | 97615 | Pamandzi | -12.785519 | 45.285309 | 921707 | 11442 | +262 | 🟡 |
| YT |  | 97620 | Chirongui | -12.907640 | 45.095600 | 1090415 | 6173 | +262 | 🟡 |
| YT |  | 97625 | Kani-Kéli | -12.971648 | 45.126067 | 1090476 | 4854 | +262 | 🟡 |
| YT |  | 97630 | Mtsamboro | -12.690469 | 45.074227 | 1090126 | 7724 | +262 | 🟡 |
| YT |  | 97640 | Sada | -12.850105 | 45.102843 | 1090340 | 9832 | +262 | 🟡 |
| YT |  | 97650 | Mamoudzou | -12.708994 | 45.118695 | 921815 | 54831 | +262 | 🟡 |
| YT |  | 97660 | Dembeni | -12.843701 | 45.184304 | 921917 | 10141 | +262 | 🟡 |
| YT |  | 97670 | Ouangani | -12.855694 | 45.140096 | 1090311 | 7272 | +262 | 🟡 |

## Country navigation

- [Previous: Kosovo (XK)](../../europe/south/xk/README.md)
- [Next: South Africa (ZA)](../za/README.md)
