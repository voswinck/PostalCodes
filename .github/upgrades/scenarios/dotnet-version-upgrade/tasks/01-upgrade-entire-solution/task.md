# 01-upgrade-entire-solution: Upgrade the complete solution to net10.0

Verify the available .NET 10 SDK and any global toolchain configuration, then retarget `PostalCodes.Core`, `PostalCodes.SqlServer`, `PostalCodes.Cli`, and `PostalCodes.Tests` together to net10.0. Keep the existing SDK-style project structure and application behavior. Apply package changes per project, limited to compatibility with net10.0; this includes evaluating the two recommended Microsoft.Extensions package updates in the CLI and resolving the framework-provided `System.Net.Http` and `System.Text.RegularExpressions` references in the test project inline. Do not introduce Central Package Management or broaden the migration with optional modernization of compatible or merely deprecated packages.

Review the assessment's 26 behavioral-change notices around `System.Uri` in Core, SqlServer, and Tests for applicability while repairing any compilation or runtime incompatibilities discovered by the migration. The assessment contains no binary- or source-incompatible APIs, so these notices are advisory rather than automatic code changes. Preserve existing test project references and validate the complete dependency graph after the atomic update.

**Done when**: All four projects target net10.0; restore succeeds; only net10.0 compatibility-required package changes are present; unsupported framework-provided references are resolved inline; existing behavior is preserved; the entire solution builds with zero errors; and the existing applicable test suite passes. Central Package Management remains deferred, with adoption recorded as a post-migration recommendation: once projects are SDK-style and on a single TFM, CPM can be added without migration-time VersionOverride friction.

## Execution research (confirmed 2026-12-11)

- Scope is exactly four SDK-style projects: `src/PostalCodes.Core/PostalCodes.Core.csproj` (leaf), `src/PostalCodes.SqlServer/PostalCodes.SqlServer.csproj` (depends on Core), `src/PostalCodes.Cli/PostalCodes.Cli.csproj` (depends on Core + SqlServer), and `tests/PostalCodes.Tests/PostalCodes.Tests.csproj` (depends on Core + SqlServer).
- Every project declares `<TargetFramework>net8.0</TargetFramework>` directly; no `Directory.Build.props`, `Directory.Packages.props`, or `global.json` exists. Retarget each value in place to `net10.0`.
- A compatible .NET 10 SDK was found by `validate_dotnet_sdk_installation`; no Visual Studio MSBuild is present/required. Use `dotnet restore/build/test` because all projects are SDK-style and contain no special Visual Studio build requirements.
- Package definitions are per-project (no CPM). Required package actions:
  - CLI: update `Microsoft.Extensions.Hosting` and `Microsoft.Extensions.Http` from `8.0.1` to assessment recommendation `10.0.16`.
  - Tests: remove `System.Net.Http` 4.3.4 and `System.Text.RegularExpressions` 4.3.1 because net10.0 supplies both assemblies.
  - Leave `NetTopologySuite.IO.ShapeFile` 2.1.0 and `xunit` 2.5.3 unchanged: their notices are optional/deprecation-only, not compatibility requirements.
  - Preserve all other direct package versions and project references.
- No `// STUB:` markers were found in the solution.
- Build-order evidence: Core → SqlServer → CLI/Tests. However, this task explicitly requests an all-at-once/atomic upgrade and final validation, so no intermediate partial retargeted state will be retained.
- CLI runtime validation will be non-data-mutating: run `dotnet run --no-build --project src\PostalCodes.Cli -- --help` and a read-only source listing command (for example `list-sources`) after the net10.0 build; do not run scrape/migrate/enrichment workflows or begin France data work.

## Behavioral API review

- Assessment `Api.0003` reports 26 `System.Uri` behavioral-change notices: 8 in Core, 12 in SqlServer, and 6 in Tests. The affected constructors consume configured HTTPS download URLs, relative file names, HTML-decoded HTTPS links, and fixed `https://example.test/...` values; `LocalPath` is used only to derive a cached file name and the Uri values are passed to `HttpClient`.
- Authoritative migration reference: the assessment's linked [.NET version upgrade guidance](https://go.microsoft.com/fwlink/?linkid=2265227), plus the local occurrence details captured by `query_dotnet_assessment`.
- Disposition: **applicable, low impact / advisory**. Inputs reviewed are absolute HTTPS URLs or a relative segment combined with an absolute HTTPS base, with no observed platform-path or malformed-URL trigger. No proactive Uri code change is warranted. Existing parser/download tests and post-upgrade CLI startup/read-only checks are the required runtime checks; any unexpected net10.0 behavior discovered there must be fixed before completion.

## Decomposition assessment input

The common breakdown hint `multi-project-dependency-ordering` has a MUST condition for 3+ dependent projects undergoing a TFM/package upgrade, while the test hint requires test references to remain valid. The task also covers the complete solution, an entire-application scope trigger. Escalate to TaskBreaker for a binding verdict before source edits; preserve the confirmed all-at-once strategy and prohibit parallel or retained half-migrated states in any split.
