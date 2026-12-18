# Azerbaijan postal sources

## Country navigation

- [Previous: Åland (AX)](../../europe/north/ax/README.md)
- [Next: Bosnia and Herzegovina (BA)](../../europe/south/ba/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [AZ.zip](https://download.geonames.org/export/zip/AZ.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AZ on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AZ`
- **Taxonomy folder:** `asia/az`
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
|  GN-ZIP | [GeoNames AZ](https://download.geonames.org/export/zip/AZ.zip) | tsv | postcode (AZ prefix);place;admin1;lat;lon | CC BY 4.0 | M  |
|  GN-DUMP | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TXT zip | place; admin; latlon; population | CC BY 4.0 | H  |
|  WIKIDATA-ISO | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO 3166-2; area code; population | CC0 | M  |
|  LIBPHONENUMBER | [libphonenumber](https://github.com/google/libphonenumber/tree/master/resources/geocoding) | metadata | prefix to place | Apache 2.0 | M  |
|  ITU-E164 | [ITU national numbering plans](https://www.itu.int/oth/T0202.aspx) | PDF/HTML | numbering plan | ITU terms | M  |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Azerpoçt (`azerpost.az`); GN AZ

## Licence and ingestion note

GN CC BY

## Follow-up search

`Azərpoçt poçt indeksləri siyahÄ±`

## Current database snapshot

- Postal-code source observations: **1620**
- Unique observed postal-code keys: **1346**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **434**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **292**
- Statistical/reference places: **288**
- Ranked leading-city candidates: **1970**
- Legacy country-specific DB objects: **0**
- Persisted sources: geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/AZ.zip) / [gazetteer](https://download.geonames.org/export/dump/AZ.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/AZ/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence
#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `1001`: [Nizami Street](https://en.wikipedia.org/wiki/Nizami_Street) -> [Bakı](https://en.wikipedia.org/wiki/Nizami_Street); GeoNames place key `587084`.
- `1004`: [Embassy of Hungary in Baku](http://www.wikidata.org/entity/Q67796350) -> [Bakı](https://www.wikidata.org/wiki/Q67796350); GeoNames place key `587084`.
- `1005`: [Embassy of Belgium, Baku](http://www.wikidata.org/entity/Q104525019) -> [Bakı](https://www.wikidata.org/wiki/Q104525019); GeoNames place key `587084`.
- `1007`: [Hilton Garden Inn Baku](http://www.wikidata.org/entity/Q131299896) -> [Bakı](https://www.wikidata.org/wiki/Q131299896); GeoNames place key `587084`.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country AZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country AZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries AZ --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries AZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries AZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries AZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AZ;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_AZ`.

## Implementation record

- Retrieval: Currently persisted sources include geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 1620 observations and 1346 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_AZ].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| AZ |  | 0200 | Aghdam | 39.983611 | 46.928611 | 148619 | 37700 |  | 🟡 |
| AZ |  | 027 | Khachmaz District | 41.466667 | 48.800000 |  | 169200 |  | 🟠 |
| AZ |  | 0300 | Aghdash District | 40.633333 | 47.466667 |  | 105500 |  | 🟠 |
| AZ |  | 0400 | Aghjabadi | 40.052778 | 47.461389 | 587384 | 41200 |  | 🟡 |
| AZ |  | 0800 | Balakan District | 41.716700 | 46.400000 |  | 97600 |  | 🟠 |
| AZ |  | 0900 | Barda District | 40.366667 | 47.116667 |  | 153100 | +994 2020 | 🟡 |
| AZ | AZ-BA | 1001 | Bakı | 40.372944 | 49.840395 | 587084 | 2351300 |  | 🟢 |
| AZ | AZ-BA | 1004 | Bakı | 40.367083 | 49.835639 | 587084 | 2351300 |  | 🟢 |
| AZ | AZ-BA | 1005 | Bakı |  |  | 587084 | 2351300 |  | 🟡 |
| AZ | AZ-BA | 1007 | Bakı | 40.388450 | 49.840787 | 587084 | 2351300 | +994 12 | 🟢 |

## Country navigation

- [Previous: Åland (AX)](../../europe/north/ax/README.md)
- [Next: Bosnia and Herzegovina (BA)](../../europe/south/ba/README.md)
