# OS NGD UK postcode ingestion

Research date: 2026-12-12. Implemented adapter; live ingestion and tests are
not executed for the licensed NGD packages.
The adapter library, CLI code and test code compiled successfully.

## Downloaded Code-Point Open archive

The supplied `codepo_gb.zip` is **Code-Point Open**, not the licensed OS NGD
postcode product described below. The bundled licence points to the
[Open Government Licence v3.0](https://www.nationalarchives.gov.uk/doc/open-government-licence/version/3/).
It credits Ordnance Survey, Royal Mail and National Statistics copyright and
database rights for 2026. Preserve those acknowledgements in exports.

The archive was extracted for inspection outside the repository. It contains
120 headerless CSV files, with 1,749,385 unique postcode units verified against
every area's metadata count. It contains Great Britain only; no Northern
Ireland/BT file is supplied. Metadata states `DATASET VERSION NUMBER:
2021.4.0`, `COPYRIGHT DATE: 20261019` and `RM UPDATE DATE: 20261016`;
do not interpret the version-number field as the postcode currency date.

Archive SHA-256:
`2B1718D5F63D4EABB44C61C7B801586908F0CC7CF820844AFFA97ED2CE4C439A`.

After the user confirmed security-team approval for CLI execution, the
`codepoint-open` source was used to ingest this local archive. No source CSV
or ZIP is added to the repository:

```powershell
dotnet run --project src\PostalCodes.Cli -- run --source codepoint-open `
  --countries GB --archive 'C:\Users\voswiti\Downloads\codepo_gb.zip'
```

The adapter validates all rows, duplicate keys and per-file metadata counts
before yielding records. It maps ONS country codes to `GB-ENG`, `GB-SCT` and
`GB-WLS`, retains district and ward codes, normalizes unit postcodes, and
sets `CountryCallingCode=+44`. It does not infer town names or populations.
PQI 90 means coordinates unavailable and produces null latitude/longitude.

British National Grid coordinates are transformed to WGS84 using a
seven-parameter Helmert approximation through the existing projection
library, **not OSTN15**. This is suitable for approximate postcode lookups,
not survey-grade accuracy. The provider PQI and conversion method are
retained in `CoordinateSource`; PQI is not placed in the generic numeric
`CoordinateAccuracy` field because its semantics differ from GeoNames.
Original grid coordinates remain in the user's archive.

Code-Point Open has a source-specific typed bulk upsert path; other source
upserts are unchanged. Stable postcode hashes make retries idempotent.
The initial slow JSON run was stopped and explicitly marked failed, retaining
its committed rows for retry. Imports commit batches, not a whole national
snapshot. Source records absent from future archives are not automatically
deleted.

Focused tests passed: 17 for Code-Point/NGD parsing and licence checks;
the six Code-Point tests passed again after adding the bulk path. Final
database verification confirmed the completed run
`088b5d9b-bc76-4b39-8848-5ccecc9323d4`: 1,749,385 read and written,
zero rejected, and no duplicate postcode units. Duration was approximately
11 minutes 30 seconds. Retrying updated the initial run's committed rows
without duplicating them.

| Constituent country | Imported units | Unknown coordinates |
|---|---:|---:|
| England | 1,495,353 | 855 |
| Scotland | 161,771 | 32 |
| Wales | 92,261 | 1 |
| Total | 1,749,385 | 888 |

Verified samples include `AB10 1AB` at approximately `57.149067, -2.097014`,
`SO16 0AS` at `50.938123, -1.470636`, and `SW1A 1AA` at
`51.501009, -0.141588`. These are postcode locations, not address coordinates.
No BT units were imported. The temporary extraction was removed after
inspection; the original download remains unchanged.

## Availability and recommended route

[GB Postcodes](https://docs.os.uk/osngd/data-structure/administrative-and-statistical-units/gb-postcodes)
provides Royal Mail PAF postcode units for England, Scotland and Wales.
[NI Postcodes](https://docs.os.uk/osngd/data-structure/administrative-and-statistical-units/ni-postcodes)
provides Northern Ireland separately. Both use ISO country `GB`; Northern
Ireland is not part of the Republic of Ireland (`IE`).

Use **Select+Build full CSV Postcode Unit Point packages** for both regions.
The [Features API](https://docs.os.uk/os-apis/accessing-os-apis/os-ngd-api-features)
excludes NI Postcodes and limits requests to 100 features, so it is not the
recommended route for a whole-UK bulk import.
[OS Downloads API](https://docs.os.uk/os-apis/accessing-os-apis/os-downloads-api/getting-started/automating-os-premium-data-downloads)
automates retrieval of packages already ordered through the Data Hub.
The importer does not create recipes or order packages.

## Licence and credentials

The user selected Data Exploration Licence access. This is **not open data
or permission for production, general internal operational use or
redistribution**. Confirm entitlement to both GB and NI postcode packages.
The collection pages describe three-month trials; the current
[DEL page](https://www.ordnancesurvey.co.uk/licensing/data-exploration-licence)
describes six months for OS data and three months for third-party data.
Use the expiry and restrictions in your actual agreement, not an assumed
duration. Follow its security, attribution and return/destruction obligations.

Keep exploration data in a restricted evaluation database and cache, separate
from production and public exports. OS runs require an explicit `--connection`
to avoid silently using the shared default database.
The expiry check blocks subsequent runs;
it does not automatically remove data already imported, block SQL queries or
enforce export restrictions. Arrange expiry cleanup and access controls.

Create an API project with OS Downloads API enabled and set these environment
variables securely, without putting secrets in manifests, command history or
source control:

- `OS_DOWNLOADS_API_KEY`: project API key.
- `OS_GB_POSTCODES_PACKAGE_ID`: GB full CSV postcode-point package ID.
- `OS_NI_POSTCODES_PACKAGE_ID`: NI full CSV postcode-point package ID.
- `OS_DATA_LICENCE_EXPIRES_ON`: confirmed expiry (`yyyy-MM-dd`), using the
  earlier date if the two packages have different entitlement periods.

The API key is sent in the `key` header only to `api.os.uk`. Redirects are
handled manually without forwarding that header to download-storage hosts.
Unexpected hosts fail explicitly. Never paste keys or signed download URLs
into chat or public logs.

## Automatic workflow

After the antivirus issue is resolved through the approved security process:

```powershell
# Use a restricted evaluation connection, not the shared default database.
dotnet run --project src\PostalCodes.Cli -- run --source os-gb-postcodes `
  --countries GB --connection $env:POSTALCODES_CONNECTION_STRING
dotnet run --project src\PostalCodes.Cli -- run --source os-ni-postcodes `
  --countries GB --connection $env:POSTALCODES_CONNECTION_STRING
```

Run both commands from an approved scheduler for repeated retrieval. Each run
checks `/dataPackages/{id}/versions/latest` and downloads that version's ZIP
files. Cached files are keyed by package, version and filename; supplied sizes
and MD5 checksums are verified. `--force-download` refreshes a damaged cache.

Order only Postcode Unit Point CSV files, without related-component or other
feature types. The importer looks for `postcodeunitpoint` CSV filenames and
requires `postcode`, `latitude`, `longitude`, `versionavailabletodate`.
It rejects non-FULL supplies, wrong formats, malformed rows, region mismatches,
duplicate current postcode units and empty supplies. All archives are parsed
before any postal rows are yielded for database upsert. Live package filenames
and responses still need verification against your entitled download.

Superseded rows with `versionavailabletodate` populated are skipped. Full
postcodes are normalized with a single space before the inward code.
Coordinates use the supplied ETRS89 latitude/longitude attributes, avoiding
conversion from British National Grid. `CoordinateSource=os-ngd-etrs89`
preserves that distinction from WGS84; no high-precision datum equivalence
is claimed. NI units must begin `BT` and receive `StateIso=GB-NIR`.
GB units do not receive a guessed constituent country or town.

Post towns, populations and telephone area codes are not supplied by this
adapter. PAF delivery-point counts must not be interpreted as population.
GeoNames GB remains excluded independently of the licensed OS sources.

The existing engine upserts stable source/region/postcode keys in batches;
reruns do not create another observation for the same postcode. It does not
delete previously imported units absent from a later full supply, implement
change-only deletion events, or atomically publish a whole national snapshot.
Use this for initial/evaluation ingestion, not a guarantee that retained
observations are all currently active. A failed database write can leave
earlier committed batches, with the ingestion run marked failed.

## Validation status

Focused tests cover CSV normalization, quoted fields, NI country mapping,
invalid coordinates, wrong regions, superseded rows and licence expiry.
They passed as part of the 17-test focused run. No licensed OS NGD package has been downloaded
or ingested; full-UK coverage and live API behaviour remain unverified.
Compilation passed. To rerun the focused NGD tests:

```powershell
dotnet test tests\PostalCodes.Tests\PostalCodes.Tests.csproj `
  --filter "FullyQualifiedName~OsPostcodeCsvParserTests"
```
