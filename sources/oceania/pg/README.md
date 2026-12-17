# Papua New Guinea postal sources

## Country navigation

- [Previous: French Polynesia (PF)](../pf/README.md)
- [Next: Philippines (PH)](../../asia/ph/README.md)


## Navigation

- [Up: Oceania index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for PG on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `PG`
- **Taxonomy folder:** `oceania/pg`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
- **Granularity:** A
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| png-post | PNG Post | http://www.postpng.com.pg | web | no bulk list located | unknown | L |
| geonames-postal | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| libphonenumber | libphonenumber | https://github.com/google/libphonenumber | metadata | national calling codes | Apache 2.0 | H |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |

Candidates are cross-references, not blanket legal approval. Inactive countries remain record-only; do not ingest conflicting GeoNames rows without an explicit correction rule.

## Recommended starting point

PNG Post (`postpng.com.pg`); GN missing

## Licence and ingestion note

unknown

## Follow-up search

`PNG Post postcode list`

## Current database snapshot

- Canonical observations: **13**
- Unique postcodes: **13**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **13**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **1**
- Statistical/reference places: **55**
- Ranked leading-city candidates: **4**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/PG.zip) / [gazetteer](https://download.geonames.org/export/dump/PG.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/PG/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country PG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country PG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries PG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries PG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries PG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PG;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_PG`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 13 observations and 13 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_PG].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| PG | PG-NCD | 111 | Port Moresby | -9.478889 | 147.149444 | 2088122 | 283733 |  | 🟢 |
| PG | PG-NCD | 121 | Ela Beach Hotel & Apartments | -9.479329 | 147.154527 |  |  |  | 🟡 |
| PG |  | 211 | Alotau | -10.308304 | 150.448110 | 2133990 | 10025 |  | 🟡 |
| PG | AU-NSW | 2302 | Lions Club Australia |  |  |  |  |  | 🟡 |
| PG | PG-WPD | 281 | Highlander Hotel | -5.862558 | 144.225070 |  |  |  | 🟡 |
| PG |  | 411 | Huon Gulf Hotel & Apartments | -6.750000 | 147.000000 |  |  |  | 🟠 |
| PG | PG-EHG | 441 | Bird of Paradise Hotel and Apartments | -6.082138 | 145.387015 |  |  |  | 🟡 |
| PG | PG-MPM | 511 | Madang | -5.208400 | 145.810397 | 2091996 | 27419 | +675 42 | 🟢 |
| PG |  | 611 | Kulau Lodge Beach Resort | -4.200798 | 152.099823 |  |  |  | 🟠 |
| PG | PG-EBR | 613 | Kokopo | -4.341810 | 152.270900 | 2093685 | 26273 |  | 🟢 |

## Country navigation

- [Previous: French Polynesia (PF)](../pf/README.md)
- [Next: Philippines (PH)](../../asia/ph/README.md)
