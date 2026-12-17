# Myanmar postal sources

## Country navigation

- [Previous: North Macedonia (MK)](../../europe/south/mk/README.md)
- [Next: Mongolia (MN)](../mn/README.md)


## Navigation

- [Up: Asia index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for MM on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `MM`
- **Taxonomy folder:** `asia/mm`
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| GN-DUMP | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TXT zip | place; admin; latlon; population | CC BY 4.0 | H |
| WIKIDATA-ISO | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO 3166-2; area code; population | CC0 | M |
| LIBPHONENUMBER | libphonenumber | https://github.com/google/libphonenumber/tree/master/resources/geocoding | metadata | prefix to place | Apache 2.0 | M |
| ITU-E164 | ITU national numbering plans | https://www.itu.int/oth/T0202.aspx | PDF/HTML | numbering plan | ITU terms | M |
| OSM | OpenStreetMap | https://download.geofabrik.de/asia.html | PBF | addr:postcode; place; boundaries | ODbL | L |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Myanma Posts; no GN

## Licence and ingestion note

unknown

## Follow-up search

`Myanmar postal codes list`

## Current database snapshot

- Canonical observations: **54**
- Unique postcodes: **54**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **54**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **31**
- Statistical/reference places: **610**
- Ranked leading-city candidates: **256**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/MM.zip) / [gazetteer](https://download.geonames.org/export/dump/MM.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/MM/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country MM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country MM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries MM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries MM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries MM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_MM`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 54 observations and 54 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_MM].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| MM | MM-06 | 001111 | Ahlone | 16.781122 | 96.151829 | 1329548 | 41200 | +95 11 | 🟢 |
| MM | MM-04 | 00952 | Mandalay | 21.987440 | 96.111770 | 1311874 | 1208099 | +95 2422 | 🟢 |
| MM | MM-01 | 02309 | Monywa | 22.109606 | 95.138381 | 1308522 | 182011 | +95 71470 | 🟢 |
| MM | MM-04 | 0500005999 | Mandalay | 21.974730 | 96.083590 | 1311874 | 1208099 | +95 2422 | 🟢 |
| MM | MM-04 | 05011 | Amarapura | 21.979700 | 96.086800 | 1329221 | 237618 | +95 256 | 🟢 |
| MM | MM-04 | 05021 | Mandalay | 21.981499 | 96.105860 | 1311874 | 1208099 | +95 2422 | 🟢 |
| MM | MM-04 | 05041 | Mandalay | 21.944022 | 96.093301 | 1311874 | 1208099 | +95 2422 | 🟢 |
| MM | MM-04 | 05081 | Tat-oo Dhamma Yeikthar |  |  |  |  |  | 🟡 |
| MM | MM-16 | 07162 | Maei | 19.341360 | 94.138488 |  |  |  | 🟡 |
| MM | MM-16 | 07171 | Pyay | 18.466680 | 94.375150 | 1299154 | 135308 |  | 🟢 |

## Country navigation

- [Previous: North Macedonia (MK)](../../europe/south/mk/README.md)
- [Next: Mongolia (MN)](../mn/README.md)
