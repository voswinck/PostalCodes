# Guatemala postal sources

## Country navigation

- [Previous: South Georgia (GS)](../../south/gs/README.md)
- [Next: Guam (GU)](../../../oceania/gu/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [GT.zip](https://download.geonames.org/export/zip/GT.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for GT on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `GT`
- **Taxonomy folder:** `americas/central/gt`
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
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/GT.zip | tab-txt-zip | P:p(some dept-level); S:d; L:Y; T:-; N:- | CC BY 4.0 | M |
| correo-gt | El Correo de Guatemala | n/a | html | P:l; S:-; L:-; T:-; N:- | unverified | L |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

El Correo de Guatemala; GN GT

## Licence and ingestion note

GN CC BY

## Follow-up search

`Guatemala código postal lista`

## Current database snapshot

- Canonical observations: **860**
- Unique postcodes: **552**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **308**
- Wikidata observations: **312**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **327**
- Ranked leading-city candidates: **2741**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/GT.zip) / [gazetteer](https://download.geonames.org/export/dump/GT.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/GT/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country GT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country GT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries GT --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries GT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries GT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GT;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries GT --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GT;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_GT`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-global-baseline,geonames-places,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 860 observations and 552 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_GT].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| GT | GT-GU | 01001 | Chinautla | 14.642651 | -90.513231 | 3598529 | 104972 |  | 🟢 |
| GT | GT-GU | 01002 | Chinautla | 14.632800 | -90.519900 | 3598529 | 104972 | +502 | 🟢 |
| GT | GT-GU | 01003 | Chinautla | 14.632800 | -90.519900 | 3598529 | 104972 | +502 | 🟢 |
| GT | GT-GU | 01004 | Chinautla | 14.632800 | -90.519900 | 3598529 | 104972 | +502 | 🟢 |
| GT | GT-GU | 01005 | Chinautla | 14.632800 | -90.519900 | 3598529 | 104972 | +502 | 🟢 |
| GT | GT-GU | 01006 | Chinautla | 14.632800 | -90.519900 | 3598529 | 104972 | +502 | 🟢 |
| GT | GT-GU | 01007 | Chinautla | 14.632800 | -90.519900 | 3598529 | 104972 | +502 | 🟢 |
| GT | GT-GU | 01008 | Chinautla | 14.632800 | -90.519900 | 3598529 | 104972 | +502 | 🟢 |
| GT | GT-GU | 01009 | Chinautla | 14.632800 | -90.519900 | 3598529 | 104972 | +502 | 🟢 |
| GT | GT-GU | 01010 | Chinautla |  |  | 3598529 | 104972 |  | 🟡 |

## Country navigation

- [Previous: South Georgia (GS)](../../south/gs/README.md)
- [Next: Guam (GU)](../../../oceania/gu/README.md)
