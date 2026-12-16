# TF postal sources

## Navigation

- [Up: International index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for TF on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `TF`
- **Taxonomy folder:** `international/tf`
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
| geo-names | GeoNames allCountries | https://download.geonames.org/export/zip/allCountries.zip | TSV zip | postcode; place; coordinates | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO; telephone; population; coordinates | CC0 | M |
| iso-codes | ISO 3166-2 mirror | https://salsa.debian.org/iso-codes-team/iso-codes | JSON | country/subdivision identifiers | LGPL-2.1 dataset | H |
| libphonenumber | libphonenumber | https://github.com/google/libphonenumber | metadata | calling code and number plans | Apache 2.0 | M |
| osm | OpenStreetMap | https://download.geofabrik.de/ | PBF | place; boundaries; addr:postcode | ODbL | L |

## Recommended starting point

No postal-code system recorded on the Wikipedia inventory page.

## Licence and ingestion note

Record-only; no source ingestion required.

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