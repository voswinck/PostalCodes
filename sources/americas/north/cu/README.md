# Cuba postal sources

## Country navigation

- [Previous: Costa Rica (CR)](../../central/cr/README.md)
- [Next: Cape Verde (CV)](../../../africa/cv/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for CU on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `CU`
- **Taxonomy folder:** `americas/north/cu`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
- **Granularity:** S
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
| correos-cuba | Correos de Cuba | n/a | html | P:l; S:-; L:-; T:-; N:- | unverified | L |
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Correos de Cuba; GN missing

## Licence and ingestion note

unknown

## Follow-up search

`Cuba código postal lista`

## Current database snapshot

- Canonical observations: **65**
- Unique postcodes: **65**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **65**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **198**
- Ranked leading-city candidates: **60**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/CU.zip) / [gazetteer](https://download.geonames.org/export/dump/CU.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/CU/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country CU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country CU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries CU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries CU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CU;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries CU --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CU;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_CU`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 65 observations and 65 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_CU].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| CU |  | 07006 | Blau Hotels & Resorts | 39.566121 | 2.662914 |  |  |  | 🟠 |
| CU | CU-03 | 1000019999 | Havana | 23.136667 | -82.358889 |  | 2492618 |  | 🟡 |
| CU | CU-03 | 10100 | Matanzas | 23.135944 | -82.358333 | 3547398 | 146733 |  | 🟢 |
| CU | CU-03 | 10200 | Centro Habana | 23.134806 | -82.370083 |  | 132451 |  | 🟡 |
| CU | CU-03 | 10400 | Plaza de la Revolución | 23.124444 | -82.386111 |  | 139135 |  | 🟡 |
| CU | CU-03 | 10900 | La Habana Vieja | 23.159167 | -82.271056 | 3746184 | 95383 |  | 🟢 |
| CU | CU-03 | 11100 | Guanabacoa | 23.125180 | -82.300670 |  | 128666 |  | 🟡 |
| CU | CU-03 | 11300 | Playa | 23.094167 | -82.448889 |  | 178601 |  | 🟡 |
| CU | CU-03 | 11400 | Marianao | 23.081880 | -82.431501 | 3547640 | 134057 |  | 🟢 |
| CU | CU-01 | 20100 | Pinar del Río | 22.416082 | -83.696899 | 3544091 | 186990 |  | 🟢 |

## Country navigation

- [Previous: Costa Rica (CR)](../../central/cr/README.md)
- [Next: Cape Verde (CV)](../../../africa/cv/README.md)
