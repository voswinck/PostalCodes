# Cape Verde postal sources

## Country navigation

- [Previous: Cuba (CU)](../../americas/north/cu/README.md)
- [Next: Christmas Island (CX)](../../asia/cx/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for CV on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `CV`
- **Taxonomy folder:** `africa/cv`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
- **Granularity:** S
- **Research confidence:** L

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
|  NONE | - | - | no source found | - | low  |
|  X-GNZ | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; admin; latlon | CC BY 4.0 | high  |
|  X-GNG | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TSV zip | place; latlon; population | CC BY 4.0 | high  |
|  X-WD | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | medium  |
|  X-OSM | [OpenStreetMap](https://download.geofabrik.de/africa/) | PBF | addr:postcode; place; boundaries | ODbL | low  |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

Correios de Cabo Verde; GN missing

## Licence and ingestion note

unknown

## Follow-up search

`Cabo Verde código postal lista`

## Current database snapshot

- Postal-code source observations: **22**
- Unique observed postal-code keys: **22**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **22**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **881**
- Ranked leading-city candidates: **22**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/CV.zip) / [gazetteer](https://download.geonames.org/export/dump/CV.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/CV/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `4111`: [Hilton Cabo Verde Sal Resort](http://www.wikidata.org/entity/Q49573628) -> [Santa Maria](https://en.wikipedia.org/wiki/Santa_Maria,_Cape_Verde); GeoNames place key `3374218`.
- `7425`: [João Teves](https://en.wikipedia.org/wiki/Jo%C3%A3o_Teves) -> [João Teves](https://www.wikidata.org/wiki/Q3077671); GeoNames place key `8441167`.

#### Current postal-code format validation

- The retained normalized format is **four numeric digits** ([format reference](https://en.wikipedia.org/wiki/List_of_postal_codes)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### João Teves locality and municipality

- For `7425`, [João Teves](https://pt.wikipedia.org/wiki/Jo%C3%A3o_Teves) is the seat of São Lourenço dos Órgãos, `CV-SO` ([ISO codes](https://en.wikipedia.org/wiki/ISO_3166-2:CV)); the earlier boundary result used zero instead of the letter O. The GeoNames populated-place estimate of 627 has no stated year and is not a postcode population. The postal assignment should still be independently confirmed.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country CV --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CV;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country CV --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CV;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries CV --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CV;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries CV --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CV;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries CV --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CV;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_CV`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 22 observations and 22 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_CV].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| CV | CV-RG | 1110 | Ribeira Grande | 17.182744 | -25.065494 |  | 2950 |  | 🟡 |
| CV | CV-RG | 1120 | Ponta do Sol | 17.201756 | -25.091453 |  | 4738 |  | 🟡 |
| CV | CV-PN | 1310 | Porto Novo | 17.020833 | -25.066667 |  |  |  | 🟡 |
| CV | CV-SV | 2110 | Mindelo | 16.891353 | -24.987983 |  | 70468 |  | 🟡 |
| CV | CV-TS | 3121 | Tarrafal de São Nicolau | 16.566667 | -24.355556 |  |  |  | 🟡 |
| CV | CV-SL | 4111 | Santa Maria | 16.595099 | -22.916969 | 3374218 | 8400 |  | 🟢 |
| CV | CV-BV | 5110 | Boa Vista | 16.103333 | -22.803611 |  | 12000 |  | 🟡 |
| CV | CV-BV | 5111 | Rabil | 16.129292 | -22.886622 | 3374301 | 1401 |  | 🟢 |
| CV | CV-BV | 5129 | Fundo das Figueiras | 16.150000 | -22.733333 |  | 241 |  | 🟡 |
| CV | CV-TA | 7100 | Tarrafal | 15.278656 | -23.751644 |  | 30000 |  | 🟡 |

## Country navigation

- [Previous: Cuba (CU)](../../americas/north/cu/README.md)
- [Next: Christmas Island (CX)](../../asia/cx/README.md)
