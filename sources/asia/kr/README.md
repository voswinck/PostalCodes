# South Korea postal sources

## Country navigation

- [Previous: Cambodia (KH)](../kh/README.md)
- [Next: Kuwait (KW)](../kw/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [KR.zip](https://download.geonames.org/export/zip/KR.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for KR on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `KR`
- **Taxonomy folder:** `asia/kr`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U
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
|  EPOST-DB | [Korea Post zipcode_DB.zip](https://www.epost.go.kr/search/areacd/zipcode_DB.zip) | txt zip | zone number;sido;sigungu;road;lot | not stated on page; business use allowed | H  |
|  EPOST-CHG | [Korea Post changes DB](https://www.epost.go.kr/search/areacd/areacd_chgaddr_DB.zip) | txt zip | changed addresses | as above | H  |
|  JUSO-API | [Road-name address API](https://business.juso.go.kr/addrlink/main.do) | json API | zipNo;roadAddr;siNm;sggNm | KOGL (unverified) | M  |
|  GN-ZIP | [GeoNames KR](https://download.geonames.org/export/zip/KR.zip) | tsv | zip;place;admin1;lat;lon | CC BY 4.0 | H  |
|  GN-DUMP | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TXT zip | place; admin; latlon; population | CC BY 4.0 | H  |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Korea Post (`epost.go.kr`, HTTP 200) road-name zip code DB; juso.go.kr; GN KR

## Licence and ingestion note

Korea Post provides a free zip-code database download with terms; verify

## Follow-up search

`우편번호 DB 다운로드 우체국 도로명주소`

## Current database snapshot

- Postal-code source observations: **35843**
- Unique observed postal-code keys: **34279**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **260**
- Google exact-postcode resolutions: **245**
- Telephone-area assignments: **15505**
- Statistical/reference places: **159**
- Ranked leading-city candidates: **246189**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/KR.zip) / [gazetteer](https://download.geonames.org/export/dump/KR.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/KR/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence

#### Current postal-code format validation

- The retained normalized format is **five numeric digits; current system introduced in 2015** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_South_Korea)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country KR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country KR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries KR --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries KR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries KR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries KR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KR;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_KR`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 35843 observations and 34279 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_KR].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| KR | KR-41 | 01000 | 강북구 | 37.669800 | 127.007500 |  |  | +82 2 | 🟡 |
| KR | KR-11 | 01001 | 강북구 | 37.661200 | 127.013800 |  |  | +82 2 | 🟡 |
| KR | KR-11 | 01002 | 강북구 | 37.661800 | 127.010000 |  |  | +82 2 | 🟡 |
| KR | KR-11 | 01003 | 강북구 | 37.658600 | 127.010900 |  |  | +82 2 | 🟡 |
| KR | KR-11 | 01004 | 강북구 | 37.660000 | 127.012800 |  |  | +82 2 | 🟡 |
| KR | KR-11 | 01005 | 강북구 | 37.657500 | 127.012800 |  |  | +82 2 | 🟡 |
| KR | KR-11 | 01006 | 강북구 | 37.655200 | 127.012300 |  |  | +82 2 | 🟡 |
| KR | KR-11 | 01007 | 강북구 | 37.653500 | 127.010100 |  |  | +82 2 | 🟡 |
| KR | KR-11 | 01008 | 강북구 | 37.651200 | 127.009000 |  |  | +82 2 | 🟡 |
| KR | KR-11 | 01009 | 강북구 | 37.649400 | 127.011200 |  |  | +82 2 | 🟡 |

## Country navigation

- [Previous: Cambodia (KH)](../kh/README.md)
- [Next: Kuwait (KW)](../kw/README.md)
