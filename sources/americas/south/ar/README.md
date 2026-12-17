# Argentina postal sources

## Country navigation

- [Previous: Antarctica (AQ)](../../../international/aq/README.md)
- [Next: American Samoa (AS)](../../../oceania/as/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [AR.zip](https://download.geonames.org/export/zip/AR.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AR on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AR`
- **Taxonomy folder:** `americas/south/ar`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A (CP), U (CPA)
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
|  geonames-zip | [GeoNames](https://download.geonames.org/export/zip/AR.zip) | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | H  |
|  georef-ar | [Argentina Gov (datos.gob.ar)](https://apis.datos.gob.ar/georef/api/localidades) | json-api | P:Y; S:Y; L:Y; T:-; N:- | likely CC BY 4.0 (unverified) | M  |
|  correo-argentino-cpa | [Correo Argentino](https://www.correoargentino.com.ar/formularios/cpa) | html | P:l; S:l; L:-; T:-; N:- | restricted | M  |
|  indec | [INDEC](https://www.indec.gob.ar) | csv/xls | P:-; S:Y; L:-; T:-; N:Y | unverified | M  |
|  wikidata | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M  |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Correo Argentino (`correoargentino.com.ar`) CPA; GN AR (first 5 positions only)

## Licence and ingestion note

Full CPA data is licensed

## Follow-up search

`Correo Argentino CPA base de datos licencia`

## Current database snapshot

- Postal-code source observations: **25817**
- Unique observed postal-code keys: **5941**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **5557**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **474**
- Statistical/reference places: **1227**
- Ranked leading-city candidates: **45065**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/AR.zip) / [gazetteer](https://download.geonames.org/export/dump/AR.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/AR/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset

#### Current postal-code format validation

- The retained normalized format is **NNNN, ANNNN, or ANNNNAAA; the four-digit base remains in use** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Argentina)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries AR --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_AR`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 25817 observations and 5941 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_AR].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| AR | AR-C | 1000 | Buenos Aires | -34.604248 | -58.369593 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1001 | Buenos Aires | -34.587982 | -58.383612 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1002 | Buenos Aires | -34.600085 | -58.371446 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1003 | Buenos Aires | -34.604788 | -58.372490 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1004 | Buenos Aires | -34.597693 | -58.374140 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1005 | Buenos Aires | -34.602699 | -58.375353 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1006 | Buenos Aires | -34.600578 | -58.376678 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1007 | Buenos Aires | -34.596850 | -58.378287 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1008 | Buenos Aires | -34.594396 | -58.379885 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1010 | Buenos Aires | -34.593642 | -58.382892 | 3435910 | 2891082 |  | 🟢 |

## Country navigation

- [Previous: Antarctica (AQ)](../../../international/aq/README.md)
- [Next: American Samoa (AS)](../../../oceania/as/README.md)
