# Jersey postal sources

## Country navigation

- [Previous: Italy (IT)](../../south/it/README.md)
- [Next: Jordan (JO)](../../../asia/jo/README.md)


## Navigation

- [Up: North Europe index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [JE.zip](https://download.geonames.org/export/zip/JE.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for JE on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `JE`
- **Taxonomy folder:** `europe/north/je`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `O`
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
| JE-POST | Jersey Post | https://www.jerseypost.com | lookup | postcode | lookup-only | L |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |
| G4 | Eurostat GISCO LAU | https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Jersey Post and the shared UK-format ONSPD/PAF ecosystem; GeoNames JE is a fallback.

## Licence and ingestion note

UK/Royal Mail terms may apply; verify Jersey Post terms before redistribution.

## Follow-up search

`Jersey Post postcode database licence`

## Current database snapshot

- Canonical observations: **34**
- Unique postcodes: **31**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **29**
- Google exact-postcode resolutions: **1**
- Telephone-area assignments: **0**
- Statistical/reference places: **5**
- Ranked leading-city candidates: **155**
- Legacy country-specific DB objects: **0**
- Persisted sources: geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/JE.zip) / [gazetteer](https://download.geonames.org/export/dump/JE.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/JE/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country JE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country JE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries JE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries JE --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries JE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries JE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries JE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JE;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_JE`.

## Implementation record

- Retrieval: Persisted from geonames-global-baseline,geonames-places,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 34 observations and 31 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_JE].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| JE |  | JE1 | Saint Helier | 49.200000 | -2.133300 | 3042091 | 28000 | +44 | 🟡 |
| JE |  | JE11BA | Saint Helier | 49.183625 | -2.105664 | 3042091 | 28000 |  | 🟡 |
| JE | GB-JSY | JE2 | Saint Helier | 49.185833 | -2.110000 | 3042091 | 28000 |  | 🟢 |
| JE | GB-JSY | JE23ND | Saint Helier | 49.181600 | -2.109800 | 3042091 | 28000 |  | 🟢 |
| JE |  | JE23NF | Saint Helier | 49.182400 | -2.107200 | 3042091 | 28000 |  | 🟡 |
| JE |  | JE23NW | Saint Helier | 49.175000 | -2.125000 | 3042091 | 28000 |  | 🟡 |
| JE | GB-JSY | JE23SD | Saint Helier | 49.181941 | -2.113647 | 3042091 | 28000 |  | 🟢 |
| JE |  | JE24LE | Saint Helier | 49.189433 | -2.094636 | 3042091 | 28000 |  | 🟡 |
| JE |  | JE24TA | Saint John | 49.188800 | -2.105600 | 3042089 | 3051 |  | 🟡 |
| JE |  | JE24WE | Saint Helier | 49.184600 | -2.107800 | 3042091 | 28000 |  | 🟡 |

## Country navigation

- [Previous: Italy (IT)](../../south/it/README.md)
- [Next: Jordan (JO)](../../../asia/jo/README.md)
