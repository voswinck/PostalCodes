# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Projects Relationship Graph](assessment/project-graph.md)
  - [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
  - [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 4 | All require upgrade |
| Total NuGet Packages | 155 | 4 need upgrade |
| Total Code Files | 26 |  |
| Total Code Files with Incidents | 8 |  |
| Total Lines of Code | 3688 |  |
| Total Number of Issues | 36 |  |
| Proposed Target Framework | net10.0 |  |
| Estimated LOC to modify | 26+ | at least 0,7% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Test Coverage | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [src\PostalCodes.Cli\PostalCodes.Cli.csproj](assessment/projects/PostalCodes.Cli.md) | net8.0 | 🟢 Low | — | 2 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [src\PostalCodes.Core\PostalCodes.Core.csproj](assessment/projects/PostalCodes.Core.md) | net8.0 | 🟢 Low | 🧪 Recommended | 0 | 8 | 0 | 8+ | ClassLibrary, Sdk Style = True |
| [src\PostalCodes.SqlServer\PostalCodes.SqlServer.csproj](assessment/projects/PostalCodes.SqlServer.md) | net8.0 | 🟢 Low | 🧪 Recommended | 1 | 12 | 0 | 12+ | ClassLibrary, Sdk Style = True |
| [tests\PostalCodes.Tests\PostalCodes.Tests.csproj](assessment/projects/PostalCodes.Tests.md) | net8.0 | 🟢 Low | — | 3 | 6 | 0 | 6+ | DotNetCoreApp, Sdk Style = True |

🧪 **Test Coverage** — projects risky enough to add behavior-locking tests before upgrading, to catch regressions the upgrade may introduce. Requires the **dotnet-test** plugin.

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 151 | 97,4% |
| ⚠️ Incompatible | 2 | 1,3% |
| 🔄 Upgrade Recommended | 2 | 1,3% |
| ***Total NuGet Packages*** | ***155*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 26 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 5132 |  |
| ***Total APIs Analyzed*** | ***5158*** |  |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Uri | 16 | 61,5% | Behavioral Change |
| M:System.Uri.#ctor(System.String) | 9 | 34,6% | Behavioral Change |
| M:System.Uri.#ctor(System.Uri,System.String) | 1 | 3,8% | Behavioral Change |

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every affected API.

## Detailed Reports

- [Projects Relationship Graph](assessment/project-graph.md)
- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

- [src\PostalCodes.Cli\PostalCodes.Cli.csproj](assessment/projects/PostalCodes.Cli.md)
- [src\PostalCodes.Core\PostalCodes.Core.csproj](assessment/projects/PostalCodes.Core.md)
- [src\PostalCodes.SqlServer\PostalCodes.SqlServer.csproj](assessment/projects/PostalCodes.SqlServer.md)
- [tests\PostalCodes.Tests\PostalCodes.Tests.csproj](assessment/projects/PostalCodes.Tests.md)


