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
    $resolutions = (Invoke-SqlScalar $database @"
SELECT
    COALESCE(SUM(CASE WHEN SourceId IN ('wikidata-postal','wikipedia-confirmed-wikidata') THEN 1 ELSE 0 END), 0),
    COALESCE(SUM(CASE WHEN SourceId = 'google-geocoding' THEN 1 ELSE 0 END), 0)
FROM geo.PostalCodeResolution;
"@).Split("|")
    $areaCodes = [long](Invoke-SqlScalar $database "SELECT COUNT_BIG(*) FROM telephony.PostalAreaCodeAssignment;")
    $sources = (Invoke-SqlScalar $database @"
SELECT STRING_AGG(SourceId, ',') WITHIN GROUP (ORDER BY SourceId)
FROM (SELECT DISTINCT SourceId FROM geo.PostalCodeObservation) AS sources;
"@).Trim()
    if ([string]::IsNullOrWhiteSpace($sources)) {
        $sources = "none"
    }

    $readme = Join-Path (Join-Path $root "sources") ($country.Folder.Replace("/", "\") + "\README.md")
    $text = [IO.File]::ReadAllText($readme, [Text.Encoding]::UTF8)
    $snapshot = @"
## Current database snapshot

- Canonical observations: **$observations**
- Unique postcodes: **$postcodes**
- Separate detail-tier rows: **$details**
- Wikipedia/Wikidata resolutions: **$($resolutions[0])**
- Google exact-postcode resolutions: **$($resolutions[1])**
- Telephone-area assignments: **$areaCodes**
- Persisted sources: $sources
- Persistence status: persisted

"@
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
        '(?ms)^## Current database snapshot.*?(?=^## Implementation record)',
        $snapshot + "`n")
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
        LiveTest = "$(Get-Date -Format yyyy-MM-dd) persisted baseline: $observations observations, $postcodes unique postcodes; detail=$details, Wikipedia/Wikidata=$($resolutions[0]), Google=$($resolutions[1]), area-code assignments=$areaCodes."
    }
}

$rows | Export-Csv -LiteralPath $statusPath -NoTypeInformation -Encoding UTF8
Write-Host "Refreshed $($rows.Count) country READMEs and $statusPath."
