# Local development on Windows

## Prerequisites

- .NET 10 SDK. It includes the NuGet client used by `dotnet restore`; a
  separate `nuget.exe` is not required.
- SQL Server Express with an instance named `SQLEXPRESS`.
- `sqlcmd` for database creation and diagnostics.

Verify the tools:

```powershell
dotnet --version
dotnet --list-sdks
sqlcmd -S .\SQLEXPRESS -E -C -Q "SELECT @@VERSION;"
```

## Database

The CLI defaults to the local Express instance and the `devdb` database:

```text
Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;
```

Create the database once if it does not exist:

```powershell
sqlcmd -S .\SQLEXPRESS -E -C -b -Q `
  "IF DB_ID(N'devdb') IS NULL CREATE DATABASE [devdb];"
```

To use another server or database, set an environment variable for the current
PowerShell process:

```powershell
$env:POSTALCODES_CONNECTION_STRING = `
  'Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;'
```

## Restore and migrate

```powershell
dotnet restore PostalCodes.sln
dotnet build PostalCodes.sln
dotnet test tests\PostalCodes.Tests\PostalCodes.Tests.csproj
dotnet run --project src\PostalCodes.Cli -- migrate
dotnet run --project src\PostalCodes.Cli -- list-sources
```

The migration initializes the application schemas and objects in the existing
`devdb` database. It does not create the database itself.

## Troubleshooting

- Start the service with `Start-Service MSSQL$SQLEXPRESS` from an elevated
  PowerShell session if it is stopped.
- Use `-C` with the installed `sqlcmd` for the self-signed certificate on a
  local SQL Server Express instance.
- A `--connection` CLI option overrides `POSTALCODES_CONNECTION_STRING` for a
  single command.
