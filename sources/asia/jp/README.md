# Japan postal sources

## Country navigation

- [Previous: Jordan (JO)](../jo/README.md)
- [Next: Kenya (KE)](../../africa/ke/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [JP.zip](https://download.geonames.org/export/zip/JP.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for JP on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `JP`
- **Taxonomy folder:** `asia/jp`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U, S
- **Research confidence:** H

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
|  JPOST-UTF8 | [Japan Post ken_all UTF-8](https://www.post.japanpost.jp/service/search/zipcode/download/utf/zip/utf_ken_all.zip) | csv zip | jis_code;old_zip;zip7;kana;kanji pref/city/town;flags | free download; no explicit licence seen | H  |
|  JPOST-ROMAN | [Japan Post roman](https://www.post.japanpost.jp/service/search/zipcode/download/roman/KEN_ALL_ROME.zip) | csv zip | zip;roman pref/city/town | as above | H  |
|  JPOST-JIGYOSYO | [Japan Post business codes](https://www.post.japanpost.jp/service/search/zipcode/download/jigyosyo/index-zip.html) | csv zip | business zip | as above | H  |
|  JPOST-API | [Postal code and digital address API](https://www.post.japanpost.jp/service/search/zipcode/download/) | json API | zip;kanji;kana;roman | free; registration | M  |
|  GN-ZIP | [GeoNames JP](https://download.geonames.org/export/zip/JP.zip) | tsv | zip;place;lat;lon | CC BY 4.0 | M  |
|  GN-DUMP | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TXT zip | place; admin; latlon; population | CC BY 4.0 | H  |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Japan Post `https://www.post.japanpost.jp/zipcode/download.html` (HTTP 200); GN JP

## Licence and ingestion note

Free CSV, Japan Post terms say free use; verify

## Follow-up search

`郵便番号データダウンロード æ—¥æœ¬éƒµä¾¿`

## Current database snapshot

- Postal-code source observations: **271033**
- Unique observed postal-code keys: **143012**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **248**
- Telephone-area assignments: **3435**
- Statistical/reference places: **2163**
- Ranked leading-city candidates: **2590376**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,japan-post,libphonenumber-geocoding
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/JP.zip) / [gazetteer](https://download.geonames.org/export/dump/JP.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/JP/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence

#### Current postal-code format validation

- The retained normalized format is **seven numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Japan)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country JP --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JP;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country JP --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JP;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries JP --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries JP --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JP;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source japan-post --countries JP --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JP;Integrated Security=True;TrustServerCertificate=True;" --cache cache\japan-post`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries JP --connection "Server=.\SQLEXPRESS;Database=PostalCodes_JP;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_JP`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,japan-post,libphonenumber-geocoding.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 271033 observations and 143012 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_JP].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| JP | JP-01 | 001-0000 | Kitami |  |  | 2129537 | 119135 | +81 | 🟡 |
| JP | JP-01 | 001-0010 | Sapporo |  |  | 2128295 | 1973832 | +81 | 🟡 |
| JP | JP-01 | 001-0011 | Sapporo |  |  | 2128295 | 1973832 | +81 | 🟡 |
| JP | JP-01 | 001-0012 | Sapporo |  |  | 2128295 | 1973832 | +81 | 🟡 |
| JP | JP-01 | 001-0013 | Sapporo |  |  | 2128295 | 1973832 | +81 | 🟡 |
| JP | JP-01 | 001-0014 | Sapporo |  |  | 2128295 | 1973832 | +81 | 🟡 |
| JP | JP-01 | 001-0015 | Sapporo |  |  | 2128295 | 1973832 | +81 | 🟡 |
| JP | JP-01 | 001-0016 | Sapporo |  |  | 2128295 | 1973832 | +81 | 🟡 |
| JP | JP-01 | 001-0017 | Sapporo |  |  | 2128295 | 1973832 | +81 | 🟡 |
| JP | JP-01 | 001-0018 | Sapporo |  |  | 2128295 | 1973832 | +81 | 🟡 |

## Country navigation

- [Previous: Jordan (JO)](../jo/README.md)
- [Next: Kenya (KE)](../../africa/ke/README.md)
