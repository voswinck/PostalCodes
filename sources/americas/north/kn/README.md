# St Kitts and Nevis postal sources

## Navigation

- [Up: North Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for KN on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `KN`
- **Taxonomy folder:** `americas/north/kn`
- **Postal system:** No active postal-code system recorded
- **Wikipedia link status:** `R`
- **Granularity:** none
- **Research confidence:** L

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
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |
| national-statistics | National statistics office | country-specific official statistics portal | CSV/API | population; administrative boundary | verify per country | L |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

no postal-code system in practice; KN format

## Licence and ingestion note

see section 5

## Follow-up search

`St Kitts Nevis postal code`

## Telephone implementation

`ingest-nanpa-area-codes` imports active NANPA definitions. This country has a country-wide NANP area code or overlay set, so assignments are safe once postal observations exist. US/Canada are intentionally excluded from ZIP/FSA assignment because NANPA provides no postal geography.

## Implementation record

- Retrieval: Not applicable; no active postal-code system is recorded
- Parsing: Not applicable
- Test fixture: Covered by global catalogue and folder-parity test
- Live sample test: Not applicable
- Blocked fields: Country remains record-only until an active postal system or stable official source is verified

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.