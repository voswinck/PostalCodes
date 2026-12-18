# Poland postal sources

## Country navigation

- [Previous: Pakistan (PK)](../../../asia/pk/README.md)
- [Next: Saint-Pierre and Miquelon (PM)](../../../americas/north/pm/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [PL.zip](https://download.geonames.org/export/zip/PL.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for PL on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `PL`
- **Taxonomy folder:** `europe/central/pl`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U (PNA), S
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
|  PL-TERYT | [TERYT](https://dane.gov.pl/pl/dataset/1681) | XML/CSV | voivodeship; gmina | open | H  |
|  PL-PNA | [Poczta Polska PNA](https://www.pocztapolska.pl) | CSV | postcode; place | restricted (check) | M  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Poczta Polska (`pocztapolska.pl`, HTTP 200) PNA (Krajowy Rejestr Adresowy); GUGiK/TERYT

## Licence and ingestion note

PNA is a paid licence; TERYT is open

## Follow-up search

`Poczta Polska PNA baza kodów pocztowych licencja`

## Current database snapshot

- Postal-code source observations: **75790**
- Unique observed postal-code keys: **20882**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **2891**
- Google exact-postcode resolutions: **245**
- Telephone-area assignments: **11753**
- Statistical/reference places: **7883**
- Ranked leading-city candidates: **503498**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/PL.zip) / [gazetteer](https://download.geonames.org/export/dump/PL.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/PL/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Current postal-code format validation

- The retained normalized format is **five numeric digits (written NN-NNN)** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Poland)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Voivodeship code crosswalk

- The reviewed [geoBoundaries Poland ADM1 dataset](https://www.geoboundaries.org/api/current/gbOpen/POL/ADM1/) `POL-ADM1-17162690` uses former alphabetic subdivision codes. [ISO 3166-2:PL](https://en.wikipedia.org/wiki/ISO_3166-2:PL) records their replacement by numeric codes in 2018. The importer maps only the reviewed feature IDs, original codes and names; an unrecognized feature is not assigned one of these corrections solely by its old code.
- [reviewed-boundary-state.sql](reviewed-boundary-state.sql) corrects the precisely identified local 17 December 2026 boundary run. It preserves the former code in each resolution's evidence; it does not revalidate the underlying point-in-polygon association. The reviewed simplified geometry SHA-256 is `149668B6553741DECFCC347F50904E621A8593E268704FEC0BDD8F35012091C7`.
- The local transaction compared all 20,409 canonical rows and changed only the state code on 20,370 rows. The other fields were unchanged; 20,838 boundary-source resolutions were crosswalked, including resolutions not selected by the view.
- Run `sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_PL -E -C -b -i sources\europe\central\pl\reviewed-boundary-state.sql` from the repository root; the script rejects a different source run or row count.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country PL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country PL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries PL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries PL --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries PL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries PL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries PL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PL;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_PL`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 75790 observations and 20882 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_PL].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| PL | PL-14 | 00001 | Warsaw | 52.235396 | 21.010634 | 756135 | 1702139 | +48 22 | 🟢 |
| PL | PL-14 | 00-002 | Warszawa | 52.235800 | 21.010100 | PL_1007141286501 | 1861975 | +48 | 🟢 |
| PL | PL-14 | 00-003 | Warszawa | 52.235900 | 21.010500 | PL_1007141286501 | 1861975 | +48 | 🟢 |
| PL | PL-14 | 00-004 | Warszawa | 52.235800 | 21.008700 | PL_1007141286501 | 1861975 | +48 | 🟢 |
| PL | PL-14 | 00-005 | Warszawa | 52.236300 | 21.008500 | PL_1007141286501 | 1861975 | +48 | 🟢 |
| PL | PL-14 | 00-006 | Warszawa | 52.236200 | 21.009300 | PL_1007141286501 | 1861975 | +48 | 🟢 |
| PL | PL-14 | 00-007 | Warszawa | 52.234800 | 21.011300 | PL_1007141286501 | 1861975 | +48 | 🟢 |
| PL | PL-14 | 00-008 | Warszawa | 52.234400 | 21.009500 | PL_1007141286501 | 1861975 | +48 | 🟢 |
| PL | PL-14 | 00-009 | Warszawa | 52.234600 | 21.010700 | PL_1007141286501 | 1861975 | +48 | 🟢 |
| PL | PL-14 | 00-010 | Warszawa | 52.234000 | 21.010300 | PL_1007141286501 | 1861975 | +48 | 🟢 |

## Country navigation

- [Previous: Pakistan (PK)](../../../asia/pk/README.md)
- [Next: Saint-Pierre and Miquelon (PM)](../../../americas/north/pm/README.md)
