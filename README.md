# PostalCodes Ingest

A .NET 10 ingestion and quality platform for a globally partitioned,
provenance-preserving postal-code warehouse on SQL Server. Raw observations,
detail tiers, statistical places, resolutions and telephone evidence remain
separate from canonical winners.

## Current scope

- `devdb` control database plus active `PostalCodes_<ISO>` country databases.
- A `geo.vwGlobalPostalCode` union and a canonical `geo.vwPostalCode` per
  country.
- Raw observations, full-detail tiers, statistical places, ranked locality
  candidates, resolutions and postcode-to-area-code assignments.
- Global GeoNames/Wikidata/GeoBoundaries/libphonenumber enrichment and
  country-specific official/open sources.
- Generated country READMEs with executed commands, SQL-backed top-10 samples,
  emoji completeness checks and previous/next navigation.
- Idempotent adapters, reproducible ingestion runs, source attribution and
  focused validation tests.

## Documentation navigation

Start with the [global source taxonomy](sources/README.md), then follow the
continent, regional and country indexes:

- [Africa](sources/africa/README.md)
- [Americas](sources/americas/README.md)
  - [North America](sources/americas/north/README.md)
  - [Central America](sources/americas/central/README.md)
  - [South America](sources/americas/south/README.md)
- [Asia](sources/asia/README.md)
- [Europe](sources/europe/README.md)
  - [Northern Europe](sources/europe/north/README.md)
  - [Southern Europe](sources/europe/south/README.md)
  - [Central Europe](sources/europe/central/README.md)
  - [Eastern Europe](sources/europe/east/README.md)
  - [Western Europe](sources/europe/west/README.md)
  - [Europe-wide / EU](sources/europe/international/README.md)
- [Oceania](sources/oceania/README.md)
- [International sources](sources/international/README.md)

Every region index links to its country-specific source page, and each country
page links back to its regional, continental and global indexes.

Raw source observations are retained. This is intentional: postal codes are not
administrative boundaries, and different providers disagree. HASC,
population, timezone, statistical and telephone enrichments are nullable until
an evidence-backed source supplies them.

## Prerequisites

- .NET 10 SDK (NuGet restore is included with the SDK)
- A local SQL Server Express instance named `SQLEXPRESS`
- An existing empty or application-owned database named `devdb`

The default connection is:

```text
Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;
```

Override it per command with `--connection` or set
`POSTALCODES_CONNECTION_STRING`.

## Quick start

```powershell
dotnet build PostalCodes.sln

dotnet run --project src\PostalCodes.Cli -- migrate
dotnet run --project src\PostalCodes.Cli -- list-sources

# One-country smoke test
dotnet run --project src\PostalCodes.Cli -- run `
  --source geonames-postal --countries LI

# Multiple countries
dotnet run --project src\PostalCodes.Cli -- run `
  --source geonames-postal --countries US,DE,FR

# UK statistical references: load before non-UK ingestion
dotnet run --project src\PostalCodes.Cli -- run `
  --source doogal-postcodes --countries GB `
  --archive cache\doogal-postcodes\postcodes.zip
dotnet run --project src\PostalCodes.Cli -- run `
  --source onspd-uk --countries GB,GG,JE,IM `
  --archive 'C:\Users\voswi\Downloads\ONSPD_FEB_2026.zip'

# Split every standard GeoNames ISO archive below the row threshold into
# PostalCodes_<ISO>; register it in devdb and rebuild geo.vwGlobalPostalCode
dotnet run --project src\PostalCodes.Cli -- ingest-geonames-global `
  --max-records 50000 `
  --report artifacts\geonames-global-ingest-report.csv

# Global open cross-reference layers
dotnet run --project src\PostalCodes.Cli -- ingest-geonames-places `
  --countries US,DE,DK
dotnet run --project src\PostalCodes.Cli -- ingest-libphone-geocoding `
  --country DE
dotnet run --project src\PostalCodes.Cli -- ingest-geoboundaries-state `
  --country DE
