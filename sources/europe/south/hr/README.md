# Croatia postal sources

## Country navigation

- [Previous: Honduras (HN)](../../../americas/central/hn/README.md)
- [Next: Haiti (HT)](../../../americas/north/ht/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [HR.zip](https://download.geonames.org/export/zip/HR.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for HR on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `HR`
- **Taxonomy folder:** `europe/south/hr`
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
|  HR-POSTA | [Hrvatska posta](https://www.posta.hr) | lookup | postcode | lookup-only | L  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |
|  G4 | [Eurostat GISCO LAU](https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units) | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

HP Hrvatska pošta (`posta.hr`); GN HR

## Licence and ingestion note

GN CC BY

## Follow-up search

`Hrvatska pošta popis poštanskih brojeva`

## Current database snapshot

- Postal-code source observations: **7690**
- Unique observed postal-code keys: **917**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **310**
- Wikidata observations: **916**
- Google exact-postcode resolutions: **246**
- Telephone-area assignments: **29**
- Statistical/reference places: **7189**
- Ranked leading-city candidates: **14499**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/HR.zip) / [gazetteer](https://download.geonames.org/export/dump/HR.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/HR/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country HR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country HR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries HR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries HR --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries HR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries HR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries HR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HR;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_HR`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 7690 observations and 917 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_HR].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| HR | HR-21 | 10000 | Zagreb | 45.834846 | 15.970761 | 3186886 | 663592 | +385 1 | 🟢 |
| HR | HR-21 | 10001 | Zagreb City Theater Komedija | 45.816103 | 15.978273 |  |  | +385 1 | 🟡 |
| HR | HR-21 | 10002 | Faculty of Mechanical Engineering and Naval Architecture, Zagreb | 45.795312 | 15.971833 |  |  | +385 1 | 🟡 |
| HR | HR-21 | 10010 | Buzin | 45.757699 | 16.000214 | 3202934 | 1074 | +385 1 | 🟢 |
| HR | HR-21 | 10020 | Odra | 45.730701 | 15.951316 | 3194216 | 2630 | +385 1 | 🟢 |
| HR | HR-21 | 10040 | Zagreb | 45.841111 | 16.055639 | 3186886 | 663592 | +385 1 | 🟢 |
| HR | HR-21 | 10090 | Zagreb | 45.805361 | 15.877528 | 3186886 | 663592 | +385 1 | 🟢 |
| HR | HR-21 | 10104 | Zagreb | 45.781944 | 15.922500 | 3186886 | 663592 | +385 1 | 🟢 |
| HR | HR-21 | 10105 | Zagreb | 45.809520 | 15.960620 | 3186886 | 663592 | +385 1 | 🟢 |
| HR | HR-21 | 10108 | Peščenica | 45.812860 | 16.009050 | 3193470 | 795 |  | 🟢 |

## Country navigation

- [Previous: Honduras (HN)](../../../americas/central/hn/README.md)
- [Next: Haiti (HT)](../../../americas/north/ht/README.md)
