# Repeatable scrape and enrichment run

A scrape run has explicit phases. A later phase never changes the raw postal or
statistics snapshot in place; it creates versioned matches that can be reviewed
and replayed.

## 1. Snapshot and validate

For each enabled manifest:

1. Record provider URL, release/version, retrieval timestamp and licence.
2. Download to `.partial`, calculate SHA-256, and atomically publish the cache
   entry.
3. Parse only the documented columns.
4. Reject malformed rows with a reason and retain the rejected-row count.
5. Store each source record under its provider-qualified key.

Command today:

```powershell
dotnet run --project src\PostalCodes.Cli -- migrate
dotnet run --project src\PostalCodes.Cli -- run `
  --source doogal-postcodes --countries GB `
  --archive cache\doogal-postcodes\postcodes.zip
dotnet run --project src\PostalCodes.Cli -- run `
  --source onspd-uk --countries GB,GG,JE,IM `
  --archive 'C:\Users\voswi\Downloads\ONSPD_FEB_2026.zip'
dotnet run --project src\PostalCodes.Cli -- run `
  --source geonames-postal --countries US,DE,FR
```

## 2. Import official statistical places

Import versioned places into `stats.StatisticalPlace` before resolving
leading cities. Prefer the following hierarchy:

1. Official postal provider's own commune/municipality key, where published.
2. National statistics office municipality/locality data.
3. Eurostat GISCO/NUTS/local administrative units for European coverage.
4. GeoNames place population as a clearly lower-priority fallback.

Required attributes:

- country;
- statistics system and namespaced key;
- official name and aliases;
- admin/ISO/HASC crosswalk identifiers when verified;
- coordinates and coordinate method;
- population, reference year and population geography;
- source version, URL and retrieval time.

Do not assign the national population from a country row to a postal code.
Do not copy a municipality population into a postcode column without retaining
`PopulationGeography` and `PopulationYear`.

## 3. Build postal-to-statistics candidates

Run all hard gates first:

- country must match;
- known state/admin identifiers must not contradict;
- unsupported or partial postal codes are not treated as complete;
- a restricted statistical or administrative source does not enter the public
  compatibility view.

Generate candidates in this order:

1. exact `StatisticalSystem + StatKey` crosswalk;
2. official postal-provider municipality key;
3. exact normalized name within the same state/admin hierarchy;
4. alias/alternate-name match;
5. spatial candidate within the configured distance threshold;
6. fuzzy-name review candidate.

## 4. Rank leading cities

`GeographicMatcher.RankPlaces` uses a 100-point weighted profile:

| Signal | Default weight | Rule |
|---|---:|---|
| Exact statistical key | 40 | strongest evidence |
| Normalized name | 28 | diacritic/case/spacing-insensitive |
| Administrative level 1 | 10 | same state/region |
| Administrative level 2 | 8 | same county/province |
| Spatial proximity | 8 | exponential score at a 25 km scale |
| Population | 5 | logarithmic, so megacities cannot erase identity evidence |
| Administrative centre | 1 | tie-breaking evidence |

Population is deliberately the final differentiator among equally strong
matches, not permission to replace Berlin with the largest nearby place.
Results are stored in `geo.PostalCityCandidate` with method, score, confidence,
rank, source population geography and evidence. The strongest ten candidates
per observation are retained to prevent state-wide or spatial fallback sets
from bloating the projection; `IsPrimary` selects the address prefill.

Reject-to-review thresholds:

- `high`: score at least 70;
- `medium`: 25–69;
- `low`: below 25, never auto-approved as an address default;
- conflicting state/admin identity: excluded;
- fuzzy name below 72 and no spatial/admin evidence: excluded.

The view exposes `LeadingCity` and the remaining strongest candidates as
`FollowUpCities` in rank order. The aggregation is `nvarchar(max)` and the
projection uses indexed one-row summaries rather than repeated correlated
subqueries.

After official statistical places have been imported:

```powershell
dotnet run --project src\PostalCodes.Cli -- rank-cities --countries DE,US
```

For France, import the many-to-many La Poste associations and INSEE statistical
places before ranking:

```powershell
dotnet run --project src\PostalCodes.Cli -- ingest-fr-references
dotnet run --project src\PostalCodes.Cli -- rank-cities --countries FR
dotnet run --project src\PostalCodes.Cli -- ingest-fr-area-codes
```

The postal importer preserves every official commune for a postcode. Population
is INSEE commune/arrondissement population, never postcode population, and the
French area-code command records low-confidence historical 01–05 regions that
are not authoritative after 2023 portability.

The command replaces the derived candidates for every postal observation in
the selected country. A run with zero statistical places exits successfully
with zero ranked observations and does not manufacture a city assignment.

For Ireland, use the separate point-in-town workflow instead of generic city
ranking for the CSO town data:

```powershell
dotnet run --project src\PostalCodes.Cli -- run --source geonames-postal --countries IE
dotnet run --project src\PostalCodes.Cli -- ingest-ie-towns
```

Inspect `stats.vwIrishPostalTownCoverage` for both matches and unmatched
observations. CSO population describes the built-up town, not the routing key;
the GeoNames point alone cannot establish routing-area membership. See
[eircode-cso-ie.md](../../sources/europe/north/ie/eircode-cso-ie.md).

## 5. Refine area codes after city resolution

Area-code ranking is a separate stage because telephone geography may cross
postal and administrative boundaries.

Evidence order:

1. authoritative boundary polygon intersection/overlap;
2. postal-centroid containment in an official telephone boundary;
3. reviewed rate-centre or NPA-NXX place alias;
4. exact normalized city and state;
5. administrative subdivision candidate;
6. country/state-only candidate.

Polygon overlap can contribute 70 points, place-name match 22 and subdivision
match 8. A name-only US `TWINCITIES` style match is retained at medium/low
confidence; it must not be promoted merely because it is the first result.
Overlay codes and postal/telephone boundary overlap remain separate assignments.

Write candidates to `telephony.PostalAreaCodeAssignment` with:

- match score and rank;
- confidence and method;
- overlap percentage when measurable;
- evidence/source version;
- primary-display flag.

For Germany, ingest the official Bundesnetzagentur prefix directory and dated
boundary polygons before projecting area codes:

```powershell
dotnet run --project src\PostalCodes.Cli -- ingest-de-area-codes
```

The importer discovers the current `Aktuelle_Grenzen_<date>.zip` from BNetzA's
landing page, reprojects EPSG:31467 polygons, and creates only
`centroid-in-polygon` assignments. It does not publish source geometry or
invent a fallback for postal points outside the official boundaries.

## 6. Review queue

Review required when:

- the leading and next candidate scores are close;
- a low/medium fuzzy or alias match became primary;
- multiple city candidates share the same postal/admin region;
- population provenance/geography differs between statistical sources;
- a postal code intersects multiple telephone areas;
- the requested area has overlays;
- a HASC/statistical crosswalk is disputed or historic.

## 7. Publish

Publish only after:

- source and run status are completed;
- expected country counts pass minimum thresholds;
- no restricted source marked `IsActive` for public projection;
- city ranking and area-code assignment counts are reported;
- attribution and source-version endpoint data are available.

## Example audit queries

```sql
SELECT *
FROM geo.vwPostalCityRanking
WHERE CountryIso = 'DE'
  AND PostalCode = '10115'
ORDER BY CandidateRank;

SELECT
    CountryIso,
    PostalCode,
    LeadingCity,
    FollowUpCities,
    StatKey,
    Population,
    PopulationYear,
    PopulationGeography,
    AreaCode
FROM geo.vwPostalCode
WHERE CountryIso = 'DE'
  AND PostalCode = '10115';
```
