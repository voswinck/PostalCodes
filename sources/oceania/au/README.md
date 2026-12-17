# Australia postal sources

## Country navigation

- [Previous: Austria (AT)](../../europe/central/at/README.md)
- [Next: Åland (AX)](../../europe/north/ax/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [AU.zip](https://download.geonames.org/export/zip/AU.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AU on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AU`
- **Taxonomy folder:** `oceania/au`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A (POA)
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
|  geonames-au | [GeoNames](https://download.geonames.org/export/zip/AU.zip) | TSV zip | place;state;latlon | CC BY 4.0 | H  |
|  g-naf | [Geoscape](https://data.gov.au/data/api/3/action/package_show?id=geocoded-national-address-file-g-naf) | PSV zip | postcode;locality;state;address coordinates | CC BY 4.0 plus EULA | H  |
|  abs-poa | [Australian Bureau of Statistics](https://www.abs.gov.au/statistics/standards/australian-statistical-geography-standard-asgs-edition-3/jul2021-jun2026/access-and-downloads/digital-boundary-files/POA_2021_AUST_GDA2020_SHP.zip) | SHP | postcode area;centroid | CC BY 4.0 terms to verify | M  |
|  australianpostcodes | [Matthew Proctor community mirror](https://raw.githubusercontent.com/matthewproctor/australianpostcodes/master/australian_postcodes.csv) | CSV | postcode;locality;state;latlon | licence undeclared | M  |
|  auspost-paf | [Australia Post](https://auspost.com.au/business/marketing-and-communications/access-data-and-insights/address-data/postcode-data) | licensed | postcode;place;unit address | restricted | H  |
|  geonames-postal | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M  |

Candidates are cross-references, not blanket legal approval. Inactive countries remain record-only; do not ingest conflicting GeoNames rows without an explicit correction rule.

## Recommended starting point

Australia Post PAF is paid. Open fallback: ABS POA digital boundaries (`abs.gov.au`, HTTP 200); GN AU

## Licence and ingestion note

ABS data is CC BY 4.0, to confirm. POA is an approximation of postcodes

## Follow-up search

`ABS postal area POA digital boundary file`

## Current database snapshot

- Postal-code source observations: **21280**
- Unique observed postal-code keys: **3218**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **2673**
- Wikidata observations: **2721**
- Google exact-postcode resolutions: **209**
- Telephone-area assignments: **3698**
- Statistical/reference places: **12786**
- Ranked leading-city candidates: **1418**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/AU.zip) / [gazetteer](https://download.geonames.org/export/dump/AU.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/AU/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence

#### Current postal-code format validation

- The retained normalized format is **four numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postcodes_in_Australia)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country AU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country AU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries AU --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries AU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries AU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries AU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AU;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_AU`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 21280 observations and 3218 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_AU].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| AU | AU-NT | 0800 | Darwin | -12.438056 | 130.841111 |  | 139902 | +61 8892 | 🟢 |
| AU | AU-NT | 0801 | Darwin | -12.461100 | 130.841800 |  |  | +61 8892 | 🟡 |
| AU | AU-NT | 0803 | Wagait Beach | -12.434800 | 130.744300 |  |  | +61 | 🟡 |
| AU | AU-NT | 0804 | Parap | -12.430500 | 130.841400 |  |  | +61 | 🟡 |
| AU | AU-NT | 0810 | Wagaman | -12.367594 | 130.867747 |  | 3884 | +61 879051 | 🟢 |
| AU | AU-NT | 0811 | Casuarina | -12.374000 | 130.882200 |  |  | +61 | 🟡 |
| AU | AU-NT | 0812 | Karama | -12.401100 | 130.917000 |  | 4944 |  | 🟡 |
| AU | AU-NT | 0813 | Karama | -12.402200 | 130.916000 |  |  | +61 | 🟡 |
| AU | AU-NT | 0814 | Nightcliff | -12.383000 | 130.851700 |  |  | +61 | 🟡 |
| AU | AU-NT | 0815 | Charles Darwin University | -12.377900 | 130.883000 |  |  | +61 | 🟡 |

## Country navigation

- [Previous: Austria (AT)](../../europe/central/at/README.md)
- [Next: Åland (AX)](../../europe/north/ax/README.md)
