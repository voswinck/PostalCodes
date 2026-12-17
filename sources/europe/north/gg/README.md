# Guernsey postal sources

## Country navigation

- [Previous: French Guiana (GF)](../../../americas/south/gf/README.md)
- [Next: Ghana (GH)](../../../africa/gh/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [GG.zip](https://download.geonames.org/export/zip/GG.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for GG on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `GG`
- **Taxonomy folder:** `europe/north/gg`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `O`
- **Granularity:** U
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
| GG-POST | Guernsey Post | https://www.guernseypost.com | lookup | postcode | lookup-only | L |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |
| G4 | Eurostat GISCO LAU | https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Guernsey Post (`guernseypost.com`); GN GG

## Licence and ingestion note

UK PAF format; GN GG

## Follow-up search

`Guernsey postcodes list GY`

## Current database snapshot

- Canonical observations: **36**
- Unique postcodes: **29**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **3**
- Wikidata observations: **22**
- Google exact-postcode resolutions: **2**
- Telephone-area assignments: **0**
- Statistical/reference places: **7**
- Ranked leading-city candidates: **179**
- Legacy country-specific DB objects: **0**
- Persisted sources: geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/GG.zip) / [gazetteer](https://download.geonames.org/export/dump/GG.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/GG/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country GG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country GG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries GG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries GG --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries GG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries GG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries GG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GG;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_GG`.

## Implementation record

- Retrieval: Persisted from geonames-global-baseline,geonames-places,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 36 observations and 29 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_GG].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| GG |  | GY1 | Saint Peter Port | 49.450000 | -2.600000 | 3042287 | 16488 | +44 | 🟡 |
| GG |  | GY10 | Sark | 49.710000 | -2.200000 | 6696201 | 600 | +44 | 🟡 |
| GG |  | GY11AX | Saint Peter Port | 49.449100 | -2.532640 | 3042287 | 16488 |  | 🟡 |
| GG |  | GY11DG | La Seigneurie | 49.451300 | -2.537700 | 6608633 | 170 |  | 🟡 |
| GG |  | GY11HB | Saint Peter Port | 49.454753 | -2.537382 | 3042287 | 16488 |  | 🟡 |
| GG |  | GY11HL | Saint Peter Port | 49.453222 | -2.540611 | 3042287 | 16488 |  | 🟡 |
| GG |  | GY11JQ | Saint Peter Port | 49.454836 | -2.544319 | 3042287 | 16488 |  | 🟡 |
| GG |  | GY11UG | Saint Peter Port | 49.458967 | -2.540845 | 3042287 | 16488 |  | 🟡 |
| GG |  | GY12NZ | Saint Peter Port | 49.457063 | -2.538634 | 3042287 | 16488 |  | 🟡 |
| GG |  | GY13RY | Saint Peter Port | 49.460000 | -2.551940 | 3042287 | 16488 |  | 🟡 |

## Country navigation

- [Previous: French Guiana (GF)](../../../americas/south/gf/README.md)
- [Next: Ghana (GH)](../../../africa/gh/README.md)
