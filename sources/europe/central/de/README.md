# Germany postal sources

## Country navigation

- [Previous: Czechia (CZ)](../cz/README.md)
- [Next: Denmark (DK)](../../north/dk/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [DE.zip](https://download.geonames.org/export/zip/DE.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify free archive:** [country download portal](https://www.geoapify.com/data-share/postcodes/) — currently listed for this country; source-specific licence and attribution apply. See the [Geoapify source note](../../../international/geoapify-postal-codes.md).
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `DE`
- **Taxonomy folder:** `europe/central/de`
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
|  DE-OSM | [suche-postleitzahl.org](https://www.suche-postleitzahl.org/downloads) | CSV/GeoJSON | place; polygons | ODbL | M  |
|  DE-BNETZA | [BNetzA Ortsnetzkennzahlen](https://www.bundesnetzagentur.de) | CSV | phone | open (check) | M  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Deutsche Post has no free official list; open route is OSM-derived or the federal geodata portal; GN DE

## Licence and ingestion note

OSM data is ODbL; GN CC BY

## Follow-up search

`Deutschland Postleitzahlen Open Data Gebiete`

## Current database snapshot

- Postal-code source observations: **31554**
- Unique observed postal-code keys: **10937**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **8258**
- Google exact-postcode resolutions: **120**
- Telephone-area assignments: **49657**
- Statistical/reference places: **35625**
- Ranked leading-city candidates: **129479**
- Legacy country-specific DB objects: **3**
- German postcode-reference matches: **5462**
- Persisted sources: bnetza-onb,de-municipality-references,eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,plz-postleitzahlsuche,postal-codes-net,wikidata-postal,wikipedia-enclaves
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/DE.zip) / [gazetteer](https://download.geonames.org/export/dump/DE.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/DE/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Current postal-code format validation

- The retained normalized format is **five numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Germany)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country DE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country DE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries DE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-de-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\bnetza-onb`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-de-references --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\de-municipality-references`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries DE --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries DE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries DE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries DE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- resolve-de-plz-cities --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\plz-postleitzahlsuche`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-postal-codes-net --country DE --country-slug germany --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\postal-codes-net\DE`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-wikipedia-enclaves --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikipedia-enclaves`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_DE`.

## Implementation record

- Retrieval: Currently persisted sources include bnetza-onb,de-municipality-references,eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,plz-postleitzahlsuche,postal-codes-net,wikidata-postal,wikipedia-enclaves.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 31554 observations and 10937 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_DE].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| DE | DE-SN | 01053 | Commerzbank AG | 51.056200 | 13.732300 |  |  | +49 351 | 🟡 |
| DE | DE-SN | 01054 | Dresden | 51.028300 | 13.736590 | 2935022 | 564904 | +49 351 | 🟢 |
| DE | DE-SN | 01055 | Dresdner Druck-u.Verlagshaus GmbH &Co.KG Unternehmensbereich Zeitungen | 51.056900 | 13.728700 |  |  | +49 351 | 🟡 |
| DE | DE-SN | 01056 | Finanzamt Dresden - Nord | 51.035500 | 13.740400 |  |  | +49 351 | 🟡 |
| DE | DE-SN | 01057 | HUK-Coburg | 51.045600 | 13.738700 |  |  | +49 351 | 🟡 |
| DE | DE-SN | 01058 | AOK Sachsen - Die Gesundheitskasse | 51.046600 | 13.726800 |  |  | +49 351 | 🟡 |
| DE | DE-SN | 01059 | Deutsche Telekom AG, GSUS | 51.082600 | 13.725800 |  |  | +49 351 | 🟡 |
| DE | DE-SN | 01060 | Mitteldeutscher Rundfunk Landesfunkhaus Sachsen | 51.103700 | 13.770900 |  |  | +49 351 | 🟡 |
| DE | DE-SN | 01062 | Custody of the TU Dresden | 51.029520 | 13.737640 |  |  | +49 351 | 🟡 |
| DE | DE-SN | 01063 | Deutsche Post AG HR Service Germany | 51.033400 | 13.707200 |  |  | +49 351 | 🟡 |

## Country navigation

- [Previous: Czechia (CZ)](../cz/README.md)
- [Next: Denmark (DK)](../../north/dk/README.md)
