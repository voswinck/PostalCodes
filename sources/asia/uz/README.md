# Uzbekistan postal sources

## Country navigation

- [Previous: Uruguay (UY)](../../americas/south/uy/README.md)
- [Next: Vatican City (VA)](../../europe/south/va/README.md)


## Navigation

- [Up: Asia index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for UZ on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `UZ`
- **Taxonomy folder:** `asia/uz`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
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

O'zbekiston Pochtasi; GN missing

## Licence and ingestion note

unknown

## Follow-up search

`Uzbekistan postal codes list`

## Current database snapshot

- Canonical observations: **81**
- Unique postcodes: **81**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **81**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **149**
- Ranked leading-city candidates: **205**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/UZ.zip) / [gazetteer](https://download.geonames.org/export/dump/UZ.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/UZ/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country UZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_UZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country UZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_UZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries UZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_UZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries UZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_UZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries UZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_UZ;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_UZ`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-places,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 81 observations and 81 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_UZ].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| UZ | UZ-TK | 100000 | Tashkent | 41.311111 | 69.279722 | 1512569 | 1978028 |  | 🟢 |
| UZ | UZ-TK | 100020 | Alisher Navoiy shoh ko'chasi | 41.320830 | 69.259170 |  |  |  | 🟡 |
| UZ | UZ-TK | 100027 | Hilton Tashkent City | 41.312840 | 69.248660 |  |  |  | 🟡 |
| UZ | UZ-TK | 100030 | Bektemir | 41.237778 | 69.345556 |  | 27500 |  | 🟡 |
| UZ | UZ-TK | 100031 | Tashkent | 41.301103 | 69.259500 | 1512569 | 1978028 |  | 🟢 |
| UZ | UZ-TK | 100047 | DoubleTree by Hilton Tashkent | 41.303283 | 69.319513 |  |  |  | 🟡 |
| UZ | UZ-TK | 100052 | Yunusobod | 41.325739 | 69.296355 | 1512296 | 352000 |  | 🟢 |
| UZ |  | 100060 | Bank Saderat Tashkent |  |  |  |  |  | 🟠 |
| UZ | UZ-TK | 100084 | Yunusobod | 41.328586 | 69.293936 | 1512296 | 352000 |  | 🟢 |
| UZ | UZ-TK | 100125 | Yunusobod | 41.338400 | 69.340880 | 1512296 | 352000 |  | 🟢 |

## Country navigation

- [Previous: Uruguay (UY)](../../americas/south/uy/README.md)
- [Next: Vatican City (VA)](../../europe/south/va/README.md)
