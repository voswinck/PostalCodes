# Heard and McDonald Islands postal sources

## Navigation

- [Up: Oceania index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [HM.zip](https://download.geonames.org/export/zip/HM.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for HM on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `HM`
- **Taxonomy folder:** `oceania/hm`
- **Postal system:** No active postal-code system recorded
- **Wikipedia link status:** `R`
- **Granularity:** none
- **Research confidence:** M

## Resolution strategy

### Leading city/place name

Not applicable: no active postal-code system is recorded.

### Best-fit ISO-3166-2 StateIso

Not applicable: no active postal-code system is recorded.

### Latitude and longitude

Not applicable: no active postal-code system is recorded.

### Telephone area codes

No postal-based telephone enrichment is required; record national calling-code metadata separately.

### Population and ambiguous place names

Not applicable: no active postal-code system is recorded.

## Verified source candidates

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| geonames-postal | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| libphonenumber | libphonenumber | https://github.com/google/libphonenumber | metadata | national calling codes | Apache 2.0 | H |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |
| national-statistics | National statistics office | country-specific official statistics portal | CSV/API | population; administrative boundary | verify per country | L |

Candidates are cross-references, not blanket legal approval. Inactive countries remain record-only; do not ingest conflicting GeoNames rows without an explicit correction rule.

## Recommended starting point

no code system

## Licence and ingestion note

see section 5

## Follow-up search

`n/a`

## Implementation record

- Retrieval: Not applicable; no active postal-code system is recorded
- Parsing: Not applicable
- Test fixture: Covered by global catalogue and folder-parity test
- Live sample test: Not applicable
- Blocked fields: Country remains record-only until an active postal system or stable official source is verified

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.