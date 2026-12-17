# Belarus postal sources

## Country navigation

- [Previous: Bhutan (BT)](../../../asia/bt/README.md)
- [Next: Canada (CA)](../../../americas/north/ca/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [BY.zip](https://download.geonames.org/export/zip/BY.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for BY on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `BY`
- **Taxonomy folder:** `europe/east/by`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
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
| BY-BELPOST | Belpochta | https://www.belpost.by | lookup | place | lookup-only | L |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |
| G4 | Eurostat GISCO LAU | https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Belpochta (`belpost.by`); GN BY

## Licence and ingestion note

GN CC BY

## Follow-up search

`Белпочта почтовые индексы справочник`

## Current database snapshot

- Canonical observations: **6271**
- Unique postcodes: **3704**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **3139**
- Google exact-postcode resolutions: **1**
- Telephone-area assignments: **2672**
- Statistical/reference places: **415**
- Ranked leading-city candidates: **39712**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/BY.zip) / [gazetteer](https://download.geonames.org/export/dump/BY.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/BY/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country BY --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BY;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country BY --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BY;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries BY --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BY;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries BY --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries BY --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BY;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries BY --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BY;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries BY --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BY;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_BY`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 6271 observations and 3704 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_BY].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| BY | BY-HR | 1593 | Baruny | 54.199167 | 26.015000 | 629697 | 2500 | +375 1593 | 🟢 |
| BY | BY-VI | 201752 | Dzisna | 55.667500 | 28.456389 | 629055 | 1500 |  | 🟢 |
| BY | BY-MI | 202111 | Sarachy | 52.803611 | 27.834167 | 622406 | 1350 | +375 174 | 🟢 |
| BY | BY-MI | 202115 | Hantsavichy | 52.983333 | 26.416667 | 627909 | 13155 |  | 🟢 |
| BY | BY-MI | 202128 | Pyatryshki | 54.163333 | 27.162778 | 623577 | 1946 |  | 🟢 |
| BY | BY-MI | 202135 | Barysaw | 54.323889 | 28.337500 | 630376 | 133700 |  | 🟢 |
| BY | BY-MI | 202136 | Barysaw | 54.378611 | 28.575278 | 630376 | 133700 |  | 🟢 |
| BY | BY-MI | 202143 | Slutsk | 53.002500 | 27.403330 | 621741 | 58995 | +375 1795 | 🟢 |
| BY | BY-MI | 202148 | Urechcha | 53.116389 | 28.036944 | 620558 | 3300 |  | 🟢 |
| BY | BY-MI | 202154 | Kurkovo | 54.162778 | 28.088611 | 8248231 | 351 |  | 🟢 |

## Country navigation

- [Previous: Bhutan (BT)](../../../asia/bt/README.md)
- [Next: Canada (CA)](../../../americas/north/ca/README.md)
