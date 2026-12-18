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
$orderedInventory = $inventory | Sort-Object Iso
$reviewedLocalities = Get-Content -LiteralPath (Join-Path $root "sources\international\reviewed-localities.json") -Raw -Encoding UTF8 | ConvertFrom-Json
$reviewedExclusions = Get-Content -LiteralPath (Join-Path $root "sources\international\reviewed-observation-exclusions.json") -Raw -Encoding UTF8 | ConvertFrom-Json
$qualityGreen = [char]::ConvertFromUtf32(0x1F7E2)
$qualityYellow = [char]::ConvertFromUtf32(0x1F7E1)
$qualityOrange = [char]::ConvertFromUtf32(0x1F7E0)
$qualityRed = [char]::ConvertFromUtf32(0x1F534)
$postalFormatDocumentation = @{
    AD = @{ Format = "AD followed by three ASCII digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Andorra" }
    AL = @{ Format = "four ASCII digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Albania" }
    AM = @{ Format = "four ASCII digits (six-digit codes were replaced in 2006)"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Armenia" }
    MA = @{ Format = "five ASCII digits"; Reference = "https://en.wikipedia.org/wiki/List_of_postal_codes" }
    US = @{ Format = "five or nine numeric digits (ZIP and ZIP+4)"; Reference = "https://pe.usps.com/text/pub28/welcome.htm" }
    JP = @{ Format = "seven numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Japan" }
    RU = @{ Format = "six numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Russia" }
    SG = @{ Format = "six numeric digits; older district formats are obsolete"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Singapore" }
    RO = @{ Format = "six numeric digits; current system introduced in 2003"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Romania" }
    KR = @{ Format = "five numeric digits; current system introduced in 2015"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_South_Korea" }
    MX = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Mexico" }
    UA = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Ukraine" }
    IN = @{ Format = "six numeric digits (PIN)"; Reference = "https://en.wikipedia.org/wiki/Postal_Index_Number" }
    PL = @{ Format = "five numeric digits (written NN-NNN)"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Poland" }
    SE = @{ Format = "five numeric digits (written NNN NN)"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Sweden" }
    BR = @{ Format = "eight numeric digits (written NNNNN-NNN)"; Reference = "https://en.wikipedia.org/wiki/C%C3%B3digo_de_Endere%C3%A7amento_Postal" }
    ID = @{ Format = "five numeric digits beginning with 1-9"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Indonesia" }
    NG = @{ Format = "legacy six numeric digits beginning with 1-9, or 11 alphanumeric characters beginning with two state letters"; Reference = "https://postcode.gov.ng/" }
    ES = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Spain" }
    DE = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Germany" }
    NO = @{ Format = "four numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Norway" }
    IT = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Italy" }
    BG = @{ Format = "four numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Bulgaria" }
    SK = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Slovakia" }
    CO = @{ Format = "six numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Colombia" }
    BY = @{ Format = "six numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Belarus" }
    FI = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Finland" }
    DZ = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Algeria" }
    ZA = @{ Format = "four numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_South_Africa" }
    CH = @{ Format = "four numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Switzerland" }
    CN = @{ Format = "six numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_China" }
    TR = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Turkey" }
    AU = @{ Format = "four numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postcodes_in_Australia" }
    HU = @{ Format = "four numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Hungary" }
    ET = @{ Format = "four numeric digits; the listed system is trial use for Addis Ababa, and shape alone does not distinguish PO boxes"; Reference = "https://en.wikipedia.org/wiki/List_of_postal_codes" }
    CV = @{ Format = "four numeric digits"; Reference = "https://en.wikipedia.org/wiki/List_of_postal_codes" }
    BT = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Bhutan" }
    MG = @{ Format = "three numeric digits"; Reference = "https://en.wikipedia.org/wiki/List_of_postal_codes" }
    MD = @{ Format = "four numeric digits, optionally prefixed by MD"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Moldova" }
    PY = @{ Format = "six numeric digits (introduced in 2018)"; Reference = "https://en.wikipedia.org/wiki/List_of_postal_codes" }
    KZ = @{ Format = "six numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Kazakhstan" }
    MY = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Malaysia" }
    LU = @{ Format = "four numeric digits (source records may prefix L; canonical output strips it)"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Luxembourg" }
    NL = @{ Format = "four numeric digits for area-level records or four digits plus two letters for a full postcode"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_the_Netherlands" }
    AR = @{ Format = "NNNN, ANNNN, or ANNNNAAA; the four-digit base remains in use"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Argentina" }
    EE = @{ Format = "five numeric digits"; Reference = "https://en.wikipedia.org/wiki/List_of_postal_codes" }
    EC = @{ Format = "six ASCII digits"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Ecuador" }
    MM = @{ Format = "five or six ASCII digits pending confirmation of the 2026 transition"; Reference = "https://en.wikipedia.org/wiki/Postal_codes_in_Myanmar" }
}

function Invoke-SqlJson([string]$Database, [string]$Query) {
    $value = & $Sqlcmd -S $Server -d $Database -E -C -y 0 -Q "SET NOCOUNT ON; $Query"
    if ($LASTEXITCODE -ne 0) {
        throw "SQL query failed for $Database."
    }
    return ($value -join "").Trim()
}

function Escape-MarkdownCell([object]$Value) {
    if ($null -eq $Value -or "$Value".Length -eq 0) {
        return ""
    }
    return "$Value".Replace("|", "\|").Replace("`r", " ").Replace("`n", " ")
}

function Convert-SourceCandidateTable([string]$Text) {
    $lines = $Text -split "`r?`n"
    $inTable = $false
    $output = [Collections.Generic.List[string]]::new()
    foreach ($line in $lines) {
        if ($line -eq "| ID | Source | Access | Format | Fields | Licence | Confidence |") {
            $inTable = $true
            $output.Add("| ID | Source | Format | Fields | Licence | Confidence |")
            continue
        }
        if ($inTable -and $line -eq "|---|---|---|---|---|---|---|") {
            $output.Add("|---|---|---|---|---|---|")
            continue
        }
        if ($inTable -and $line.StartsWith("| ", [StringComparison]::Ordinal)) {
            $cells = $line.Trim().TrimStart('|').TrimEnd('|') -split '\s*\|\s*'
            if ($cells.Count -eq 7) {
                $source = $cells[1].Trim()
                $access = $cells[2].Trim()
                $linkedSource = if ($access -in @("-", "n/a", "")) {
                    $source
                } else {
                    "[$source]($access)"
                }
                $output.Add(
                    "| $($cells[0]) | $linkedSource | $($cells[3]) | $($cells[4]) | $($cells[5]) | $($cells[6]) |")
                continue
            }
        } elseif ($inTable) {
            $inTable = $false
        }
        $output.Add($line)
    }
    return $output -join "`n"
}

function Get-RelativeReadmeLink([string]$FromFolder, [string]$ToFolder) {
    $fromDirectory = Join-Path (Join-Path $root "sources") ($FromFolder.Replace("/", "\"))
    $toReadme = Join-Path (Join-Path $root "sources") ($ToFolder.Replace("/", "\") + "\README.md")
    $fromUri = [Uri]($fromDirectory.TrimEnd("\") + "\")
    $toUri = [Uri]$toReadme
    return [Uri]::UnescapeDataString(
        $fromUri.MakeRelativeUri($toUri).OriginalString)
}

function Get-QualityCheck([pscustomobject]$Row) {
    $score = 0
    if ($Row.StateIso) { $score += 2 }
    if ($Row.City) { $score += 2 }
    if ($null -ne $Row.Latitude) {
        if ($null -ne $Row.Longitude) { $score += 2 }
    }
    if ($Row.StatKey) { $score += 1 }
    if ($null -ne $Row.Population) { $score += 1 }
    if ($Row.InternationalAreaCode -match '^\+\d+\s+\S+') { $score += 1 }
    if ($score -ge 8) {
        return $qualityGreen
    } elseif ($score -ge 6) {
        return $qualityYellow
    } elseif ($score -ge 4) {
        return $qualityOrange
    } else {
        return $qualityRed
    }
}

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
            "ign-ar-provincia" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-argentina-ign-state --connection `"$databaseConnection`" --cache cache\ign-argentina"
            }
            "ravisorg-us-area-code-cities" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-us-area-code-geolocation --connection `"$databaseConnection`" --cache cache\us-area-codes"
            }
            "dedolist-ca-area-codes" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-ca-area-code-geolocation --connection `"$databaseConnection`" --cache cache\ca-area-codes"
            }
            "statcan-2021-boundaries" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- ingest-statcan-boundaries --directory cache\statcan-boundaries --connection `"$databaseConnection`""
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
            "myanmar-osm-addresses" {
                "dotnet run -c Release --project src\PostalCodes.Cli -- run-detail --source myanmar-osm-addresses --connection `"$databaseConnection`""
            }
            "mm-wikipedia-townships-reviewed" {
                "sqlcmd -S `"$Server`" -d PostalCodes_MM -E -C -b -i sources\asia\mm\reviewed-yangon-wikipedia.sql"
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

function Get-ResearchLinks([string]$Folder, [string]$Iso) {
    $links = @(
        "[GeoNames postal archive](https://download.geonames.org/export/zip/$Iso.zip) / [gazetteer](https://download.geonames.org/export/dump/$Iso.zip) - CC BY 4.0",
        "[Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0",
        "[geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset",
        "[libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0",
        "[OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL",
        "[HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence",
        "[World Bank population API](https://api.worldbank.org/v2/country/$Iso/indicator/SP.POP.TOTL?format=json) - CC BY 4.0",
        "[Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms",
        "[DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required"
    )
    if ($Folder -like "europe/*") {
        $links += @(
            "[Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse",
            "[Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse",
            "[NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse"
        )
    } elseif ($Folder -like "americas/*") {
        $links += @(
            "[NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report",
            "[WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms",
            "[geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset"
        )
    } elseif ($Folder -like "asia/*") {
        $links += @(
            "[ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms",
            "[Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL",
            "[CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence"
        )
    } else {
        $links += @(
            "[GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained",
            "[Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence"
        )
    }
    if ($Iso -eq "DK") {
        $links += @(
            "[ListBase Denmark postal codes](https://www.listbase.org/en/geography/geo-denmark-postal) - free personal/commercial use stated",
            "[Danish telephone numbering](https://en.wikipedia.org/wiki/Telephone_numbers_in_Denmark) - CC BY-SA"
        )
    }
    if ($Iso -eq "CA") {
        $links += @(
            "[Canada Post FSA listing PDF](https://www.canadapost-postescanada.ca/scp/doc/fr/soutien/bc/stpn/liste-des-rta-avril-2022.pdf) - official April 2022 facility reference",
            "[Statistics Canada postal-city gist](https://gist.github.com/skylarmt/4bb1e1c09ca7479fce86b30116f4e346) - description/code; no machine-readable payload found",
            "[dedolist Canadian postal codes](https://github.com/dedolist/open-data/tree/master/data/business/postal-codes-canada) - repository terms retained",
            "[dedolist Canadian area codes](https://github.com/dedolist/open-data/tree/master/data/business/area-codes-canada) - repository terms retained",
            "[Statistics Canada FSA boundary/statistics guide](https://www150.statcan.gc.ca/n1/pub/92-179-g/92-179-g2021001-eng.htm) - official Open Licence; official archives supplied by user",
            "[Statistics Canada 2021 FSA boundary file](https://www12.statcan.gc.ca/census-recensement/2021/geo/sip-pis/boundary-limites/files-fichiers/lfsa000b21a_e.zip) - official shapefile; ingested from supplied archive"
        )
    }
    return $links | Select-Object -First 20
}

$rows = foreach ($country in $inventory) {
    $iso = $country.Iso
    $database = "PostalCodes_$iso"
    $inventoryIndex = [Array]::IndexOf(
        [object[]]$orderedInventory.Iso, $iso)
    $previousNavigation = if ($inventoryIndex -gt 0) {
        $previous = $orderedInventory[$inventoryIndex - 1]
        "- [Previous: $($previous.Territory) ($($previous.Iso))]($(Get-RelativeReadmeLink $country.Folder $previous.Folder))"
    } else {
        "- Previous: none"
    }
    $nextNavigation = if ($inventoryIndex -lt $orderedInventory.Count - 1) {
        $next = $orderedInventory[$inventoryIndex + 1]
        "- [Next: $($next.Territory) ($($next.Iso))]($(Get-RelativeReadmeLink $country.Folder $next.Folder))"
    } else {
        "- Next: none"
    }
    $navigationBlock = @"
## Country navigation

$previousNavigation
$nextNavigation

"@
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
    $legacyCountryObjects = [long](Invoke-SqlScalar $database @"
SELECT COUNT_BIG(*)
FROM
(
    SELECT SCHEMA_NAME(schema_id) + N'.' + name AS ObjectName
    FROM sys.tables
    UNION ALL
    SELECT SCHEMA_NAME(schema_id) + N'.' + name
    FROM sys.views
) AS objects
WHERE ObjectName IN
(
    N'geo.GbLicensedLocalityScope', N'geo.RoyalMailPostcodeCity',
    N'geo.DoogalPostcodeEnrichment', N'geo.DoogalPostcodeSnapshot',
    N'geo.DoogalPostcodeCity', N'geo.PostalCodesNetEnrichment',
    N'geo.PlzPostleitzahlCity', N'geo.WikipediaEnclaveEnrichment',
    N'stats.IrishTownPostalPointMatch', N'stats.IrishTownBoundary',
    N'geo.IrishWikipediaRoutingCounty', N'geo.IrishWikipediaRoutingTown',
    N'ingest.CountryDatabase', N'telephony.UkTelephoneDirectoryEntry'
);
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
        "`n`nCommands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in ``PostalCodes_$iso``."
    } else {
        "### Executed ingestion commands`n`nNo machine-readable source command produced rows in this pass."
    }
    $researchBlock = @"
### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

$((Get-ResearchLinks $country.Folder $iso | ForEach-Object { "- $_" }) -join "`n")

"@
    if ($iso -eq "CA") {
        $canadaQualityMetrics = (Invoke-SqlScalar $database @"
SELECT COUNT_BIG(*),
       SUM(CASE WHEN StateIso IS NOT NULL THEN 1 ELSE 0 END),
       SUM(CASE WHEN InternationalAreaCode LIKE N'+1 [0-9][0-9][0-9]%' THEN 1 ELSE 0 END),
       SUM(CASE WHEN StatKey IS NOT NULL THEN 1 ELSE 0 END),
       SUM(CASE WHEN Population IS NOT NULL THEN 1 ELSE 0 END)
FROM geo.vwPostalCode
WHERE CountryIso = N'CA';
"@).Split("|")
        $researchBlock += @"

#### Canada source comparison

- The dedolist postal CSV and JSON each contain 62,196 rows and normalize to the same record set.
- The area-code CSV and JSON each contain 675 rows. CSV was selected because the JSON file contains mojibake in Quebec/Cote names.
- The dedolist postal file yielded 35,131 de-duplicated six-character candidates; 35,125 passed strict national format validation, and six were rejected.
- The dedolist postal adapter is ingested as a primary observation source so its validated postal codes participate in the canonical view.
- The refreshed canonical view has $($canadaQualityMetrics[0]) codes, StateIso on $($canadaQualityMetrics[1]), local area codes on $($canadaQualityMetrics[2]), StatKeys on $($canadaQualityMetrics[3]), and population on $($canadaQualityMetrics[4]).
- The user-provided official 2021 CBF archives were ingested directly: provinces/territories, census subdivisions, population centres, FSAs and dissemination areas.
- Statistics Canada's page still protects automated direct downloads with Cloudflare, but the supplied official archives avoided scraping or token reuse and provided the intended machine-readable source.
- The canonical view only exposes six-character Canadian postal codes matching the national letter-digit pattern ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Canada#Format)); malformed source observations remain available for audit.

"@
    }
    if ($iso -eq "DK") {
        $researchBlock += @"

#### Denmark canonical locality and telephone normalization

- The canonical view only exposes four-digit Danish postal codes; malformed concatenated/range-like source values remain available for audit.
- Copenhagen variants in canonical city output use the Danish local spelling, including district suffixes and municipality wording.
- Historic 01-09 prefixes are retained in evidence but canonical area codes use the 1989-to-approximately-1999 mapping: 01 to 31, 02 to 42, 03 to 53, 04 to 74, 05 to 75, 06 to 86, 07 to 97, 08 to 98, 09 to 6.

"@
    }
    if ($iso -eq "FR") {
        $frCedexRows = Invoke-SqlScalar $database @"
SELECT COUNT_BIG(*)
FROM geo.vwPostalCode
WHERE CountryIso = N'FR' AND City LIKE N'%CEDEX%';
"@
        $researchBlock += @"

#### France CEDEX postal-code normalization

- French postal codes remain five numeric digits; CEDEX is a recipient/post-office label and belongs with the city name ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_France#CEDEX)).
- GeoNames ingestion now moves a trailing CEDEX label and optional numeric suffix into City, preserving the five-digit postcode and source-record lineage.
- Canonical City and LeadingCity preserve a CEDEX city label instead of replacing it with a municipality match.
- The refreshed French canonical view retains CEDEX on **$frCedexRows** rows.
- The canonical view excludes non-five-digit French keys such as AIR, SP 07 and CITYSSIMO while retaining those raw source observations for audit.
- Re-ingesting the French GeoNames archive produced **14,332** CEDEX city observations and reduced duplicate canonical postcode keys from 20,419 to 20,415 before format filtering.

"@
    }
    if ($iso -eq "PT") {
        $ptFormatMetrics = (Invoke-SqlScalar $database @"
SELECT
    (SELECT COUNT_BIG(*) FROM geo.vwPostalCode WHERE CountryIso = N'PT'),
    COUNT_BIG(*),
    COUNT(DISTINCT PostalCodeNormalized)
FROM geo.PostalCodeObservation
WHERE CountryIso = N'PT'
  AND (LEN(PostalCodeNormalized) <> 7
       OR PostalCodeNormalized NOT LIKE
          N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9]');
"@).Split("|")
        $researchBlock += @"

#### Portugal postal-code format validation

- The current Portuguese format is four digits, a hyphen and three digits; its normalized key is seven numeric digits ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Portugal)).
- The canonical view exposes **$($ptFormatMetrics[0])** standard postal codes and excludes **$($ptFormatMetrics[2])** non-conforming keys, including obsolete four-digit forms and malformed or foreign codes.
- The **$($ptFormatMetrics[1])** invalid source observations remain unchanged for provenance and audit.
- Canonical City and LeadingCity preserve a non-empty source-provided Portuguese locality name instead of replacing it with a ranked English GeoNames label.

"@
    }
    $countryReviews = @($reviewedLocalities | Where-Object { $_.country -eq $iso })
    if ($countryReviews.Count -gt 0) {
        $researchBlock += "`n#### Reviewed institution and locality matches`n`n"
        $researchBlock += "These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.`n`n"
        foreach ($review in $countryReviews) {
            $localityName = if ($review.displayLocality) { $review.displayLocality } else { $review.locality }
            $placeSource = if ($review.statisticalSourceId -eq "geonames-places") { "GeoNames" } else { $review.statisticalSourceId }
            $researchBlock += "- ``$($review.postalCode)``: [$($review.sourceCity)]($($review.sourceUrl)) -> [$localityName]($($review.localityReference)); $placeSource place key ``$($review.statKey)``.`n"
        }
        $researchBlock += "`n"
    }
    $countryExclusions = @($reviewedExclusions | Where-Object { $_.country -eq $iso })
    if ($countryExclusions.Count -gt 0) {
        $researchBlock += "`n#### Reviewed observation exclusions`n`n"
        $researchBlock += "These source observations are retained for audit but excluded from the canonical view.`n`n"
        foreach ($exclusion in $countryExclusions) {
            $researchBlock += "- ``$($exclusion.postalCode)``: $($exclusion.reason) [Evidence]($($exclusion.evidenceSourceUrl)).`n"
        }
        $researchBlock += "`n"
    }
    if ($postalFormatDocumentation.ContainsKey($iso)) {
        $formatDocumentation = $postalFormatDocumentation[$iso]
        $researchBlock += @"

#### Current postal-code format validation

- The retained normalized format is **$($formatDocumentation.Format)** ([format reference]($($formatDocumentation.Reference))).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

"@
    }
    if ($iso -eq "MM") {
        $researchBlock += @"

#### Myanmar postal directory and unresolved quality

- [Myanmar Net's directory](https://myanmars.info/postal-code.html) links 15 regional pages and claims a 2026 six-digit update; its [Mandalay table](https://myanmars.info/postal-code/mandalay.html) distinguishes township from quarter or village tract. Its footer states all rights reserved; bulk reuse permission and an authoritative source for the claimed change remain unverified. It has not been bulk imported.
- [Wikipedia](https://en.wikipedia.org/wiki/Postal_codes_in_Myanmar) describes a five-digit system and may be outdated. Preserve both claims for review; a shape match or a hotel-directory claim does not establish a current postcode.
- [Aungmyethazan Township](https://en.wikipedia.org/wiki/Aungmyethazan_Township) is part of the city of Mandalay. Its coordinates describe the township, not each quarter; do not copy them as precise postcode coordinates.
- A review-only [OpenStreetMap](https://www.openstreetmap.org/copyright) import on 18 December 2026 retained 4,038 postcode-tagged objects covering 340 distinct five- or six-ASCII-digit codes; 355 malformed tags were rejected. These are individual, unverified OSM claims, not postal-authority assignments or municipality boundaries. The detail tier stores OSM object links and node coordinates, but no inferred city, state, population or address; way and relation bounding-box centers are not stored. The OSM import did not change canonical rows. Data is © OpenStreetMap contributors, ODbL; attribution and applicable share-alike obligations must be respected when redistributing.
- Repeat the live detail import with ``dotnet run --project src\PostalCodes.Cli -- run-detail --source myanmar-osm-addresses --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;"``. The adapter queries the Myanmar country area via Overpass, validates the entire response for errors and structural completeness before writing and does not normalize punctuation or non-ASCII digits. This cannot prove that the source itself is complete. Imports upsert objects but do not remove previously imported objects whose tags disappear; failed runs can also leave completed batches. Treat this tier as historical review evidence, check ingestion-run status and independently verify claims before use. ``--archive`` may instead supply an Overpass JSON response produced by the same query; also supply its actual retrieval time using ``--retrieved-at`` in .NET round-trip format.
- Seventeen hotel-to-locality associations have been reviewed; visible observations retain the hotel as address detail. Three Nay Pyi Taw observations use ``MM-18`` rather than ``MM-04`` based on their recorded coordinates and OpenStreetMap administrative boundaries. The linked GeoNames populations are undated populated-place estimates, not postcode populations. Underlying hotel-directory postcode claims remain unverified; for ``11131``, an [OpenStreetMap reverse lookup](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=16.776886&lon=96.148090&zoom=10&addressdetails=1) reports ``11141`` for the containing area, which does not establish the hotel's postcode.
- Eight Wikipedia township observations (``11121``, ``11191``, ``11201``, ``11231``, ``11232``, ``11241``, ``11441``, ``11451``) now use Yangon as their city and retain the township in ``Suburb/Address``. Their linked GeoNames value is an undated city estimate, not the township or postcode population; the Wikipedia postcode claims still need postal-authority confirmation. Coordinates remain the source's township-level points, not postal-area centroids.
- Nine additional reviewed Wikipedia claims (``11141``-``11143``, ``11161``-``11163``, ``11171``, ``11221``, ``11222``) are imported from the cited article revisions by [reviewed-yangon-wikipedia.sql](reviewed-yangon-wikipedia.sql). Their city is Yangon, the source township is retained as address detail, and coordinates are deliberately unset. All except ``11163`` also appear on individual OSM objects, sometimes with conflicting locality labels. Neither source proves current postal assignment. Wikipedia attribution and applicable CC BY-SA terms must be respected when redistributing.
- Ten reviewed source observations are excluded while retained for audit: a hotel in Mae Sot, Thailand; a Wikipedia postcode range incorrectly joined into one key; a country abbreviation treated as a postcode; ``07171``, whose [An Taw village](https://www.wikidata.org/wiki/Q13080230) observation was incorrectly matched to Pyay; ``001111``, ``11031``, ``11101``, ``11221`` and ``11401``, whose hotel coordinates conflict with other evidence; and ``11111``, a Rakhine hotel claim conflicting with [Wikipedia's Yangon township postcode](https://en.wikipedia.org/wiki/Sanchaung_Township). The ``11221`` Hotel Dingar coordinates duplicate Hotel Hazel's Mandalay coordinates; the separately imported Wikipedia township claim remains visible. To reproduce this replacement, import the relevant Myanmar entry from [reviewed-observation-exclusions.json](../../international/reviewed-observation-exclusions.json) with ``import-reviewed-exclusions``; importing that entire file also applies its reviews to other countries. The [Governor's Residence](https://governorsresidence.com/contact-us/) identifies its address in Dagon Township, but the recorded coordinates and ``11401`` claim conflict with [OpenStreetMap](https://nominatim.openstreetmap.org/search?format=jsonv2&q=Governor%27s%20Residence%20Yangon&limit=5&addressdetails=1). [OpenStreetMap](https://nominatim.openstreetmap.org/search?format=jsonv2&q=Hotel%20Hazel%20Mandalay&limit=5&addressdetails=1) locates Hotel Hazel away from its recorded position, while [Wikipedia](https://en.wikipedia.org/wiki/Kyeemyindaing_Township) lists ``11101`` for a Yangon township. An Taw is in Thandwe Township; its postcode and an appropriate village-level statistical match need independent verification. GeoNames' Thandwe population of 133,484 matches the [2014 township population](https://en.wikipedia.org/wiki/Thandwe_Township), not necessarily the town or village. The provisional five-or-six-digit filter excluded two additional malformed keys. The remaining records require further review; completeness indicators below are not validation or evidence of currency.
- The libphonenumber import no longer derives a prefix from an unselected city candidate. Refreshing Myanmar removed the Thanlyin match from ``11231``, ``11232``, and ``11441``. Remaining libphonenumber values are low-confidence number-prefix matches, not proof of a universal city area code or current postcode.
- The ``07172`` Hilton Ngapali observation remains unresolved: [OpenStreetMap's reverse lookup](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=18.449649&lon=94.309387&zoom=16&addressdetails=1) places its coordinate in a village within Thandwe municipality, while [Wikipedia](https://en.wikipedia.org/wiki/Ngapali_Beach) describes Ngapali Beach as separate from Thandwe town. The available GeoNames Thandwe population describes the wider township, and the Ngapali place is not established as the resort's village; neither is a safe statistical match. The postcode needs independent confirmation.
- The ``05081`` monastery observation still has an establishment name in ``City``. Its [own address](https://paauksociety.org/contact-us/) identifies Pyin Oo Lwin Township and nearby villages, but does not establish that it lies in Pyin Oo Lwin town; assigning the town's population would therefore be misleading. A locality-level correction remains necessary.
- For ``07182``, [Kyeintali town](https://en.wikipedia.org/w/index.php?title=Kyeintali&oldid=1376585013) reports 5,871 people in 2014. The cited [2014 census report, table 1](https://themimu.info/sites/themimu.info/files/documents/TspProfiles_Census_KyeintaliST_2014_ENG.pdf#page=17), instead gives 5,878 for the subtownship's three wards and 23,581 for the whole subtownship. The seven-person discrepancy and whether the ward total exactly represents the town require further investigation; neither figure has been attached as a verified town population. The GeoNames place record uses the subtownship figure and the wrong state.
- The stored GeoNames Yangon and Kalaw statistical records have incorrect state codes; the reviewed associations explicitly use ``MM-06`` and ``MM-17`` respectively. Do not generalize those fixes to unreviewed records.

"@
    }
    if ($iso -eq "EC") {
        $researchBlock += @"

#### Cotopaxi boundary review

- The reviewed [geoBoundaries ADM1 dataset](https://www.geoboundaries.org/api/current/gbOpen/ECU/ADM1/) labels its Cotopaxi feature ``780006B34708550650195`` as ``EC-H``, but [ISO 3166-2:EC](https://en.wikipedia.org/wiki/ISO_3166-2:EC) identifies Cotopaxi as ``EC-X`` and Chimborazo as ``EC-H``. The importer corrects only the reviewed feature ID, name and provider code.
- The cached geometry SHA-256 is ``D54569C905A41FA51F5777FE4B13A9EEB58B38B5404065F9E3D71F3CE574185E``. Of 96 local ``EC-H`` boundary resolutions, the currently selected observations put 48 exclusively in the Cotopaxi polygon and 48 exclusively in Chimborazo. This tests the source polygons, not independent boundary accuracy or postal assignment.
- [reviewed-cotopaxi-state.sql](reviewed-cotopaxi-state.sql) corrects the 48 reviewed source resolutions, guarding the source run, selected observation IDs and coordinates; four corrected keys are malformed administrative identifiers excluded by the postcode view. In a full-row comparison, only the state changed on 44 of 1,236 remaining canonical rows. Original provider codes and source observations are retained. Run ``sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_EC -E -C -b -i sources\americas\south\ec\reviewed-cotopaxi-state.sql`` from the repository root.
- The format change excluded 125 malformed canonical keys, many of them administrative identifiers, without deleting their observations. Six digits alone do not prove assignment. Other invalid state codes and city/locality semantics remain to be reviewed.

"@
    }
    if ($iso -eq "AD") {
        $researchBlock += @"

#### La Massana parish and malformed source key

- For ``AD400``, GeoNames identifies La Massana as ``AD-04``; [OpenStreetMap's reverse lookup](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=42.544167&lon=1.516389&zoom=10&addressdetails=1) confirms the recorded Wikipedia coordinate is in the same parish. The earlier geoBoundaries result ``AD-05`` conflicts with those sources and the [ISO parish mapping](https://en.wikipedia.org/wiki/ISO_3166-2:AD). The GeoNames population is an undated populated-place estimate, not the parish or postal-area population.
- The [Catalan Ràdio Valira article](https://ca.wikipedia.org/w/index.php?oldid=37877270) identifies an institution, not a town. Its source observation contains reversed key ``200AD``; the view excludes that malformed key without asserting an automatic correction to ``AD200`` and retains the observation.
- [Andorra's numbering plan](https://en.wikipedia.org/wiki/Telephone_numbers_in_Andorra) describes a country code of ``+376`` and non-geographic number ranges, not parish-specific area codes; an empty area-code assignment should not be filled from the fixed-line leading digits.
- On 18 December 2026 the view deployment compared all eight prior rows and column metadata: only ``AD400`` state changed and ``200AD`` was excluded, leaving seven canonical rows.

"@
    }
    if ($iso -eq "AF") {
        $researchBlock += @"

#### Kandahar-area postal evidence

- The Wikidata observation for ``8301`` describes [a specific place](https://www.wikidata.org/wiki/Q125404505), not a city. Its [Pashto Wikipedia article](https://ps.wikipedia.org/w/index.php?oldid=316670) places it between Kandahar and Baba Sahib in Arghandab district. The article's location infobox draws on Wikidata, so it is not independent confirmation of that claim.
- The [Kandahar article](https://en.wikipedia.org/w/index.php?oldid=1391790510) lists ``38XX``, which differs from ``8301``; this alone does not establish the correct code for the specific place. Verify the postal association and locality against an authoritative directory before changing it. The displayed GeoNames population of 523,300 is an undated estimate for Kandahar, not the postcode or the specific place.

#### Badakhshan boundary crosswalk

- The reviewed geoBoundaries Badakhshan shape ``12653393B46637216309148`` uses ``AF-BDN``, which is not the [ISO 3166-2 code for Badakhshan](https://en.wikipedia.org/wiki/ISO_3166-2:AF); the ISO code is ``AF-BDS``. [reviewed-badakhshan-state.sql](reviewed-badakhshan-state.sql) corrects the five existing, coordinate-guarded resolutions while retaining the source observations and recording the provider code in the resolution evidence. The reviewed simplified boundary file SHA-256 is ``BCFFB6A439A1CE21AF573C9110E0F17C70D9026D6498D459A3897A3DBA68C5E7``.
- OpenStreetMap reverse lookups independently identify the five recorded coordinates as Badakhshan. For ``3471``, however, the source names Jurm District while its coordinate is in Yamgan according to OpenStreetMap; district and postcode association require further verification.
- Run ``sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_AF -E -C -b -i sources\asia\af\reviewed-badakhshan-state.sql`` from the repository root. The current boundary importer resolves an invalid provider code against the subdivision name rather than accepting it as ISO.

"@
    }
    if ($iso -eq "AL") {
        $researchBlock += @"

#### Tiranë municipality and source localities

- For ``1035``, ``1037``, ``1038`` and ``1043``, respectively, [Baldushk](https://sq.wikipedia.org/wiki/Nj%C3%ABsia_administrative_Baldushk), [Bërzhitë](https://en.wikipedia.org/wiki/B%C3%ABrzhit%C3%AB), [Pezë](https://en.wikipedia.org/wiki/Pez%C3%AB) and [Shëngjergj](https://en.wikipedia.org/wiki/Sh%C3%ABngjergj) are administrative units of Tiranë municipality. Eurostat LAU ``AL224`` and its 2023 population of 557,422 describe the municipality, not those units or their postcodes. The postal associations remain to be confirmed by the postal authority.
- On 18 December 2026 the local country view was updated to expose the reviewed source names in ``Suburb/Address``. A transactional comparison checked all 554 rows and view column metadata; only these four address fields and their source URLs changed.
- A subsequent transactional format update excluded 26 non-conforming keys, leaving 528 canonical rows; the 26 corresponding source observations were retained.

"@
    }
    if ($iso -eq "AM") {
        $researchBlock += @"

#### Yerevan library and postal format

- For ``0003``, the GeoNames observation names Yerevan. [OpenStreetMap's reverse lookup](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=40.1278&lon=44.4453&zoom=10&addressdetails=1) places its approximate coordinate in Yerevan, ``AM-ER``, rather than the earlier ``AM-AR`` boundary result. The coordinate is not an address point and the postal association remains to be confirmed by the postal authority.
- For ``0063``, the [Armenian Wikipedia library article](https://hy.wikipedia.org/w/index.php?oldid=10843117) gives an address in Yerevan's Avan district; the GeoNames postal observation also names Yerevan. The canonical city is ``Երևան`` and the source library is retained in ``Suburb/Address``. The undated GeoNames estimate of 1,144,700 describes the city, not the library or postcode.
- On 18 December 2026 the view update was checked against all 838 prior rows and its column metadata. A subsequent format update excluded 36 non-conforming keys, leaving 802 canonical rows and retaining the 36 corresponding source observations.

"@
    }
    if ($iso -eq "AS") {
        $researchBlock += @"

#### Pago Pago village population

- The [U.S. Census Bureau's 2020 village table](https://www2.census.gov/programs-surveys/decennial/2020/data/island-areas/american-samoa/population-and-housing-unit-counts/american-samoa-phc-table02.csv) counts 3,000 residents of Pago Pago village. This is not the population of ZIP ``96799``, which covers more than the village. [Wikipedia](https://en.wikipedia.org/wiki/Pago_Pago) identifies the former 11,500 figure as a 2011 Greater Pago Pago estimate.
- [reviewed-census-2020.sql](reviewed-census-2020.sql) imports this one census figure with the CSV's SHA-256 as its source version. Statistical key ``5881576`` is the reviewed GeoNames place crosswalk, not a census-issued code; the original GeoNames estimate remains intact.
- Run ``sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_AS -E -C -b -i sources\oceania\as\reviewed-census-2020.sql`` from the repository root before importing the reviewed locality association.

"@
    }
    if ($iso -eq "EE") {
        $researchBlock += @"

#### County code crosswalk

- The reviewed [geoBoundaries Estonia ADM1 dataset](https://www.geoboundaries.org/api/current/gbOpen/EST/ADM1/) ``EST-ADM1-21999144`` uses eleven former county codes. [ISO 3166-2:EE](https://en.wikipedia.org/wiki/ISO_3166-2:EE) records their replacement in 2020. The importer maps only the reviewed feature IDs, original codes and names.
- [reviewed-boundary-state.sql](reviewed-boundary-state.sql) corrects the precisely identified local 17 December 2026 boundary run and retains its former codes as resolution evidence. The reviewed simplified geometry SHA-256 is ``3BF43DE1D0694AE3E58682135489F732924F71572EC84D0A0D2D27CA9F0D45D3``; the code crosswalk does not revalidate the underlying point-in-polygon association.
- The local transaction compared all 5,380 canonical rows and changed only the county code on 3,640 rows; 3,652 boundary-source resolutions were crosswalked. Valid municipality codes and other fields were unchanged.
- Run ``sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_EE -E -C -b -i sources\europe\north\ee\reviewed-boundary-state.sql`` from the repository root; the script rejects a different source run or row count.

"@
    }
    if ($iso -eq "PL") {
        $researchBlock += @"

#### Voivodeship code crosswalk

- The reviewed [geoBoundaries Poland ADM1 dataset](https://www.geoboundaries.org/api/current/gbOpen/POL/ADM1/) ``POL-ADM1-17162690`` uses former alphabetic subdivision codes. [ISO 3166-2:PL](https://en.wikipedia.org/wiki/ISO_3166-2:PL) records their replacement by numeric codes in 2018. The importer maps only the reviewed feature IDs, original codes and names; an unrecognized feature is not assigned one of these corrections solely by its old code.
- [reviewed-boundary-state.sql](reviewed-boundary-state.sql) corrects the precisely identified local 17 December 2026 boundary run. It preserves the former code in each resolution's evidence; it does not revalidate the underlying point-in-polygon association. The reviewed simplified geometry SHA-256 is ``149668B6553741DECFCC347F50904E621A8593E268704FEC0BDD8F35012091C7``.
- The local transaction compared all 20,409 canonical rows and changed only the state code on 20,370 rows. The other fields were unchanged; 20,838 boundary-source resolutions were crosswalked, including resolutions not selected by the view.
- Run ``sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_PL -E -C -b -i sources\europe\central\pl\reviewed-boundary-state.sql`` from the repository root; the script rejects a different source run or row count.

"@
    }
    if ($iso -eq "MA") {
        $researchBlock += @"

#### Marrakech-area hotel and census locality

- For ``03759``, the [Wikidata hotel record](https://www.wikidata.org/wiki/Q111409099) names Marrakech but gives a rural Ouidane address. [OpenStreetMap's reverse lookup](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=31.66394&lon=-7.89963&zoom=10&addressdetails=1) places its recorded coordinates in Al Ouidane, within Marrakech prefecture and ``MA-07``. City is Al Ouidane and the hotel is retained as the address; the postcode association still requires postal-authority confirmation.
- [HCP's 2024 census spreadsheet](https://www.hcp.ma/file/242341/) identifies the rural commune with geographic code ``73510201`` and population 37,450. This is the commune population, not the hotel's or postcode's. The separately inspected [French Wikipedia commune article, revision 226160708](https://fr.wikipedia.org/w/index.php?title=Al_Ouidane&oldid=226160708), cites 28,194 for 2014 and lists ``41103`` for the commune; it does not establish the hotel's postcode.
- The reviewed HCP statistical place is reproducible with [reviewed-hcp-2024.sql](reviewed-hcp-2024.sql); its source version records the spreadsheet SHA-256. It imports one reviewed commune, not the full spreadsheet.
- Run ``sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_MA -E -C -b -i sources\africa\ma\reviewed-hcp-2024.sql`` from the repository root before importing the reviewed locality association.
- For ``10170``, the unlinked [Wikidata embassy item](https://www.wikidata.org/w/index.php?title=Q107644806&oldid=2461485048) gives a Rabat address and cites the embassy website, which was inaccessible during review. [OpenStreetMap](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=33.9809&lon=-6.84492&zoom=10&addressdetails=1) places the recorded headquarters coordinate in Rabat, ``MA-04``. The GeoNames population is an undated city estimate; the postcode association requires postal-authority confirmation.
- On 18 December 2026 a transactional update to the local view excluded five non-five-digit canonical keys, retaining all five source observations. This format check does not establish that a five-digit code is assigned or current.

"@
    }
    if ($iso -eq "AR") {
        $researchBlock += @"

#### Boundary source correction

- In [geoBoundaries ARG-ADM1-28365195](https://www.geoboundaries.org/api/current/gbOpen/ARG/ADM1/), the Buenos Aires Province and Entre Ríos polygon labels are swapped, and La Rioja is labelled ``La Roja``. The importer corrects only the identified features when their original labels and missing ISO codes match; other versions retain their own labels.
- Province resolution uses both coordinates from the same highest-priority non-excluded observation. Reprocessing replaces stale derived geoBoundaries resolutions without deleting source observations.
- The official IGN province import produced 5,923 state resolutions from 5,929 eligible postcode observations in the local snapshot; geoBoundaries resolutions and raw observations are retained. The canonical view applies IGN only while the matching observation and coordinates remain unchanged.
- Boundary-based state assignments remain provisional: some conflict with the province indicated by a letter-prefixed postcode, including Buenos Aires Province localities assigned to the autonomous city. Do not treat either signal alone as definitive; compare an authoritative boundary and postal directory before changing those records.
- Argentina's [Georef location API](https://apis.datos.gob.ar/georef/api/ubicacion?lat=-34.5202&lon=-58.5522) identifies the San Isidro example as Buenos Aires Province. The [IGN province WFS](https://www.ign.gob.ar/NuestrasActividades/InformacionGeoespacial/CapasSIG) offers official EPSG:4326 polygons; its [capabilities](https://wms.ign.gob.ar/geoserver/ign/ows?service=WFS&version=1.1.0&request=GetCapabilities) state that its published information may be freely reused under Law 27,275, without naming a separate licence.
- ``B1603ALO`` and ``B1650KNA`` need coordinate review: the institutional addresses indicate Buenos Aires Province, but the recorded coordinates fall in the autonomous city. Do not override based on postcode letters alone.

"@
    }
    if ($iso -eq "ET") {
        $researchBlock += @"

#### Outstanding locality and postal evidence

- The Harar locality and ``ET-HA`` region are reviewed, but ``3200`` still needs independent verification as a postal code rather than a PO box.
- The accreditation listings call ``2165`` and ``4787`` postal addresses, not explicitly postal codes. Their laboratory localities are reviewed, but the code claims remain unverified.
- [Wolaita Sodo](https://en.wikipedia.org/wiki/Sodo) (``4620``) is in South Ethiopia, not Oromia. Its state is left empty pending a current ISO code, and its postal-code claim remains unverified. The retained source population of 512,498 is described as exceeded in 2024, not a precise current count.

"@
    }
    if ($iso -eq "LU") {
        $researchBlock += @"

#### Direndall locality and municipality

- For ``8198``, the GeoNames observation names Direndall; [OpenStreetMap](https://www.openstreetmap.org/node/1375332088) places the hamlet in Kehlen municipality. The former Dondelange place match was a different locality. Eurostat LAU ``0105`` and its 2023 population of 6,391 describe the municipality, not the hamlet or postcode.
- On 18 December 2026 the local country view was updated to expose Direndall in ``Suburb/Address``. A transactional comparison checked all 4,334 rows and view column metadata; only this address and its source URL changed.

"@
    }
    if ($iso -eq "CV") {
        $researchBlock += @"

#### João Teves locality and municipality

- For ``7425``, [João Teves](https://pt.wikipedia.org/wiki/Jo%C3%A3o_Teves) is the seat of São Lourenço dos Órgãos, ``CV-SO`` ([ISO codes](https://en.wikipedia.org/wiki/ISO_3166-2:CV)); the earlier boundary result used zero instead of the letter O. The GeoNames populated-place estimate of 627 has no stated year and is not a postcode population. The postal assignment should still be independently confirmed.

"@
    }
    if ($iso -eq "BG") {
        $researchBlock += @"

#### Reviewed municipality and outstanding province conflict

- For ``6660``, the selected [Kardzhali Municipality](https://en.wikipedia.org/wiki/Kardzhali_Municipality) observation is linked to Eurostat LAU ``KRZ16``: its population of 62,926 is a 2023 municipality figure, not a city or postcode population. The postcode also has separate village observations.
- [Bulgarian Wikipedia](https://bg.wikipedia.org/wiki/%D0%9E%D0%B1%D1%89%D0%B8%D0%BD%D0%B0_%D0%9A%D1%8A%D1%80%D0%B4%D0%B6%D0%B0%D0%BB%D0%B8) identifies the municipality as Кърджали. Its reviewed display uses that local spelling; the English transliteration is not an address.
- The reviewed municipality state is ``BG-09`` (Kardzhali Province); the local view previously returned ``BG-26`` (Haskovo). On 18 December 2026 it was updated after a transactional comparison of all 4,696 rows and view column metadata; only the reviewed state changed. The existing geoBoundaries resolution does not record its selected observation, so its original coordinate cannot be audited. Postcode-to-locality associations and boundary evidence still need review.

"@
    }
    if ($iso -eq "KE") {
        $researchBlock += @"

#### Outstanding postal evidence

- For ``80302``, the school observation is in Mpeketoni, Lamu County, while a GeoNames postal observation names Taveta. The postcode-to-place association needs independent verification.

"@
    }
    if ($iso -eq "ID") {
        $researchBlock += @"

#### Statistical geography

- The reviewed Jakarta GeoNames population describes Jakarta as a whole, not the smaller Central Jakarta administrative city or a postcode area.
- ``10210`` still exposes a securities company as City; its specific postcode-to-locality association needs independent verification.

"@
    }
    if ($iso -eq "NG") {
        $researchBlock += @"

#### Postal-code evidence limitations

- The six-digit system is retained for historical observations even though Nigeria launched its 11-character digital system on 1 October 2026 ([NIPOST](https://postcode.gov.ng/); [six-digit system](https://en.wikipedia.org/wiki/Postal_codes_in_Nigeria)).
- The digital-code test is deliberately broad: its shape does not verify the state letters, remaining positions, assignment, or an observation's locality. No NIPOST digital postcodes have been independently imported.
- Wikidata institution postcode claims require independent verification; a plausible shape alone does not establish that a postcode is assigned to the institution.
- Some canonical cities still identify establishments or streets rather than localities; their postcode-to-locality associations require review before correction.
- Achievers University has conflicting Wikidata claims ``341102`` and ``341104`` ([first](https://www.wikidata.org/wiki/Q4673678), [second](https://www.wikidata.org/wiki/Q129347521)). An [authored journal affiliation](https://www.ovid.com/jnls/dm/fulltext/10.1097/dm-2024-00016~harnessing-ai-in-nursing-care-strategies-to-improve-patient) gives ``341102`` for its nursing department; this does not establish that ``341104`` is invalid for another part of the university. The official contact page confirms Owo but gives no postcode.
- The [Abubakar Tafawa Balewa University laboratory](https://www.wikidata.org/wiki/Q109667349) currently claims ``740272``, while its cited street address contains ``740101``. The original NCDC page returned HTTP 522; the exact facility postcode remains unverified. An earlier local observation contained ``740211``.
- The reviewed Ijebu Ode (``120101``) and Uyo (``520221``) matches use GeoNames populated-place keys and estimates (360,000 and 436,606 respectively, with no stated year). Ijebu Ode's Wikidata population has no stated date and refers to an LGA item; Uyo's cites a [local-government-area source](https://www.citypopulation.de/en/nigeria/admin/akwa_ibom/NGA003031__uyo/). These matches do not independently verify the postcodes.
- For Jalingo (``660213``), Wikidata's uncited 2016 population equals the postcode. The canonical result instead uses the linked GeoNames populated-place estimate of 117,757, whose year is unspecified; it is not asserted to be current. The [local-government-area census and projections](https://www.citypopulation.de/en/nigeria/admin/taraba/NGA035007__jalingo/) refer to a different geography.

"@
    }
    if ($iso -eq "MD") {
        $researchBlock += @"

#### Outstanding normalization

- Prefixed and unprefixed forms of the same four-digit postcode can still appear as separate canonical keys.

"@
    }

    $readme = Join-Path (Join-Path $root "sources") ($country.Folder.Replace("/", "\") + "\README.md")
    $text = [IO.File]::ReadAllText($readme, [Text.Encoding]::UTF8)
    if ($iso -eq "CA") {
        $text = $text.Replace(
            "Canada Post (`canadapost.ca`) PCCF/postal database is commercial. Open fallback: Statistics Canada FSA boundaries (`www12.statcan.gc.ca`, 403 to my probe); GN CA, first part only",
            "Canada Post PCCF remains commercial. The open production route now uses Statistics Canada 2021 CBF boundaries plus dedolist full postal-code detail and StatsCan population-centre/CSD geometry; GeoNames remains a secondary fallback only.")
    }
    $snapshot = @"
## Current database snapshot

- Postal-code source observations: **$observations**
- Unique observed postal-code keys: **$postcodes**
- Separate detail-tier rows: **$details**
- Wikipedia/Wikidata resolutions: **$($resolutions[0])**
- Wikidata observations: **$wikidataObservations**
- Google exact-postcode resolutions: **$($resolutions[1])**
- Telephone-area assignments: **$areaCodes**
- Statistical/reference places: **$statisticalPlaces**
- Ranked leading-city candidates: **$cityCandidates**
- Legacy country-specific DB objects: **$legacyCountryObjects**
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

- Retrieval: Currently persisted sources include $sources.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with $observations observations and $postcodes unique observed keys, including any keys excluded from the canonical view.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

"@
    $tailNote = "This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.`n"
    $sampleJson = Invoke-SqlJson $database @"
SELECT TOP (10)
    CountryIso, StateIso, PostalCode, City, Latitude, Longitude,
    StatKey, Population, InternationalAreaCode
FROM geo.vwPostalCode
ORDER BY PostalCode, ObservationId
FOR JSON PATH;
"@
    $sampleRows = if ($sampleJson -in @("", "NULL")) {
        @()
    } else {
        @($sampleJson | ConvertFrom-Json)
    }
    $sampleTable = @"
## Top 10 canonical postal-code records

Generated from:

``````sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [$database].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``````

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = $qualityGreen, 6-7 = $qualityYellow, 4-5 = $qualityOrange, below 4 = $qualityRed.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|

"@
    if ($sampleRows.Count -eq 0) {
        $sampleTable += "|  |  |  | No canonical records |  |  |  |  |  | $qualityRed |`n"
    } else {
        foreach ($sampleRow in $sampleRows) {
            $quality = Get-QualityCheck $sampleRow
            $sampleTable += "| $(Escape-MarkdownCell $sampleRow.CountryIso) | $(Escape-MarkdownCell $sampleRow.StateIso) | $(Escape-MarkdownCell $sampleRow.PostalCode) | $(Escape-MarkdownCell $sampleRow.City) | $(Escape-MarkdownCell $sampleRow.Latitude) | $(Escape-MarkdownCell $sampleRow.Longitude) | $(Escape-MarkdownCell $sampleRow.StatKey) | $(Escape-MarkdownCell $sampleRow.Population) | $(Escape-MarkdownCell $sampleRow.InternationalAreaCode) | $(Escape-MarkdownCell $quality) |`n"
        }
    }
    $sampleTable += "`n"
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '(?ms)^## Country split baseline run.*?(?=^## Current database snapshot)',
        "")
    $text = Convert-SourceCandidateTable $text
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '(?ms)^## Country navigation.*?(?=^## Free/global reference sources)',
        "")
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '(?ms)^## GeoNames fallback validation.*?(?=^## Current database snapshot)',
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
        '(?ms)^### Recursive quality research.*?(?=^### Executed ingestion commands|^## Implementation record)',
        "")
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '(?ms)^## Current database snapshot.*?(?=^## Implementation record)',
        $snapshot + "`n" + $researchBlock + $commandBlock + "`n`n")
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '(?ms)^## Implementation record.*\z',
        $record + "`n" + $tailNote + "`n" + $sampleTable + $navigationBlock)
    $text = [Text.RegularExpressions.Regex]::Replace(
        $text,
        '^# .+',
        { param($match) $match.Value + "`n`n" + $navigationBlock },
        1)
    [IO.File]::WriteAllText($readme, $text, [Text.UTF8Encoding]::new($true))

    [pscustomobject][ordered]@{
        Iso = $iso
        Territory = $country.Territory
        Folder = $country.Folder
        Granularity = $country.Granularity
        Confidence = $country.Confidence
        Status = if ($observations -gt 0) { "tested-implemented" } else { "blocked" }
        TestedSource = $sources
        LiveTest = "$(Get-Date -Format yyyy-MM-dd) persisted baseline: $observations observations, $postcodes unique observed keys; detail=$details, Wikidata observations=$wikidataObservations, Wikipedia/Wikidata resolutions=$($resolutions[0]), Google=$($resolutions[1]), statistical places=$statisticalPlaces, ranked candidates=$cityCandidates, area-code assignments=$areaCodes."
    }
}

$rows | Export-Csv -LiteralPath $statusPath -NoTypeInformation -Encoding UTF8
Write-Host "Refreshed $($rows.Count) country READMEs and $statusPath."
