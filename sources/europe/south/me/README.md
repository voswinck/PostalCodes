# Montenegro postal sources

## Country navigation

- [Previous: Moldova (MD)](../../east/md/README.md)
- [Next: Saint Martin (FR) (MF)](../../../americas/north/mf/README.md)


## Navigation

- [Up: South Europe index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for ME on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `ME`
- **Taxonomy folder:** `europe/south/me`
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |
| G4 | Eurostat GISCO LAU | https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M |
| G5 | OpenStreetMap | https://download.geofabrik.de/europe.html | PBF | address postcode; place; boundary coordinates | ODbL | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Pošta Crne Gore (`posta.me`); no GN

## Licence and ingestion note

unknown

## Follow-up search

`Pošta Crne Gore poštanski brojevi`

## Current database snapshot

- Canonical observations: **38**
- Unique postcodes: **38**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **38**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **3**
- Statistical/reference places: **426**
- Ranked leading-city candidates: **56**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/ME.zip) / [gazetteer](https://download.geonames.org/export/dump/ME.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/ME/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country ME --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ME;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country ME --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ME;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries ME --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ME;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries ME --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ME;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries ME --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ME;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries ME --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ME;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_ME`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 38 observations and 38 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_ME].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| ME |  | 11000 | Narodna knjiga |  |  |  |  |  | 🟠 |
| ME |  | 20000 | embassy of North Macedonia in Podgorica |  |  |  |  |  | 🟠 |
| ME | ME-16 | 81000 | Podgorica | 42.441389 | 19.262778 | 3193044 | 236852 |  | 🟢 |
| ME | ME-16 | 81206 | Tuzi | 42.365556 | 19.331389 | 3188584 | 3789 |  | 🟢 |
| ME | ME-09 | 81210 | Kolašin | 42.822290 | 19.516530 | 3197896 | 2989 |  | 🟢 |
| ME | ME-06 | 81250 | Cetinje | 42.389444 | 18.924722 | 3202641 | 15137 | +382 41 | 🟢 |
| ME | ME-16 | 81304 | Golubovci | 42.334444 | 19.225278 | 3200422 | 3110 |  | 🟢 |
| ME | ME-12 | 81400 | Nikšić | 42.773100 | 18.944460 | 3194494 | 58212 |  | 🟢 |
| ME | ME-07 | 81410 | Danilovgrad | 42.551560 | 19.105830 | 3202194 | 5208 |  | 🟢 |
| ME | ME-15 | 81435 | Plužine | 43.152780 | 18.839440 | 3193131 | 1494 |  | 🟢 |

## Country navigation

- [Previous: Moldova (MD)](../../east/md/README.md)
- [Next: Saint Martin (FR) (MF)](../../../americas/north/mf/README.md)
