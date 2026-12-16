# Projects Relationship Graph

[← Back to the assessment index](../assessment.md)

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;PostalCodes.Core.csproj</b><br/><small>net8.0</small>"]
    P2["<b>📦&nbsp;PostalCodes.SqlServer.csproj</b><br/><small>net8.0</small>"]
    P3["<b>📦&nbsp;PostalCodes.Cli.csproj</b><br/><small>net8.0</small>"]
    P4["<b>📦&nbsp;PostalCodes.Tests.csproj</b><br/><small>net8.0</small>"]
    P2 --> P1
    P3 --> P1
    P3 --> P2
    P4 --> P1
    P4 --> P2
    click P1 "projects/PostalCodes.Core.md"
    click P2 "projects/PostalCodes.SqlServer.md"
    click P3 "projects/PostalCodes.Cli.md"
    click P4 "projects/PostalCodes.Tests.md"

```

