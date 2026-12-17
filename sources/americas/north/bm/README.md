# Bermuda postal sources

## Country navigation

- [Previous: Saint Barthélemy (BL)](../bl/README.md)
- [Next: Brunei (BN)](../../../asia/bn/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [BM.zip](https://download.geonames.org/export/zip/BM.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for BM on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `BM`
- **Taxonomy folder:** `americas/north/bm`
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
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/BM.zip | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | csv | P:-; S:-; L:-; T:Y(441); N:- | terms unverified | H |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |
| national-statistics | National statistics office | country-specific official statistics portal | CSV/API | population; administrative boundary | verify per country | L |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Bermuda Post Office; GN BM

## Licence and ingestion note

GN CC BY

## Follow-up search

`Bermuda postal codes list`

## Telephone implementation

`ingest-nanpa-area-codes` imports active NANPA definitions. This country has a country-wide NANP area code or overlay set, so assignments are safe once postal observations exist. US/Canada are intentionally excluded from ZIP/FSA assignment because NANPA provides no postal geography.

## Current database snapshot

- Canonical observations: **133**
- Unique postcodes: **102**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **133**
- Statistical/reference places: **15**
- Ranked leading-city candidates: **170**
- Legacy country-specific DB objects: **0**
- Persisted sources: geonames-global-baseline,geonames-places,nanpa-npa
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/BM.zip) / [gazetteer](https://download.geonames.org/export/dump/BM.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/BM/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country BM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country BM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries BM --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries BM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-nanpa-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\nanpa`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries BM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_BM;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_BM`.

## Implementation record

- Retrieval: Persisted from geonames-global-baseline,geonames-places,nanpa-npa; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 133 observations and 102 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_BM].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| BM |  | CR 01 | Hamilton Parish | 32.326400 | -64.741100 | 13353866 | 5862 | +1 441 | 🟡 |
| BM |  | CR 02 | Hamilton Parish | 32.326400 | -64.741100 | 13353866 | 5862 | +1 441 | 🟡 |
| BM |  | CR 03 | Hamilton Parish | 32.326400 | -64.741100 | 13353866 | 5862 | +1 441 | 🟡 |
| BM |  | CR 04 | Hamilton Parish | 32.326400 | -64.741100 | 13353866 | 5862 | +1 441 | 🟡 |
| BM |  | CR BX | Hamilton Parish | 32.326400 | -64.741100 | 13353866 | 5862 | +1 441 | 🟡 |
| BM |  | DD 01 | St George's Parish | 32.372600 | -64.694400 | 13353867 | 5659 | +1 441 | 🟡 |
| BM |  | DD 02 | St George's Parish | 32.372600 | -64.694400 | 13353867 | 5659 | +1 441 | 🟡 |
| BM |  | DD 03 | St George's Parish | 32.372600 | -64.694400 | 13353867 | 5659 | +1 441 | 🟡 |
| BM |  | DV 01 | Devonshire Parish | 32.302800 | -64.755800 | 13353864 | 7330 | +1 441 | 🟡 |
| BM |  | DV 02 | Devonshire Parish | 32.302800 | -64.755800 | 13353864 | 7330 | +1 441 | 🟡 |

## Country navigation

- [Previous: Saint Barthélemy (BL)](../bl/README.md)
- [Next: Brunei (BN)](../../../asia/bn/README.md)
