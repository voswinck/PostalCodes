# Jamaica postal sources

## Navigation

- [Up: North Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for JM on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `JM`
- **Taxonomy folder:** `americas/north/jm`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A
- **Research confidence:** L

## Resolution strategy

### Leading city/place name

Use an official delivery-place/locality source first. For multiple place names on one unique postcode, rank by exact postcode association, administrative identity, normalized-name evidence and spatial distance; use population only as the final disambiguator.

### Best-fit ISO-3166-2 StateIso

Map authoritative national subdivision/administrative codes to ISO 3166-2 through an explicit, versioned crosswalk. Never infer the ISO code from a postal prefix or provider subdivision label alone.

### Latitude and longitude

Prefer official postcode-unit centroids or delivery-point/area centroids. Retain coordinate accuracy, method, CRS and dataset version. Area centroids must not be presented as address points.

### Telephone area codes

Use authoritative geographic numbering-area boundaries or place-code directories. Store postcode-to-area assignments separately because postal and telephone geographies can overlap.

### Population and ambiguous place names

Population is not mandatory for normal postcode fields. Use it only when the same unique postcode has more than one plausible place name, and keep population geography and reference year. A city population is not a postcode population.

## Verified source candidates

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| jamaica-post | Jamaica Post | https://jamaicapost.gov.jm | html | P:l; S:-; L:-; T:-; N:- | unverified | L |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | csv | P:-; S:-; L:-; T:Y(876/658); N:- | terms unverified | H |
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Jamaica Post (`jamaicapost.gov.jm`); no GN

## Licence and ingestion note

unknown

## Follow-up search

`Jamaica Post postal zones list`

## Telephone implementation

`ingest-nanpa-area-codes` imports active NANPA definitions. This country has a country-wide NANP area code or overlay set, so assignments are safe once postal observations exist. US/Canada are intentionally excluded from ZIP/FSA assignment because NANPA provides no postal geography.

## Current database snapshot

- Canonical observations: **0**
- Unique postcodes: **0**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Persistence status: blocked

## Implementation record

- Retrieval: Blocked; no unrestricted machine-readable source was verified for this country in the current pass
- Parsing: No adapter published until a stable format and reuse terms are confirmed
- Test fixture: Catalogue structure and field-resolution policy covered by global tests
- Live sample test: Not run because the available official/lookup source is restricted, unavailable, API-keyed, or not yet machine-readable
- Blocked fields: See source candidates and confidence notes; population is tie-break only, never mandatory postcode population

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.