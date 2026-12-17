# Vietnam postal sources

## Country navigation

- [Previous: US Virgin Islands (VI)](../../americas/north/vi/README.md)
- [Next: Wallis and Futuna (WF)](../../oceania/wf/README.md)


## Navigation

- [Up: Asia index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [VN.zip](https://download.geonames.org/export/zip/VN.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for VN on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `VN`
- **Taxonomy folder:** `asia/vn`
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
| GN-ZIP | GeoNames VN | https://download.geonames.org/export/zip/VN.zip | tsv | 14 rows only | CC BY 4.0 | L |
| GN-DUMP | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TXT zip | place; admin; latlon; population | CC BY 4.0 | H |
| WIKIDATA-ISO | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO 3166-2; area code; population | CC0 | M |
| LIBPHONENUMBER | libphonenumber | https://github.com/google/libphonenumber/tree/master/resources/geocoding | metadata | prefix to place | Apache 2.0 | M |
| ITU-E164 | ITU national numbering plans | https://www.itu.int/oth/T0202.aspx | PDF/HTML | numbering plan | ITU terms | M |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

VNPost (`vnpost.vn`) mã bưu chính; GN VN

## Licence and ingestion note

GN CC BY

## Follow-up search

`VNPost mã bưu chính quá»‘c gia danh sách`

## Current database snapshot

- Canonical observations: **292**
- Unique postcodes: **288**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **278**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **28**
- Statistical/reference places: **568**
- Ranked leading-city candidates: **1005**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/VN.zip) / [gazetteer](https://download.geonames.org/export/dump/VN.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/VN/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country VN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country VN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries VN --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries VN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries VN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries VN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VN;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_VN`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 292 observations and 288 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_VN].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| VN |  | 00000 | Phu Quoc | 10.317195 | 103.857118 | 8531735 | 294419 |  | 🟡 |
| VN | VN-HN | 000004 | Hanoi | 21.029970 | 105.846710 | 1581130 | 8053663 |  | 🟢 |
| VN | VN-24 | 000052 | Đồng Hới | 17.479000 | 106.634000 | 1582886 | 133672 |  | 🟢 |
| VN | VN-40 | 000062 | Phan Thiết | 10.943000 | 108.194000 | 1571058 | 228536 |  | 🟢 |
| VN | VN-HN | 000084 | Hanoi | 21.031894 | 105.848152 | 1581130 | 8053663 |  | 🟢 |
| VN | VN-26 | 000543 | Huế | 16.472000 | 107.595000 | 1580240 | 1380000 |  | 🟢 |
| VN | VN-HN | 000844 | Hoàn Kiếm | 21.029400 | 105.844000 | 8616124 | 135618 |  | 🟢 |
| VN | VN-HN | 001000 | Gia Lâm | 21.031200 | 105.856000 | 9871722 | 309353 |  | 🟢 |
| VN | VN-34 | 0058 | Cam Ranh | 12.095976 | 109.189167 | 1586350 | 146771 |  | 🟢 |
| VN | VN-HN | 0084 | Hoàn Kiếm | 21.043000 | 105.840000 | 8616124 | 135618 |  | 🟢 |

## Country navigation

- [Previous: US Virgin Islands (VI)](../../americas/north/vi/README.md)
- [Next: Wallis and Futuna (WF)](../../oceania/wf/README.md)