dotnet run --project src\PostalCodes.Cli -- ingest-eurostat-lau `
  --countries DE,DK

# Re-rank after official statistical places have been imported
dotnet run --project src\PostalCodes.Cli -- rank-cities --countries DE,US

# Register views, then import reviewed evidence after source and place ingestion
dotnet run --project src\PostalCodes.Cli -- register-country-databases `
  --countries AZ,BT,CV,EG,ET,KE,MA,MD,MG
dotnet run --project src\PostalCodes.Cli -- import-reviewed-localities `
  --file sources\international\reviewed-localities.json
dotnet run --project src\PostalCodes.Cli -- import-reviewed-exclusions `
  --file sources\international\reviewed-observation-exclusions.json

# France: official La Poste + INSEE COG/population references and ranking
dotnet run --project src\PostalCodes.Cli -- run `
  --source french-postal-code --countries FR
dotnet run --project src\PostalCodes.Cli -- ingest-fr-references
dotnet run --project src\PostalCodes.Cli -- rank-cities --countries FR
dotnet run --project src\PostalCodes.Cli -- ingest-fr-area-codes

# Germany: municipality corrections and Residents for NULL-population postcodes
dotnet run --project src\PostalCodes.Cli -- ingest-de-references
dotnet run --project src\PostalCodes.Cli -- ingest-de-area-codes
dotnet run --project src\PostalCodes.Cli -- ingest-postal-codes-net --country DE
dotnet run --project src\PostalCodes.Cli -- resolve-de-plz-cities
dotnet run --project src\PostalCodes.Cli -- ingest-wikipedia-enclaves

# Ireland: GeoNames routing-key points and CSO 2022 towns
dotnet run --project src\PostalCodes.Cli -- run --source geonames-postal --countries IE
dotnet run --project src\PostalCodes.Cli -- ingest-ie-towns
dotnet run --project src\PostalCodes.Cli -- ingest-ie-area-codes
dotnet run --project src\PostalCodes.Cli -- ingest-ie-wikipedia

# UK: licensed telephone directories and explicitly low-confidence proximity estimates
dotnet run --project src\PostalCodes.Cli -- ingest-uk-area-codes --licensed-sources-confirmed

# Canada: detail postal records, telephone cities and official 2021 boundaries
dotnet run --project src\PostalCodes.Cli -- run-detail `
  --source dedolist-ca-postal --countries CA
dotnet run --project src\PostalCodes.Cli -- ingest-ca-area-code-geolocation
dotnet run --project src\PostalCodes.Cli -- ingest-statcan-boundaries `
  --directory cache\statcan-boundaries

# Denmark: open postal list and 1989-era mapped historic prefixes
dotnet run --project src\PostalCodes.Cli -- run `
  --source listbase-dk-postal --countries DK
dotnet run --project src\PostalCodes.Cli -- ingest-dk-historic-area-codes

# Correct multi-valued and ward-labelled GB cities using Royal Mail's finder
dotnet run --project src\PostalCodes.Cli -- resolve-gb-royalmail-cities `
  --royal-mail-terms-confirmed
```

Irish matches are approximate point-in-town evidence, not routing-key
populations. Query `stats.vwIrishPostalTownCoverage` for matches and unmatched
observations; see [eircode-cso-ie.md](sources/europe/north/ie/eircode-cso-ie.md). Irish telephone
assignments are low-confidence place matches, not routing-key boundaries; see
[area-codes.md](sources/international/area-codes.md). The Wikipedia importer adds listed
post towns and extracts linked town infobox telephone fields separately; see
[eircode-cso-ie.md](sources/europe/north/ie/eircode-cso-ie.md#wikipedia-routing-towns).

Run `--help` for all options. Downloaded archives are atomically cached under
`cache\<source-id>` and refreshed after the manifest's cache lifetime (24
hours for GeoNames). Add `--force-download` to refresh immediately.

