# Afghanistan postal sources

## Country navigation

- [Previous: Andorra (AD)](../../europe/south/ad/README.md)
- [Next: Anguilla (AI)](../../americas/north/ai/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for AF on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AF`
- **Taxonomy folder:** `asia/af`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A
- **Research confidence:** L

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
|  GN-DUMP | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TXT zip | place; admin; latlon; population | CC BY 4.0 | H  |
|  WIKIDATA-ISO | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO 3166-2; area code; population | CC0 | M  |
|  LIBPHONENUMBER | [libphonenumber](https://github.com/google/libphonenumber/tree/master/resources/geocoding) | metadata | prefix to place | Apache 2.0 | M  |
|  ITU-E164 | [ITU national numbering plans](https://www.itu.int/oth/T0202.aspx) | PDF/HTML | numbering plan | ITU terms | M  |
|  OSM | [OpenStreetMap](https://download.geofabrik.de/asia.html) | PBF | addr:postcode; place; boundaries | ODbL | L  |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Afghan Post; no GN; only a format description

## Licence and ingestion note

unknown

## Follow-up search

`Afghanistan postal codes list Afghan Post`

## Current database snapshot

- Postal-code source observations: **6**
- Unique observed postal-code keys: **6**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **1**
- Wikidata observations: **6**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **1**
- Statistical/reference places: **113**
- Ranked leading-city candidates: **1**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/AF.zip) / [gazetteer](https://download.geonames.org/export/dump/AF.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/AF/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence

#### Kandahar-area postal evidence

- The Wikidata observation for `8301` describes [a specific place](https://www.wikidata.org/wiki/Q125404505), not a city. Its [Pashto Wikipedia article](https://ps.wikipedia.org/w/index.php?oldid=316670) places it between Kandahar and Baba Sahib in Arghandab district. The article's location infobox draws on Wikidata, so it is not independent confirmation of that claim.
- The [Kandahar article](https://en.wikipedia.org/w/index.php?oldid=1391790510) lists `38XX`, which differs from `8301`; this alone does not establish the correct code for the specific place. Verify the postal association and locality against an authoritative directory before changing it. The displayed GeoNames population of 523,300 is an undated estimate for Kandahar, not the postcode or the specific place.

#### Badakhshan boundary crosswalk

- The reviewed geoBoundaries Badakhshan shape `12653393B46637216309148` uses `AF-BDN`, which is not the [ISO 3166-2 code for Badakhshan](https://en.wikipedia.org/wiki/ISO_3166-2:AF); the ISO code is `AF-BDS`. [reviewed-badakhshan-state.sql](reviewed-badakhshan-state.sql) corrects the five existing, coordinate-guarded resolutions while retaining the source observations and recording the provider code in the resolution evidence. The reviewed simplified boundary file SHA-256 is `BCFFB6A439A1CE21AF573C9110E0F17C70D9026D6498D459A3897A3DBA68C5E7`.
- OpenStreetMap reverse lookups independently identify the five recorded coordinates as Badakhshan. For `3471`, however, the source names Jurm District while its coordinate is in Yamgan according to OpenStreetMap; district and postcode association require further verification.
- Run `sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_AF -E -C -b -i sources\asia\af\reviewed-badakhshan-state.sql` from the repository root. The current boundary importer resolves an invalid provider code against the subdivision name rather than accepting it as ISO.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country AF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country AF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries AF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries AF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries AF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AF;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_AF`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 6 observations and 6 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_AF].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| AF | AF-BDS | 3456 | Darayim District | 36.872500 | 70.468611 |  |  |  | 🟡 |
| AF | AF-BDS | 3459 | Ambaran | 37.752200 | 70.387500 |  |  |  | 🟡 |
| AF | AF-BDS | 3462 | Khash | 36.940278 | 70.725556 |  |  |  | 🟡 |
| AF | AF-BDS | 3471 | Jurm | 36.561150 | 70.807470 |  |  |  | 🟡 |
| AF | AF-BDS | 3473 | Ishkashim District | 36.706389 | 71.573056 |  |  |  | 🟡 |
| AF |  | 8301 | Kandahār | 31.642100 | 65.683300 | 1138336 | 523300 | +93 30 | 🟡 |

## Country navigation

- [Previous: Andorra (AD)](../../europe/south/ad/README.md)
- [Next: Anguilla (AI)](../../americas/north/ai/README.md)
