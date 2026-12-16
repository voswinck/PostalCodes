# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade the complete PostalCodes solution from .NET 8 to net10.0
**Scope**: Four SDK-style projects, approximately 3.7k LOC, with a shallow Core → SqlServer → Cli dependency chain and an existing test project

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: All four projects already use SDK-style project files and target net8.0; the assessment found no binary or source-incompatible APIs and only a small package-compatibility surface.

Projects in scope are `PostalCodes.Core`, `PostalCodes.SqlServer`, `PostalCodes.Cli`, and `PostalCodes.Tests`.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | All-at-Once | Four modern SDK-style projects with a clear, shallow dependency graph can be migrated atomically. |
| Package Management | Per-Project (defer CPM to post-migration) | Defers Central Package Management so this migration changes only package versions needed for net10.0 compatibility. |
| Unsupported Packages | Resolve Inline | The limited compatibility issues, including framework-provided test dependencies, are small enough to resolve during the atomic upgrade. |
| Test Coverage | Skip | Preserve upgrade scope and use the existing test suite rather than generating a pre-upgrade baseline. |

## Tasks

### 01-upgrade-entire-solution: Upgrade the complete solution to net10.0

Verify the available .NET 10 SDK and any global toolchain configuration, then retarget `PostalCodes.Core`, `PostalCodes.SqlServer`, `PostalCodes.Cli`, and `PostalCodes.Tests` together to net10.0. Keep the existing SDK-style project structure and application behavior. Apply package changes per project, limited to compatibility with net10.0; this includes evaluating the two recommended Microsoft.Extensions package updates in the CLI and resolving the framework-provided `System.Net.Http` and `System.Text.RegularExpressions` references in the test project inline. Do not introduce Central Package Management or broaden the migration with optional modernization of compatible or merely deprecated packages.

Review the assessment's 26 behavioral-change notices around `System.Uri` in Core, SqlServer, and Tests for applicability while repairing any compilation or runtime incompatibilities discovered by the migration. The assessment contains no binary- or source-incompatible APIs, so these notices are advisory rather than automatic code changes. Preserve existing test project references and validate the complete dependency graph after the atomic update.

**Done when**: All four projects target net10.0; restore succeeds; only net10.0 compatibility-required package changes are present; unsupported framework-provided references are resolved inline; existing behavior is preserved; the entire solution builds with zero errors; and the existing applicable test suite passes. Central Package Management remains deferred, with adoption recorded as a post-migration recommendation: once projects are SDK-style and on a single TFM, CPM can be added without migration-time VersionOverride friction.
