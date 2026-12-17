# Brazil postal sources

## Navigation

- [Up: South Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [BR.zip](https://download.geonames.org/export/zip/BR.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for BR on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `BR`
- **Taxonomy folder:** `americas/south/br`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U (DNE), A
- **Research confidence:** M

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
| correios-dne | Correios | https://www.correios.com.br | commercial | P:r; S:r; L:r; T:-; N:- | paid licence | H |
| ibge-cnefe | IBGE | https://www.ibge.gov.br | csv | P:Y; S:Y; L:Y; T:-; N:- | IBGE open (unverified) | M |
| brasilapi-cep | BrasilAPI | https://brasilapi.com.br/api/cep/v2/{cep} | json-api | P:Y; S:Y; L:Y; T:-; N:- | aggregator terms | M |
| viacep | ViaCEP | https://viacep.com.br/ws/{cep}/json/ | json-api | P:Y; S:Y; L:-; T:-; N:- | aggregator terms | M |
| ibge-localidades | IBGE | https://servicodados.ibge.gov.br/api/v1/localidades/municipios | json-api | P:Y; S:Y; L:-; T:-; N:- | IBGE open | H |
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Correios CEP (DNE) via `correios.com.br` (HTTP 200); IBGE

## Licence and ingestion note

DNE is a paid licence; IBGE is open. GN only covers major codes

## Follow-up search

`Correios DNE base de CEP licença`

## GeoNames fallback validation

2026-12-16 live probe: 5,525 records, 5,525 unique postcodes, 0 invalid, 100% city, ISO StateIso, and coordinates. Scope: complete partial GeoNames major-code archive. No telephone area-code or population data are present.

## Country split baseline run

- Database: `PostalCodes_BR`
- GeoNames archive: 5525 records; 5525 unique postcodes; 5525 written; 0 rejected.
- Status: Ingested.
- Enrichment/result: GeoNames places skipped: archive absent or above 10,000-row sample threshold

## Current database snapshot

- Canonical observations: **5525**
- Unique postcodes: **5525**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Persistence status: tested-implemented

## Implementation record

- Retrieval: Implemented and persisted through geonames-global-baseline; the canonical country database contains the baseline observations shown above. - Parsing: Source adapters are registered and validated; canonical rows retain raw source provenance, normalization and country-specific field mappings. - Test fixture: Focused parser/adapter tests pass for the implemented source path; global catalog tests cover country structure and field policy. - Live sample test: 2026-12-17 persisted baseline: 5525 observations, 5525 unique postcodes; detail=0, Wikipedia/Wikidata=0, Google=0, area-code assignments=0. - Blocked fields: Remaining NULL fields are source-specific gaps, not an indication that the country was skipped; they require a separately licensed/open telephone, population, address-detail or government source.

This entry is a research lead, not a licence determination. Verify the current
publisher terms, download format, update cadence and redistribution conditions
before implementing an adapter or ingesting the dataset.