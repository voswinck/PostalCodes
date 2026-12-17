# Colombia postal sources

## Country navigation

- [Previous: China (CN)](../../../asia/cn/README.md)
- [Next: Costa Rica (CR)](../../central/cr/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [CO.zip](https://download.geonames.org/export/zip/CO.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for CO on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `CO`
- **Taxonomy folder:** `americas/south/co`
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
|  geonames-zip | [GeoNames](https://download.geonames.org/export/zip/CO.zip) | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | M  |
|  472-codigo-postal | [4-72](https://www.4-72.com.co/codigo-postal) | html | P:l; S:l; L:-; T:-; N:- | restricted | M  |
|  dane-divipola | [DANE via datos.gov.co](https://www.datos.gov.co) | json/csv | P:Y; S:Y; L:-; T:-; N:Y | unverified | M  |
|  wikidata | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M  |
|  nanpa-npa | [NANPA](https://reports.nanpa.com/public/npa_report.csv) | CSV | North American telephone plan | verify terms | H  |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

4-72 (`4-72.com.co`) codigo postal; GN CO

## Licence and ingestion note

GN CC BY

## Follow-up search

`4-72 código postal Colombia lista`

## Current database snapshot

- Postal-code source observations: **3804**
- Unique observed postal-code keys: **3719**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **85**
- Wikidata observations: **123**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **417**
- Statistical/reference places: **1074**
- Ranked leading-city candidates: **629**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/CO.zip) / [gazetteer](https://download.geonames.org/export/dump/CO.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/CO/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset

#### Current postal-code format validation

- The retained normalized format is **six numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Colombia)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country CO --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CO;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country CO --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CO;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries CO --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries CO --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CO;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries CO --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CO;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries CO --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CO;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_CO`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 3804 observations and 3719 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_CO].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| CO | CO-ANT | 050001 | Medellín | 6.250200 | -75.567585 |  | 2529403 | +57 6042 | 🟢 |
| CO | CO-ANT | 050002 | Medellin | 6.295700 | -75.542200 |  |  | +57 6042 | 🟡 |
| CO | CO-ANT | 050003 | Medellin | 6.290500 | -75.551700 |  |  | +57 6042 | 🟡 |
| CO | CO-ANT | 050004 | Medellin | 6.284200 | -75.560200 |  |  | +57 6042 | 🟡 |
| CO | CO-ANT | 050005 | Medellin | 6.278600 | -75.545700 |  |  | +57 6042 | 🟡 |
| CO | CO-ANT | 050006 | Medellin | 6.276600 | -75.561300 |  |  | +57 6042 | 🟡 |
| CO | CO-ANT | 050007 | Medellin | 6.266300 | -75.508600 |  |  | +57 6042 | 🟡 |
| CO | CO-ANT | 050010 | Medellín | 6.267431 | -75.569093 | 3674962 | 1999979 | +57 6042 | 🟢 |
| CO | CO-ANT | 050011 | Medellin | 6.266100 | -75.545000 |  |  | +57 6042 | 🟡 |
| CO | CO-ANT | 050012 | Medellín | 6.245750 | -75.571510 | 3674962 | 1999979 | +57 6042 | 🟢 |

## Country navigation

- [Previous: China (CN)](../../../asia/cn/README.md)
- [Next: Costa Rica (CR)](../../central/cr/README.md)
