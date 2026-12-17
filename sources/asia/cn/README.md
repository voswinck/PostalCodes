# China postal sources

## Country navigation

- [Previous: Chile (CL)](../../americas/south/cl/README.md)
- [Next: Colombia (CO)](../../americas/south/co/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [CN.zip](https://download.geonames.org/export/zip/CN.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for CN on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `CN`
- **Taxonomy folder:** `asia/cn`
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
|  GN-ZIP | [GeoNames CN](https://download.geonames.org/export/zip/CN.zip) | tsv | postcode (ends 00);place;admin1;lat;lon | CC BY 4.0 | M  |
|  CHINAPOST | [China Post postcode lookup](https://www.chinapost.com.cn/) | html lookup | postcode | restricted | L  |
|  GN-DUMP | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TXT zip | place; admin; latlon; population | CC BY 4.0 | H  |
|  WIKIDATA-ISO | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO 3166-2; area code; population | CC0 | M  |
|  LIBPHONENUMBER | [libphonenumber](https://github.com/google/libphonenumber/tree/master/resources/geocoding) | metadata | prefix to place | Apache 2.0 | M  |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

China Post (`chinapost.com.cn`); NBS administrative codes; GN CN (only codes ending 00)

## Licence and ingestion note

Full China Post code list is restricted. GN partial

## Follow-up search

`中国邮政编码 查询 数据`

## Current database snapshot

- Postal-code source observations: **5436**
- Unique observed postal-code keys: **3384**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **3084**
- Google exact-postcode resolutions: **1**
- Telephone-area assignments: **75**
- Statistical/reference places: **3552**
- Ranked leading-city candidates: **16379**
- Legacy country-specific DB objects: **0**
- Persisted sources: geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/CN.zip) / [gazetteer](https://download.geonames.org/export/dump/CN.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/CN/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence

#### Current postal-code format validation

- The retained normalized format is **six numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_China)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country CN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country CN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries CN --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries CN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries CN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries CN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CN;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_CN`.

## Implementation record

- Retrieval: Currently persisted sources include geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 5436 observations and 3384 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_CN].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| CN |  | 000852 | Ramada Wyndham Hong Kong Grand View | 22.291020 | 114.197380 |  |  |  | 🟠 |
| CN | CN-NM | 010000 | Hohhot | 40.815070 | 111.662930 | 2036892 | 3446100 |  | 🟢 |
| CN |  | 010010 | Xincheng District | 40.856780 | 111.659180 |  | 699672 |  | 🟠 |
| CN |  | 010020 | Saihan District | 40.790700 | 111.695480 |  | 885321 |  | 🟠 |
| CN |  | 010021 | Inner Mongolia University | 40.811217 | 111.683386 |  |  |  | 🟠 |
| CN |  | 010030 | Huimin District | 40.807270 | 111.618040 |  | 436042 |  | 🟠 |
| CN |  | 010031 | Horinger County | 40.377640 | 111.817650 |  | 169856 |  | 🟠 |
| CN |  | 010100 | Hohhot | 40.717410 | 111.126370 | 2036892 | 3446100 |  | 🟡 |
| CN |  | 010200 | Hohhot | 40.274540 | 111.190960 | 2036892 | 3446100 |  | 🟡 |
| CN |  | 010300 | Jungar Banner | 40.810600 | 111.652200 |  |  | +86 | 🟠 |

## Country navigation

- [Previous: Chile (CL)](../../americas/south/cl/README.md)
- [Next: Colombia (CO)](../../americas/south/co/README.md)
