# Ireland: Eircode routing keys and CSO statistics

Research date: 2026-12-12. Status: **implemented** for CSO town boundaries,
town population, and approximate GeoNames point-in-town evidence. No
authoritative routing-key crosswalk or routing-key population is implemented.

## Conclusion

The open routing-key points and the Census 2022 small-area statistics are
available, but they do not themselves establish which small areas or residents
belong to each routing key. Unlike the French La Poste-to-INSEE relationship,
an open, authoritative, redistribution-compatible routing-key-to-small-area
crosswalk was not verified. Do not report a small area's population as the
population of the routing key containing its representative point.

An official routing-key-level statistical publication or a licensed,
vintage-matched address-to-routing-key and address-to-small-area assignment
could provide a stronger route. Check the right to publish derived results
and account for coverage and census residence definitions. A polygon overlay
would normally be an **estimate**, not an exact address-based census count.

## Routing keys and points

| Property | Finding |
|---|---|
| Format | Three-character routing key, not the complete seven-character Eircode |
| Primary open source | [GeoNames IE.zip](https://download.geonames.org/export/zip/IE.zip), UTF-8 tab-delimited |
| Alternative | [DataHub CSV](https://postal.datahub.io/ie/ie.csv), derived from GeoNames, not independent evidence |
| Licence | Both providers declare CC BY 4.0; retain GeoNames attribution and identify DataHub transformations if used |
| Coverage | The DataHub snapshot inspected on 2026-12-12 has 139 rows and 139 distinct keys |
| DataHub snapshot | [Metadata](https://datahub.io/logistics/postal-codes-ie/_r/-/datapackage.yaml): modified 2026-10-02; SHA-256 `fcfa907bb79ba2255817029e60773b03d14148e526fae7c9daa69d469cdf2959` |
| Granularity | One source-labelled place and estimated WGS84 point per key; no county or alternative city values in the DataHub snapshot |

[Eircode](https://www.eircode.ie/what-is-eircode) describes the routing key as
relating to the principal post town and delivery span; the last four characters
identify the address. Preserve codes as strings, including `D6W`. The place
label is not a complete list of localities, a municipality identifier, or
proof that all addresses are in one county or province.

The [GeoNames specification](https://download.geonames.org/export/zip/readme.txt)
says coordinates can be derived from matched place names or neighbouring
postcodes. Accuracy `4` means a GeoNames toponym, not an address or polygon
centroid; some records have no accuracy value. For example, the DataHub CSV
lists `D6W`, `Dublin 6W`, `53.3087`, `-6.3012`, with blank accuracy.
Do not silently treat any such point as a routing-area centroid or boundary.
DataHub assigns province-level ISO codes; that is source metadata, not
evidence that the entire routing area lies in that province.

The existing GeoNames adapter can read Ireland rows, but it does not explicitly
mark their postal precision as a routing key. Its current generic mapping also
sets `StateIso` directly from upstream admin1; verify semantics before using
that field. DataHub's schema differs from GeoNames and cannot be fed directly
to the existing tab-delimited adapter.

## CSO Census 2022

The [CSO small-area age and sex service](https://services-eu1.arcgis.com/BuS9rtTsYEV5C0xh/arcgis/rest/services/CensusHub2022_T1_1_SA/FeatureServer/0)
provides Census 2022 Table 1.1 with polygons and population/age counts.
Its [item metadata](https://www.arcgis.com/sharing/rest/content/items/5554c43eae934846a2b580b32fdec33f?f=pjson)
identifies CSO/Tailte Eireann, CC BY 4.0, EPSG:2157 and 20-metre-generalised
2022 boundaries. [CSO's reuse policy](https://www.cso.ie/en/aboutus/whoweare/copyrightpolicy/)
also states CC BY 4.0 for its statistics. Verify the terms of each separately
obtained product, not just its catalogue listing.

The service queried on 2026-12-12 returned 18,919 features and a maximum page
size of 2,000. It exposes:

```text
GUID, GEOGID, SA_PUB2022, SA_GEOGID_2022,
T1_1AGETT, T1_1AGETM, T1_1AGETF,
T1_1AGE0T ... T1_1AGE19T, T1_1AGE20_24T ... T1_1AGEGE_85T
```

For a reproducible schema check, the first returned feature had
`SA_PUB2022=268098009`, `SA_GEOGID_2022=A268098009`, and
`T1_1AGETT=254` (`134` male, `120` female). These are **small-area** figures,
not a routing-key result. Identify the exact join fields and verify uniqueness
against the selected boundary snapshot before joining separate datasets.
Use pagination or IDs, check the reported record limit, retain null/suppressed
values as such, and audit counts and population totals.

For un-generalised geometry, [Tailte Eireann's 2022 small-area dataset](https://data.gov.ie/dataset/cso-small-areas-national-statistical-boundaries-2022-ungeneralised)
offers GeoJSON and GeoPackage among other formats. The catalogue says no
licence specified, but the [publisher's ArcGIS item](https://www.arcgis.com/sharing/rest/content/items/70a33cbb8bd7406da0d571be28624721?f=pjson)
states CC BY 4.0 and credits CSO and Tailte Eireann; preserve that attribution
and review the item terms for the actual download. Its metadata describes
updates to some area IDs and higher-level attributes: snapshot, checksum, and
validate identifiers rather than assuming every 2022-labelled file is identical.

The [interactive map](https://visual.cso.ie/) is useful for exploration, but
the machine-readable service is preferable for repeatable ingestion. Small
areas are statistical reporting units, not Eircode areas.

## Income is a separate dataset

Do not infer income from census age, social class or deprivation. CSO's
[URLIA15](https://ws.cso.ie/public/api.restful/PxStat.Data.Cube_API.ReadDataset/URLIA15/JSON-stat/2.0/en)
is a verified 2024 median-income dataset by **type** of urban/rural area, not
individual small area or routing key. It is not a postcode income join.
Find a suitable separately published income product with verified geography,
year, population universe, suppression rules and licence before adding income.
Medians cannot generally be obtained by averaging or summing area medians.

## Routing-key boundaries and licence gate

An [Esri Ireland ArcGIS item](https://www.arcgis.com/sharing/rest/content/items/bad8348841ca45a7b271364577afd7a5?f=pjson)
exposes a routing-key feature service, but its item metadata has empty
description, attribution and licence fields. Its source, vintage, construction
and permission to use or redistribute geometries and derived crosswalks are
unverified. Public visibility or an extract endpoint is not a licence.
Treat it as a lead only; seek written terms and provenance before use.

[Eircode's products](https://www.eircode.ie/business/products-and-services)
describe paid ECAF address data and ECAD coordinates/boundary information;
the stated direct end-user terms restrict sharing. Specific derived-statistics
and export rights must be negotiated, not assumed.

## Implemented CSO town ingestion

The [CSO map](https://visual.cso.ie/?body=entity/ima/cop/2022&boundary=C04160V04929)
uses [this GeoJSON boundary endpoint](https://ws.cso.ie/public/api.static/PxStat.Data.GeoMap_API.Read/01bf8f2912f9795a10c35581cba0dff4).
Each feature contains a `properties.code` GUID, English name `en`, and
WGS84 `MultiPolygon`. The user-provided snapshot and downloaded map response
each contained 867 features and were identical after parsing as JSON.

The [CSO Census 2022 town population service](https://services-eu1.arcgis.com/BuS9rtTsYEV5C0xh/arcgis/rest/services/CensusHub2022_T1_1_BUA/FeatureServer/0)
uses the same GUID and exposes `T1_1AGETT`, the total population of the built-up
area. Its [publisher metadata](https://www.arcgis.com/sharing/rest/content/items/1067e79110034997b09dd7abdeab0f60?f=json)
states CC BY 4.0 and credits CSO/Tailte Eireann. For example, Athlone GUID
`04070383-7373-4213-8a48-c6a8083a2bcb` has a 2022 town population of 22,869.
The [CSO JSON-stat table](https://ws.cso.ie/public/api.restful/PxStat.Data.Cube_API.ReadDataset/SAP2022T1T1TOWN22/JSON-stat/2.0/en)
also publishes age and sex breakdowns, but this importer currently loads only
total population. Age and income are not ingested.

Run:

```powershell
dotnet run --project src\PostalCodes.Cli -- run --source geonames-postal --countries IE
dotnet run --project src\PostalCodes.Cli -- ingest-ie-towns
```

The importer caches both responses, hashes them, rejects duplicate or
inconsistent GUID sets and truncated population responses, and stores each
town in `stats.StatisticalPlace` with `PopulationGeography=cso-built-up-area`.
The versioned polygon and both source hashes are in `stats.IrishTownBoundary`.
`stats.IrishTownPostalPointMatch` contains every GeoNames IE routing-key
observation point intersecting a town polygon; the point is estimated and the
method is `geonames-point-in-cso-town`. Boundaries include holes and separate
polygon parts. These relationships are neither postal assignments nor proof
that a town is wholly covered by a routing key. The importer does not fill the
generic city-ranking table or project these matches into `geo.vwPostalCode`.

Query all observations, including those without an intersecting town:

```sql
SELECT PostalCode, PostalPlace, Town, Population, PopulationYear,
       PopulationGeography, MatchMethod
FROM stats.vwIrishPostalTownCoverage
ORDER BY PostalCode, Town;
```

The point-match-only view `stats.vwIrishTownPostalPointMatch` also includes
snapshot hashes. In the 2026-12-12 run, 867 towns had population and 124 of
139 GeoNames routing-key observation points intersected a town. The remaining
15 stay unmatched rather than being assigned by name or proximity. The same
town may appear for multiple routing keys: its population must not be summed
across those keys or described as routing-key population. Re-running replaces
the current point matches and retains earlier versioned town snapshots.

## Telephone area codes

After ingesting the routing-key observations and optionally the CSO towns, run:

```powershell
dotnet run --project src\PostalCodes.Cli -- ingest-ie-area-codes
```

The importer records low-confidence place-name candidates, not a telephone
boundary or a definitive code for an entire routing key. See
[area-codes.md](../../../international/area-codes.md#ireland-geographic-numbering-areas) for source
attribution, exclusions and matching limitations. Combine the two kinds of
evidence without treating either as a routing-key boundary:

```sql
WITH irish_area AS
(
    SELECT assignment.ObservationId, definition.CountryCallingCode,
           definition.AreaCode, assignment.Method, assignment.Confidence
    FROM telephony.PostalAreaCodeAssignment AS assignment
    INNER JOIN telephony.AreaCodeDefinition AS definition
        ON definition.AreaCodeDefinitionId = assignment.AreaCodeDefinitionId
    WHERE definition.SourceId = N'ie-telephone-areas'
)
SELECT coverage.PostalCode, coverage.PostalPlace, coverage.Town,
       coverage.Population, coverage.PopulationGeography,
       irish_area.CountryCallingCode, irish_area.AreaCode,
       irish_area.Method, irish_area.Confidence
FROM stats.vwIrishPostalTownCoverage AS coverage
LEFT JOIN irish_area ON irish_area.ObservationId = coverage.ObservationId
ORDER BY coverage.PostalCode, coverage.Town;
```

## Wikipedia routing towns

The [Wikipedia routing-area list](https://en.wikipedia.org/wiki/List_of_Eircode_routing_areas_in_Ireland)
identifies post towns for routing keys, with more than one town for some keys.
The GeoNames import already contains 139 distinct routing keys; the Wikipedia
import adds separate town associations rather than duplicating postal
observations or changing the GeoNames representative points.

```powershell
dotnet run --project src\PostalCodes.Cli -- ingest-ie-wikipedia
```

The command downloads the list and each linked English Wikipedia page,
requests uncached pages sequentially, and caches them for seven days;
`--force-download` refreshes all pages. It extracts geographic telephone
area codes from infobox fields and normalizes national trunk and `+353`
formats. Pages with no field or unsupported formats remain explicitly
marked, not guessed. Each town row retains the article URL, raw field,
normalized codes, content hashes and retrieval times. The source is Wikipedia
contributors, [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/);
retain attribution and comply with share-alike terms when redistributing.
The list and infoboxes may be incomplete or inaccurate and are not an
authoritative postal or telephone boundary dataset.

```sql
SELECT RoutingKey, Town, PostCounty, TelephoneRaw, AreaCode,
       TelephoneStatus, ArticleUrl
FROM geo.vwIrishWikipediaRoutingTown
ORDER BY RoutingKey, Town, AreaCode;
```

The importer adds a **low-confidence** telephone candidate only where the
listed towns yield one distinct recognized code and the observation has no
existing assignment. If towns list different codes, no single candidate is
selected; the town-level codes remain queryable. Existing assignments are
preserved, and conflicts with a single scraped code are counted. A missing
field for another town does not prove that the selected code covers that
town, let alone the routing key. Existing `stats.vwIrishPostalTownCoverage`
continues to show CSO point-in-town results, not Wikipedia post-town
associations. Re-running atomically replaces the current Wikipedia snapshot
and its assignments; cached page hashes identify the input.

### Historical findings and execution blocker (2026-12-12)

This checkpoint predates the ranked-town ingestion described below.

**Wikipedia ingestion is implemented but not verified complete or applied.**
The descriptions and query above describe the intended workflow, not a
successful database run.

- The inspected Wikipedia routing table contains 153 town associations for
  139 distinct routing keys. GeoNames already supplies all 139 keys; the
  missing information is additional post-town associations, not new keys.
  For example, A92 includes Ardee and Drogheda, and A94 includes Blackrock
  and Booterstown. Source labels can differ: Wikipedia lists Claremorris for
  F12, while GeoNames labels its representative place Knock.
- Linked town infoboxes provide additional telephone evidence. Inspected
  examples include Athenry `+353(0)91`, Dunboyne `+353(0)1`,
  Carrigaline `+353(0)21`, and Bray `01 (+3531)`. These normalize to `91`,
  `1`, `21`, and `1` respectively, with country calling code `+353`.
  These examples have not yet been applied through the Wikipedia importer.
- The HTML parser handles routing-table links, repeated routing keys,
  telephone infobox labels, national/international formats and multiple
  codes. It retains missing or unsupported fields explicitly, rejects
  non-geographic codes, and does not guess from general article text.
- The assignment logic preserves existing telephone assignments and reports
  conflicts. Different codes across listed towns prevent selection of a
  single new candidate. Town associations are stored separately from
  GeoNames observations and CSO population evidence.
- The latest focused parser/matching test run passed 28 tests. The CLI build
  passed with zero warnings and errors. Small validation guards added after
  that test run were build-checked, but the focused tests have not been
  rerun since those guards were added.
- Read-only database verification after the interrupted runs found 139
  GeoNames routing keys, 49 curated Irish telephone definitions and 103
  existing low-confidence assignments. The other 36 observations remain
  unassigned by that curated importer.
- `geo.IrishWikipediaRoutingTown` was absent in the database at verification.
  Consequently, neither the Wikipedia town snapshot nor its proposed new
  telephone assignments is verified persisted; the Wikipedia query above
  is not yet available there.

The user reported that the antivirus scanner automatically deletes the
generated CLI executable after detecting `HEU_AEGIS_CRYPT`. Runs terminated
without normal completion output and left partial page caches; a reported
zero process exit code was not evidence of a successful ingest. The detection
may be a false positive, but that has not been independently established.
Execution is paused pending security-team/vendor review. Do not disable the
scanner or bypass quarantine to complete the import.

After the detection is resolved through the approved security process:

1. Rebuild and rerun the focused Wikipedia parser/matching tests.
2. Run `ingest-ie-wikipedia`, checking its explicit completion counts and
   snapshot hash; review missing fields, unsupported values and conflicts.
3. Verify the persisted town associations, routing-key coverage and
   telephone candidates, including the examples above.
4. Rerun against the cache to verify idempotence and preservation of existing
   assignments. Record actual results here rather than assuming full
   telephone coverage.

## Ranked towns and follow-up cities (2026-12-13)

`ingest-ie-wikipedia` now also reads the
[historic municipality list](https://en.wikipedia.org/wiki/List_of_cities,_boroughs_and_towns_in_the_Republic_of_Ireland)
and recursively fetches its linked town articles, alongside the routing-area
list's articles. Only infobox Eircode fields establish additional town/key
references. Keys are checked against the existing 139 Irish observations;
multiple keys and explicit numeric ranges are preserved. Full address
Eircodes are not truncated into town-wide associations. Missing and
unsupported fields are not inferred from counties, nearby towns or article
body text. The historic list is not a complete inventory of modern localities;
its absence does not invalidate a town in the routing-area list.

Ranking prefers an exact normalized native place label, then matching
infobox routing-key evidence, then an explicit routing-list reference.
Population breaks equal-score ties, followed by ordinal town name. Up to ten
distinct place candidates are retained per observation. Rank one supplies
`City` and `LeadingCity`; subsequent ranks supply `FollowUpCities`.
Infobox associations have medium confidence, routing-list-only associations
low confidence. Neither confidence establishes postal boundaries.

CSO population, year, geography and GUID are attached only for a unique
normalized town-name or documented census-name alias match. The recognized
CSO suffixes "city and suburbs" and "town and environs" are retained in
the provenance but removed for matching. Ambiguous matches remain without
CSO statistics. The municipality list's 2011 populations are **not** imported.
Unmatched towns have an internal `wikipedia-ie-town` identity, never presented
as a CSO `StatKey` in `geo.vwPostalCode`. Town populations remain populations
of the named CSO built-up area, not populations of individual routing keys.

The town table retains raw Eircode fields, extraction status, all extracted
keys, municipality-list hash and membership, telephone evidence and article
hash/timestamps. Candidate JSON additionally records the exact CSO source
version and matched geography. Publication replaces only this importer's
rankings and references transactionally; unrelated existing Irish rankings
require an explicit merge decision. Generic `rank-cities` preserves these
source-owned Irish rankings. Existing non-Wikipedia telephone assignments
are preserved; new telephone assignments require one uncontested code.

```powershell
dotnet build src\PostalCodes.Cli --configuration Release -p:UseAppHost=false
dotnet src\PostalCodes.Cli\bin\Release\net10.0\PostalCodes.Cli.dll ingest-ie-wikipedia
```

Seven-day cached pages are reused without `--force-download`. This invocation
uses the previously approved managed-DLL execution mode; it neither disables
the antivirus scanner nor claims its earlier detection has been resolved.
Retain Wikipedia contributors' CC BY-SA 4.0 attribution and CSO/Tailte
Eireann's CC BY 4.0 attribution for linked census figures.

```sql
SELECT PostalCode, City, LeadingCity, FollowUpCities, StatKey,
       Population, PopulationYear, PopulationGeography
FROM geo.vwPostalCode WHERE CountryIso = 'IE' ORDER BY PostalCode;

SELECT RoutingKey, Town, EircodeRaw, EircodeStatus,
       EircodeMatchesJson, IsMunicipalityListed, ArticleUrl
FROM geo.IrishWikipediaRoutingTown ORDER BY RoutingKey, Town;
```

### Verified publication

Two completed runs, the second using the cache without force-downloading,
published the same snapshot:
`0712BCEFB8C5CEFE61A28BD56A2FE7C48563CD4B7A660549DA7FB2B24AEFD207`.

| Measure | Verified result |
|---|---:|
| Historic municipalities parsed | 85 |
| Unique linked articles fetched and referenced | 165 |
| Articles with recognized Eircode fields | 114 |
| Town/key references and ranked candidates | 187 |
| Routing keys with a leading candidate | 139 / 139 |
| Routing keys with follow-up cities | 41 |
| Unique towns with an unambiguous CSO match | 125 |
| Candidates with CSO 2022 population | 147 |
| Routing keys with any population-bearing candidate | 129 |
| Leading cities with CSO 2022 population | 105 |
| Telephone fields: found / missing / unsupported | 118 / 44 / 3 |
| Additional uncontested telephone assignments | 27 |
| Routing keys with a telephone assignment | 130 / 139 |

SQL verified contiguous candidate ranks, exactly one primary per observation,
and population year/geography. The semantic fingerprint of all 187 candidates
was identical across cache runs. All 103 pre-existing non-Wikipedia telephone
assignment rows had the same SHA-256 fingerprint before and after publication.
The rerun left 165 Wikipedia place records and 130 total telephone assignments,
without duplicate publication.

Examples: A92 leads with Drogheda (CSO population 44,135), followed by Ardee
(5,478) and the unlinked-to-CSO Laytown-Bettystown-Mornington reference.
A94 leads with Blackrock, followed by Booterstown and Monkstown; unsupported
CSO identifiers/populations remain null. D01 and D15 retain native Dublin 1
and Dublin 15 respectively, with Dublin as a follow-up carrying the 2022
city-and-suburbs population. That population must not be summed across Dublin
routing keys. F12 now selects the documented post town Claremorris; the
original GeoNames observation label remains separately stored.

At this 2026-12-13 checkpoint, nine keys still had no telephone assignment:
A45, F35, F94, P14, P32, P67, T34, T56 and W34. Eight lacked a usable town
telephone field, and F94's competing 71/74 evidence left it unassigned. The
F94 ambiguity was resolved in the later county and primary-town update below.
Three observations overall had multiple scraped codes; existing assignments
on the others were preserved.

The focused parser/ranking suite passed 25 tests, and the CLI build had no
warnings or errors. The 26-column postal projection's SQL types were unchanged.
The exact GB TOP-50 ordered query completed after publication in 5.7 seconds
server time (the pre-change cold check took 37.5 seconds); this is not a claim
of the earlier millisecond performance under current shared-server conditions.
No GB or OpenWeather ingestion was resumed.

## Further work after the licence decision

1. Import versioned CSO small-area statistics and geometry separately, retaining
   CSO identifier, geography, census date, field definitions and licence.
2. If an authoritative address-based or published statistical correspondence
   is obtained, retain every association, its source vintage, coverage and
   permitted uses. Assign only supported population claims.
3. Otherwise, only if a suitable polygon source is licensed, intersect the
   two geographies in a suitable projected CRS. Preserve all overlaps and
   coverage; report gaps, overlaps and slivers. Area-weighted allocation
   assumes uniform population within each small area; address or population
   weights can improve estimates but require their own provenance and rights.
   A centroid-only assignment is also an estimate and can misallocate an
   entire small area. No routing-key polygons means no defensible overlay.
4. Store estimates separately from observed CSO counts with method, allocation
   weights, reference years, geometry versions, uncertainty and licence. Check
   national reconciliation, 139-key coverage, cross-boundary cases, missing
   source values and conservation of allocated counts. Never label an estimate
   or a town's population as an exact routing-key census.

## County ISO, Wikipedia populations and contact supplements: verified

The latest completed ingestion and cache-only rerun published snapshot
`EA88F74AB30DAE961AF9E79F0ECA0D7E9F07821F8485673FD854274DE9B13C46`.
This supersedes the earlier nine-unassigned-key findings, without replacing
the underlying GeoNames observations or CSO census records.

| Measure | Verified result |
|---|---:|
| Routing keys / town references / linked articles | 139 / 187 / 165 |
| Routing keys with follow-up cities | 41 |
| Routing keys qualifying for county-level StateIso | 124 / 139 |
| Routing keys retaining their original province | 15 |
| Articles with a dated Wikipedia population | 137 |
| Ranked candidates with population | 161 / 187 |
| Candidates retaining CSO population | 147 |
| Routing keys with any population-bearing candidate | 137 / 139 |
| Leading cities with population | 114 / 139 |
| Additional organization-contact telephone estimates | 8 |
| Routing keys with a telephone assignment | 138 / 139 |

### Strict county rule

County identifiers come from the traditional-county table in
[ISO 3166-2:IE](https://en.wikipedia.org/wiki/ISO_3166-2:IE), not province
identifiers or vehicle-registration abbreviations. Each routing key is
evaluated against all its distinct referenced town articles. A town votes
only if its infobox, routing-list post county and historic municipality core
and other counties collectively identify one county. Unknown or multi-county
towns remain in the denominator but do not vote; explicitly recognized
Northern Ireland counties cannot become Republic-of-Ireland county votes.
Dublin council names containing Dublin refer to the same traditional county.

Only **strictly more than 90%** agreement qualifies: exactly 90% fails.
Qualified values are projected into `geo.vwPostalCode.StateIso`, while the
original observation is preserved. If strict agreement is insufficient, the
primary-place fallback below is used where evidence permits; otherwise the
original province remains. This measures referenced towns, not residents,
addresses, land area or an authoritative postal boundary.

When strict agreement is insufficient, the importer now uses the highest-ranked
city candidate with a single county, preferring the municipality table's Core
County, then a single county in the town article, then the routing-list post
county. These rows have status `primary-place-county`. This fallback describes
the selected leading/reference place, not the full routing-area geography;
the original province remains in the raw observation. For example, W23 projects
Kildare (`IE-KE`): Maynooth is the leading city and Leixlip is the follow-up;
Leixlip's Core County is Kildare even though its article also mentions Dublin.

The 15 primary-place county mappings are A82, A92, A98, E32, E91, H53, N37,
N41, P51, R42, R93, V94, W23, X91 and Y34. Decisions, status, counts and
complete county evidence are retained in `geo.IrishWikipediaRoutingCounty`.

### Requested towns and population provenance

Existing CSO 2022 population takes precedence. Dated, strictly integer
Wikipedia infobox counts are retained separately, and used as a fallback only
when no CSO count is available. Undated, approximate, percentage and decimal
values are rejected rather than converted into population counts. The historic
municipality list's population column is still not imported.

| Key | Leading place | StateIso | Projected population | Year | Telephone prefix |
|---|---|---|---:|---:|---|
| A45 | Oldtown | IE-D | 523 | 2022 | 1 |
| F35 | Ballyhaunis | IE-MO | 2,773 | 2022 | 94 |
| F94 | Donegal | IE-DL | 2,749 | 2022 | 74 |
| P14 | Crookstown | IE-CO | 183 | 2022 | 21 |
| P32 | Donoughmore | IE-CO | 2,725 | 2016 | 21 |
| P67 | Mitchelstown | IE-CO | 3,744 | 2022 | 25 |
| T34 | Whitechurch | IE-CO | 719 | 2022 | 21 |
| T56 | Watergrasshill | IE-CO | 1,840 | 2022 | 21 |
| W34 | Monasterevin | IE-KE | 5,307 | 2022 | 45 |

The eight existing CSO figures above were verified unchanged. Donoughmore is
different: its Wikipedia page describes a parish. Its infobox labels 2,725
as 2011, but the dated population-history table lists 2,633 in 2011 and 2,725
in 2016. The explicit latest history row is used, with
`PopulationGeography=wikipedia-parish-electoral-divisions`; it is **not**
presented as a CSO town count or assigned a fabricated CSO `StatKey`.
The raw infobox and history remain in population evidence, extraction status
is `found-table-infobox-conflict`, and ingestion reports the conflict.

### Eight public contact supplements

These are low-confidence **town-contact-prefix estimates**, not verified
telephone coverage for a town or routing key. Full organizational contact
numbers are normalized against the existing Irish geographic-code whitelist.
For Garda pages only the first primary telephone link is used, not regional
office contacts. Raw Wikipedia telephone fields and their missing statuses
remain unchanged; supplemental source URLs, hashes, retrieval dates, numbers,
codes, parsing status and address-validation requirements are stored separately.

| Key / town | Prefix | Public evidence source |
|---|---|---|
| A45 / Oldtown | 1 | [St. Mary's National School contact](https://www.oldtownns.ie/contact-us/) |
| F35 / Ballyhaunis | 94 | [Ballyhaunis Garda Station](https://www.garda.ie/en/contact-us/station-directory/ballyhaunis.html) |
| P14 / Crookstown | 21 | [Crookstown Garda Station](https://www.garda.ie/en/contact-us/station-directory/crookstown.html) |
| P32 / Donoughmore | 21 | [Stuake Garda Station, Donoughmore](https://www.garda.ie/en/contact-us/station-directory/stuake.html) |
| P67 / Mitchelstown | 25 | [Mitchelstown Garda Station](https://www.garda.ie/en/contact-us/station-directory/mitchelstown.html) |
| T34 / Whitechurch | 21 | [Whitechurch National School contact](https://whitechurchns.ie/contact-us/) |
| T56 / Watergrasshill | 21 | [Watergrasshill Garda Station](https://www.garda.ie/en/contact-us/station-directory/watergrasshill.html) |
| W34 / Monasterevin | 45 | [Monasterevin Garda Station](https://www.garda.ie/en/contact-us/station-directory/monasterevin.html) |

Seven contacts explicitly include a matching full address Eircode. Whitechurch
is weaker: its contact page identifies the school but omits an address Eircode.
Its [school information page](https://whitechurchns.ie/about-us/) identifies
the Diocese of Cloyne; retain this distinction from County Dublin's
Whitechurch. Its supplement explicitly records that address-prefix validation
was not required. Public-directory terms vary; do not treat these sources as
covered by Wikipedia's CC BY-SA licence.

F94 now selects Donegal as its curated primary town: its recorded 2022
population (2,749) exceeds Bundoran's (2,599), and its geographic prefix is
74. This explicit primary-town override resolves the competing 71 evidence
from Bundoran and Ballyshannon; all three town values remain in assignment
evidence. The result remains a low-confidence routing-town estimate, not a
verified telephone boundary. The publication retains all 103 pre-existing
non-Wikipedia telephone assignments; there are now 28 Wikipedia-infobox
assignments and eight separate contact-prefix estimates.

```sql
SELECT RoutingKey, CountyIso, TotalTowns, CountyTowns, Status
FROM geo.IrishWikipediaRoutingCounty
ORDER BY RoutingKey;

SELECT RoutingKey, Town, WikipediaPopulation, WikipediaPopulationYear,
       WikipediaPopulationGeography, WikipediaPopulationStatus,
       TelephoneRaw, TelephoneStatus, TelephoneSupplementCodesJson,
       TelephoneSupplementEvidence
FROM geo.IrishWikipediaRoutingTown
ORDER BY RoutingKey, Town;
```

### County and primary-town update (2026-12-14)

The cached publication retained snapshot
`EA88F74AB30DAE961AF9E79F0ECA0D7E9F07821F8485673FD854274DE9B13C46`.
All 139 routing keys now project a county code: 124 by strict greater-than-90%
agreement and 15 with `primary-place-county` evidence. No Irish routing key
retains a one-letter province value in the postal projection.

F94 now ranks Donegal first (population 2,749, 2022), followed by Bundoran
(2,599) and Ballyshannon (2,246). Its selected area code is 74; the 71 evidence
from the other towns is preserved. Across Ireland, 139 observations have an
area-code assignment: the 103 existing non-Wikipedia assignments remain, with
36 new Wikipedia assignments (28 infobox and eight contact-prefix estimates).
The ingestion reported two other ambiguous observations and no conflicts with
existing assignments.

The focused Irish suite passed 44 tests, and the managed-DLL CLI build had
zero warnings or errors. SQL checks verified W23=`IE-KE`, F94=`IE-DL` with
Donegal primary and area code 74, all 15 primary-place county statuses, and
zero remaining one-letter province values. The ranked candidate count remains
187, with 165 place records in the snapshot.

The postal view still has the same 26 columns and SQL types. The ordered GB
TOP-50 output fingerprint was unchanged, and exact ordered TOP-50/TOP-100
queries completed in 54/97 ms server elapsed time in this check. This is a
point-in-time measurement on a shared server, not a latency guarantee.
No GB or OpenWeather ingestion was resumed, and no licensed GB input or README
was changed.
