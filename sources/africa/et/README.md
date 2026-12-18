# Ethiopia postal sources

## Country navigation

- [Previous: Spain (ES)](../../europe/south/es/README.md)
- [Next: Finland (FI)](../../europe/north/fi/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for ET on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `ET`
- **Taxonomy folder:** `africa/et`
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
|  NONE | - | - | no source found; OSM 237 objects | - | low  |
|  X-GNZ | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; admin; latlon | CC BY 4.0 | high  |
|  X-GNG | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TSV zip | place; latlon; population | CC BY 4.0 | high  |
|  X-WD | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | medium  |
|  X-OSM | [OpenStreetMap](https://download.geofabrik.de/africa/) | PBF | addr:postcode; place; boundaries | ODbL | low  |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

Ethiopian Postal Service; GN missing

## Licence and ingestion note

unknown

## Follow-up search

`Ethiopia postal codes list`

## Current database snapshot

- Postal-code source observations: **19**
- Unique observed postal-code keys: **19**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **19**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **3**
- Statistical/reference places: **252**
- Ranked leading-city candidates: **31**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/ET.zip) / [gazetteer](https://download.geonames.org/export/dump/ET.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/ET/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `4620`: [Wolaita Sodo](https://en.wikipedia.org/wiki/Sodo) -> [Wolaita Sodo](https://en.wikipedia.org/wiki/Sodo); GeoNames place key `7910079`.
- `2165`: [Federal Police Commission Referral Hospital Laboratory](http://www.wikidata.org/entity/Q140987769) -> [Addis Ababa](https://eas-eth.org/federal-police-commission-referral-hospital-laboratory/); GeoNames place key `344979`.
- `4787`: [Hema Advanced Diagnostic Laboratory](http://www.wikidata.org/entity/Q141000227) -> [Addis Ababa](https://eas-eth.org/hema-advanced-diagnostic-laboratory/); GeoNames place key `344979`.
- `3200`: [Harar](https://en.wikipedia.org/wiki/Harar) -> [Harar](https://en.wikipedia.org/wiki/Harar); GeoNames place key `335035`.
- `1888`: [Adama Science and Technology University](https://en.wikipedia.org/wiki/Adama_Science_and_Technology_University) -> [Nazrēt](https://en.wikipedia.org/wiki/Adama); GeoNames place key `330186`.

#### Reviewed observation exclusions

These source observations are retained for audit but excluded from the canonical view.

- `1888`: The university identifies 1888 as its PO box, not a postal code. [Evidence](https://portal.astu.edu.et/pages/contact).

#### Current postal-code format validation

- The retained normalized format is **four numeric digits; the listed system is trial use for Addis Ababa, and shape alone does not distinguish PO boxes** ([format reference](https://en.wikipedia.org/wiki/List_of_postal_codes)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Outstanding locality and postal evidence

- The Harar locality and `ET-HA` region are reviewed, but `3200` still needs independent verification as a postal code rather than a PO box.
- The accreditation listings call `2165` and `4787` postal addresses, not explicitly postal codes. Their laboratory localities are reviewed, but the code claims remain unverified.
- [Wolaita Sodo](https://en.wikipedia.org/wiki/Sodo) (`4620`) is in South Ethiopia, not Oromia. Its state is left empty pending a current ISO code, and its postal-code claim remains unverified. The retained source population of 512,498 is described as exceeded in 2024, not a precise current count.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country ET --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ET;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country ET --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ET;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries ET --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ET;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries ET --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ET;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries ET --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ET;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_ET`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 19 observations and 19 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_ET].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| ET | ET-AA | 1164 | Addis Ababa | 8.991062 | 38.792810 | 344979 | 3860000 | +251 115 | 🟢 |
| ET | ET-AA | 1165 | Addis Ababa | 9.035833 | 38.752500 | 344979 | 3860000 | +251 115 | 🟢 |
| ET | ET-AA | 2165 | Addis Ababa |  |  | 344979 | 3860000 |  | 🟡 |
| ET | ET-HA | 3200 | Harar | 9.311111 | 42.127778 | 335035 | 157000 |  | 🟢 |
| ET |  | 4620 | Wolaita Sodo | 6.860000 | 37.760000 | 7910079 | 512498 |  | 🟡 |
| ET | ET-AA | 4787 | Addis Ababa | 9.021896 | 38.837754 | 344979 | 3860000 |  | 🟢 |
| ET | ET-AM | 6000 | Bahir Dar | 11.585000 | 37.390000 |  | 243300 |  | 🟡 |
| ET | ET-AM | 6200 | Gonder | 12.600000 | 37.466667 | 336014 | 466000 |  | 🟢 |

## Country navigation

- [Previous: Spain (ES)](../../europe/south/es/README.md)
- [Next: Finland (FI)](../../europe/north/fi/README.md)
