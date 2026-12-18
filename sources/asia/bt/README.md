# Bhutan postal sources

## Country navigation

- [Previous: Brazil (BR)](../../americas/south/br/README.md)
- [Next: Belarus (BY)](../../europe/east/by/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for BT on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `BT`
- **Taxonomy folder:** `asia/bt`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S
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

Bhutan Post; GN missing

## Licence and ingestion note

unknown

## Follow-up search

`Bhutan Post postal code list`

## Current database snapshot

- Postal-code source observations: **12**
- Unique observed postal-code keys: **12**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **12**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **2**
- Statistical/reference places: **36**
- Ranked leading-city candidates: **8**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/BT.zip) / [gazetteer](https://download.geonames.org/export/dump/BT.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/BT/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence
#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `11002`: [Hotel Osel](http://www.wikidata.org/entity/Q115478476) -> [Thimphu](https://www.wikidata.org/wiki/Q115478476); GeoNames place key `1252416`.
- `11001`: [Ariya Hotel](http://www.wikidata.org/entity/Q115478475) -> [Thimphu](https://www.wikidata.org/wiki/Q115478475); GeoNames place key `1252416`.
- `12008`: [Olathang Hotel](http://www.wikidata.org/entity/Q115478466) -> [Paro](https://www.wikidata.org/wiki/Q115478466); GeoNames place key `1252490`.

#### Current postal-code format validation

- The retained normalized format is **five numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Bhutan)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country BT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country BT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries BT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries BT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries BT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BT;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_BT`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 12 observations and 12 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_BT].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| BT | BT-15 | 00975 | Dorji Elements | 27.478400 | 89.638900 |  |  |  | 🟡 |
| BT | BT-15 | 11001 | Thimphu | 27.448900 | 89.659100 | 1252416 | 98676 |  | 🟢 |
| BT | BT-15 | 11002 | Thimphu | 27.475200 | 89.636000 | 1252416 | 98676 |  | 🟢 |
| BT | BT-11 | 12001 | The Village Lodge | 27.444413 | 89.384970 |  |  |  | 🟡 |
| BT | BT-11 | 12002 | Le Meridien Paro, Riverfront | 27.384896 | 89.447057 |  |  |  | 🟡 |
| BT | BT-11 | 12008 | Paro | 27.428900 | 89.400039 | 1252490 | 11448 |  | 🟢 |
| BT | BT-23 | 13001 | Amankora Punakha | 27.623941 | 89.835203 |  |  |  | 🟡 |
| BT | BT-12 | 21006 | Gedu | 26.930000 | 89.500000 |  |  |  | 🟡 |
| BT | BT-33 | 32002 | Amankora | 27.556573 | 90.746866 |  |  |  | 🟡 |
| BT | BT-TY | 46002 | Khamdang Gewog | 27.483333 | 91.566667 |  |  |  | 🟡 |

## Country navigation

- [Previous: Brazil (BR)](../../americas/south/br/README.md)
- [Next: Belarus (BY)](../../europe/east/by/README.md)
