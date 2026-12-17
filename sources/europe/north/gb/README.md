# United Kingdom postal sources

## Country navigation

- [Previous: France (FR)](../../west/fr/README.md)
- [Next: Georgia (GE)](../../../asia/ge/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [GB.zip](https://download.geonames.org/export/zip/GB.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for GB on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `GB`
- **Taxonomy folder:** `europe/north/gb`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `O`
- **Granularity:** U (ONSPD, Code-Point Open)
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
| GB-CPO | Code-Point Open | https://api.os.uk/downloads/v1/products/CodePointOpen/downloads | CSV zip | postcode; easting/northing; admin | OGL v3 | H |
| GB-ONSPD | ONSPD | https://geoportal.statistics.gov.uk/search?q=ONSPD | CSV | latlon; region; country | OGL v3 | H |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Royal Mail PAF is paid. Open fallback: ONS Postcode Directory (`geoportal.statistics.gov.uk`, HTTP 200) and `data.gov.uk` (HTTP 200); Code-Point Open (Ordnance Survey)

## Licence and ingestion note

ONSPD under OGL v3 with Royal Mail and OS caveats; contains Royal Mail data, so check the notice

## Follow-up search

`ONS Postcode Directory download licence Royal Mail`

## Current database snapshot

- Canonical observations: **27450**
- Unique postcodes: **3002**
- Separate detail-tier rows: **3607346**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **238**
- Telephone-area assignments: **15864**
- Statistical/reference places: **6387**
- Ranked leading-city candidates: **211587**
- Legacy country-specific DB objects: **6**
- Persisted sources: doogal-postcodes,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,onspd-uk
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/GB.zip) / [gazetteer](https://download.geonames.org/export/dump/GB.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/GB/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country GB --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GB;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country GB --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GB;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries GB --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GB;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run-detail --source doogal-postcodes --countries GB --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GB;Integrated Security=True;TrustServerCertificate=True;" --archive cache\doogal-postcodes.zip`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries GB --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries GB --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GB;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run-detail --source onspd-uk --countries GB --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GB;Integrated Security=True;TrustServerCertificate=True;" --archive cache\onspd-uk.zip`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries GB --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GB;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_GB`.

## Implementation record

- Retrieval: Persisted from doogal-postcodes,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,onspd-uk; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 27450 observations and 3002 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_GB].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| GB | GB-SCT | AB10 | Aberdeen | 57.143700 | -2.098100 | 2657832 | 198590 | +44 1224 | 🟢 |
| GB | GB-SCT | AB11 | Aberdeen | 57.143700 | -2.098100 | 2657832 | 198590 | +44 1224 | 🟢 |
| GB | GB-SCT | AB12 | Aberdeen | 57.143700 | -2.098100 | 2657832 | 198590 | +44 1224 | 🟢 |
| GB | GB-SCT | AB13 | Aberdeen | 57.108600 | -2.239200 | 2657832 | 198590 | +44 1224 | 🟢 |
| GB | GB-SCT | AB14 | Peterculter | 57.099300 | -2.265900 | 2640352 | 4560 | +44 | 🟢 |
| GB | GB-SCT | AB15 | Aberdeen | 57.137800 | -2.166300 | 2657832 | 198590 | +44 1224 | 🟢 |
| GB | GB-SCT | AB16 | Aberdeen | 57.160000 | -2.156700 | 2657832 | 198590 | +44 1224 | 🟢 |
| GB | GB-SCT | AB21 | Aberdeen | 57.211100 | -2.203700 | 2657832 | 198590 | +44 1224 | 🟢 |
| GB | GB-SCT | AB22 | Kintore | 57.186500 | -2.121400 | 2645358 | 4680 | +44 1224 | 🟢 |
| GB | GB-SCT | AB23 | Balmedie | 57.250500 | -2.061600 | 2656454 | 2520 | +44 1224 | 🟢 |

## Country navigation

- [Previous: France (FR)](../../west/fr/README.md)
- [Next: Georgia (GE)](../../../asia/ge/README.md)
