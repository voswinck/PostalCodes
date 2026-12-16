# Progress details — 01-upgrade-entire-solution

## 2026-12-11 execution

### Changes

- Retargeted `src/PostalCodes.Core`, `src/PostalCodes.SqlServer`, `src/PostalCodes.Cli`, and `tests/PostalCodes.Tests` from `net8.0` to `net10.0`.
- Updated CLI direct packages `Microsoft.Extensions.Hosting` and `Microsoft.Extensions.Http` from `8.0.1` to `10.0.16`.
- Removed test-project `System.Net.Http` 4.3.4 and `System.Text.RegularExpressions` 4.3.1 because both are supplied by the net10.0 framework.
- Preserved all other direct package versions and all project references. No CPM files, framework-conditional code, France-data feature work, scrape execution, database migration, or enrichment work were introduced.

### Toolchain and validation

All commands were run in `C:\Code\PostalCodes` on Windows with active SDK `10.0.405` (`dotnet --version`, exit 0). `validate_dotnet_sdk_installation` returned a compatible SDK and no Visual Studio MSBuild; `dotnet` is the applicable build tool for these SDK-style projects.

| Command | Exit | Result |
|---|---:|---|
| `dotnet restore C:\Code\PostalCodes\PostalCodes.sln` | 0 | Four-project restore succeeded; CLI restored changed package graph and remaining projects were current. |
| `dotnet build C:\Code\PostalCodes\PostalCodes.sln --no-restore -c Release` | 0 | Whole solution built; 0 warnings, 0 errors; all four DLLs emitted under `bin\Release\net10.0`. |
| `dotnet test C:\Code\PostalCodes\tests\PostalCodes.Tests\PostalCodes.Tests.csproj --no-build --no-restore -c Release` | 0 | VSTest/xUnit v2 on net10.0: 20 passed, 0 failed, 0 skipped, duration 312 ms. |
| `dotnet run --no-build -c Release --project C:\Code\PostalCodes\src\PostalCodes.Cli -- --help` | 0 | CLI startup/help succeeded and listed migrate, list-sources, validate-manifest, run, ingest, and ranking commands. |
| `dotnet run --no-build -c Release --project C:\Code\PostalCodes\src\PostalCodes.Cli -- list-sources` | 0 | Read-only CLI behavior succeeded; listed enabled `geonames-postal` source. |
| `dotnet list C:\Code\PostalCodes\PostalCodes.sln package` | 0 | Resolved requested direct versions; removed framework-provided packages are absent. |

A final source scan found no remaining net8.0 target frameworks or the removed/old package declarations. No build/test warnings require action.

## Behavioral API review

- Reviewed all 26 `Api.0003` `System.Uri` notices (Core 8, SqlServer 12, Tests 6).
- The affected values are absolute HTTPS source URLs, HTTPS-relative archive names, and fixed test URLs. The production code uses `Uri.LocalPath` only for cache filename selection and passes Uri values to HttpClient.
- Disposition: applicable but low impact/advisory; no malformed/platform-path trigger or contract change requiring a code edit was found.
- Evidence performed: all existing 20 xUnit tests passed on net10.0, including `GeoNamesPostalAdapterTests` covering Uri use; CLI `--help` and read-only `list-sources` passed on the Release net10.0 build.
- Remaining user check: none required for the validated path. Download/cache behavior against live external endpoints was intentionally not exercised because this task excludes scrape/network-data work; normal endpoint behavior remains within the existing operational smoke workflow.

## CPM follow-up

Central Package Management remains intentionally deferred. Once the migrated solution is stable on its single net10.0 TFM, CPM can be adopted separately without migration-time `VersionOverride` friction.

## Review

- IntegrityReviewer verdict: **PASS**; no blocking or advisory findings.
- Review record: `C:\Code\PostalCodes\.github\upgrades\scenarios\dotnet-version-upgrade\tasks\01-upgrade-entire-solution\review.md`
