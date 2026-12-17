# Puerto Rico postal sources

## Country navigation

- [Previous: Pitcairn Islands (PN)](../../../oceania/pn/README.md)
- [Next: Palestine (PS)](../../../asia/ps/README.md)


## Navigation

- [Up: North Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [PR.zip](https://download.geonames.org/export/zip/PR.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for PR on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `PR`
- **Taxonomy folder:** `americas/north/pr`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A (ZCTA)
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
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/PR.zip | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | H |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | csv | P:-; S:-; L:-; T:Y(787/939); N:- | terms unverified | H |
| census-zcta-place-rel | US Census Bureau | https://www2.census.gov/geo/docs/maps-data/data/rel2020/zcta520/tab20_zcta520_county20_natl.txt | pipe-txt | P:p; S:-; L:-; T:-; N:- | public domain | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

USPS ZIP; Census ZCTA; GN PR

## Licence and ingestion note

see US

## Follow-up search

`see US`

## Telephone implementation

`ingest-nanpa-area-codes` imports active NANPA definitions. This country has a country-wide NANP area code or overlay set, so assignments are safe once postal observations exist. US/Canada are intentionally excluded from ZIP/FSA assignment because NANPA provides no postal geography.

## Current database snapshot

- Canonical observations: **319**
- Unique postcodes: **180**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **10**
- Google exact-postcode resolutions: **48**
- Telephone-area assignments: **618**
- Statistical/reference places: **228**
- Ranked leading-city candidates: **501**
- Legacy country-specific DB objects: **0**
- Persisted sources: census-zcta,geonames-global-baseline,geonames-places,nanpa-npa,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/PR.zip) / [gazetteer](https://download.geonames.org/export/dump/PR.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/PR/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country PR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country PR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source census-zcta --countries PR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\census-zcta`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries PR --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries PR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-nanpa-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\nanpa`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries PR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries PR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PR;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_PR`.

## Implementation record

- Retrieval: Persisted from census-zcta,geonames-global-baseline,geonames-places,nanpa-npa,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 319 observations and 180 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_PR].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| PR |  | 00601 | Adjuntas | 18.180555 | -66.749961 | 4562485 | 5080 | +1 787 | 🟡 |
| PR |  | 00602 | Aguada | 18.352927 | -67.177532 | 4562502 | 4040 | +1 787 | 🟡 |
| PR |  | 00603 | Aguadilla | 18.428833 | -67.153972 | 4562506 | 16073 | +1 787 | 🟡 |
| PR |  | 00604 | Aguadilla | 18.427400 | -67.154100 | 4562506 | 16073 | +1 787 | 🟡 |
| PR |  | 00605 | Aguadilla | 18.427400 | -67.154100 | 4562506 | 16073 | +1 787 | 🟡 |
| PR |  | 00606 | Maricao | 18.158320 | -66.932928 | 4566178 | 1172 | +1 787 | 🟡 |
| PR |  | 00610 | Añasco | 18.289616 | -67.117951 | 4562600 | 6136 | +1 787 | 🟡 |
| PR |  | 00611 | Cayuco | 18.276316 | -66.807165 | 4563376 | 1284 | +1 787 | 🟡 |
| PR |  | 00612 | Arecibo | 18.416727 | -66.700090 | 4562635 | 87754 | +1 787 | 🟡 |
| PR |  | 00613 | Arecibo | 18.472400 | -66.715700 | 4562635 | 87754 | +1 787 | 🟡 |

## Country navigation

- [Previous: Pitcairn Islands (PN)](../../../oceania/pn/README.md)
- [Next: Palestine (PS)](../../../asia/ps/README.md)
