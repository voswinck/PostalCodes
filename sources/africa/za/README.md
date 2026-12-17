# South Africa postal sources

## Country navigation

- [Previous: Mayotte (YT)](../yt/README.md)
- [Next: Zambia (ZM)](../zm/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [ZA.zip](https://download.geonames.org/export/zip/ZA.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for ZA on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `ZA`
- **Taxonomy folder:** `africa/za`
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
|  SAPO-TXT | [SA Post Office](https://www.postoffice.co.za/Questions/postalcodes.txt) | quoted CSV | PlaceName,BoxCode,StrCode,Town | not stated (restricted per repo note) | medium  |
|  SAPO-XLS | [SA Post Office](https://www.postoffice.co.za/Questions/postalcodes.xls) | XLS | same as TXT | not stated | low  |
|  GN-ZA | [GeoNames](https://download.geonames.org/export/zip/ZA.zip) | TSV | 3920 rows/3266 unique | CC BY 4.0 | medium  |
|  X-GNZ | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; admin; latlon | CC BY 4.0 | high  |
|  X-GNG | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TSV zip | place; latlon; population | CC BY 4.0 | high  |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

SAPO postal code lookup (`postoffice.co.za`); GN ZA

## Licence and ingestion note

GN CC BY; official data restricted

## Follow-up search

`South African Post Office postal code list`

## Current database snapshot

- Postal-code source observations: **5275**
- Unique observed postal-code keys: **3489**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **1355**
- Google exact-postcode resolutions: **215**
- Telephone-area assignments: **492**
- Statistical/reference places: **998**
- Ranked leading-city candidates: **13907**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/ZA.zip) / [gazetteer](https://download.geonames.org/export/dump/ZA.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/ZA/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence

#### Current postal-code format validation

- The retained normalized format is **four numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_South_Africa)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country ZA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ZA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country ZA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ZA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries ZA --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries ZA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ZA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries ZA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ZA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries ZA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ZA;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_ZA`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 5275 observations and 3489 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_ZA].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| ZA | ZA-GP | 0001 | City of Tshwane Metropolitan Municipality | -25.666667 | 28.333333 |  | 3275152 |  | 🟡 |
| ZA | ZA-GP | 0002 | Pretoria | -25.757400 | 28.221500 | 964137 | 2112693 |  | 🟢 |
| ZA | ZA-GP | 0003 | Pretoria | -25.706900 | 28.229400 | 964137 | 2112693 | +27 | 🟢 |
| ZA | ZA-GP | 0004 | Pretoria | -25.706900 | 28.229400 | 964137 | 2112693 | +27 | 🟢 |
| ZA | ZA-GP | 0005 | Pretoria | -25.706900 | 28.229400 | 964137 | 2112693 | +27 | 🟢 |
| ZA | ZA-GP | 0006 | Pretoria | -25.773333 | 28.071389 | 964137 | 2112693 |  | 🟢 |
| ZA | ZA-GP | 0007 | Pretoria | -25.706900 | 28.229400 | 964137 | 2112693 | +27 | 🟢 |
| ZA | ZA-GP | 0008 | Pretoria | -25.756652 | 28.075735 | 964137 | 2112693 |  | 🟢 |
| ZA | ZA-GP | 0009 | Pretoria | -25.706900 | 28.229400 | 964137 | 2112693 | +27 | 🟢 |
| ZA | ZA-GP | 0010 | Pretoria | -25.802822 | 28.279418 | 964137 | 2112693 |  | 🟢 |

## Country navigation

- [Previous: Mayotte (YT)](../yt/README.md)
- [Next: Zambia (ZM)](../zm/README.md)
