# Egypt postal sources

## Country navigation

- [Previous: Estonia (EE)](../../europe/north/ee/README.md)
- [Next: Spain (ES)](../../europe/south/es/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for EG on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `EG`
- **Taxonomy folder:** `africa/eg`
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
|  EGYPTPOST | [Egypt Post](https://www.egyptpost.gov.eg/) | web | unknown | unknown | low  |
|  X-GNZ | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; admin; latlon | CC BY 4.0 | high  |
|  X-GNG | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TSV zip | place; latlon; population | CC BY 4.0 | high  |
|  X-WD | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | medium  |
|  X-OSM | [OpenStreetMap](https://download.geofabrik.de/africa/) | PBF | addr:postcode; place; boundaries | ODbL | low  |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

Egypt Post (`egyptpost.gov.eg`); GN missing

## Licence and ingestion note

unknown

## Follow-up search

`Egypt Post postal codes list`

## Current database snapshot

- Postal-code source observations: **141**
- Unique observed postal-code keys: **141**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **141**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **42**
- Statistical/reference places: **264**
- Ranked leading-city candidates: **617**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/EG.zip) / [gazetteer](https://download.geonames.org/export/dump/EG.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/EG/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `11252`: [El-Demerdash hospital](http://www.wikidata.org/entity/Q16124984) -> [Cairo](https://www.wikidata.org/wiki/Q16124984); GeoNames place key `360630`.
- `11736`: [Heliopolis Towers Hotel](http://www.wikidata.org/entity/Q105554563) -> [Cairo](https://www.wikidata.org/wiki/Q105554563); GeoNames place key `360630`.
- `12541`: [El Saidia Secondary school](http://www.wikidata.org/entity/Q12241644) -> [Giza](https://www.wikidata.org/wiki/Q12241644); GeoNames place key `360995`.
- `11251`: [Faculty of Arts Cairo University](https://en.wikipedia.org/wiki/Faculty_of_Arts_Cairo_University) -> [Giza](https://en.wikipedia.org/wiki/Cairo_University); GeoNames place key `360995`.
- `11211`: [Hilton Cairo Zamalek Residences](http://www.wikidata.org/entity/Q140757294) -> [Cairo](https://www.wikidata.org/wiki/Q140757294); GeoNames place key `360630`.
- `11432`: [Faculty Of Physical Therapy, Cairo University](http://www.wikidata.org/entity/Q109298049) -> [Giza](https://www.wikidata.org/wiki/Q109298049); GeoNames place key `360995`.
- `11221`: [Conrad Cairo](http://www.wikidata.org/entity/Q62068054) -> [Cairo](https://www.wikidata.org/wiki/Q62068054); GeoNames place key `360630`.
- `11341`: [African Export-Import Bank](https://en.wikipedia.org/wiki/African_Export%E2%80%93Import_Bank) -> [Cairo](https://en.wikipedia.org/wiki/African_Export%E2%80%93Import_Bank); GeoNames place key `360630`.
- `11431`: [Hilton Cairo Nile Maadi](http://www.wikidata.org/entity/Q140770529) -> [Cairo](https://www.wikidata.org/wiki/Q140770529); GeoNames place key `360630`.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country EG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country EG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries EG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries EG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries EG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EG;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_EG`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 141 observations and 141 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_EG].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| EG | EG-C | 11211 | Cairo | 30.067524 | 31.222389 | 360630 | 9606916 |  | 🟢 |
| EG | EG-C | 11221 | Cairo | 30.065482 | 31.227640 | 360630 | 9606916 |  | 🟢 |
| EG | EG-GZ | 11251 | Giza | 30.029430 | 31.208910 | 360995 | 4367343 |  | 🟢 |
| EG | EG-C | 11252 | Cairo | 30.073521 | 31.276054 | 360630 | 9606916 |  | 🟢 |
| EG | EG-C | 11256 | Hadayek El Kobba | 30.096700 | 31.310300 |  | 341321 |  | 🟡 |
| EG | EG-C | 11261 | Kafr El Olow | 29.818100 | 31.301800 |  | 74932 |  | 🟡 |
| EG | EG-C | 11341 | Cairo | 30.095689 | 31.318571 | 360630 | 9606916 |  | 🟢 |
| EG | EG-C | 11421 | Ḩalwān | 29.847740 | 31.342750 | 355795 | 230000 |  | 🟢 |
| EG | EG-C | 11431 | Cairo | 29.986181 | 31.229851 | 360630 | 9606916 |  | 🟢 |
| EG | EG-GZ | 11432 | Giza | 30.036364 | 31.204281 | 360995 | 4367343 |  | 🟢 |

## Country navigation

- [Previous: Estonia (EE)](../../europe/north/ee/README.md)
- [Next: Spain (ES)](../../europe/south/es/README.md)
