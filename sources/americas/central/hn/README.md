# Honduras postal sources

## Country navigation

- [Previous: Guinea-Bissau (GW)](../../../africa/gw/README.md)
- [Next: Croatia (HR)](../../../europe/south/hr/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [HN.zip](https://download.geonames.org/export/zip/HN.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for HN on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `HN`
- **Taxonomy folder:** `americas/central/hn`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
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
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/HN.zip | tab-txt-zip | P:p; S:p; L:Y; T:-; N:- | CC BY 4.0 | M |
| honducor | Honducor | n/a | html | P:l; S:-; L:-; T:-; N:- | unverified | L |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Honducor; GN HN

## Licence and ingestion note

GN CC BY

## Follow-up search

`Honduras código postal lista`

## Current database snapshot

- Canonical observations: **44**
- Unique postcodes: **40**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **2**
- Wikidata observations: **6**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **19**
- Statistical/reference places: **544**
- Ranked leading-city candidates: **13**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/HN.zip) / [gazetteer](https://download.geonames.org/export/dump/HN.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/HN/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country HN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country HN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries HN --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries HN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries HN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HN;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries HN --connection "Server=.\SQLEXPRESS;Database=PostalCodes_HN;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_HN`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 44 observations and 40 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_HN].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| HN | HN-FM | 11101 | Tegucigalpa | 14.105783 | -87.204706 | 3600949 | 850848 | +504 2202 | 🟢 |
| HN | HN-FM | 12101 | Comayagua | 14.098183 | -87.207172 | 3613321 | 58784 | +504 2770 | 🟢 |
| HN | HN-CM | 12111 | Siguatepeque | 14.596900 | -87.831000 |  |  | +504 2773 | 🟡 |
| HN | HN-EP | 13101 | Yuscaran | 13.943900 | -86.852800 |  |  | +504 2892 | 🟡 |
| HN | HN-EP | 13201 | Danli | 14.033300 | -86.583300 |  |  | +504 2883 | 🟡 |
| HN | HN-IN | 14101 | La Esperanza | 14.311100 | -88.180600 |  |  | +504 2783 | 🟡 |
| HN | HN-IN | 14201 | Jesus de Otoro | 14.487800 | -87.981800 |  |  | +504 | 🟡 |
| HN | HN-LP | 15101 | La Paz | 14.319400 | -87.679200 |  |  | +504 2774 | 🟡 |
| HN | HN-LP | 15201 | Marcala | 14.156600 | -88.034700 |  |  | +504 | 🟡 |
| HN | HN-OL | 16101 | Juticalpa | 14.666700 | -86.219400 |  |  | +504 2885 | 🟡 |

## Country navigation

- [Previous: Guinea-Bissau (GW)](../../../africa/gw/README.md)
- [Next: Croatia (HR)](../../../europe/south/hr/README.md)