## SQL model

The engine creates:

| Object | Purpose |
|---|---|
| `ingest.DataSource` | Licence, attribution, provider and precedence |
| `ingest.IngestionRun` | Reproducible run status, counts and country selection |
| `geo.PostalCodeObservation` | Source-native record with provenance and enrichment fields |
| `geo.PostalCodeDetail` | Full postcode/address-style tier excluded from compact canonical output |
| `geo.PostalCodeResolution` | Field-level resolutions and exact-source evidence |
| `stats.StatisticalPlace` | Versioned official place, statistical key and population |
| `stats.StatisticalBoundary` | Statistical and administrative polygon evidence |
| `geo.PostalCityCandidate` | Ranked leading/follow-up city evidence |
| `telephony.AreaCodeDefinition` | Country/NPA/NXX-style definitions and source version |
| `telephony.PostalAreaCodeAssignment` | Many-to-many postal and calling-area relationships |
| `geo.vwPostalCityRanking` | Explainable ranked city candidates |
| `geo.vwPostalCode` | Canonical country output with source/field winners |
| `devdb.ingest.CountryDatabase` | Control-plane country database registry |
| `devdb.geo.vwGlobalPostalCode` | Canonical union across active country databases |

The canonical view contains `CountryIso`, `StateIso`, `PostalCode`, `City`,
`Suburb/Address`, `Latitude`, `Longitude`, `HASC`, `HascRegionName`,
`StatKey`, `Population`, `TimeZone`, `CountryCallingCode`, `InternationalAreaCode`
and `AreaCode`, plus source provenance. Country-specific legacy tables are
retained only in the databases that require them.

Query a country directly:

```sql
SELECT TOP (100) *
FROM [PostalCodes_LI].geo.vwPostalCode
WHERE CountryIso = 'LI'
ORDER BY PostalCode, City;
```

Country filters on `geo.vwPostalCode` are pushed into the postcode-key lookup
before selecting the winning source observation. Keep the country projection
from those keys: projecting it only from the winner can make SQL Server rank
all countries before applying the filter. Existing country/postcode and
candidate-ranking indexes support this lookup.

On the local 193-country setup, some `vwGlobalPostalCode` lookups exhaust SQL
Server's query-planning resources. Query the appropriate country database
directly when that happens. Adding country predicates to every union branch
can improve planning, but is not deployed: it would silently hide any
out-of-country rows subsequently inserted into a country database.

## Ingestion from a manifest

```powershell
dotnet run --project src\PostalCodes.Cli -- validate-manifest `
  --manifest sources\international\manifests\geonames.yml

dotnet run --project src\PostalCodes.Cli -- run `
  --manifest sources\international\manifests\geonames.yml --countries AT
```

