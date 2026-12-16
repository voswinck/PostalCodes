# src\PostalCodes.SqlServer\PostalCodes.SqlServer.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 2
- **Number of Files**: 5
- **Number of Files with Incidents**: 3
- **Lines of Code**: 1645
- **Estimated LOC to modify**: 12+ (at least 0,7% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [C:\Code\PostalCodes\src\PostalCodes.Core\PostalCodes.Core.csproj](../projects/PostalCodes.Core.md)

**Depended on by (2)** — projects that reference this one:

- [C:\Code\PostalCodes\src\PostalCodes.Cli\PostalCodes.Cli.csproj](../projects/PostalCodes.Cli.md)
- [C:\Code\PostalCodes\tests\PostalCodes.Tests\PostalCodes.Tests.csproj](../projects/PostalCodes.Tests.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P3["<b>📦&nbsp;PostalCodes.Cli.csproj</b><br/><small>net8.0</small>"]
        P4["<b>📦&nbsp;PostalCodes.Tests.csproj</b><br/><small>net8.0</small>"]
        click P3 "../projects/PostalCodes.Cli.md"
        click P4 "../projects/PostalCodes.Tests.md"
    end
    subgraph current["PostalCodes.SqlServer.csproj"]
        MAIN["<b>📦&nbsp;PostalCodes.SqlServer.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/PostalCodes.SqlServer.md"
    end
    subgraph downstream["Dependencies (1)"]
        P1["<b>📦&nbsp;PostalCodes.Core.csproj</b><br/><small>net8.0</small>"]
        click P1 "../projects/PostalCodes.Core.md"
    end
    P3 --> MAIN
    P4 --> MAIN
    MAIN --> P1

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 12 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 2092 |  |
| ***Total APIs Analyzed*** | ***2104*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| NetTopologySuite.IO.ShapeFile | 2.1.0 | — | 🔵 Optional | Das NuGet-Paket ist veraltet |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

