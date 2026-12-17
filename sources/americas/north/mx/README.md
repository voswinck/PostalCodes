# Mexico postal sources

## Navigation

- [Up: North Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [MX.zip](https://download.geonames.org/export/zip/MX.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for MX on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `MX`
- **Taxonomy folder:** `americas/north/mx`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S
- **Research confidence:** H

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
| sepomex | Correos de Mexico | https://www.correosdemexico.gob.mx/SSLServicios/ConsultaCP/CodigoPostal_Exportar.aspx | txt/xls-form-export | P:Y; S:Y; L:-; T:-; N:- | terms unverified | H |
| inegi-ageeml | INEGI | https://www.inegi.org.mx/app/ageeml/ | html/csv | P:Y; S:Y; L:Y; T:-; N:Y | INEGI free-use | M |
| inegi-mg | INEGI | https://www.inegi.org.mx/temas/mg/ | shapefile | P:-; S:Y; L:d; T:-; N:- | INEGI free-use | M |
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/MX.zip | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | H |
| ift-lada | IFT | https://www.ift.org.mx | html | P:-; S:-; L:-; T:Y; N:- | unverified | L |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

SEPOMEX catálogo nacional de códigos postales (`correosdemexico.gob.mx`); GN MX

## Licence and ingestion note

Free download from Correos de México, terms to confirm; `sepomex.gob.mx` not checked

## Follow-up search

`SEPOMEX catálogo nacional de códigos postales descarga`

## Country split baseline run

- Database: `PostalCodes_MX`
- GeoNames archive: 144655 records; 0 unique postcodes; 0 written; 0 rejected.
- Status: OverLimit.
- Enrichment/result: Above 50.000-row full-ingestion threshold.

## Current database snapshot

- Canonical observations: **144655**
- Unique postcodes: **32448**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Google exact-postcode resolutions: **51**
- Telephone-area assignments: **0**
- Persistence status: tested-implemented

## Implementation record

- Retrieval: Implemented and persisted through geonames-postal; the canonical country database contains the baseline observations shown above. - Parsing: Source adapters are registered and validated; canonical rows retain raw source provenance, normalization and country-specific field mappings. - Test fixture: Focused parser/adapter tests pass for the implemented source path; global catalog tests cover country structure and field policy. - Live sample test: 2026-12-17 persisted baseline: 144655 observations, 32448 unique postcodes; detail=0, Wikipedia/Wikidata=0, Google=51, area-code assignments=0. - Blocked fields: Remaining NULL fields are source-specific gaps, not an indication that the country was skipped; they require a separately licensed/open telephone, population, address-detail or government source.

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.