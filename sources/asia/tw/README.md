# Taiwan postal sources

## Country navigation

- [Previous: Trinidad and Tobago (TT)](../../americas/north/tt/README.md)
- [Next: Tanzania (TZ)](../../africa/tz/README.md)


## Navigation

- [Up: Asia index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for TW on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `TW`
- **Taxonomy folder:** `asia/tw`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S, U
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| CHP-3PLUS3 | Chunghwa Post 3+3 download page | https://www.post.gov.tw/post/internet/Download/index.jsp?ID=2288 | csv/xls | zip3;zip33;county;township;road | GODL v1 (data.gov.tw) | M |
| DATAGOV-3PLUS3 | data.gov.tw 3+3 dataset | https://data.gov.tw/dataset/150689 | csv/Web Service | zip33 | GODL v1 | M |
| GN-DUMP | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TXT zip | place; admin; latlon; population | CC BY 4.0 | H |
| WIKIDATA-ISO | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO 3166-2; area code; population | CC0 | M |
| LIBPHONENUMBER | libphonenumber | https://github.com/google/libphonenumber/tree/master/resources/geocoding | metadata | prefix to place | Apache 2.0 | M |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Chunghwa Post (`post.gov.tw`) 3+2/3+3 zip files; data.gov.tw

## Licence and ingestion note

Open data on data.gov.tw, check licence

## Follow-up search

`中華郵政 郵遞區號 資料下載 政府資料開放平台`

## Current database snapshot

- Canonical observations: **732**
- Unique postcodes: **732**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **732**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **145**
- Statistical/reference places: **87**
- Ranked leading-city candidates: **2028**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/TW.zip) / [gazetteer](https://download.geonames.org/export/dump/TW.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/TW/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country TW --connection "Server=.\SQLEXPRESS;Database=PostalCodes_TW;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country TW --connection "Server=.\SQLEXPRESS;Database=PostalCodes_TW;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries TW --connection "Server=.\SQLEXPRESS;Database=PostalCodes_TW;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries TW --connection "Server=.\SQLEXPRESS;Database=PostalCodes_TW;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries TW --connection "Server=.\SQLEXPRESS;Database=PostalCodes_TW;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_TW`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 732 observations and 732 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_TW].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| TW | TW-TPE | 100 | Taipei | 25.037500 | 121.562500 | 1668341 | 7871900 | +886 2 | 🟢 |
| TW | TW-TPE | 100004 | Taipei | 25.044081 | 121.532218 | 1668341 | 7871900 | +886 2 | 🟢 |
| TW | TW-TPE | 100005 | Zhongshan Hall | 25.043100 | 121.510000 |  |  |  | 🟡 |
| TW | TW-TPE | 100006 | New Taipei City | 25.039986 | 121.510792 | 12908892 | 4004367 | +886 2 | 🟢 |
| TW |  | 100022 | Q97752136 |  |  |  |  |  | 🟠 |
| TW | TW-TPE | 10005 | Taipei | 25.044540 | 121.501460 | 1668341 | 7871900 | +886 2 | 🟢 |
| TW | TW-TPE | 100052 | Taipei | 25.030900 | 121.512000 | 1668341 | 7871900 | +886 2 | 🟢 |
| TW |  | 100216 | National Human Rights Commission |  |  |  |  |  | 🟠 |
| TW | TW-TPE | 10029 | Neihu | 25.046090 | 121.506740 | 1671467 | 274538 | +886 2 | 🟢 |
| TW | TW-TPE | 10042 | Zhongshan Hall | 25.043100 | 121.510000 |  |  |  | 🟡 |

## Country navigation

- [Previous: Trinidad and Tobago (TT)](../../americas/north/tt/README.md)
- [Next: Tanzania (TZ)](../../africa/tz/README.md)
