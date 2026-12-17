# Algeria postal sources

## Country navigation

- [Previous: Dominican Republic (DO)](../../americas/north/do/README.md)
- [Next: Ecuador (EC)](../../americas/south/ec/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [DZ.zip](https://download.geonames.org/export/zip/DZ.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for DZ on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `DZ`
- **Taxonomy folder:** `africa/dz`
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
|  GN-DZ | [GeoNames](https://download.geonames.org/export/zip/DZ.zip) | TSV | 15951 rows/3162 unique; admin1 wilaya 01-58 | CC BY 4.0 | medium  |
|  X-GNZ | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; admin; latlon | CC BY 4.0 | high  |
|  X-GNG | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TSV zip | place; latlon; population | CC BY 4.0 | high  |
|  X-WD | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | medium  |
|  X-OSM | [OpenStreetMap](https://download.geofabrik.de/africa/) | PBF | addr:postcode; place; boundaries | ODbL | low  |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

Algérie Poste; GN DZ

## Licence and ingestion note

GN CC BY

## Follow-up search

`Algérie Poste code postal liste`

## Current database snapshot

- Postal-code source observations: **16771**
- Unique observed postal-code keys: **3635**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **347**
- Wikidata observations: **820**
- Google exact-postcode resolutions: **13**
- Telephone-area assignments: **276**
- Statistical/reference places: **356**
- Ranked leading-city candidates: **5249**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/DZ.zip) / [gazetteer](https://download.geonames.org/export/dump/DZ.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/DZ/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence

#### Current postal-code format validation

- The retained normalized format is **five numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Algeria)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country DZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country DZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries DZ --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries DZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries DZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries DZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DZ;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_DZ`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 16771 observations and 3635 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_DZ].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| DZ | DZ-01 | 01000 | Adrar | 27.874167 | -0.293889 | 2508813 | 68276 |  | 🟢 |
| DZ | DZ-01 | 01001 | Timimoun | 29.250000 | 0.233333 | 2476403 | 22086 |  | 🟢 |
| DZ | DZ-01 | 01002 | Adrar Sidi Med Belekbir | 28.070000 | 0.115800 |  |  | +213 | 🟡 |
| DZ | DZ-01 | 01003 | Aoulef | 26.973611 | 1.081111 | 2506795 | 21723 |  | 🟢 |
| DZ | DZ-01 | 01004 | Izrafine | 26.709900 | 0.194300 |  |  | +213 | 🟡 |
| DZ | DZ-01 | 01005 | Adrar 1er Nov 54 | 28.070000 | 0.115800 |  |  | +213 | 🟡 |
| DZ | DZ-01 | 01006 | Adrar Cite Administrative | 28.070000 | 0.115800 |  |  | +213 | 🟡 |
| DZ | DZ-01 | 01007 | Zaouiet Kounta | 27.216700 | -0.200000 |  | 17116 |  | 🟡 |
| DZ | DZ-01 | 01008 | Baamar | 28.214500 | -0.133500 |  |  | +213 | 🟡 |
| DZ | DZ-01 | 01009 | Sali | 26.983333 | -0.033333 | 2482428 | 3948 |  | 🟢 |

## Country navigation

- [Previous: Dominican Republic (DO)](../../americas/north/do/README.md)
- [Next: Ecuador (EC)](../../americas/south/ec/README.md)
