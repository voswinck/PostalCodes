# Moldova postal sources

## Country navigation

- [Previous: Monaco (MC)](../../west/mc/README.md)
- [Next: Montenegro (ME)](../../south/me/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [MD.zip](https://download.geonames.org/export/zip/MD.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for MD on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `MD`
- **Taxonomy folder:** `europe/east/md`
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
|  MD-POSTA | [Posta Moldovei](https://www.posta.md) | lookup | place | lookup-only | L  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |
|  G4 | [Eurostat GISCO LAU](https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units) | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Poșta Moldovei (`posta.md`); GN MD

## Licence and ingestion note

GN CC BY

## Follow-up search

`Poșta Moldovei coduri poștale`

## Current database snapshot

- Postal-code source observations: **3081**
- Unique observed postal-code keys: **1410**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **1328**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **254**
- Statistical/reference places: **232**
- Ranked leading-city candidates: **1271**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/MD.zip) / [gazetteer](https://download.geonames.org/export/dump/MD.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/MD/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `MD2012`: [Embassy of the United Kingdom, Chișinău](http://www.wikidata.org/entity/Q5369947) -> [Chișinău](https://www.gov.uk/world/organisations/british-embassy-chisinau); GeoNames place key `618426`.
- `MD2028`: [Austrian School Moldova](http://www.wikidata.org/entity/Q138303481) -> [Chișinău](https://www.scoala-austriaca-moldova.com/kontakt); GeoNames place key `618426`.
- `2001`: [Embassy of the Czech Republic, Chișinău](http://www.wikidata.org/entity/Q5369924) -> [Chișinău](https://www.wikidata.org/wiki/Q5369924); GeoNames place key `618426`.
- `2004`: [Embassy of Hungary, Chișinău](https://en.wikipedia.org/wiki/Embassy_of_Hungary,_Chi%C8%99in%C4%83u) -> [Chișinău](https://en.wikipedia.org/wiki/List_of_diplomatic_missions_in_Moldova); GeoNames place key `618426`.
- `2009`: [Embassy of Austria, Chișinău](http://www.wikidata.org/entity/Q5369555) -> [Chișinău](https://www.wikidata.org/wiki/Q5369555); GeoNames place key `618426`.
- `2012`: [Embassy of Germany, Chișinău](https://en.wikipedia.org/wiki/Embassy_of_Germany,_Chi%C8%99in%C4%83u) -> [Chișinău](https://en.wikipedia.org/wiki/List_of_diplomatic_missions_in_Moldova); GeoNames place key `618426`.
- `2062`: ["Nicolae Iorga" Lyceum](http://www.wikidata.org/entity/Q115329273) -> [Chișinău](https://www.wikidata.org/wiki/Q115329273); GeoNames place key `618426`.

#### Current postal-code format validation

- The retained normalized format is **four numeric digits, optionally prefixed by MD** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Moldova)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Outstanding normalization

- Prefixed and unprefixed forms of the same four-digit postcode can still appear as separate canonical keys.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country MD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MD;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country MD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MD;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries MD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MD;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries MD --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries MD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MD;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries MD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MD;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries MD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MD;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_MD`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 3081 observations and 1410 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_MD].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| MD | MD-CU | 2001 | Chișinău |  |  | 618426 | 635994 |  | 🟡 |
| MD | MD-CU | 2004 | Chișinău | 47.030000 | 28.830278 | 618426 | 635994 | +373 22 | 🟢 |
| MD | MD-CU | 2009 | Chișinău |  |  | 618426 | 635994 |  | 🟡 |
| MD | MD-CU | 2012 | Chișinău |  |  | 618426 | 635994 |  | 🟡 |
| MD | MD-CU | 2062 | Chișinău |  |  | 618426 | 635994 |  | 🟡 |
| MD | MD-CU | 2085 | Cruzești | 47.081100 | 28.972100 |  | 1709 |  | 🟡 |
| MD | MD-CU | 2092 | Tohatin | 47.050000 | 28.933333 |  | 4045 |  | 🟡 |
| MD | MD-CU | 2093 | Grătiești | 47.098056 | 28.823889 |  | 7299 |  | 🟡 |
| MD | MD-SO | 3018 | Dărcăuți | 48.226400 | 27.982200 |  | 941 |  | 🟡 |
| MD | MD-SO | 3023 | Holoșnița | 48.250000 | 28.183333 |  | 788 |  | 🟡 |

## Country navigation

- [Previous: Monaco (MC)](../../west/mc/README.md)
- [Next: Montenegro (ME)](../../south/me/README.md)
