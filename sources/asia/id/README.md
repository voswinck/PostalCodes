# Indonesia postal sources

## Country navigation

- [Previous: Hungary (HU)](../../europe/central/hu/README.md)
- [Next: Ireland (IE)](../../europe/north/ie/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [ID.zip](https://download.geonames.org/export/zip/ID.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for ID on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `ID`
- **Taxonomy folder:** `asia/id`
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| GN-ZIP | GeoNames ID | https://download.geonames.org/export/zip/ID.zip | tsv | postcode;kelurahan;admin1;lat;lon | CC BY 4.0 | M |
| GN-DUMP | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TXT zip | place; admin; latlon; population | CC BY 4.0 | H |
| WIKIDATA-ISO | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO 3166-2; area code; population | CC0 | M |
| LIBPHONENUMBER | libphonenumber | https://github.com/google/libphonenumber/tree/master/resources/geocoding | metadata | prefix to place | Apache 2.0 | M |
| ITU-E164 | ITU national numbering plans | https://www.itu.int/oth/T0202.aspx | PDF/HTML | numbering plan | ITU terms | M |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Pos Indonesia (`posindonesia.co.id`); GN ID; BPS

## Licence and ingestion note

GN CC BY

## Follow-up search

`Pos Indonesia kode pos database`

## Current database snapshot

- Canonical observations: **85683**
- Unique postcodes: **9142**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **3749**
- Wikidata observations: **4625**
- Google exact-postcode resolutions: **177**
- Telephone-area assignments: **1720**
- Statistical/reference places: **552**
- Ranked leading-city candidates: **15368**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/ID.zip) / [gazetteer](https://download.geonames.org/export/dump/ID.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/ID/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country ID --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ID;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country ID --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ID;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries ID --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries ID --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ID;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries ID --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ID;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries ID --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ID;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_ID`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 85683 observations and 9142 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_ID].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| ID | ID-JI | 0 | Malang | -7.799613 | 112.516674 | 1636722 | 889359 |  | 🟢 |
| ID |  | 000 | STKIP Modern Ngawi |  |  |  |  |  | 🔴 |
| ID | ID-SU | 0000 | Medan | 3.601399 | 98.646894 | 1214520 | 2486283 | +62 61 | 🟢 |
| ID | ID-JT | 00000 | Pekalongan | -6.888743 | 109.662379 | 1631766 | 324564 |  | 🟢 |
| ID | ID-JI | 00126 | Surabaya | -7.275836 | 112.699710 | 1625822 | 3018022 | +62 31 | 🟢 |
| ID |  | 014180 | Akademi Kebidanan Baruna Husada Sibuhuan |  |  |  |  |  | 🔴 |
| ID | ID-AC | 0651 | Banda Aceh | 5.550000 | 95.317500 |  | 235305 |  | 🟡 |
| ID | ID-SS | 0711 | Palembang | -2.983333 | 104.764444 |  | 1535952 | +62 711 | 🟢 |
| ID | ID-RI | 0761 | Pekanbaru | 0.533333 | 101.450000 |  | 983356 | +62 761 | 🟢 |
| ID | ID-BA | 08771 | Banjar Wangsian | -8.693814 | 115.488446 | 7055418 | 2353 |  | 🟢 |

## Country navigation

- [Previous: Hungary (HU)](../../europe/central/hu/README.md)
- [Next: Ireland (IE)](../../europe/north/ie/README.md)
