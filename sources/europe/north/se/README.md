# Sweden postal sources

## Country navigation

- [Previous: Sudan (SD)](../../../africa/sd/README.md)
- [Next: Singapore (SG)](../../../asia/sg/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [SE.zip](https://download.geonames.org/export/zip/SE.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for SE on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `SE`
- **Taxonomy folder:** `europe/north/se`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U, S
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
|  SE-LM | [Lantmateriet](https://api.lantmateriet.se) | API | address; coords | check | M  |
|  SE-POSTNORD | [PostNord](https://www.postnord.se) | lookup | postcode | restricted | L  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

PostNord (`postnord.se`, 403 to my probe); Lantmäteriet open address data; GN SE

## Licence and ingestion note

PostNord's list is a paid product; Lantmäteriet partly open

## Follow-up search

`PostNord postnummerregister licens öppna data`

## Current database snapshot

- Postal-code source observations: **19776**
- Unique observed postal-code keys: **19000**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **889**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **8804**
- Statistical/reference places: **2579**
- Ranked leading-city candidates: **19158**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/SE.zip) / [gazetteer](https://download.geonames.org/export/dump/SE.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/SE/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Current postal-code format validation

- The retained normalized format is **five numeric digits (written NNN NN)** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Sweden)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country SE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country SE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries SE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries SE --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries SE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries SE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries SE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SE;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_SE`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 19776 observations and 19000 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_SE].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| SE |  | 00000 | Swedish Agency for Cultural Policy Analysis |  |  |  |  |  | 🔴 |
| SE | SE-AB | 100 04 | Stockholm | 59.332600 | 18.064900 | 0180 | 984748 | +46 8 | 🟢 |
| SE | SE-AB | 100 05 | Stockholm | 59.332600 | 18.064900 | 0180 | 984748 | +46 8 | 🟢 |
| SE | SE-AB | 100 19 | Stockholm | 59.332600 | 18.064900 | 0180 | 984748 | +46 8 | 🟢 |
| SE | SE-AB | 100 26 | Stockholm | 59.332600 | 18.064900 | 0180 | 984748 | +46 8 | 🟢 |
| SE | SE-AB | 100 28 | Stockholm | 59.332600 | 18.064900 | 0180 | 984748 | +46 8 | 🟢 |
| SE | SE-AB | 100 29 | Stockholm | 59.332600 | 18.064900 | 0180 | 984748 | +46 8 | 🟢 |
| SE | SE-AB | 100 31 | Stockholm | 59.332600 | 18.064900 | 0180 | 984748 | +46 8 | 🟢 |
| SE | SE-AB | 100 40 | Stockholm | 59.332600 | 18.064900 | 0180 | 984748 | +46 8 | 🟢 |
| SE | SE-AB | 100 41 | Stockholm | 59.332600 | 18.064900 | 0180 | 984748 | +46 8 | 🟢 |

## Country navigation

- [Previous: Sudan (SD)](../../../africa/sd/README.md)
- [Next: Singapore (SG)](../../../asia/sg/README.md)
