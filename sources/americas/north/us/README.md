# United States postal sources

## Navigation

- [Up: North Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [US.zip](https://download.geonames.org/export/zip/US.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify free archive:** [country download portal](https://www.geoapify.com/data-share/postcodes/) — currently listed for this country; source-specific licence and attribution apply. See the [Geoapify source note](../../../international/geoapify-postal-codes.md).
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `US`
- **Taxonomy folder:** `americas/north/us`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `O`
- **Granularity:** A (ZCTA), U (paid)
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
| census-zcta-gaz | US Census Bureau | https://www2.census.gov/geo/docs/maps-data/data/gazetteer/2025_Gazetteer/2025_Gaz_zcta_national.zip | pipe-txt-zip | P:-; S:-; L:Y; T:-; N:- | public domain | H |
| census-zcta-place-rel | US Census Bureau | https://www2.census.gov/geo/docs/maps-data/data/rel2020/zcta520/tab20_zcta520_place20_natl.txt | pipe-txt | P:Y; S:d; L:-; T:-; N:- | public domain | H |
| acs-api | US Census Bureau | https://api.census.gov/data/2023/acs/acs5?get=B01003_001E&for=zip%20code%20tabulation%20area:* | json | P:-; S:-; L:-; T:-; N:Y | public domain | M |
| hud-usps-crosswalk | HUD | https://www.huduser.gov/hudapi/public/usps | json-api | P:Y; S:Y; L:-; T:-; N:- | HUD terms (check) | M |
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/US.zip | tab-txt-zip | P:Y; S:Y; L:Y; T:-; N:- | CC BY 4.0 | H |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

USPS ZIP (no free full dataset); Census ZCTA boundaries (`census.gov`, HTTP 200); HUD USPS crosswalk; GN US

## Licence and ingestion note

Census data is public domain; USPS data is licensed

## Follow-up search

`Census ZCTA cartographic boundary files`

## GeoNames fallback validation

2026-12-16 live probe: 10,000 records, 10,000 unique postcodes, 0 invalid, 100% city, ISO StateIso, and coordinates. Scope: bounded 10,000-row sample. No telephone area-code or population data are present.

## Current database snapshot

- Canonical observations: **75143**
- Unique postcodes: **41499**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **241**
- Telephone-area assignments: **68018**
- Statistical/reference places: **31734**
- Ranked leading-city candidates: **182927**
- Persisted sources: census-zcta,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,nanpa-npa,ravisorg-us-area-code-cities
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/US.zip) / [gazetteer](https://download.geonames.org/export/dump/US.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/US/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country US --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country US --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source census-zcta --countries US --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\census-zcta`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries US --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries US --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-nanpa-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\nanpa`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-us-area-code-geolocation --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\us-area-codes`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries US --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_US`.

## Implementation record

- Retrieval: Persisted from census-zcta,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,nanpa-npa,ravisorg-us-area-code-cities; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 75143 observations and 41499 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.
