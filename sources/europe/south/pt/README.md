# Portugal postal sources

## Country navigation

- [Previous: Palestine (PS)](../../../asia/ps/README.md)
- [Next: Palau (PW)](../../../oceania/pw/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [PT.zip](https://download.geonames.org/export/zip/PT.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for PT on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `PT`
- **Taxonomy folder:** `europe/south/pt`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U (CTT), S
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
|  PT-CTT | [CTT](https://www.ctt.pt) | licensed | postcode | paid | M  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |
|  G4 | [Eurostat GISCO LAU](https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units) | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

CTT (`ctt.pt`) codigos postais, a paid licence; GN PT; Geoapi open source

## Licence and ingestion note

CTT PT7 dataset licensed; do not redistribute

## Follow-up search

`CTT códigos postais base de dados licença`

## Current database snapshot

- Postal-code source observations: **208420**
- Unique observed postal-code keys: **198540**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **1478**
- Google exact-postcode resolutions: **178**
- Telephone-area assignments: **58890**
- Statistical/reference places: **4497**
- Ranked leading-city candidates: **887023**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/PT.zip) / [gazetteer](https://download.geonames.org/export/dump/PT.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/PT/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Portugal postal-code format validation

- The current Portuguese format is four digits, a hyphen and three digits; its normalized key is seven numeric digits ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Portugal)).
- The canonical view exposes **197797** standard postal codes and excludes **743** non-conforming keys, including obsolete four-digit forms and malformed or foreign codes.
- The **743** invalid source observations remain unchanged for provenance and audit.
- Canonical City and LeadingCity preserve a non-empty source-provided Portuguese locality name instead of replacing it with a ranked English GeoNames label.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country PT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country PT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries PT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries PT --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries PT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries PT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries PT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PT;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_PT`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 208420 observations and 198540 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_PT].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| PT | PT-11 | 1000-001 | Lisboa | 38.716700 | -9.133300 | 2267057 | 517802 | +351 21 | 🟢 |
| PT | PT-11 | 1000-002 | Lisboa | 38.716700 | -9.133300 | 2267057 | 517802 | +351 21 | 🟢 |
| PT | PT-11 | 1000-003 | Lisboa | 38.716700 | -9.133300 | 2267057 | 517802 | +351 21 | 🟢 |
| PT | PT-11 | 1000-004 | Lisboa | 38.716700 | -9.133300 | 2267057 | 517802 | +351 21 | 🟢 |
| PT | PT-11 | 1000-005 | Lisboa | 38.716700 | -9.133300 | 2267057 | 517802 | +351 21 | 🟢 |
| PT | PT-11 | 1000-007 | Lisboa | 38.716700 | -9.133300 | 2267057 | 517802 | +351 21 | 🟢 |
| PT | PT-11 | 1000-008 | Lisboa | 38.716700 | -9.133300 | 2267057 | 517802 | +351 21 | 🟢 |
| PT | PT-11 | 1000-009 | Lisboa | 38.716700 | -9.133300 | 2267057 | 517802 | +351 21 | 🟢 |
| PT | PT-11 | 1000-010 | Lisboa | 38.716700 | -9.133300 | 2267057 | 517802 | +351 21 | 🟢 |
| PT | PT-11 | 1000-011 | Lisboa | 38.716700 | -9.133300 | 2267057 | 517802 | +351 21 | 🟢 |

## Country navigation

- [Previous: Palestine (PS)](../../../asia/ps/README.md)
- [Next: Palau (PW)](../../../oceania/pw/README.md)
