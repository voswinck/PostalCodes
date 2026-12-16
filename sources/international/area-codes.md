# Telephone area-code enrichment

Postal delivery geography and telephone-numbering geography are independent.
No verified official global, US or German source directly maps postal codes to
geographic dialling codes.

Use the model in `telephony.AreaCodeDefinition` and
`telephony.PostalAreaCodeAssignment`:

| Field | Meaning |
|---|---|
| `CountryCallingCode` | International country/territory prefix, e.g. `+1` or `+49` |
| `AreaCode` | National area code without trunk prefix, e.g. `612` or `30` |
| `Method` | `centroid-in-polygon`, `polygon-overlap`, `rate-centre-name`, etc. |
| `Confidence` | `high`, `medium` or `low`, with an evidence string |
| `IsPrimary` | Compatibility selection for the one-value API view |

Never assume a one-to-one relationship. A postal area may overlap multiple
calling areas, and an area-code overlay permits multiple codes in one place.
The compatibility view returns one `IsPrimary` value; the API should later
expose all assignments.

## Match algorithm for a scrape run

`GeographicMatcher.RankAreaCodes` applies hard country and state gates, then
scores candidates:

| Evidence | Default points |
|---|---:|
| Official telephone polygon overlap | up to 70 |
| Normalized place/rate-centre name | up to 22 |
| State or administrative subdivision | 8 |

The strongest official result is selected only within the same country and
without contradictory state evidence. A country or state match by itself is
not accepted as a high-confidence postal assignment.

Provider order:

1. postal-centroid containment in an official area-code polygon;
2. measured postal-polygon intersection percentage;
3. reviewed rate-centre/NXX alias within the same state;
4. exact normalized city plus state;
5. subdivision-only candidate for manual review.

For a repeated scrape, regenerate candidates against the newly dated telephone
source, preserve the previous version, and compare additions/removals before
publishing. A NANPA rate-centre name, BNetzA polygon and libphonenumber prefix
are three different evidence systems and must not be merged into one raw
provider field.

## Examples

### Minneapolis, US: `+1 612`

NANPA verifies NPA 612 as an in-service Minnesota code and its NPA-NXX data
uses the free-text rate centre `TWINCITIES`. It does not publish a direct
ZIP-to-NPA map or an NPA polygon. Store 612 as a `medium` candidate from a
reviewed, state-constrained rate-centre crosswalk. Codes 651, 763 and 952 were
split from 612 and remain relevant neighbouring candidates; do not populate all
Minneapolis postal codes with 612 because the split boundaries are absent from
the download.

### Berlin, DE: `+49 30`

BNetzA publishes the official `30;Berlin;1` area-code name row and 5,200
Ortsnetz boundary polygons. A postal centroid-to-Ortsnetz polygon join is the
preferred method. Keep `30` as the international area code and derive national
display `030` only at presentation time.

See [nanpa.md](../americas/north/international/nanpa.md) and
[bnetza.md](../europe/central/de/bnetza.md) for verified datasets,
formats and legal restrictions.

### France: historical `01`–`05` zones

The page
<https://en.wikipedia.org/wiki/Local_telephone_area_codes_in_France> summarizes
the five historical French numbering zones:

| Zone | Historical regions |
|---|---|
| 01 | Île-de-France |
| 02 | Brittany, Normandy, Centre-Val de Loire, Pays de la Loire, Réunion, Mayotte |
| 03 | Bourgogne-Franche-Comté, Grand Est, Hauts-de-France |
| 04 | Auvergne-Rhône-Alpes, Corsica, PACA and the former Languedoc-Roussillon part of Occitania |
| 05 | Nouvelle-Aquitaine, former Midi-Pyrénées part of Occitania, Guadeloupe, Martinique, French Guiana |

Treat these only as low-confidence historical/regional assignments. Since
1 January 2023, geographic portability allows a French fixed-line number to
retain its prefix away from its historical zone. The zones are too broad to
identify a specific local city exchange, and the finer elementary dialing
codes are not represented.

The importer joins official La Poste postal associations to INSEE region and
department codes, allowing a postcode that crosses departmental telephone-zone
boundaries to retain more than one candidate. Occitania is split at department
level: former Languedoc-Roussillon is zone 04 and former Midi-Pyrénées is zone
05. Codes are stored without the national trunk zero (`1`–`5`), producing
international display values such as `+33 4`.

```powershell
dotnet run --project src\PostalCodes.Cli -- ingest-fr-area-codes
```

