# Haiti postal sources

## Country navigation

- [Previous: Croatia (HR)](../../../europe/south/hr/README.md)
- [Next: Hungary (HU)](../../../europe/central/hu/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [HT.zip](https://download.geonames.org/export/zip/HT.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for HT on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `HT`
- **Taxonomy folder:** `americas/north/ht`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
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
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/HT.zip | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | M |
| haiti-post | Haiti Post | n/a | html | P:l; S:-; L:-; T:-; N:- | unverified | L |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Haiti Post; GN HT

## Licence and ingestion note

GN CC BY

## Follow-up search

`Haïti code postal liste`

## Current database snapshot

- Canonical observations: **319**
- Unique postcodes: **234**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **81**
- Wikidata observations: **83**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **115**
- Ranked leading-city candidates: **159**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/HT.zip) / [gazetteer](https://download.geonames.org/export/dump/HT.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/HT/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country HT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country HT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries HT --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries HT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries HT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries HT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HT;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_HT`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-global-baseline,geonames-places,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 319 observations and 234 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_HT].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| HT | HT-OU | 12901 | Carrefour | 18.536100 | -72.406600 | 6201369 | 511345 |  | 🟢 |
| HT | HT-OU | 6350 | Fonds Verrettes | 18.383333 | -71.850000 | 3725222 | 2789 |  | 🟢 |
| HT | HT-OU | C4MPRX7 | Tigwav | 18.434500 | -72.862560 | 3718962 | 117504 |  | 🟢 |
| HT | HT-ND | HT1110 | Cap-Haïtien (la ville) | 19.739400 | -72.182500 |  |  | +509 | 🟡 |
| HT | HT-ND | HT1111 | Bande-du-Nord (quartier du Cap) | 19.739400 | -72.182500 |  |  | +509 | 🟡 |
| HT | HT-ND | HT1112 | Labadie (quartier du Cap) | 19.739400 | -72.182500 |  |  | +509 | 🟡 |
| HT | HT-ND | HT1113 | Haut-du-Cap (quartier du Cap) | 19.739400 | -72.182500 |  |  | +509 | 🟡 |
| HT | HT-ND | HT1114 | Petite-Anse | 19.739400 | -72.182500 |  |  | +509 | 🟡 |
| HT | HT-ND | HT1120 | Quartier-Morin | 19.697000 | -72.157100 |  |  | +509 | 🟡 |
| HT | HT-ND | HT1130 | Limonade | 19.670100 | -72.124300 |  |  | +509 | 🟡 |

## Country navigation

- [Previous: Croatia (HR)](../../../europe/south/hr/README.md)
- [Next: Hungary (HU)](../../../europe/central/hu/README.md)
