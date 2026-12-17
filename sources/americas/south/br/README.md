# Brazil postal sources

## Country navigation

- [Previous: Brunei (BN)](../../../asia/bn/README.md)
- [Next: Bhutan (BT)](../../../asia/bt/README.md)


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

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  correios-dne | [Correios](https://www.correios.com.br) | commercial | P:r; S:r; L:r; T:-; N:- | paid licence | H  |
|  ibge-cnefe | [IBGE](https://www.ibge.gov.br) | csv | P:Y; S:Y; L:Y; T:-; N:- | IBGE open (unverified) | M  |
|  brasilapi-cep | [BrasilAPI](https://brasilapi.com.br/api/cep/v2/{cep}) | json-api | P:Y; S:Y; L:Y; T:-; N:- | aggregator terms | M  |
|  viacep | [ViaCEP](https://viacep.com.br/ws/{cep}/json/) | json-api | P:Y; S:Y; L:-; T:-; N:- | aggregator terms | M  |
|  ibge-localidades | [IBGE](https://servicodados.ibge.gov.br/api/v1/localidades/municipios) | json-api | P:Y; S:Y; L:-; T:-; N:- | IBGE open | H  |
|  geonames-zip | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M  |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Correios CEP (DNE) via `correios.com.br` (HTTP 200); IBGE

## Licence and ingestion note

DNE is a paid licence; IBGE is open. GN only covers major codes

## Follow-up search

`Correios DNE base de CEP licença`

## Current database snapshot

- Postal-code source observations: **16626**
- Unique observed postal-code keys: **14249**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **11101**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **430**
- Statistical/reference places: **5782**
- Ranked leading-city candidates: **55331**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/BR.zip) / [gazetteer](https://download.geonames.org/export/dump/BR.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/BR/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset

#### Current postal-code format validation

- The retained normalized format is **eight numeric digits (written NNNNN-NNN)** ([format reference](https://en.wikipedia.org/wiki/C%C3%B3digo_de_Endere%C3%A7amento_Postal)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country BR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country BR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries BR --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries BR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries BR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries BR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BR;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_BR`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 16626 observations and 14249 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_BR].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| BR | BR-SP | 01000000 | São Paulo | -23.547778 | -46.635556 | 3448439 | 12400232 | +55 1 | 🟢 |
| BR | BR-SP | 01001001 | Abertura | -23.550523 | -46.634298 |  |  | +55 1 | 🟡 |
| BR | BR-SP | 01001900 | Centro de Documentação e Memória da Unesp | -23.549903 | -46.636503 |  |  | +55 1 | 🟡 |
| BR | BR-SP | 01002001 | Guinle Building | -23.548861 | -46.634278 |  |  |  | 🟡 |
| BR | BR-SP | 01003000 | Giuseppe Verdi by Amadeo Zani | -23.546586 | -46.636777 |  |  | +55 1 | 🟡 |
| BR | BR-SP | 01005010 | Beijo eterno | -23.549810 | -46.636670 |  |  | +55 1 | 🟡 |
| BR | BR-SP | 01007040 | Guanabara | -23.545795 | -46.636573 |  |  |  | 🟡 |
| BR |  | 01008000 | Q10369244 |  |  |  |  |  | 🔴 |
| BR |  | 01009000 | Secretariat of Public Security, State of São Paulo |  |  |  |  |  | 🔴 |
| BR | BR-SP | 01009906 | Fundação para o Desenvolvimento da UNESP | -23.546445 | -46.638987 |  |  | +55 1 | 🟡 |

## Country navigation

- [Previous: Brunei (BN)](../../../asia/bn/README.md)
- [Next: Bhutan (BT)](../../../asia/bt/README.md)
