# Türkiye postal sources

## Country navigation

- [Previous: Tunisia (TN)](../../africa/tn/README.md)
- [Next: Trinidad and Tobago (TT)](../../americas/north/tt/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [TR.zip](https://download.geonames.org/export/zip/TR.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for TR on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `TR`
- **Taxonomy folder:** `asia/tr`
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
|  GN-ZIP | [GeoNames TR](https://download.geonames.org/export/zip/TR.zip) | tsv | postcode;place;admin1;admin2;lat;lon | CC BY 4.0 | M  |
|  GN-DUMP | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TXT zip | place; admin; latlon; population | CC BY 4.0 | H  |
|  WIKIDATA-ISO | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO 3166-2; area code; population | CC0 | M  |
|  LIBPHONENUMBER | [libphonenumber](https://github.com/google/libphonenumber/tree/master/resources/geocoding) | metadata | prefix to place | Apache 2.0 | M  |
|  ITU-E164 | [ITU national numbering plans](https://www.itu.int/oth/T0202.aspx) | PDF/HTML | numbering plan | ITU terms | M  |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

PTT (`ptt.gov.tr`) posta kodu; GN TR

## Licence and ingestion note

GN CC BY

## Follow-up search

`PTT posta kodu listesi`

## Current database snapshot

- Postal-code source observations: **37787**
- Unique observed postal-code keys: **3348**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **1480**
- Google exact-postcode resolutions: **12**
- Telephone-area assignments: **7581**
- Statistical/reference places: **12060**
- Ranked leading-city candidates: **244615**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/TR.zip) / [gazetteer](https://download.geonames.org/export/dump/TR.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/TR/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence

#### Current postal-code format validation

- The retained normalized format is **five numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Turkey)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country TR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_TR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country TR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_TR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries TR --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries TR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_TR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries TR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_TR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries TR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_TR;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_TR`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 37787 observations and 3348 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_TR].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| TR | TR-53 | 00053 | Sulak | 41.216111 | 41.197778 |  | 406 |  | 🟡 |
| TR | TR-01 | 01000 | Kurttepe | 37.058611 | 35.266667 | 305469 | 6978 |  | 🟢 |
| TR | TR-01 | 01010 | Yalmanlı | 37.339700 | 35.632000 | 297807 | 579 | +90 | 🟢 |
| TR | TR-01 | 01020 | Kuyumcular | 37.339700 | 35.632000 | 7642393 | 626 | +90 | 🟢 |
| TR | TR-01 | 01030 | Sayca | 37.339700 | 35.632000 | 301425 | 312 | +90 | 🟢 |
| TR | TR-01 | 01040 | Akkaya | 37.339700 | 35.632000 | 7643059 | 303 | +90 | 🟢 |
| TR | TR-01 | 01050 | Gölbaşı | 37.339700 | 35.632000 | 7642390 | 772 | +90 | 🟢 |
| TR | TR-01 | 01060 | Karakuyu | 37.339700 | 35.632000 | 310920 | 921 | +90 | 🟢 |
| TR | TR-01 | 01070 | Meydan | 37.339700 | 35.632000 |  |  | +90 | 🟡 |
| TR | TR-01 | 01080 | Tepecikören | 37.339700 | 35.632000 | 299327 | 1105 | +90 | 🟢 |

## Country navigation

- [Previous: Tunisia (TN)](../../africa/tn/README.md)
- [Next: Trinidad and Tobago (TT)](../../americas/north/tt/README.md)
