# PostalCodes Ingest

A .NET 8 ingestion engine for building a traceable global postal-code database
on SQL Server. The initial implementation ingests the GeoNames postal-code
dump; the source and adapter boundaries are prepared for country-specific
downloads, web scrapers, REST APIs and enrichment populators.

## Current scope

- SQL Server schema for source provenance, ingestion runs and postal-code
  observations.
- Idempotent GeoNames ZIP ingestion, including `allCountries.zip` and full
  CA/NL archives.
- Configurable source manifests and one-file source documentation.
- A ranked compatibility view exposing the requested fields.
- Validation tests and a repeatable command-line workflow.

Raw source observations are retained. This is intentional: postal codes are not
administrative boundaries, and different providers disagree. HASC,
population, timezone, statistical and telephone enrichments are nullable until
an evidence-backed source supplies them.

## Prerequisites

- .NET 8 SDK
- SQL Server reachable as `localhost`
- Existing empty or application-owned database `devdb`

The default connection is:

```text
Server=localhost;Database=devdb;Integrated Security=True;TrustServerCertificate=True;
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

# Global GeoNames baseline (GB is excluded for licence reasons)
dotnet run --project src\PostalCodes.Cli -- run --source geonames-postal

# Re-rank after official statistical places have been imported
dotnet run --project src\PostalCodes.Cli -- rank-cities --countries DE,US

# France: official La Poste + INSEE COG/population references and ranking
dotnet run --project src\PostalCodes.Cli -- run `
  --source french-postal-code --countries FR
dotnet run --project src\PostalCodes.Cli -- ingest-fr-references
dotnet run --project src\PostalCodes.Cli -- rank-cities --countries FR
dotnet run --project src\PostalCodes.Cli -- ingest-fr-area-codes

# Germany: municipality corrections and Residents for NULL-population postcodes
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

# Correct multi-valued and ward-labelled GB cities using Royal Mail's finder
dotnet run --project src\PostalCodes.Cli -- resolve-gb-royalmail-cities `
  --royal-mail-terms-confirmed
```

