# New Caledonia postal sources

## Country navigation

- [Previous: Namibia (NA)](../../africa/na/README.md)
- [Next: Niger (NE)](../../africa/ne/README.md)


## Navigation

- [Up: Oceania index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [NC.zip](https://download.geonames.org/export/zip/NC.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for NC on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `NC`
- **Taxonomy folder:** `oceania/nc`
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| laposte-hexasmal | La Poste | https://data.laposte.fr/data-fair/api/v1/datasets/laposte-hexasmal/raw | CSV | postcode;commune;INSEE | Licence Ouverte 2.0 | H |
| geonames-nc | GeoNames | https://download.geonames.org/export/zip/NC.zip | TSV zip | postcode;place;latlon | CC BY 4.0 | H |
| opt-nc | OPT-NC | https://www.opt.nc/ | lookup | postcode lookup | lookup terms | M |
| geonames-postal | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |

Candidates are cross-references, not blanket legal approval. Inactive countries remain record-only; do not ingest conflicting GeoNames rows without an explicit correction rule.

## Recommended starting point

OPT-NC (`opt.nc`) 988xx; GN NC

## Licence and ingestion note

GN CC BY

## Follow-up search

`OPT Nouvelle-Calédonie code postal liste`

## Current database snapshot

- Canonical observations: **102**
- Unique postcodes: **50**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **2**
- Telephone-area assignments: **0**
- Statistical/reference places: **65**
- Ranked leading-city candidates: **209**
- Legacy country-specific DB objects: **0**
- Persisted sources: french-postal-code,geonames-global-baseline,geonames-places
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/NC.zip) / [gazetteer](https://download.geonames.org/export/dump/NC.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/NC/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country NC --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NC;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country NC --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NC;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source french-postal-code --countries NC --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NC;Integrated Security=True;TrustServerCertificate=True;" --cache cache\french-postal-code`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries NC --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries NC --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NC;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries NC --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NC;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_NC`.

## Implementation record

- Retrieval: Persisted from french-postal-code,geonames-global-baseline,geonames-places; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 102 observations and 50 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_NC].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| NC |  | 98800 | Nouméa | -22.263985 | 166.456205 | 2139521 | 93060 | +687 | 🟡 |
| NC |  | 98809 | Mont-Dore | -22.228514 | 166.535211 | 2140066 | 24680 | +687 | 🟡 |
| NC |  | 98810 | Mont-Dore | -22.265035 | 166.563938 | 2140066 | 24680 | +687 | 🟡 |
| NC |  | 98811 | Wala | -19.702470 | 163.654560 | 2137713 | 890 | +687 | 🟡 |
| NC |  | 98812 | Bouloupari | -21.862985 | 166.050959 | 2141722 | 2146 | +687 | 🟡 |
| NC |  | 98813 | Canala | -21.520372 | 165.964955 | 2141658 | 3538 | +687 | 🟡 |
| NC |  | 98814 | Ouvéa | -20.408440 | 166.536380 | 2141305 | 3401 | +687 | 🟡 |
| NC |  | 98815 | Hienghène | -20.689369 | 164.944037 | 2141050 | 2668 | +687 | 🟡 |
| NC |  | 98816 | Houaïlou | -21.278703 | 165.627046 | 2141006 | 4562 | +687 | 🟡 |
| NC |  | 98817 | Kaala-Gomén | -20.667436 | 164.397440 | 2140915 | 1897 | +687 | 🟡 |

## Country navigation

- [Previous: Namibia (NA)](../../africa/na/README.md)
- [Next: Niger (NE)](../../africa/ne/README.md)
