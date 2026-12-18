# American Samoa postal sources

## Country navigation

- [Previous: Argentina (AR)](../../americas/south/ar/README.md)
- [Next: Austria (AT)](../../europe/central/at/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [AS.zip](https://download.geonames.org/export/zip/AS.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AS on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AS`
- **Taxonomy folder:** `oceania/as`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A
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

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  geonames-all | [GeoNames](https://download.geonames.org/export/zip/allCountries.zip) | TSV zip | single 96799 row;latlon | CC BY 4.0 | H  |
|  geonames-postal | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M  |
|  wikidata | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M  |
|  libphonenumber | [libphonenumber](https://github.com/google/libphonenumber) | metadata | national calling codes | Apache 2.0 | H  |
|  osm-geofabrik | [OpenStreetMap](https://download.geofabrik.de/) | PBF | addr:postcode; place; boundaries | ODbL | M  |

Candidates are cross-references, not blanket legal approval. Inactive countries remain record-only; do not ingest conflicting GeoNames rows without an explicit correction rule.

## Recommended starting point

USPS ZIP 96799, see US

## Licence and ingestion note

see US

## Follow-up search

`see US`

## Current database snapshot

- Postal-code source observations: **1**
- Unique observed postal-code keys: **1**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **1**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **1**
- Statistical/reference places: **52**
- Ranked leading-city candidates: **2**
- Legacy country-specific DB objects: **0**
- Persisted sources: as-us-census-2020-reviewed,geonames-global-baseline,geonames-places,nanpa-npa
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/AS.zip) / [gazetteer](https://download.geonames.org/export/dump/AS.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/AS/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `96799`: [Pago Pago](https://download.geonames.org/export/zip/AS.zip) -> [Pago Pago](https://en.wikipedia.org/wiki/Pago_Pago); as-us-census-2020-reviewed place key `5881576`.

#### Pago Pago village population

- The [U.S. Census Bureau's 2020 village table](https://www2.census.gov/programs-surveys/decennial/2020/data/island-areas/american-samoa/population-and-housing-unit-counts/american-samoa-phc-table02.csv) counts 3,000 residents of Pago Pago village. This is not the population of ZIP `96799`, which covers more than the village. [Wikipedia](https://en.wikipedia.org/wiki/Pago_Pago) identifies the former 11,500 figure as a 2011 Greater Pago Pago estimate.
- [reviewed-census-2020.sql](reviewed-census-2020.sql) imports this one census figure with the CSV's SHA-256 as its source version. Statistical key `5881576` is the reviewed GeoNames place crosswalk, not a census-issued code; the original GeoNames estimate remains intact.
- Run `sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_AS -E -C -b -i sources\oceania\as\reviewed-census-2020.sql` from the repository root before importing the reviewed locality association.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country AS --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AS;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country AS --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AS;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries AS --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries AS --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AS;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-nanpa-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AS;Integrated Security=True;TrustServerCertificate=True;" --cache cache\nanpa`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries AS --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AS;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_AS`.

## Implementation record

- Retrieval: Currently persisted sources include as-us-census-2020-reviewed,geonames-global-baseline,geonames-places,nanpa-npa.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 1 observations and 1 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_AS].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| AS |  | 96799 | Pago Pago | -14.279444 | -170.700556 | 5881576 | 3000 | +1 684 | 🟡 |

## Country navigation

- [Previous: Argentina (AR)](../../americas/south/ar/README.md)
- [Next: Austria (AT)](../../europe/central/at/README.md)
