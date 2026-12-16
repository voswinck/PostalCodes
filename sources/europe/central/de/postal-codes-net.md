# Postal-codes.net municipality and Residents enrichment

The reusable client requests
`https://postal-codes.net/codes/<country-slug>/<postal-code>/`.
For Germany, use `germany` and preserve all five postcode digits, including
leading zeros. The parser checks both the page heading and canonical URL
against the requested country/postcode before extracting `Municipality` and
`Residents` from `dl.stats > div.stat` label/value pairs.
If Residents is absent, blank or marked unavailable, `District population`
is used as a separately labelled fallback. Invalid numeric Residents values
fail explicitly rather than silently switching geography. Density is never
used as population.

## Run

```powershell
dotnet run --project src\PostalCodes.Cli -- migrate
dotnet run --project src\PostalCodes.Cli -- ingest-postal-codes-net --country DE
# Retry previously unmatched population records with the district fallback
dotnet run --project src\PostalCodes.Cli -- ingest-postal-codes-net --country DE --force-download
```

Only postcodes with NULL `Population` in `geo.vwPostalCode` are selected.
Matching pages must contain a municipality and an integer Residents or
District population value. The service stores evidence in
`geo.PostalCodesNetEnrichment`, keeping `Residents` and `DistrictPopulation`
in separate columns; the
view overrides `City` and `LeadingCity` with that municipality and fills
only missing population. Existing populations and raw source observations
are unchanged. DE `StateIso` is prefixed with `DE-` in the output view;
NULL states stay NULL and already-prefixed states are not prefixed twice.

Requests are sequential, separated by at least 250 ms, with a 30-second
HTTP timeout and up to three attempts for HTTP 429/5xx. Successful HTML
is atomically cached under `cache\postal-codes-net\<country>`.
Each lookup is committed separately with its URL, retrieval timestamp,
response hash and matched/missing-stats/not-found status. Reruns skip
previous attempts; `--force-download` retries still-missing populations
and refreshes their cached pages. Malformed/mismatched pages and HTTP
errors other than 404 fail explicitly. Optional `--limit` bounds a run.

Other countries may be requested using their ISO code and site slug:
`ingest-postal-codes-net --country <ISO> --country-slug <site-slug>`.
Their HTML must use the same Municipality/population structure; coverage,
geography and licensing must be reviewed before importing them.

## Population meaning and attribution

The German pages identify Residents as **Zensus 2022 postcode estimates**
derived by assigning 100-metre census grid cells to the nearest postcode
centre. They are not official postcode-boundary counts or municipality
populations, even when the page names a municipality. The source pages
contain some contradictory map explanatory text; use their explicit
census methodology rather than treating every number as a municipal total.

The importer retains `PopulationYear=2022` only where the page's source note
explicitly mentions Zensus 2022, and labels `PopulationGeography` as a
nearest-centre postcode-grid estimate. Pages without that note retain an
unknown year/geography label. These estimates do not enter statistical-place
ranking or replace existing official municipality populations.

District fallback values are totals for the named Kreis/district, not the
postcode or municipality. They are exposed only when other population sources
and Residents are missing, with an explicit district `PopulationGeography`
label. `PopulationYear` is read from a matching District population table
cell's dated `.vs` annotation; absent dates stay NULL and never inherit a
Zensus 2022 year. The inspected pages attribute district population to
Wikidata. For example, `10850` names Berlin and supplies 3,913,644 residents
for the district, dated 2025-12-31.

On 2026-12-15 the site's robots file allowed crawling. This is not a blanket
redistribution licence. The inspected pages attribute census data to the
Statistisches Bundesamt and regional statistics to the federal/state
statistical offices under Datenlizenz Deutschland 2.0. Retain postal-codes.net
as the compilation/derivation source and the named upstream providers and
licence in exports; review the actual applicable licence and site terms.

- [Robots](https://postal-codes.net/robots.txt)
- [Example: 01054](https://postal-codes.net/codes/germany/01054/)
- [Official German statistical references](../../../international/official-statistics.md#germany--destatis)

## Initial Residents-only DE run (2026-12-15)

All 1,099 initially NULL-population DE postcodes were attempted:

| Result | Postcodes |
|---|---:|
| Municipality and Residents matched | 852 |
| Required statistics absent | 246 |
| Page not found (87491) | 1 |

The output retains 10,815 DE postcodes and the 9,716 previously populated
records; 247 still have NULL population. All 852 matches project the scraped
municipality in both `City` and `LeadingCity` and the Residents value in
`Population`. No unattempted NULL-population postcodes remain. All non-NULL
DE state values are valid prefixed ISO 3166-2 codes; the single unknown state
remains NULL.

Example: `01054` now projects `DE-SN`, `Dresden` in both city columns,
`Population=13172`, and `PopulationYear=2022`, with the postcode-estimate
geography label. The raw GeoNames organisation name is preserved separately.
`01264` remains unchanged apart from its state prefix because the page lacks
required statistics.

The CLI built with zero warnings/errors, and all 18 focused parser/client
tests passed. Interrupted imports resumed from committed lookup evidence.

## District fallback retry (2026-12-15)

The 247 remaining NULL-population DE postcodes were retried with fresh pages:
246 matched using District population; only `87491` remained unavailable.
There are now 852 Residents-based and 246 district-based source corrections.
The DE output retains 10,815 rows, of which 10,814 have population.

`10850` now projects `Berlin` in both city columns, `Population=3913644`,
`PopulationYear=2025`, and
`PopulationGeography=district population: Berlin (postal-codes.net fallback; not postcode population)`.
Its raw Residents field remains NULL and DistrictPopulation stores the total.
`01264` similarly uses Dresden's district population 564,904 for 2024.
The unmatched `87491` retains `Jungholz` from the city-only PLZ fallback.

Comparison across all 26 output columns confirmed 246 intended population,
municipality and provenance changes, with all 10,568 previously populated
records and all unrelated fields unchanged. The CLI built without warnings
or errors; all 38 focused scraper tests passed. Two repeated exact DE queries
completed in 6.079 and 5.716 seconds.

## Query performance

The exact `SELECT * FROM geo.vwPostalCode WHERE CountryIso = 'DE'` query was
measured before and after the 2026-12-15 view correction. Previously the
country filter ran after winner selection for all 3,699,610 observations;
execution took 170.3 seconds. Projecting the country from the postcode keys
allows filtering before that selection and uses existing indexed seeks.
No additional indexes or materialized data were necessary.

Instrumented execution fell to 6.2 seconds; three subsequent executions of
the exact uninstrumented query took 3.405, 4.485 and 3.294 seconds. All 10,815
DE rows and all 26 output columns were compared against the pre-change
snapshot with zero differences. Timings depend on server load and cache.
