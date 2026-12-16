# tests\PostalCodes.Tests\PostalCodes.Tests.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 2
- **Dependants**: 0
- **Number of Files**: 7
- **Number of Files with Incidents**: 2
- **Lines of Code**: 353
- **Estimated LOC to modify**: 6+ (at least 1,7% of the project)

## Related Projects

**Depends on (2)** — projects this one references:

- [C:\Code\PostalCodes\src\PostalCodes.Core\PostalCodes.Core.csproj](../projects/PostalCodes.Core.md)
- [C:\Code\PostalCodes\src\PostalCodes.SqlServer\PostalCodes.SqlServer.csproj](../projects/PostalCodes.SqlServer.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["PostalCodes.Tests.csproj"]
        MAIN["<b>📦&nbsp;PostalCodes.Tests.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/PostalCodes.Tests.md"
    end
    subgraph downstream["Dependencies (2)"]
        P1["<b>📦&nbsp;PostalCodes.Core.csproj</b><br/><small>net8.0</small>"]
        P2["<b>📦&nbsp;PostalCodes.SqlServer.csproj</b><br/><small>net8.0</small>"]
        click P1 "../projects/PostalCodes.Core.md"
        click P2 "../projects/PostalCodes.SqlServer.md"
    end
    MAIN --> P1
    MAIN --> P2

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 6 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 422 |  |
| ***Total APIs Analyzed*** | ***428*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| System.Net.Http | 4.3.4 | — | 🔴 Mandatory | Die Funktionalität des NuGet-Pakets ist im Frameworkverweis enthalten |
| System.Text.RegularExpressions | 4.3.1 | — | 🔴 Mandatory | Die Funktionalität des NuGet-Pakets ist im Frameworkverweis enthalten |
| xunit | 2.5.3 | — | 🔵 Optional | Das NuGet-Paket ist veraltet |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

