# Slovenia postal sources

## Country navigation

- [Previous: Saint Helena (SH)](../../../africa/sh/README.md)
- [Next: Svalbard and Jan Mayen (SJ)](../../north/sj/README.md)


## Navigation

- [Up: Central Europe index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [SI.zip](https://download.geonames.org/export/zip/SI.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for SI on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `SI`
- **Taxonomy folder:** `europe/central/si`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U (RPE), S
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
| SI-GURS | GURS RPE | https://www.e-prostor.gov.si | GML/CSV | place; coords; municipality | CC BY 4.0 (check) | M |
| SI-POSTA | Posta Slovenije | https://www.posta.si | lookup | place | lookup-only | L |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Pošta Slovenije (`posta.si`) plus GURS RPE register; GN SI

## Licence and ingestion note

RPE is open data (`e-prostor.gov.si`)

## Follow-up search

`Pošta Slovenije poštne številke seznam GURS RPE`

## Current database snapshot

- Canonical observations: **863**
- Unique postcodes: **574**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **307**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **61**
- Statistical/reference places: **6124**
- Ranked leading-city candidates: **2902**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/SI.zip) / [gazetteer](https://download.geonames.org/export/dump/SI.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/SI/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country SI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country SI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries SI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries SI --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries SI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries SI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries SI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SI;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_SI`.

## Implementation record

- Retrieval: Persisted from eurostat-lau-2023,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 863 observations and 574 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_SI].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| SI |  | 1000 | Ljubljana | 46.054400 | 14.508700 | 3196359 | 272220 | +386 1 | 🟡 |
| SI |  | 1000LJUBLJANA | Faculty of Computer and Information Science |  |  |  |  |  | 🟠 |
| SI |  | 1001 | Ljubljana | 46.051100 | 14.505100 | 3196359 | 272220 | +386 1 | 🟡 |
| SI |  | 1005 | Ljubljana | 46.054400 | 14.508700 | 3196359 | 272220 | +386 1 | 🟡 |
| SI |  | 1107 | Embassy of Romania, Ljubljana |  |  |  |  |  | 🟠 |
| SI |  | 1110 | Španski Borci |  |  |  |  |  | 🟠 |
| SI | SI-061 | 1210 | Ljubljana | 46.120833 | 14.438056 | 3196359 | 272220 | +386 1 | 🟢 |
| SI | SI-061 | 1211 | Ljubljana | 46.128056 | 14.488889 | 3196359 | 272220 | +386 1 | 🟢 |
| SI |  | 1215 | Medvode | 46.130490 | 14.402720 | 3195281 | 5380 |  | 🟡 |
| SI |  | 1216 | Smlednik | 46.164200 | 14.432500 | 3190474 | 500 | +386 | 🟡 |

## Country navigation

- [Previous: Saint Helena (SH)](../../../africa/sh/README.md)
- [Next: Svalbard and Jan Mayen (SJ)](../../north/sj/README.md)