### Ireland: geographic numbering areas

The curated `reference-2026-12-12` snapshot uses geographic codes and
numbering-area place names from [Wikipedia contributors' list](https://en.wikipedia.org/wiki/List_of_dialling_codes_in_the_Republic_of_Ireland)
(CC BY-SA 4.0), with selected place names cross-checked against
[AreaCodeBase](https://irl.areacodebase.com/). AreaCodeBase offers a paid
database; no bulk download or redistribution licence was established, so it
is used for cross-checking rather than as an ingested dataset. The curated
snapshot is not automatically refreshed; review and version it when updating.
`RetrievedAtUtc` records the snapshot date at midnight UTC, not a measured
download time.

Store `+353` and the code without national trunk `0`, so `01`, `0402` and
`0504` display internationally as `+353 1`, `+353 402` and `+353 504`.
Mobile, service and Northern Ireland access codes are not Irish geographic
assignments.

The importer matches GeoNames IE routing-key place names or, if available,
the CSO town containing the GeoNames representative point to listed places.
The city/suburb labels and Dublin postal districts have explicit aliases;
otherwise only normalized exact names are used. Conflicting codes and
unmatched places are left unassigned. All assignments have `low` confidence:
telephone areas and Eircode routing areas do not have the same boundaries,
town names can be ambiguous, and number portability further limits inference.
Even an unambiguous place match does not establish the code for every address
in the routing key. `IsPrimary` only lets the compatibility view display a
single candidate and does not increase its confidence.

```powershell
dotnet run --project src\PostalCodes.Cli -- run --source geonames-postal --countries IE
dotnet run --project src\PostalCodes.Cli -- ingest-ie-towns
dotnet run --project src\PostalCodes.Cli -- ingest-ie-area-codes
```

Re-running atomically replaces this source's Irish assignments and keeps older
versioned definitions. The importer fails if no IE GeoNames routing-key data
is present. CSO town enrichment is optional, but running it first improves
the evidence and coverage.

The additional `ingest-ie-wikipedia` command scrapes the linked town
infoboxes in the Wikipedia routing-area list. It retains multiple town codes
and missing or unsupported fields in `geo.vwIrishWikipediaRoutingTown`, and
only adds an unambiguous low-confidence candidate when no assignment already
exists. See [eircode-cso-ie.md](../europe/north/ie/eircode-cso-ie.md#wikipedia-routing-towns).

### United Kingdom: licensed directories and approximate local codes

```powershell
dotnet run --project src\PostalCodes.Cli -- ingest-uk-area-codes `
  --licensed-sources-confirmed --cache C:\Data\PostalCodes\uk-phone-cache
```

The operator confirmed provider licences for Doogal and AreaCodeBase. The
explicit confirmation flag is required for subsequent runs too. These
licences have not been independently reviewed and do **not** make the combined
database openly redistributable. Doogal restricts AI agents in its robots
policy; use this workflow only with provider authorization covering automated
collection and the intended database use. Wikipedia material is attributed to
Wikipedia contributors under CC BY-SA 4.0.

Sources and bounded traversal:

- [Doogal's directory](https://www.doogal.co.uk/UKPhoneCodes), using its
  complete [CSV export](https://www.doogal.co.uk/UKPhoneCodesCSV/) rather
  than repeatedly scraping individual maps. Its GeoJSON/KML exports contain
  representative **points**, not verified telephone-area polygons.
- [Wikipedia's current dialling-code list](https://en.wikipedia.org/wiki/List_of_dialling_codes_in_the_United_Kingdom):
  parse short-code tables and long-code lists, discard unused/historical
  entries, then follow linked articles matching directory locality names for
  decimal coordinates. Broad administrative regions mentioned alongside a
  town are not substituted for that town's location.
  Lists elsewhere in the article describing former codes are not imported.
- [AreaCodeBase](https://gbr.areacodebase.com/): visit one NDC page for each
  distinct current code discovered in the directories, retain geographic
  (`G`) city records only, and deduplicate carrier blocks. This is a
  directory cross-check, **not** an exhaustive carrier allocation crawl:
  numbered pagination, language mirrors, mobile/service codes and arbitrary
  outbound links are not traversed.
  The `gbr` directory is queried for GB codes only, not Crown Dependency
  codes. Current codes found only on Wikipedia can contribute their linked
  town coordinates as well.

Requests are sequential, with at least one second between new downloads.
Responses are cached outside source control, with atomic file replacement.
Cached pages are reused until `--force-download`; they have no automatic TTL.
Each snapshot records URLs, SHA-256 hashes, actual download/cache timestamps,
and directory entries. A failed parse or fetch prevents assignment publication.
The source-specific definitions and `telephony.UkTelephoneDirectoryEntry`
retain snapshots; a rerun atomically replaces only this importer's estimates.
An individual AreaCodeBase HTTP 404 is explicitly reported and retained in the
snapshot manifest; other providers' definitions remain available. Missing
pages above 20% of requested NDCs fail the run rather than publishing a
probably broken crawl. Other fetch/parse failures prevent publication.
`ingest.IngestionRun` records completion/failure. Staging uses bounded bulk
batches rather than a multi-million-row JSON payload.

Codes are stored without the trunk zero: `020` becomes `+44 20`.
`023 8`/`023 9` and `028 xx` include subscriber prefixes and normalize to
`23` and `28`, respectively. True six-digit national codes such as `013873`
remain distinct. Guernsey (`GG`, `1481`), Jersey (`JE`, `1534`) and the Isle
of Man (`IM`, `1624`) are **not** GB codes. `28` is restricted to GB `BT`
postcodes; it cannot win proximity matching for Scotland.

At the operator's request to maximize coverage, every eligible observation
with coordinates receives its nearest same-country directory code, measured
by great-circle distance. Both Wikipedia town coordinates and Doogal points
are used. A Doogal point more than 30 km from **all** linked Wikipedia towns
for that code is retained as source evidence but excluded from matching.
This catches misplaced directory points without claiming that either source
defines a telephone boundary.

All assignments use `nearest-directory-point-estimate`, `Confidence=low`,
`MatchScore=-1`, `IsPrimary=0`, and no fabricated polygon-overlap percentage.
Existing stronger assignments are retained and rank ahead of these estimates.
The second-nearest **distinct code** and its distance are retained too: a lead below 5 km is
flagged ambiguous, and distance above 30 km is flagged distant. These are
diagnostic flags, **not** cutoffs: distant and ambiguous results are still
stored. Equal distances are resolved deterministically. Missing coordinates
remain unassigned; no area code is fabricated from just a country prefix.

Inspect `telephony.vwUkPostalAreaCodeEstimate` for the method, confidence,
distances, ambiguity flags, source/version, point location name, URL and hash.
`geo.vwPostalCode` can display the selected estimate but its legacy contract
does not expose these warnings; use the detailed view for quality-sensitive
consumers. Nearest points, postcode centroids, number portability and
telephone service boundaries are distinct concepts: **these estimates do
not verify the code for an address or subscriber**.

#### Verified GB ingestion: 12 December 2026

The cached ingestion completed successfully in `devdb`, with no forced
downloads. Run `BD770305-2F52-4157-8C92-21210195CE1D` completed at
`2026-12-12 22:38:02 UTC` after approximately 5 minutes 56 seconds.
Snapshot SHA-256:
`4D6F2AC58A407AA4BE9B5434F4035CDABFED6BB4AF25B4A491267C3FFF82FB77`.

| GB coverage | Observations | Estimates | Unassigned |
|---|---:|---:|---:|
| England | 1,495,353 | 1,494,498 | 855 |
| Scotland | 161,771 | 161,739 | 32 |
| Wales | 92,261 | 92,260 | 1 |
| **Total** | **1,749,385** | **1,748,497** | **888** |

Coverage is approximately **99.95%** of the imported Code-Point GB
observations and **100% of those with coordinates**. All 888 unassigned
observations lack coordinates. The archive contains no Northern Ireland/BT
postcodes, and there are currently no Crown Dependency postal observations;
their imported telephone definitions do not imply postcode coverage.

| Provider | Source-specific definitions | Directory entries | Retained proximity points |
|---|---:|---:|---:|
| Doogal | 610 | 645 | 611 |
| Wikipedia | 611 | 1,314 | 613 |
| AreaCodeBase | 608 | 641 | 0 |
| **Total** | **1,829** | **2,600** | **1,224** |

These are provider-specific records, not 1,829 distinct geographic codes.
There are 611 distinct normalized codes across the directories, including
the three Crown Dependency codes. Wikipedia supplies the additional
`16977` Brampton code absent from Doogal. The 1,218 successfully parsed pages
include regional tables on the Northern Ireland NDC page; all matching
geographic tables are processed and carrier duplicates are removed.
There were no missing NDC HTTP 404s in the completed snapshot.
Thirty-four Doogal points were retained as evidence but excluded from matching
because of the documented coordinate cross-check.

SQL verification found exactly 1,748,497 assignments for 1,748,497 distinct
observations, no missing coordinate-bearing GB observations, no country
mismatches, no non-BT GB assignments to `28`, and no invalid confidence,
score, primary, overlap or JSON metadata. The 103 curated Irish assignments
were unchanged. The focused UK and existing Irish telephone tests passed
**51/51**; the CLI build completed without warnings or errors.

Persisted quality flags: **640,707 ambiguous** estimates and **31 distant**
estimates. Maximum nearest-point distance is **36.003 km**. No confidence
upgrade is implied by high numerical coverage.

| Sample postcode | Estimated international code | Directory place | Distance km |
|---|---|---|---:|
| AB10 1AB | +44 1224 | Aberdeen | 0.180 |
| SW1A 1AA | +44 20 | London | 1.195 |
| SO16 0AS | +44 23 | Southampton | 5.578 |
| CF10 1EP | +44 29 | Cardiff | 0.647 |
| EH1 1YZ | +44 131 | Edinburgh | 0.410 |
| CA8 1RW | +44 1697 | Brampton | 0.144 |

SO16 0AS is flagged ambiguous: its second candidate is `1794`, 5.934 km
away. CA8 1RW has a tied `16977` runner-up at 0.144 km and is also flagged
ambiguous. Such examples illustrate why the selected value is an estimate,
not an address-level telephone allocation.

```sql
SELECT PostalCode, CountryCallingCode, AreaCode, DirectoryPlace,
       Confidence, DistanceKm, SecondAreaCode, SecondCodeDistanceKm,
       IsAmbiguous, IsDistant
FROM telephony.vwUkPostalAreaCodeEstimate
WHERE CountryIso = 'GB' AND PostalCode = 'SW1A 1AA';
```

During resumption a full-country `geo.vwPostalCode` query blocked schema
refresh with a schema lock. It was cancelled only after explicit user
approval. Finish broad read queries before starting ingestion, and prefer
indexed direct-table or postcode-filtered detailed-view checks for validation.
SQL staging now explicitly uses `COLLATE DATABASE_DEFAULT` for its entry key,
so a differing `tempdb` collation does not prevent publication. Failed
attempts and the suspension pause remain recorded in `ingest.IngestionRun`;
no partial UK assignments were published by those attempts.

#### Postal-view performance after GB telephone enrichment

The original compatibility view globally ranked observations, city candidates
and telephone assignments before returning a small page. With 1.75 million GB
observations and assignments, `TOP (50)` could still sort/spool large tables.
Adding another country/postcode index alone would not remove those operations.

The schema now retains the existing `(CountryIso, PostalCode)` ordered index
and adds `IX_PostalCodeObservation_Winner` on
`(CountryIso, PostalCodeNormalized)`, including source and ranking metadata.
`IX_PostalAreaCodeAssignment_Projection` is upgraded in place to
`(ObservationId, IsPrimary DESC, MatchScore DESC, CandidateRank ASC)`,
including definition ID and confidence. The migration is idempotent; it does
not add a duplicate telephone index.

`geo.vwPostalCode` resolves source winners within each normalized-postcode
partition and retrieves leading/follow-up cities and telephone codes through
local indexed `APPLY` operations. It preserves country/normalized-postcode
deduplication, active-source filtering, ranking priorities, the ten-city limit,
fallback values and all 26 output columns and their SQL types.

Verified in `devdb`: the unchanged query below returned 50 rows in **12 ms
SQL Server elapsed time**, compared with the reported five-minute timeout.
All output fields matched the original implementation for 200 postcodes across
GB, FR, DE and IE, using complete source-observation partitions (279
observations) rather than filtering away competing source records. FR `01410`
and IE `A94` point lookups completed in 15 ms and 4 ms respectively.

```sql
SELECT TOP (50) *
FROM [devdb].[geo].[vwPostalCode]
WHERE CountryIso = 'GB'
ORDER BY PostalCode;
```

These timings validate bounded country/postcode lookups, not unbounded national
exports. Returning every postcode still requires processing and transferring
millions of rows; page or stream such exports rather than opening the full
sorted country result in a grid. The earlier schema-lock warning still applies
to long-running reads during migrations.
