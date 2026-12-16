# Global split GeoNames baseline run

Run date: 2026-12-16.

## Command

```powershell
dotnet run --project src\PostalCodes.Cli -- ingest-geonames-global `
  --max-records 50000 `
  --report artifacts\geonames-global-ingest-report.csv
```

## Iteration result

- GeoNames standard country ZIPs scanned: 125
- Fully ingested in country databases: 115
- Above 50,000 rows and not bulk-ingested: 10
- Failed archives: 0
- Empty archives: 0
- Registered active country databases: 125 (includes six no-system GeoNames
  stub ZIPs retained for ingestion evidence; their documentation folders are
  omitted from the active source taxonomy)
- Canonical rows in `devdb.geo.vwGlobalPostalCode`: 341,779
- Canonical rows with city: 341,779
- Canonical rows with coordinates: 341,779
- Canonical rows with ISO 3166-2 StateIso: 219,033
- Canonical rows with telephone area code: 529
- Canonical rows with population: 7,793

The 10 over-limit archives are intentionally not silently imported:
AE, FR, ID, IN, JP, MX, PE, PL, PT and SG. Their country databases and
registry entries exist, but postal observations remain empty until an
explicit higher-volume workflow is run.

## Database layout

Each ISO uses `PostalCodes_<ISO>`. The control database `devdb` contains
`ingest.CountryDatabase` and the cross-database
`geo.vwGlobalPostalCode` union view. Every country observation table has a
minimal source/country/postcode index and a post-ingest nonclustered
columnstore analytics index.

The source tables retain raw observations. Official/open overlays are separate
sources; canonical winner selection and field-level city/StateIso/coordinate
fallback operate without replacing raw evidence.

## Official/open enrichments applied

- Switzerland/Liechtenstein: swisstopo official locality directory
- French overseas territories and France data: La Poste dataset
- Japan (official adapter implemented; GeoNames country is above the baseline
  threshold, so no full GeoNames baseline was imported)
- US/PR/VI: US Census ZCTA points and place relationships
- Namibia: NamPost postcode/region table
- NANPA: country-wide territory assignments only; US and Canada were not
  assigned from a national plan alone
- Small-country GeoNames populated places for candidate ranking and
  population tie-breaks where the reference archive was below the
  10,000-row enrichment threshold

Population remains city/place evidence and is never relabelled as postcode
population.
