# Belgium postal sources

## Country navigation

- [Previous: Bangladesh (BD)](../../../asia/bd/README.md)
- [Next: Bulgaria (BG)](../../east/bg/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [BE.zip](https://download.geonames.org/export/zip/BE.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for BE on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `BE`
- **Taxonomy folder:** `europe/west/be`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S (municipality)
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
| BE-BOSA | BOSA BeSt Address | https://opendata.bosa.be | CSV | postcode; municipality; coords | CC0/open | M |
| BE-BPOST | bpost postal codes | https://www.bpost.be | CSV | postcode | bpost terms | L |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

bpost postal-code CSV (`bpost.be`, 404 on guessed path); GN BE

## Licence and ingestion note

bpost publishes free reference file, terms unverified

## Follow-up search

`bpost postcodes belgique csv open data`

## Current database snapshot

- Canonical observations: **4097**
- Unique postcodes: **1314**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **1145**
- Wikidata observations: **1312**
- Google exact-postcode resolutions: **249**
- Telephone-area assignments: **260**
- Statistical/reference places: **3261**
- Ranked leading-city candidates: **7026**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/BE.zip) / [gazetteer](https://download.geonames.org/export/dump/BE.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/BE/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country BE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country BE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries BE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries BE --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries BE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries BE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries BE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BE;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_BE`.

## Implementation record

- Retrieval: Persisted from eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 4097 observations and 1314 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_BE].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| BE | BE-BRU | 1000 | Ixelles | 50.846667 | 4.351667 | 2795011 | 86671 | +32 2 | 🟢 |
| BE | BE-WAL | 1008 | Chapelle-à-Wattines |  |  | 2800502 | 893 | +32 71 | 🟡 |
| BE | BE-BRU | 1009 | Archennes | 50.847399 | 4.364273 | 2803098 | 1571 |  | 🟢 |
| BE | BE-BRU | 1010 | Finnevaux | 50.852778 | 4.364444 | 2798340 | 214 |  | 🟢 |
| BE | BE-BRU | 1011 | Saint-Josse-ten-Noode | 50.848105 | 4.367744 | 2787387 | 27366 | +32 2 | 🟢 |
| BE |  | 1017SG | Het Theaterfestival |  |  |  |  |  | 🔴 |
| BE | BE-BRU | 1020 | Brussels | 50.846667 | 4.351667 | 2800866 | 1019022 | +32 2 | 🟢 |
| BE | BE-BRU | 1030 | Schaerbeek | 50.867500 | 4.373611 | 2787149 | 132761 |  | 🟢 |
| BE |  | 1031 | Q118214101 |  |  |  |  |  | 🔴 |
| BE |  | 1035 | Q118206607 |  |  |  |  |  | 🔴 |

## Country navigation

- [Previous: Bangladesh (BD)](../../../asia/bd/README.md)
- [Next: Bulgaria (BG)](../../east/bg/README.md)