Irish matches are approximate point-in-town evidence, not routing-key
populations. Query `stats.vwIrishPostalTownCoverage` for matches and unmatched
observations; see [eircode-cso-ie.md](sources/eircode-cso-ie.md). Irish telephone
assignments are low-confidence place matches, not routing-key boundaries; see
[area-codes.md](sources/area-codes.md). The Wikipedia importer adds listed
post towns and extracts linked town infobox telephone fields separately; see
[eircode-cso-ie.md](sources/eircode-cso-ie.md#wikipedia-routing-towns).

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
| `stats.StatisticalPlace` | Versioned official place, statistical key and population |
| `geo.PostalCityCandidate` | Ranked leading/follow-up city evidence |
| `geo.PostalCodesNetEnrichment` | Postcode-specific municipality/Residents evidence and lookup status |
| `geo.PlzPostleitzahlCity` | City-only Ort fallback for DE records still missing population |
| `geo.WikipediaEnclaveEnrichment` | Verified enclave postal aliases, geographic identity, municipality population and telephone evidence |
| `telephony.AreaCodeDefinition` | Country/NPA/NXX-style definitions and source version |
| `telephony.PostalAreaCodeAssignment` | Many-to-many postal and calling-area relationships |
| `telephony.UkTelephoneDirectoryEntry` | Versioned UK directory places, points and page hashes |
| `telephony.vwUkPostalAreaCodeEstimate` | UK proximity estimates with explicit quality warnings |
| `geo.vwPostalCityRanking` | Explainable ranked city candidates |
| `geo.vwPostalCode` | Ranked output shaped for future API use |

The output view contains `CountryISO`, `StateISO`, `PostalCode`, `City`,
`Suburb/Address`, `Latitude`, `Longitude`, `HASC`, `HascRegionName`,
`StatKey`, `Population`, `TimeZone`, `CountryCallingCode`, `InternationalAreaCode`
and `AreaCode`, plus source provenance.

Query a result:

```sql
SELECT TOP (100) *
FROM geo.vwPostalCode
WHERE CountryIso = 'LI'
ORDER BY PostalCode, City;
```

Country filters on `geo.vwPostalCode` are pushed into the postcode-key lookup
before selecting the winning source observation. Keep the country projection
from those keys: projecting it only from the winner can make SQL Server rank
all countries before applying the filter. Existing country/postcode and
candidate-ranking indexes support this lookup.

## Ingestion from a manifest

```powershell
dotnet run --project src\PostalCodes.Cli -- validate-manifest `
  --manifest sources\manifests\geonames.yml

dotnet run --project src\PostalCodes.Cli -- run `
  --manifest sources\manifests\geonames.yml --countries AT
```

Each manifest has a paired human-readable source record in `sources\`.
See [DATA_SOURCES.md](DATA_SOURCES.md) for status, quality, licensing and
recommended precedence, and [IMPLEMENTATION_PLAN.md](IMPLEMENTATION_PLAN.md)
for staged delivery.

For repeatable city/population and area-code enrichment, follow
[SCRAPE_RUN.md](SCRAPE_RUN.md). Official statistics sources and required
population provenance are catalogued in
[official-statistics.md](sources/official-statistics.md).

DE output state suffixes are exposed as ISO 3166-2 codes such as `DE-SN`.
Registered cross-border postal aliases use Wikipedia in preference to generic
city/population and telephone enrichments. Jungholz remains `DE/87491` for
postal lookup; its Austrian identity (`AT`, `AT-7`, local postcode `6691`) is
stored separately in `geo.WikipediaEnclaveEnrichment`. The requested
`StateIso = DE-BY` override applies only to this German postal alias, not its
geographic locality. See [wikipedia-enclaves.md](sources/wikipedia-enclaves.md).
Postal-codes.net supplies municipality overrides and Residents only for
postcodes initially missing population; the German Residents are explicitly
labelled Zensus 2022 nearest-centre postcode estimates, not municipality
totals. See [postal-codes-net.md](sources/postal-codes-net.md).
When Residents is unavailable, District population is a separately labelled
fallback for otherwise missing population; it is not a postcode population.
Retry previously unmatched records with `ingest-postal-codes-net --country DE
--force-download`.
For records still missing population, the PLZ-PostleitzahlSuche.de Ort
fallback corrects only the city columns; see
[plz-postleitzahlsuche.md](sources/plz-postleitzahlsuche.md).

Licensed OS NGD postcode-point ingestion is available through the
`os-gb-postcodes` and `os-ni-postcodes` sources for GB and Northern Ireland.
These are restricted exploration sources, not open-data replacements for
GeoNames. See [os-postcodes.md](sources/os-postcodes.md) for package setup,
licence-expiry controls, automated downloads and current validation limits.
For a downloaded Code-Point Open GB ZIP, use `run --source codepoint-open
--countries GB --archive <path>`; the data stays outside the repository.
This open-data product covers Great Britain, not Northern Ireland.
Royal Mail corrections are stored separately from raw observations and applied
to `City`, `LeadingCity` and `Suburb/Address`. Use `--retry-failed` to retry
previously unresolved postcodes. See
[royal-mail-postcode.md](sources/royal-mail-postcode.md).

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
output view. See [google-geocoding.md](sources/google-geocoding.md) for
matching rules, billing and storage restrictions.

## Adding another source

1. Create a manifest under `sources\manifests`.
2. Add `sources\<source>.md` documenting provider, URL, format, cadence,
   licence, coverage, limitations and field mappings.
3. Implement `ISourceAdapter` in `PostalCodes.Core`.
4. Register the adapter in the CLI (or in a future host's dependency-injection
   container).
5. Add parser tests and, if practical, a deterministic small fixture.
6. Run the source for one country and inspect rejected/run counts before full
   coverage.

Source-specific transforms belong in an adapter. Cross-source joins and manual
code crosswalks belong in separate enrichment populators, never in a
postal-source parser.
