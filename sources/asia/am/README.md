# Armenia postal sources

## Country navigation

- [Previous: Albania (AL)](../../europe/south/al/README.md)
- [Next: Antarctica (AQ)](../../international/aq/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [AM.zip](https://download.geonames.org/export/zip/AM.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AM on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AM`
- **Taxonomy folder:** `asia/am`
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
|  GN-ZIP | [GeoNames AM](https://download.geonames.org/export/zip/AM.zip) | tsv | postcode;place;admin1;lat;lon | CC BY 4.0 | M  |
|  GN-DUMP | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TXT zip | place; admin; latlon; population | CC BY 4.0 | H  |
|  WIKIDATA-ISO | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO 3166-2; area code; population | CC0 | M  |
|  LIBPHONENUMBER | [libphonenumber](https://github.com/google/libphonenumber/tree/master/resources/geocoding) | metadata | prefix to place | Apache 2.0 | M  |
|  ITU-E164 | [ITU national numbering plans](https://www.itu.int/oth/T0202.aspx) | PDF/HTML | numbering plan | ITU terms | M  |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

HayPost (`haypost.am`); GN AM

## Licence and ingestion note

GN CC BY

## Follow-up search

`HayPost postal codes Armenia list`

## Current database snapshot

- Postal-code source observations: **947**
- Unique observed postal-code keys: **838**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **109**
- Wikidata observations: **175**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **123**
- Statistical/reference places: **983**
- Ranked leading-city candidates: **1016**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/AM.zip) / [gazetteer](https://download.geonames.org/export/dump/AM.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/AM/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `0003`: [Yerevan](https://download.geonames.org/export/zip/AM.zip) -> [Երևան](https://hy.wikipedia.org/wiki/%D4%B5%D6%80%D6%87%D5%A1%D5%B6); GeoNames place key `616052`.
- `0063`: [Avan Library №1](http://www.wikidata.org/entity/Q115020021) -> [Երևան](https://hy.wikipedia.org/wiki/%D4%B5%D6%80%D6%87%D5%A1%D5%B6); GeoNames place key `616052`.

#### Current postal-code format validation

- The retained normalized format is **four ASCII digits (six-digit codes were replaced in 2006)** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Armenia)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Yerevan library and postal format

- For `0003`, the GeoNames observation names Yerevan. [OpenStreetMap's reverse lookup](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=40.1278&lon=44.4453&zoom=10&addressdetails=1) places its approximate coordinate in Yerevan, `AM-ER`, rather than the earlier `AM-AR` boundary result. The coordinate is not an address point and the postal association remains to be confirmed by the postal authority.
- For `0063`, the [Armenian Wikipedia library article](https://hy.wikipedia.org/w/index.php?oldid=10843117) gives an address in Yerevan's Avan district; the GeoNames postal observation also names Yerevan. The canonical city is `Երևան` and the source library is retained in `Suburb/Address`. The undated GeoNames estimate of 1,144,700 describes the city, not the library or postcode.
- On 18 December 2026 the view update was checked against all 838 prior rows and its column metadata. A subsequent format update excluded 36 non-conforming keys, leaving 802 canonical rows and retaining the 36 corresponding source observations.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country AM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country AM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries AM --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries AM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries AM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries AM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AM;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_AM`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 947 observations and 838 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_AM].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| AM | AM-ER | 0001 | Yerevan | 40.183368 | 44.519670 | 616052 | 1144700 | +374 11 | 🟢 |
| AM | AM-ER | 0002 | Yerevan |  |  | 616052 | 1144700 | +374 11 | 🟡 |
| AM | AM-ER | 0003 | Երևան | 40.127800 | 44.445300 | 616052 | 1144700 | +374 11 | 🟢 |
| AM | AM-ER | 0004 | Yerevan | 40.166800 | 44.447400 | 616052 | 1144700 | +374 11 | 🟢 |
| AM | AM-ER | 0005 | Yerevan | 40.159824 | 44.512206 | 616052 | 1144700 | +374 11 | 🟢 |
| AM | AM-ER | 0006 | Yerevan | 40.151400 | 44.486900 | 616052 | 1144700 | +374 11 | 🟢 |
| AM | AM-ER | 0008 | Yerevan | 40.154900 | 44.512500 | 616052 | 1144700 | +374 11 | 🟢 |
| AM | AM-ER | 0009 | Yerevan | 40.188611 | 44.522222 | 616052 | 1144700 | +374 11 | 🟢 |
| AM | AM-ER | 0010 | Yerevan |  |  | 616052 | 1144700 | +374 11 | 🟡 |
| AM | AM-ER | 0011 | Yerevan | 40.191900 | 44.538200 | 616052 | 1144700 | +374 11 | 🟢 |

## Country navigation

- [Previous: Albania (AL)](../../europe/south/al/README.md)
- [Next: Antarctica (AQ)](../../international/aq/README.md)
