# Chile postal sources

## Country navigation

- [Previous: Switzerland (CH)](../../../europe/central/ch/README.md)
- [Next: China (CN)](../../../asia/cn/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [CL.zip](https://download.geonames.org/export/zip/CL.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for CL on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `CL`
- **Taxonomy folder:** `americas/south/cl`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S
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
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/CL.zip | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | M |
| correos-chile | Correos de Chile | https://www.correos.cl/codigo-postal | html | P:l; S:l; L:-; T:-; N:- | restricted | M |
| bcn-division-politica | BCN | https://www.bcn.cl/siit/divisionpolitica | html | P:-; S:Y; L:-; T:-; N:- | unverified | L |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Correos de Chile (`correos.cl`); GN CL (first digits only)

## Licence and ingestion note

full data restricted

## Follow-up search

`Correos de Chile códigos postales base`

## Current database snapshot

- Canonical observations: **442**
- Unique postcodes: **368**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **74**
- Wikidata observations: **96**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **7**
- Statistical/reference places: **382**
- Ranked leading-city candidates: **1190**
- Legacy country-specific DB objects: **0**
- Persisted sources: geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/CL.zip) / [gazetteer](https://download.geonames.org/export/dump/CL.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/CL/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country CL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country CL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries CL --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries CL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries CL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries CL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CL;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_CL`.

## Implementation record

- Retrieval: Persisted from geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 442 observations and 368 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_CL].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| CL |  | 04304 | Punitaqui | -30.900000 | -71.266667 | 3874815 | 10418 |  | 🟡 |
| CL |  | 1000000 | Arica | -18.478389 | -70.321222 | 3899361 | 241653 |  | 🟡 |
| CL |  | 1040000 | Camarones | -18.930000 | -69.699100 | 3897169 | 606 | +56 | 🟡 |
| CL |  | 1070000 | Putre | -18.428700 | -69.311600 | 3874552 | 2765 | +56 | 🟡 |
| CL |  | 1080000 | General Lagos | -17.828600 | -69.574900 | 3889021 | 684 | +56 | 🟡 |
| CL |  | 1100000 | Iquique | -20.214100 | -70.152400 | 3887127 | 199587 |  | 🟡 |
| CL |  | 1130000 | Alto Hospicio | -20.191300 | -70.011900 | 3899887 | 142086 | +56 | 🟡 |
| CL |  | 1140000 | Huara | -19.535900 | -69.984800 | 3887766 | 2858 | +56 | 🟡 |
| CL | CL-TA | 1150000 | Camiña | -19.300000 | -69.416667 | 3897143 | 1335 |  | 🟢 |
| CL |  | 1160000 | Colchane | -19.353100 | -68.847000 | 3894309 | 1728 | +56 | 🟡 |

## Country navigation

- [Previous: Switzerland (CH)](../../../europe/central/ch/README.md)
- [Next: China (CN)](../../../asia/cn/README.md)
