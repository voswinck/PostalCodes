# src\PostalCodes.Cli\PostalCodes.Cli.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 2
- **Dependants**: 0
- **Number of Files**: 1
- **Number of Files with Incidents**: 1
- **Lines of Code**: 278
- **Estimated LOC to modify**: 0+ (at least 0,0% of the project)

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
    subgraph current["PostalCodes.Cli.csproj"]
        MAIN["<b>📦&nbsp;PostalCodes.Cli.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/PostalCodes.Cli.md"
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
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 339 |  |
| ***Total APIs Analyzed*** | ***339*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Extensions.Hosting | 8.0.1 | 10.0.16 | 🟡 Potential | Ein NuGet-Paketupgrade wird empfohlen |
| Microsoft.Extensions.Http | 8.0.1 | 10.0.16 | 🟡 Potential | Ein NuGet-Paketupgrade wird empfohlen |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

