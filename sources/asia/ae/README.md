# United Arab Emirates postal sources

## Navigation

- [Up: Asia index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [AE.zip](https://download.geonames.org/export/zip/AE.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AE on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AE`
- **Taxonomy folder:** `asia/ae`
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
| GN-DUMP | GeoNames gazetteer | https://download.geonames.org/export/dump/ | TXT zip | place; admin; latlon; population | CC BY 4.0 | H |
| WIKIDATA-ISO | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO 3166-2; area code; population | CC0 | M |
| LIBPHONENUMBER | libphonenumber | https://github.com/google/libphonenumber/tree/master/resources/geocoding | metadata | prefix to place | Apache 2.0 | M |
| ITU-E164 | ITU national numbering plans | https://www.itu.int/oth/T0202.aspx | PDF/HTML | numbering plan | ITU terms | M |
| OSM | OpenStreetMap | https://download.geofabrik.de/asia.html | PBF | addr:postcode; place; boundaries | ODbL | L |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

no code system (GN lists AE, treat as unverified)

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