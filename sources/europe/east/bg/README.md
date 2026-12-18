# Bulgaria postal sources

## Country navigation

- [Previous: Belgium (BE)](../../west/be/README.md)
- [Next: Bahrain (BH)](../../../asia/bh/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [BG.zip](https://download.geonames.org/export/zip/BG.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for BG on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `BG`
- **Taxonomy folder:** `europe/east/bg`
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
|  BG-EKATTE | [NSI EKATTE](https://www.nsi.bg) | CSV | place; oblast; pop | open | M  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |
|  G4 | [Eurostat GISCO LAU](https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units) | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Bulgarian Posts (`bgpost.bg`); GN BG

## Licence and ingestion note

GN CC BY

## Follow-up search

`Български пощи пощенски кодове списък`

## Current database snapshot

- Postal-code source observations: **9646**
- Unique observed postal-code keys: **4709**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **3992**
- Wikidata observations: **4342**
- Google exact-postcode resolutions: **7**
- Telephone-area assignments: **3992**
- Statistical/reference places: **622**
- Ranked leading-city candidates: **23468**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/BG.zip) / [gazetteer](https://download.geonames.org/export/dump/BG.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/BG/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `6660`: [Kardzhali](https://en.wikipedia.org/wiki/Kardzhali_Municipality) -> [Kardzhali](https://www.wikidata.org/wiki/Q2452987); eurostat-lau-2023 place key `KRZ16`.

#### Current postal-code format validation

- The retained normalized format is **four numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Bulgaria)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Reviewed municipality and outstanding province conflict

- For `6660`, the selected [Kardzhali Municipality](https://en.wikipedia.org/wiki/Kardzhali_Municipality) observation is linked to Eurostat LAU `KRZ16`: its population of 62,926 is a 2023 municipality figure, not a city or postcode population. The postcode also has separate village observations.
- [Bulgarian Wikipedia](https://bg.wikipedia.org/wiki/%D0%9E%D0%B1%D1%89%D0%B8%D0%BD%D0%B0_%D0%9A%D1%8A%D1%80%D0%B4%D0%B6%D0%B0%D0%BB%D0%B8) identifies the municipality as Кърджали. Its reviewed display uses that local spelling; the English transliteration is not an address.
- The reviewed municipality state is `BG-09` (Kardzhali Province); the local view previously returned `BG-26` (Haskovo). On 18 December 2026 it was updated after a transactional comparison of all 4,696 rows and view column metadata; only the reviewed state changed. The existing geoBoundaries resolution does not record its selected observation, so its original coordinate cannot be audited. Postcode-to-locality associations and boundary evidence still need review.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country BG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country BG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries BG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries BG --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries BG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries BG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries BG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BG;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_BG`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 9646 observations and 4709 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_BG].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| BG | BG-22 | 1000 | Stolichna Municipality | 42.686470 | 23.305610 |  | 1303813 |  | 🟡 |
| BG | BG-22 | 1113 | East Plaza Hotel | 42.670449 | 23.365081 |  |  | +359 2 | 🟡 |
| BG | BG-22 | 1137 | Pancharevo | 42.591503 | 23.409339 |  | 3304 | +359 357 | 🟢 |
| BG |  | 1142 | embassy of Moldova in Bulgaria |  |  |  |  |  | 🔴 |
| BG | BG-22 | 1151 | Lozen | 42.600000 | 23.483333 | 729543 | 6312 |  | 🟢 |
| BG |  | 1164 | Big Data for Smart Society Institute (GATE) |  |  |  |  |  | 🔴 |
| BG | BG-22 | 1165 | Dolni Pasarel | 42.533333 | 23.500000 |  | 1247 | +359 7120 | 🟢 |
| BG | BG-22 | 1186 | German | 42.609743 | 23.410634 |  | 2922 | +359 2 | 🟢 |
| BG | BG-22 | 1191 | Kokalyane | 42.583333 | 23.416667 |  | 2029 | +359 2 | 🟢 |
| BG | BG-22 | 1211 | Zhiten | 42.816667 | 23.250000 |  | 696 | +359 721 | 🟢 |

## Country navigation

- [Previous: Belgium (BE)](../../west/be/README.md)
- [Next: Bahrain (BH)](../../../asia/bh/README.md)
