# Albania postal sources

## Country navigation

- [Previous: Anguilla (AI)](../../../americas/north/ai/README.md)
- [Next: Armenia (AM)](../../../asia/am/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [AL.zip](https://download.geonames.org/export/zip/AL.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AL on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AL`
- **Taxonomy folder:** `europe/south/al`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A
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
|  AL-POSTA | [Posta Shqiptare](https://www.postashqiptare.al) | lookup | postcode | lookup-only | L  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |
|  G4 | [Eurostat GISCO LAU](https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units) | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

GN AL; Posta Shqiptare (`postashqiptare.al`)

## Licence and ingestion note

GN CC BY

## Follow-up search

`Albania postal codes list Posta Shqiptare`

## Current database snapshot

- Postal-code source observations: **925**
- Unique observed postal-code keys: **554**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **366**
- Wikidata observations: **431**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **598**
- Statistical/reference places: **478**
- Ranked leading-city candidates: **5731**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/AL.zip) / [gazetteer](https://download.geonames.org/export/dump/AL.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/AL/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `1035`: [Post office Baldushk](http://www.wikidata.org/entity/Q139988154) -> [Tiranë](https://en.wikipedia.org/wiki/Tirana); eurostat-lau-2023 place key `AL224`.
- `1037`: [Post office Bërzhitë](http://www.wikidata.org/entity/Q139988157) -> [Tiranë](https://en.wikipedia.org/wiki/Tirana); eurostat-lau-2023 place key `AL224`.
- `1038`: [Pezë](https://en.wikipedia.org/wiki/Pez%C3%AB) -> [Tiranë](https://en.wikipedia.org/wiki/Tirana); eurostat-lau-2023 place key `AL224`.
- `1043`: [Post office Shëngjergj](http://www.wikidata.org/entity/Q139988132) -> [Tiranë](https://en.wikipedia.org/wiki/Tirana); eurostat-lau-2023 place key `AL224`.

#### Current postal-code format validation

- The retained normalized format is **four ASCII digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Albania)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Tiranë municipality and source localities

- For `1035`, `1037`, `1038` and `1043`, respectively, [Baldushk](https://sq.wikipedia.org/wiki/Nj%C3%ABsia_administrative_Baldushk), [Bërzhitë](https://en.wikipedia.org/wiki/B%C3%ABrzhit%C3%AB), [Pezë](https://en.wikipedia.org/wiki/Pez%C3%AB) and [Shëngjergj](https://en.wikipedia.org/wiki/Sh%C3%ABngjergj) are administrative units of Tiranë municipality. Eurostat LAU `AL224` and its 2023 population of 557,422 describe the municipality, not those units or their postcodes. The postal associations remain to be confirmed by the postal authority.
- On 18 December 2026 the local country view was updated to expose the reviewed source names in `Suburb/Address`. A transactional comparison checked all 554 rows and view column metadata; only these four address fields and their source URLs changed.
- A subsequent transactional format update excluded 26 non-conforming keys, leaving 528 canonical rows; the 26 corresponding source observations were retained.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country AL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country AL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries AL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries AL --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries AL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries AL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries AL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AL;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_AL`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 925 observations and 554 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_AL].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| AL | AL-11 | 1001 | Tirana | 41.351686 | 19.860733 | 3183875 | 418495 | +355 42 | 🟢 |
| AL | AL-11 | 1002 | Tirana | 41.324700 | 19.797400 | 3183875 | 418495 | +355 42 | 🟢 |
| AL | AL-11 | 1003 | Tirana | 41.301437 | 19.846586 | 3183875 | 418495 | +355 42 | 🟢 |
| AL | AL-11 | 1004 | Tirana | 41.328270 | 19.837897 | 3183875 | 418495 | +355 42 | 🟢 |
| AL | AL-11 | 1005 | Tirana | 41.332723 | 19.837620 | 3183875 | 418495 | +355 42 | 🟢 |
| AL | AL-11 | 1006 | Tirana | 41.324700 | 19.797400 | 3183875 | 418495 | +355 42 | 🟢 |
| AL | AL-11 | 1007 | Tirana | 41.344376 | 19.836775 | 3183875 | 418495 | +355 42 | 🟢 |
| AL | AL-11 | 1008 | Tirana | 41.324700 | 19.797400 | 3183875 | 418495 | +355 42 | 🟢 |
| AL | AL-11 | 1009 | Tirana | 41.324700 | 19.797400 | 3183875 | 418495 | +355 42 | 🟢 |
| AL | AL-11 | 1010 | Tirana | 41.320300 | 19.826000 | 3183875 | 418495 | +355 42 | 🟢 |

## Country navigation

- [Previous: Anguilla (AI)](../../../americas/north/ai/README.md)
- [Next: Armenia (AM)](../../../asia/am/README.md)
