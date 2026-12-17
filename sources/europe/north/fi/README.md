# Finland postal sources

## Country navigation

- [Previous: Ethiopia (ET)](../../../africa/et/README.md)
- [Next: Falkland Islands (FK)](../../../americas/south/fk/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [FI.zip](https://download.geonames.org/export/zip/FI.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for FI on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `FI`
- **Taxonomy folder:** `europe/north/fi`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S, A (areas)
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
|  FI-POSTI | [Posti PCF](https://www.posti.fi/en/for-businesses/customer-support/postal-code-services) | fixed-width | postcode; name; municipality | Posti terms | H  |
|  FI-PAAVO | [Statistics Finland Paavo](https://geo.stat.fi) | WFS | area; pop | CC BY 4.0 | H  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Posti postal code file (`posti.fi`); Statistics Finland postal-code area boundaries (`stat.fi`)

## Licence and ingestion note

Statistics Finland boundaries CC BY 4.0, to confirm

## Follow-up search

`Tilastokeskus postinumeroalueet paikkatietoaineisto`

## Current database snapshot

- Postal-code source observations: **4529**
- Unique observed postal-code keys: **3648**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **881**
- Wikidata observations: **953**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **535**
- Statistical/reference places: **1274**
- Ranked leading-city candidates: **26132**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/FI.zip) / [gazetteer](https://download.geonames.org/export/dump/FI.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/FI/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Current postal-code format validation

- The retained normalized format is **five numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Finland)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country FI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country FI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries FI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries FI --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries FI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries FI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries FI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FI;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_FI`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 4529 observations and 3648 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_FI].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| FI | FI-06 | 00002 | Helsinki | 61.080600 | 24.273700 | 091 | 664 | +358 9 | 🟢 |
| FI | FI-18 | 00014 | Helsinki | 60.170301 | 24.950314 | 658225 | 658864 | +358 9 | 🟢 |
| FI | FI-18 | 00100 | Helsinki | 60.173752 | 24.942149 | 658225 | 658864 | +358 9 | 🟢 |
| FI | FI-04 | 00101 | Helsinki | 60.167190 | 24.921685 | 091 | 664 | +358 9 | 🟢 |
| FI | FI-18 | 00102 | Kruununhaka | 60.172500 | 24.932800 | 650744 | 7222 | +358 9 | 🟢 |
| FI | FI-18 | 00120 | Helsinki | 60.162023 | 24.936869 | 658225 | 658864 | +358 9 | 🟢 |
| FI | FI-18 | 00121 | Helsinki | 60.169500 | 24.935400 | 658225 | 658864 | +358 9 | 🟢 |
| FI | FI-18 | 00130 | Helsinki | 60.165767 | 24.950074 | 658225 | 658864 | +358 9 | 🟢 |
| FI | FI-18 | 00131 | Helsinki | 60.169500 | 24.935400 | 658225 | 658864 | +358 9 | 🟢 |
| FI | FI-18 | 00140 | Helsinki | 60.156944 | 24.956944 | 658225 | 658864 | +358 9 | 🟢 |

## Country navigation

- [Previous: Ethiopia (ET)](../../../africa/et/README.md)
- [Next: Falkland Islands (FK)](../../../americas/south/fk/README.md)
