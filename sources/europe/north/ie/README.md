# Ireland postal sources

## Country navigation

- [Previous: Indonesia (ID)](../../../asia/id/README.md)
- [Next: Israel (IL)](../../../asia/il/README.md)


## Navigation

- [Up: North Europe index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [IE.zip](https://download.geonames.org/export/zip/IE.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for IE on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `IE`
- **Taxonomy folder:** `europe/north/ie`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U (licensed), A (routing key)
- **Research confidence:** H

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
| IE-EIRCODE | Eircode | https://www.eircode.ie | licensed | unit | commercial | H |
| IE-CSO | CSO small areas | https://www.cso.ie/en/census/ | CSV | pop | CC BY 4.0 | M |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Eircode (`eircode.ie`, HTTP 200): commercial licensed database. Open fallback: Eircode routing keys via GN IE (routing keys only)

## Licence and ingestion note

Full Eircode is a paid licence; do not redistribute

## Follow-up search

`Eircode database licence routing key open data`

## Current database snapshot

- Canonical observations: **321**
- Unique postcodes: **285**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **36**
- Wikidata observations: **182**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **282**
- Statistical/reference places: **2194**
- Ranked leading-city candidates: **613**
- Legacy country-specific DB objects: **4**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,ie-cso-towns-2022,ie-telephone-areas,ie-wikipedia-routing-areas,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/IE.zip) / [gazetteer](https://download.geonames.org/export/dump/IE.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/IE/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country IE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_IE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country IE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_IE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries IE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_IE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries IE --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries IE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_IE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-ie-towns --connection "Server=.\SQLEXPRESS;Database=PostalCodes_IE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\ie-cso-towns-2022`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-ie-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_IE;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-ie-wikipedia --connection "Server=.\SQLEXPRESS;Database=PostalCodes_IE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\ie-wikipedia-routing-areas`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries IE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_IE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries IE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_IE;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_IE`.

## Implementation record

- Retrieval: Persisted from eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,ie-cso-towns-2022,ie-telephone-areas,ie-wikipedia-routing-areas,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 321 observations and 285 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_IE].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| IE | IE-D | 2 | Dublin | 53.342068 | -6.251600 | 2964574 | 1024027 | +353 1 | 🟢 |
| IE | IE-D | 20 | Dublin | 53.349722 | -6.260278 | 2964574 | 1024027 | +353 1 | 🟢 |
| IE | IE-D | 22 | Dublin | 53.349722 | -6.260278 | 2964574 | 1024027 | +353 1 | 🟢 |
| IE | IE-D | A41 | Ballyboughal | 53.519500 | -6.266700 | 25BAC4A51E77E5B97C2F51ADDE089CFFDFC35FEEBDB5CA84AB010EDD94CADB9B | 855 | +353 1 | 🟢 |
| IE | IE-D | A42 | Garristown | 53.566073 | -6.384010 | 06ea8799-a432-4fa6-8599-d0ae3d7ccde4 | 619 | +353 1 | 🟢 |
| IE | IE-D | A42Y437 | Garristown Library | 53.566537 | -6.383226 |  |  |  | 🟡 |
| IE | IE-D | A45 | Oldtown | 53.525300 | -6.315600 | fbbdfc33-9a0a-478f-9adf-a4f56dcc8ada | 523 | +353 1 | 🟢 |
| IE | IE-WW | A63 | Greystones | 53.144000 | -6.072000 | 6BBD852A47D56E7C8D039B012960058CD26F7CE5307062426B917F9C5830AD14 | 22009 | +353 1 | 🟢 |
| IE | IE-WW | A67 | Wicklow | 52.975000 | -6.049400 | 8bea8ff1-2ab8-4c62-9d95-5b31e78fa289 | 12957 | +353 404 | 🟢 |
| IE | IE-MN | A75 | Castleblayney | 54.116700 | -6.733300 | 1bc88e3a-8b27-493b-8852-88e01d368f20 | 3926 | +353 42 | 🟢 |

## Country navigation

- [Previous: Indonesia (ID)](../../../asia/id/README.md)
- [Next: Israel (IL)](../../../asia/il/README.md)