Each manifest has a paired human-readable source record in `sources\`.
See the [data source catalog](docs/data-sources/catalog.md) for status,
quality, licensing and recommended precedence, and the
[implementation plan](docs/planning/implementation-plan.md) for staged
delivery.

For repeatable city/population and area-code enrichment, follow
[the scrape runbook](docs/operations/scrape-run.md). Official statistics
sources and required population provenance are catalogued in
[official-statistics.md](sources/international/official-statistics.md).

For project structure and setup, use the [documentation index](docs/README.md)
and [local development guide](docs/local-development.md).

Global country research and implementation status are indexed by
[the source taxonomy](sources/README.md) and
[implementation-status.csv](sources/international/implementation-status.csv).

DE output state suffixes are exposed as ISO 3166-2 codes such as `DE-SN`.
Registered cross-border postal aliases use Wikipedia in preference to generic
city/population and telephone enrichments. Jungholz remains `DE/87491` for
postal lookup; its Austrian identity (`AT`, `AT-7`, local postcode `6691`) is
stored separately in `geo.WikipediaEnclaveEnrichment`. The requested
`StateIso = DE-BY` override applies only to this German postal alias, not its
geographic locality. See [wikipedia-enclaves.md](sources/europe/central/de/wikipedia-enclaves.md).
Postal-codes.net supplies municipality overrides and Residents only for
postcodes initially missing population; the German Residents are explicitly
labelled Zensus 2022 nearest-centre postcode estimates, not municipality
totals. See [postal-codes-net.md](sources/europe/central/de/postal-codes-net.md).
When Residents is unavailable, District population is a separately labelled
fallback for otherwise missing population; it is not a postcode population.
Retry previously unmatched records with `ingest-postal-codes-net --country DE
--force-download`.
For records still missing population, the PLZ-PostleitzahlSuche.de Ort
fallback corrects only the city columns; see
[plz-postleitzahlsuche.md](sources/europe/central/de/plz-postleitzahlsuche.md).

Doogal and ONSPD are statistical-reference observations for UK postcodes. Their
OA codes override the statistical key on the output view, while the pre-existing
source priority still selects the locality and coordinates. The Doogal bulk
archive does not contain a Post Town field, so the existing Doogal page
correction remains a later locality enrichment. ONSPD supplies GB/NI postcode
coverage plus `GY`, `IM` and `JE`, which are not present in the Doogal archive.
Crown dependencies are stored as `GG`, `JE` and `IM`; Northern Ireland remains
`GB` with `StateIso = GB-NIR`.

Licensed OS NGD postcode-point ingestion is available through the
`os-gb-postcodes` and `os-ni-postcodes` sources for GB and Northern Ireland.
These are restricted exploration sources, not open-data replacements for
Doogal or ONSPD. See [os-postcodes.md](sources/europe/north/gb/os-postcodes.md) for package setup,
licence-expiry controls, automated downloads and current validation limits.
For a downloaded Code-Point Open GB ZIP, use `run --source codepoint-open
--countries GB --archive <path>`; the data stays outside the repository.
The current base download URL for `codepo_gb.zip` is:

<https://api.os.uk/downloads/v1/products/CodePointOpen/downloads?area=GB&format=CSV&redirect>

This open-data product covers Great Britain, not Northern Ireland.
Royal Mail corrections are stored separately from raw observations and applied
to `City`, `LeadingCity` and `Suburb/Address`. Use `--retry-failed` to retry
previously unresolved postcodes. See
[royal-mail-postcode.md](sources/europe/north/gb/royal-mail-postcode.md).

For remaining NULL or invalid GB correction rows, Google Geocoding is available
under an agreement explicitly permitting storage of returned city names:

```powershell
dotnet run --project src\PostalCodes.Cli -- resolve-gb-google-cities `
  --google-storage-terms-confirmed
```

On Windows the key is read directly from the current user's registry-backed
`GOOGLE_GEOCODING_API_KEY` environment variable using `Environment`.
No credential file is used, and restarting the terminal is not required.
On other platforms the process environment variable is used.
Valid existing corrections and raw observations are unchanged. Google
provenance flows through the existing
output view. See [google-geocoding.md](sources/international/google-geocoding.md) for
matching rules, billing and storage restrictions.

## Adding another source

1. Create a manifest under the appropriate `sources\<continent>\...\<iso2>`
   directory, or `sources\international\manifests` for shared sources.
2. Add a source note in the corresponding country or international directory,
   documenting provider, URL, format, cadence, licence, coverage, limitations
   and field mappings. See [the global source taxonomy](sources/README.md).
3. Implement `ISourceAdapter` in `PostalCodes.Core`.
4. Register the adapter in the CLI (or in a future host's dependency-injection
   container).
5. Add parser tests and, if practical, a deterministic small fixture.
6. Run the source for one country and inspect rejected/run counts before full
   coverage.

Source-specific transforms belong in an adapter. Cross-source joins and manual
code crosswalks belong in separate enrichment populators, never in a
postal-source parser.
