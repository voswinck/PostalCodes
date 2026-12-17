# Mexico postal sources

## Country navigation

- [Previous: Malawi (MW)](../../../africa/mw/README.md)
- [Next: Malaysia (MY)](../../../asia/my/README.md)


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

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  sepomex | [Correos de Mexico](https://www.correosdemexico.gob.mx/SSLServicios/ConsultaCP/CodigoPostal_Exportar.aspx) | txt/xls-form-export | P:Y; S:Y; L:-; T:-; N:- | terms unverified | H  |
|  inegi-ageeml | [INEGI](https://www.inegi.org.mx/app/ageeml/) | html/csv | P:Y; S:Y; L:Y; T:-; N:Y | INEGI free-use | M  |
|  inegi-mg | [INEGI](https://www.inegi.org.mx/temas/mg/) | shapefile | P:-; S:Y; L:d; T:-; N:- | INEGI free-use | M  |
|  geonames-zip | [GeoNames](https://download.geonames.org/export/zip/MX.zip) | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | H  |
|  ift-lada | [IFT](https://www.ift.org.mx) | html | P:-; S:-; L:-; T:Y; N:- | unverified | L  |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

SEPOMEX catálogo nacional de códigos postales (`correosdemexico.gob.mx`); GN MX

## Licence and ingestion note

Free download from Correos de México, terms to confirm; `sepomex.gob.mx` not checked

## Follow-up search

`SEPOMEX catálogo nacional de códigos postales descarga`

## Current database snapshot

- Postal-code source observations: **147161**
- Unique observed postal-code keys: **33366**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **2506**
- Google exact-postcode resolutions: **51**
- Telephone-area assignments: **703**
- Statistical/reference places: **123471**
- Ranked leading-city candidates: **32308**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/MX.zip) / [gazetteer](https://download.geonames.org/export/dump/MX.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/MX/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset

#### Current postal-code format validation

- The retained normalized format is **five numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Mexico)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country MX --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MX;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country MX --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MX;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries MX --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries MX --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MX;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries MX --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MX;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries MX --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MX;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_MX`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 147161 observations and 33366 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_MX].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| MX | MX-MEX | 01000 | Álvaro Obregón | 19.345040 | -99.189710 | 3514663 | 726664 |  | 🟢 |
| MX | MX-MEX | 01010 | Álvaro Obregón | 19.356900 | -99.210000 | 3514663 | 726664 | +52 | 🟢 |
| MX | MX-MEX | 01020 | Álvaro Obregón | 19.351150 | -99.186600 | 3514663 | 726664 |  | 🟢 |
| MX | MX-MEX | 01029 | Cuauhtlamila | 19.336200 | -99.246800 | 8866798 | 326 | +52 | 🟢 |
| MX | MX-MEX | 01030 | Álvaro Obregón | 19.357800 | -99.175000 | 3514663 | 726664 | +52 | 🟢 |
| MX | MX-MEX | 01040 | Álvaro Obregón | 19.355600 | -99.191800 | 3514663 | 726664 | +52 | 🟢 |
| MX | MX-MEX | 01048 | Álvaro Obregón | 19.354600 | -99.194400 | 3514663 | 726664 | +52 | 🟢 |
| MX | MX-MEX | 01049 | Tlacopanco | 19.353600 | -99.196900 | 8882891 | 87 | +52 | 🟢 |
| MX | MX-MEX | 01050 | Cuauhtlamila | 19.361900 | -99.190400 | 8866798 | 326 | +52 | 🟢 |
| MX | MX-MEX | 01060 | Álvaro Obregón | 19.346900 | -99.191300 | 3514663 | 726664 | +52 | 🟢 |

## Country navigation

- [Previous: Malawi (MW)](../../../africa/mw/README.md)
- [Next: Malaysia (MY)](../../../asia/my/README.md)
