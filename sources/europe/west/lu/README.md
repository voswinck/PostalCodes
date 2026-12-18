# Luxembourg postal sources

## Country navigation

- [Previous: Lithuania (LT)](../../north/lt/README.md)
- [Next: Latvia (LV)](../../north/lv/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [LU.zip](https://download.geonames.org/export/zip/LU.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for LU on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `LU`
- **Taxonomy folder:** `europe/west/lu`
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

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  LU-DATA | [data.public.lu](https://data.public.lu/api/1/datasets/) | CSV | postcode; locality | CC0/open | L  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |
|  G4 | [Eurostat GISCO LAU](https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units) | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

POST Luxembourg and `data.public.lu` code postal dataset; GN LU

## Licence and ingestion note

Luxembourg open data portal, licence per dataset

## Follow-up search

`data.public.lu codes postaux`

## Current database snapshot

- Postal-code source observations: **4860**
- Unique observed postal-code keys: **4543**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **1**
- Wikidata observations: **341**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **2317**
- Statistical/reference places: **582**
- Ranked leading-city candidates: **11419**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/LU.zip) / [gazetteer](https://download.geonames.org/export/dump/LU.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/LU/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `L8198`: [Direndall](https://download.geonames.org/export/zip/LU.zip) -> [Kehlen](https://www.openstreetmap.org/node/1375332088); eurostat-lau-2023 place key `0105`.

#### Current postal-code format validation

- The retained normalized format is **four numeric digits (source records may prefix L; canonical output strips it)** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Luxembourg)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Direndall locality and municipality

- For `8198`, the GeoNames observation names Direndall; [OpenStreetMap](https://www.openstreetmap.org/node/1375332088) places the hamlet in Kehlen municipality. The former Dondelange place match was a different locality. Eurostat LAU `0105` and its 2023 population of 6,391 describe the municipality, not the hamlet or postcode.
- On 18 December 2026 the local database view did not yet expose Direndall in `Suburb/Address` for this reviewed match. The source observation retains the name; deploying the current view requires a separately validated migration.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country LU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country LU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries LU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries LU --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries LU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries LU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries LU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_LU;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_LU`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 4860 observations and 4543 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_LU].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| LU | LU-LU | 1111 | Luxembourg | 49.600730 | 6.115420 | 2960316 | 76684 | +352 25 | 🟢 |
| LU | LU-LU | 1112 | Luxembourg | 49.597600 | 6.121200 | 2960316 | 76684 | +352 25 | 🟢 |
| LU | LU-LU | 1113 | Luxembourg | 49.616200 | 6.174400 | 2960316 | 76684 | +352 25 | 🟢 |
| LU | LU-LU | 1114 | Luxembourg | 49.615400 | 6.123800 | 2960316 | 76684 | +352 25 | 🟢 |
| LU | LU-LU | 1115 | Kirchberg | 49.627500 | 6.155278 | 2960380 | 10725 | +352 25 | 🟢 |
| LU | LU-LU | 1116 | Luxembourg | 49.605500 | 6.116100 | 2960316 | 76684 | +352 25 | 🟢 |
| LU | LU-LU | 1117 | Luxembourg | 49.607500 | 6.118200 | 2960316 | 76684 | +352 25 | 🟢 |
| LU | LU-LU | 1118 | Luxembourg | 49.611490 | 6.126870 | 2960316 | 76684 | +352 25 | 🟢 |
| LU | LU-LU | 1119 | Luxembourg | 49.621500 | 6.161700 | 2960316 | 76684 | +352 25 | 🟢 |
| LU | LU-LU | 1120 | Luxembourg | 49.593700 | 6.119400 | 2960316 | 76684 | +352 25 | 🟢 |

## Country navigation

- [Previous: Lithuania (LT)](../../north/lt/README.md)
- [Next: Latvia (LV)](../../north/lv/README.md)
