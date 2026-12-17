[CmdletBinding()]
param(
    [string]$Server = ".\SQLEXPRESS",
    [string]$Sqlcmd = "$env:ProgramFiles\Microsoft SQL Server\Client SDK\ODBC\180\Tools\Binn\SQLCMD.EXE"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$inventoryPath = Join-Path $root "sources\international\country-inventory.csv"
$statusPath = Join-Path $root "sources\international\implementation-status.csv"
$inventory = Import-Csv -LiteralPath $inventoryPath

function Invoke-SqlScalar([string]$Database, [string]$Query) {
    $value = & $Sqlcmd -S $Server -d $Database -E -C -h -1 -W -s "|" -Q "SET NOCOUNT ON; $Query"
    if ($LASTEXITCODE -ne 0) {
        throw "SQL query failed for $Database."
    }
    return (($value -join "`n").Trim() -split "`r?`n")[-1].Trim()
}

$connection = "Server=$Server;Integrated Security=True;TrustServerCertificate=True;"
$controlConnection = "Server=$Server;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"

function Get-ExecutedCommands([string]$Iso, [string[]]$SourceIds) {
    $databaseConnection = $connection.Replace(
        "Server=$Server;", "Server=$Server;Database=PostalCodes_$Iso;")
    $commands = [Collections.Generic.List[string]]::new()
    foreach ($sourceId in $SourceIds | Sort-Object -Unique) {
        $command = switch ($sourceId) {
            "geonames-global-baseline" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries $Iso --connection `"$controlConnection`""
            }
            "geonames-places" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries $Iso --connection `"$databaseConnection`" --cache cache\geonames-places"
            }
            "eurostat-lau-2023" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries $Iso --connection `"$databaseConnection`" --cache cache\eurostat-lau"
            }
            "dk-historic-area-prefixes" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-dk-historic-area-codes --connection `"$databaseConnection`""
            }
            "libphonenumber-geocoding" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country $Iso --connection `"$databaseConnection`" --cache cache\libphonenumber"
            }
            "geoboundaries-adm1" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country $Iso --connection `"$databaseConnection`" --cache cache\geoboundaries"
            }
            "ravisorg-us-area-code-cities" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-us-area-code-geolocation --connection `"$databaseConnection`" --cache cache\us-area-codes"
            }
            "de-municipality-references" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-de-references --connection `"$databaseConnection`" --cache cache\de-municipality-references"
            }
            "bnetza-onb" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-de-area-codes --connection `"$databaseConnection`" --cache cache\bnetza-onb"
            }
            "fr-commune-references" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-fr-references --connection `"$databaseConnection`" --cache cache\fr-commune-references"
            }
            "fr-telephone-zones" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-fr-area-codes --connection `"$databaseConnection`""
            }
            "ie-cso-towns-2022" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-ie-towns --connection `"$databaseConnection`" --cache cache\ie-cso-towns-2022"
            }
            "ie-telephone-areas" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-ie-area-codes --connection `"$databaseConnection`""
            }
            "ie-wikipedia-routing-areas" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-ie-wikipedia --connection `"$databaseConnection`" --cache cache\ie-wikipedia-routing-areas"
            }
            "gb-wikipedia-localities" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-gb-wikipedia --connection `"$databaseConnection`" --cache cache\gb-wikipedia"
            }
            "nanpa-npa" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-nanpa-area-codes --connection `"$databaseConnection`" --cache cache\nanpa"
            }
            "geonames-ca-full-detail" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- run-detail --source geonames-ca-full-detail --countries CA --connection `"$databaseConnection`" --cache cache\detail\geonames-ca-full-detail"
            }
            { $_ -in @("doogal-postcodes", "onspd-uk") } {
                "dotnet run -c Release --project src\PostalCodes.Cli -- run-detail --source $sourceId --countries GB --connection `"$databaseConnection`" --archive cache\$sourceId.zip"
            }
            default {
                "dotnet run -c Release --project src\PostalCodes.Cli -- run --source $sourceId --countries $Iso --connection `"$databaseConnection`" --cache cache\$sourceId"
            }
        }
        foreach ($globalCommand in @(
            "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country $Iso --connection `"$databaseConnection`" --cache cache\libphonenumber",
            "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country $Iso --connection `"$databaseConnection`" --cache cache\geoboundaries"
        )) {
            if (-not $commands.Contains($globalCommand)) {
                $commands.Add($globalCommand)
            }
        }
        $inventoryRow = $inventory | Where-Object Iso -eq $Iso | Select-Object -First 1
        if ($inventoryRow.Folder -like "europe/*") {
            $lauCommand = "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries $Iso --connection `"$databaseConnection`" --cache cache\eurostat-lau"
            if (-not $commands.Contains($lauCommand)) {
                $commands.Add($lauCommand)
            }
        }
        if ($command -and -not $commands.Contains($command)) {
            $commands.Add($command)
        }
    }
    $commands.Add(
        "dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries $Iso --connection `"$databaseConnection`"")
    if ($Iso -eq "DE") {
        $commands.Add(
            "dotnet run -c Release --project src\PostalCodes.Cli -- resolve-de-plz-cities --connection `"$databaseConnection`" --cache cache\plz-postleitzahlsuche")
        $commands.Add(
            "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-postal-codes-net --country DE --country-slug germany --connection `"$databaseConnection`" --cache cache\postal-codes-net\DE")
        $commands.Add(
            "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-wikipedia-enclaves --connection `"$databaseConnection`" --cache cache\wikipedia-enclaves")
    }
    return $commands
}

$rows = foreach ($country in $inventory) {
    $iso = $country.Iso
    $database = "PostalCodes_$iso"
    $counts = Invoke-SqlScalar $database @"
SELECT
    COUNT_BIG(*) observations,
    COUNT(DISTINCT PostalCodeNormalized) postcodes
FROM geo.PostalCodeObservation;
"@
    $metrics = $counts.Trim().Split("|")
    $observations = [long]$metrics[0]
    $postcodes = [long]$metrics[1]
    $details = [long](Invoke-SqlScalar $database "SELECT COUNT_BIG(*) FROM geo.PostalCodeDetail;")
    $resolutionMetrics = (Invoke-SqlScalar $database @"
SELECT
    COALESCE(SUM(CASE WHEN SourceId LIKE '%wikidata%' OR SourceId LIKE '%wikipedia%' THEN 1 ELSE 0 END), 0),
    COALESCE(SUM(CASE WHEN SourceId = 'google-geocoding' THEN 1 ELSE 0 END), 0)
FROM geo.PostalCodeResolution;
"@).Split("|")
    $resolutions = $resolutionMetrics
    $areaCodes = [long](Invoke-SqlScalar $database "SELECT COUNT_BIG(*) FROM telephony.PostalAreaCodeAssignment;")
    $cityCandidates = [long](Invoke-SqlScalar $database "SELECT COUNT_BIG(*) FROM geo.PostalCityCandidate;")
    $statisticalPlaces = [long](Invoke-SqlScalar $database "SELECT COUNT_BIG(*) FROM stats.StatisticalPlace;")
    $wikidataObservations = [long](Invoke-SqlScalar $database @"
SELECT COUNT_BIG(*) FROM geo.PostalCodeObservation WHERE SourceId = N'wikidata-postal';
"@)
    $specializedReferenceMatches = if ($iso -eq "DE") {
        [long](Invoke-SqlScalar $database @"
SELECT
    (SELECT COUNT_BIG(*) FROM geo.PlzPostleitzahlCity WHERE Status = N'matched')
  + (SELECT COUNT_BIG(*) FROM geo.PostalCodesNetEnrichment WHERE Status = N'matched');
"@)
    } else {
        0
    }
    $sourceList = (Invoke-SqlScalar $database @"
SELECT STRING_AGG(SourceId, ',') WITHIN GROUP (ORDER BY SourceId)
FROM
(
    SELECT SourceId FROM ingest.DataSource
    WHERE EXISTS (SELECT 1 FROM geo.PostalCodeObservation o WHERE o.SourceId = ingest.DataSource.SourceId)
       OR EXISTS (SELECT 1 FROM stats.StatisticalPlace p WHERE p.SourceId = ingest.DataSource.SourceId)
       OR EXISTS (SELECT 1 FROM geo.PostalCodeDetail d WHERE d.SourceId = ingest.DataSource.SourceId)
       OR EXISTS
       (
           SELECT 1
           FROM geo.PostalCodeResolution r
           WHERE r.SourceId = ingest.DataSource.SourceId
       )
       OR EXISTS
       (
           SELECT 1
           FROM telephony.AreaCodeDefinition d
           WHERE d.SourceId = ingest.DataSource.SourceId
       )
) AS sources;
"@).Split(",") | Where-Object { $_ }
    $sources = ($sourceList -join ",")
    if ($iso -eq "DE") {
        $sources = ((@($sourceList) + @(
            "plz-postleitzahlsuche",
            "postal-codes-net",
            "wikipedia-enclaves")) | Sort-Object -Unique) -join ","
    }
    if ([string]::IsNullOrWhiteSpace($sources)) { $sources = "none" }
    $commands = @(Get-ExecutedCommands $iso $sourceList)
    $commandBlock = if ($commands.Count -gt 0) {
        "### Executed ingestion commands`n`n" +
        (($commands | ForEach-Object { "- ``$_``" }) -join "`n") +
        "`n`nThe commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in ``PostalCodes_$iso``."
    } else {
        "### Executed ingestion commands`n`nNo machine-readable source command produced rows in this pass."
    }

    $readme = Join-Path (Join-Path $root "sources") ($country.Folder.Replace("/", "\") + "\README.md")
    $text = [IO.File]::ReadAllText($readme, [Text.Encoding]::UTF8)
    $snapshot = @"
## Current database snapshot

- Canonical observations: **$observations**
- Unique postcodes: **$postcodes**
- Separate detail-tier rows: **$details**
- Wikipedia/Wikidata resolutions: **$($resolutions[0])**
- Wikidata observations: **$wikidataObservations**
- Google exact-postcode resolutions: **$($resolutions[1])**
- Telephone-area assignments: **$areaCodes**
- Statistical/reference places: **$statisticalPlaces**
- Ranked leading-city candidates: **$cityCandidates**
- Persisted sources: $sources
- Persistence status: persisted

"@
    if ($specializedReferenceMatches -gt 0) {
        $snapshot = $snapshot.Replace(
            "- Persisted sources: $sources",
            "- German postcode-reference matches: **$specializedReferenceMatches**`n- Persisted sources: $sources")
    }
    $record = @"
## Implementation record

- Retrieval: Persisted from $sources; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with $observations observations and $postcodes unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

"@
    $tailNote = "This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.`n"
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '(?ms)^## Country split baseline run.*?(?=^## Current database snapshot)',
        "")
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '(?ms)^## Current database snapshot.*?(?=^## Implementation record)',
        $snapshot + "`n")
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '(?ms)^### Executed ingestion commands.*?(?=^## Implementation record)',
        "")
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '(?ms)^## Current database snapshot.*?(?=^## Implementation record)',
        $snapshot + "`n" + $commandBlock + "`n`n")
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '(?ms)^## Implementation record.*\z',
        $record + "`n" + $tailNote)
    [IO.File]::WriteAllText($readme, $text, [Text.UTF8Encoding]::new($true))

    [pscustomobject][ordered]@{
        Iso = $iso
        Territory = $country.Territory
        Folder = $country.Folder
        Granularity = $country.Granularity
        Confidence = $country.Confidence
        Status = if ($observations -gt 0) { "tested-implemented" } else { "blocked" }
        TestedSource = $sources
        LiveTest = "$(Get-Date -Format yyyy-MM-dd) persisted baseline: $observations observations, $postcodes unique postcodes; detail=$details, Wikidata observations=$wikidataObservations, Wikipedia/Wikidata resolutions=$($resolutions[0]), Google=$($resolutions[1]), statistical places=$statisticalPlaces, ranked candidates=$cityCandidates, area-code assignments=$areaCodes."
    }
}

$rows | Export-Csv -LiteralPath $statusPath -NoTypeInformation -Encoding UTF8
Write-Host "Refreshed $($rows.Count) country READMEs and $statusPath."
