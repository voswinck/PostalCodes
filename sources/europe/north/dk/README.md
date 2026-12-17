# Denmark postal sources

## Country navigation

- [Previous: Germany (DE)](../../central/de/README.md)
- [Next: Dominican Republic (DO)](../../../americas/north/do/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [DK.zip](https://download.geonames.org/export/zip/DK.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for DK on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `DK`
- **Taxonomy folder:** `europe/north/dk`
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
| DK-DATAFORDELER | Datafordeler DAR | https://datafordeler.dk | API | postcode; municipality | open | M |
| DK-DAWA | DAWA | https://api.dataforsyningen.dk/postnumre | JSON | postcode; name | open | L |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

DAWA (`dawa.dk`), Danish Agency for Data Supply; the API returns postnumre

## Licence and ingestion note

Open data, free, licence terms on dawa.dk

## Follow-up search

`DAWA postnumre API Danmarks Adresser`

## Current database snapshot

- Canonical observations: **3723**
- Unique postcodes: **1166**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **1021**
- Wikidata observations: **1405**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **3713**
- Statistical/reference places: **723**
- Ranked leading-city candidates: **19333**
- Legacy country-specific DB objects: **0**
- Persisted sources: dk-historic-area-prefixes,eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,listbase-dk-postal,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/DK.zip) / [gazetteer](https://download.geonames.org/export/dump/DK.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/DK/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
- [ListBase Denmark postal codes](https://www.listbase.org/en/geography/geo-denmark-postal) - free personal/commercial use stated
- [Danish telephone numbering](https://en.wikipedia.org/wiki/Telephone_numbers_in_Denmark) - CC BY-SA

#### Denmark canonical locality and telephone normalization

- Postal observations are restricted to four numeric characters; malformed concatenated/range-like Wikidata values are removed.
- Copenhagen variants in canonical city output use the Danish local spelling, including district suffixes and municipality wording.
- Historic 01-09 prefixes are retained in evidence but canonical area codes use the 1989-to-approximately-1999 mapping: 01 to 31, 02 to 42, 03 to 53, 04 to 74, 05 to 75, 06 to 86, 07 to 97, 08 to 98, 09 to 6.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country DK --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DK;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country DK --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DK;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries DK --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DK;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-dk-historic-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DK;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries DK --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries DK --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DK;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source listbase-dk-postal --countries DK --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DK;Integrated Security=True;TrustServerCertificate=True;" --cache cache\listbase-dk-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries DK --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DK;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries DK --connection "Server=.\SQLEXPRESS;Database=PostalCodes_DK;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_DK`.

## Implementation record

- Retrieval: Persisted from dk-historic-area-prefixes,eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,listbase-dk-postal,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 3723 observations and 1166 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_DK].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| DK | DK-84 | 0800 | Høje-Taastrup | 55.647100 | 12.274200 | 169 | 55258 | +45 | 🟢 |
| DK | DK-81 | 0900 | København | 57.048000 | 9.918700 | 101 | 653664 | +45 | 🟢 |
| DK | DK-84 | 0917 | København | 55.675900 | 12.565500 | 2618425 | 1153615 | +45 | 🟢 |
| DK | DK-81 | 0960 | Udland | 56.804000 | 9.514400 |  |  | +45 | 🟡 |
| DK | DK-81 | 0999 | København | 57.720900 | 10.583900 | 101 | 653664 | +45 | 🟢 |
| DK | DK-84 | 1000 | København | 55.676111 | 12.568889 | 101 | 653664 | +45 31 | 🟢 |
| DK | DK-84 | 1001 | København | 55.675900 | 12.565500 | 101 | 653664 | +45 31 | 🟢 |
| DK | DK-84 | 1002 | København | 55.675900 | 12.565500 | 101 | 653664 | +45 31 | 🟢 |
| DK | DK-84 | 1003 | København | 55.675900 | 12.565500 | 101 | 653664 | +45 31 | 🟢 |
| DK | DK-84 | 1004 | København | 55.675900 | 12.565500 | 101 | 653664 | +45 31 | 🟢 |

## Country navigation

- [Previous: Germany (DE)](../../central/de/README.md)
- [Next: Dominican Republic (DO)](../../../americas/north/do/README.md)
