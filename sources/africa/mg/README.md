# Madagascar postal sources

## Country navigation

- [Previous: Saint Martin (FR) (MF)](../../americas/north/mf/README.md)
- [Next: Marshall Islands (MH)](../../oceania/mh/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for MG on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `MG`
- **Taxonomy folder:** `africa/mg`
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

Paositra Malagasy; GN missing

## Licence and ingestion note

unknown

## Follow-up search

`Madagascar code postal liste`

## Current database snapshot

- Postal-code source observations: **25**
- Unique observed postal-code keys: **25**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **25**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **9**
- Statistical/reference places: **151**
- Ranked leading-city candidates: **73**
- Legacy country-specific DB objects: **0**
- Persisted sources: geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/MG.zip) / [gazetteer](https://download.geonames.org/export/dump/MG.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/MG/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `201`: [Allamanda Hotel](http://www.wikidata.org/entity/Q115968608) -> [Antsiranana](https://www.wikidata.org/wiki/Q115968608); GeoNames place key `1069129`.
- `00101`: [Hotel Du Louvre](http://www.wikidata.org/entity/Q115968285) -> [Antananarivo](https://www.wikidata.org/wiki/Q115968285); GeoNames place key `1070940`.
- `105`: [Les Hautes Terres Hotel](http://www.wikidata.org/entity/Q115967834) -> [Antananarivo](https://www.wikidata.org/wiki/Q115967834); GeoNames place key `1070940`.

#### Current postal-code format validation

- The retained normalized format is **three numeric digits** ([format reference](https://en.wikipedia.org/wiki/List_of_postal_codes)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country MG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country MG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries MG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries MG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries MG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MG;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_MG`.

## Implementation record

- Retrieval: Currently persisted sources include geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 25 observations and 25 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_MG].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| MG |  | 101 | Antananarivo | -18.910000 | 47.525000 | 1070940 | 1349501 | +261 2022 | 🟡 |
| MG |  | 103 | Ambohimangakely | -18.900602 | 47.599692 |  |  |  | 🟠 |
| MG |  | 104 | Ambatondrakalavao | -19.433300 | 47.500000 |  | 13138 |  | 🟠 |
| MG |  | 105 | Antananarivo | -18.914000 | 47.527000 | 1070940 | 1349501 | +261 2022 | 🟡 |
| MG |  | 108 | Miantso | -18.716889 | 47.132308 |  |  |  | 🟠 |
| MG |  | 109 | Ambatomiady | -19.683300 | 47.416700 |  | 25062 | +261 2047 | 🟡 |
| MG |  | 110 | Alakamisy, Antsirabe II | -20.200000 | 47.316700 |  |  |  | 🟠 |
| MG |  | 113 | Ambohimanambola, Betafo | -19.800000 | 46.616700 |  | 21339 |  | 🟠 |
| MG |  | 116 | Mantasoa | -19.008333 | 47.838333 | 1060527 | 10000 |  | 🟡 |
| MG |  | 201 | Antsiranana | -12.267900 | 49.290600 | 1069129 | 136959 | +261 2082 | 🟡 |

## Country navigation

- [Previous: Saint Martin (FR) (MF)](../../americas/north/mf/README.md)
- [Next: Marshall Islands (MH)](../../oceania/mh/README.md)
