# US Virgin Islands postal sources

## Country navigation

- [Previous: British Virgin Islands (VG)](../vg/README.md)
- [Next: Vietnam (VN)](../../../asia/vn/README.md)


## Navigation

- [Up: North Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [VI.zip](https://download.geonames.org/export/zip/VI.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for VI on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `VI`
- **Taxonomy folder:** `americas/north/vi`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
- **Granularity:** A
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
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/VI.zip | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | M |
| census-zcta-gaz | US Census Bureau | https://www2.census.gov/geo/docs/maps-data/data/gazetteer/2025_Gazetteer/2025_Gaz_zcta_national.zip | pipe-txt-zip | P:-; S:-; L:p(6 rows); T:-; N:- | public domain | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | csv | P:-; S:-; L:-; T:Y(340); N:- | terms unverified | H |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

USPS ZIP, see US; GN VI

## Licence and ingestion note

see US

## Follow-up search

`see US`

## Telephone implementation

`ingest-nanpa-area-codes` imports active NANPA definitions. This country has a country-wide NANP area code or overlay set, so assignments are safe once postal observations exist. US/Canada are intentionally excluded from ZIP/FSA assignment because NANPA provides no postal geography.

## Current database snapshot

- Canonical observations: **31**
- Unique postcodes: **19**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **9**
- Google exact-postcode resolutions: **1**
- Telephone-area assignments: **22**
- Statistical/reference places: **8**
- Ranked leading-city candidates: **23**
- Legacy country-specific DB objects: **0**
- Persisted sources: census-zcta,geonames-global-baseline,geonames-places,nanpa-npa,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/VI.zip) / [gazetteer](https://download.geonames.org/export/dump/VI.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/VI/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country VI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country VI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source census-zcta --countries VI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\census-zcta`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries VI --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries VI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-nanpa-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\nanpa`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries VI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VI;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries VI --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VI;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_VI`.

## Implementation record

- Retrieval: Persisted from census-zcta,geonames-global-baseline,geonames-places,nanpa-npa,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 31 observations and 19 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_VI].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| VI |  | 00801 | St Thomas | 18.348400 | -64.974000 |  |  | +1 340 | 🟡 |
| VI |  | 0080100804 | Charlotte Amalie | 18.350000 | -64.950000 | 4795467 | 20000 |  | 🟡 |
| VI |  | 00802 | Charlotte Amalie | 18.341326 | -64.933675 | 4795467 | 20000 | +1 340 | 🟡 |
| VI |  | 00803 | St Thomas | 18.322300 | -64.963700 |  |  | +1 340 | 🟡 |
| VI |  | 00804 | St Thomas | 18.322300 | -64.963700 |  |  | +1 340 | 🟡 |
| VI |  | 00805 | St Thomas | 18.322300 | -64.963700 |  |  | +1 340 | 🟡 |
| VI |  | 00820 | Christiansted | 17.750000 | -64.750000 | 4795479 | 1866 | +1 340 | 🟡 |
| VI |  | 00821 | Christiansted | 17.750000 | -64.750000 | 4795479 | 1866 | +1 340 | 🟡 |
| VI |  | 00822 | Christiansted | 17.750000 | -64.750000 | 4795479 | 1866 | +1 340 | 🟡 |
| VI |  | 00823 | Christiansted | 17.750000 | -64.750000 | 4795479 | 1866 | +1 340 | 🟡 |

## Country navigation

- [Previous: British Virgin Islands (VG)](../vg/README.md)
- [Next: Vietnam (VN)](../../../asia/vn/README.md)
