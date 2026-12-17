# French Polynesia postal sources

## Country navigation

- [Previous: Peru (PE)](../../americas/south/pe/README.md)
- [Next: Papua New Guinea (PG)](../pg/README.md)


## Navigation

- [Up: Oceania index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [PF.zip](https://download.geonames.org/export/zip/PF.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for PF on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `PF`
- **Taxonomy folder:** `oceania/pf`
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
| laposte-hexasmal | La Poste | https://data.laposte.fr/data-fair/api/v1/datasets/laposte-hexasmal/raw | CSV | postcode;commune;INSEE | Licence Ouverte 2.0 | H |
| geonames-pf | GeoNames | https://download.geonames.org/export/zip/PF.zip | TSV zip | postcode;place;latlon | CC BY 4.0 | H |
| geonames-postal | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| libphonenumber | libphonenumber | https://github.com/google/libphonenumber | metadata | national calling codes | Apache 2.0 | H |

Candidates are cross-references, not blanket legal approval. Inactive countries remain record-only; do not ingest conflicting GeoNames rows without an explicit correction rule.

## Recommended starting point

La Poste base, 987xx; GN PF

## Licence and ingestion note

see FR

## Follow-up search

`see FR`

## Current database snapshot

- Canonical observations: **300**
- Unique postcodes: **83**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **59**
- Ranked leading-city candidates: **1168**
- Legacy country-specific DB objects: **0**
- Persisted sources: french-postal-code,geonames-global-baseline,geonames-places,libphonenumber-geocoding
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/PF.zip) / [gazetteer](https://download.geonames.org/export/dump/PF.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/PF/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country PF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country PF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source french-postal-code --countries PF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\french-postal-code`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries PF --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries PF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries PF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PF;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_PF`.

## Implementation record

- Retrieval: Persisted from french-postal-code,geonames-global-baseline,geonames-places,libphonenumber-geocoding; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 300 observations and 83 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_PF].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| PF |  | 98701 | Arue | -17.049600 | -149.546300 | 4034636 | 9458 | +689 | 🟡 |
| PF |  | 98703 | Punaauia | -17.592920 | -149.606367 | 4033779 | 25750 | +689 | 🟡 |
| PF |  | 98704 | Faaa | -17.552669 | -149.600011 | 4034561 | 29851 | +689 | 🟡 |
| PF |  | 98705 | Hitiaa | -17.591571 | -149.382863 | 4034402 | 1826 | +689 | 🟡 |
| PF |  | 98706 | Hitiaa | -17.591571 | -149.382863 | 4034402 | 1826 | +689 | 🟡 |
| PF |  | 98707 | Papeete | -17.591571 | -149.382863 | 4033936 | 26357 | +689 | 🟡 |
| PF |  | 98708 | Hitiaa | -17.591571 | -149.382863 | 4034402 | 1826 | +689 | 🟡 |
| PF |  | 98709 | Mahina | -17.505858 | -149.487398 | 4034307 | 14369 | +689 | 🟡 |
| PF |  | 98710 | Mahina | -17.505858 | -149.487398 | 4034307 | 14369 | +689 | 🟡 |
| PF |  | 98711 | Paea | -17.689001 | -149.584933 | 4034005 | 12084 | +689 | 🟡 |

## Country navigation

- [Previous: Peru (PE)](../../americas/south/pe/README.md)
- [Next: Papua New Guinea (PG)](../pg/README.md)
