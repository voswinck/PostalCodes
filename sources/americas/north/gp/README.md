# Guadeloupe postal sources

## Country navigation

- [Previous: Guinea (GN)](../../../africa/gn/README.md)
- [Next: Greece (GR)](../../../europe/south/gr/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [GP.zip](https://download.geonames.org/export/zip/GP.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for GP on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `GP`
- **Taxonomy folder:** `americas/north/gp`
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| laposte-hexasmal | La Poste | https://data.laposte.fr/data-fair/api/v1/datasets/laposte-hexasmal/raw | csv | P:Y; S:d; L:-; T:-; N:- | Licence Ouverte 2.0 | H |
| geo-api-gouv | Etalab | https://geo.api.gouv.fr/communes?codePostal=97100&fields=nom | code | codesPostaux | json-api | Licence Ouverte |
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/GP.zip | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | H |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

La Poste base, 971xx; GN GP

## Licence and ingestion note

see FR

## Follow-up search

`see FR`

## Current database snapshot

- Canonical observations: **138**
- Unique postcodes: **105**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **25**
- Ranked leading-city candidates: **321**
- Legacy country-specific DB objects: **0**
- Persisted sources: french-postal-code,geonames-global-baseline,geonames-places
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/GP.zip) / [gazetteer](https://download.geonames.org/export/dump/GP.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/GP/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country GP --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GP;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country GP --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GP;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source french-postal-code --countries GP --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GP;Integrated Security=True;TrustServerCertificate=True;" --cache cache\french-postal-code`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries GP --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries GP --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GP;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries GP --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GP;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_GP`.

## Implementation record

- Retrieval: Persisted from french-postal-code,geonames-global-baseline,geonames-places; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 138 observations and 105 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_GP].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| GP |  | 97001 CEDEX | Les Abymes | 16.271000 | -61.504500 | 3578959 | 53514 | +590 | 🟡 |
| GP |  | 97002 CEDEX | Pointe-à-Pitre | 16.242200 | -61.534300 | 3578599 | 15181 | +590 | 🟡 |
| GP |  | 97003 CEDEX | Pointe-à-Pitre | 16.242200 | -61.534300 | 3578599 | 15181 | +590 | 🟡 |
| GP |  | 97004 CEDEX | Pointe-à-Pitre | 16.242200 | -61.534300 | 3578599 | 15181 | +590 | 🟡 |
| GP |  | 97005 CEDEX | Pointe-à-Pitre | 16.242200 | -61.534300 | 3578599 | 15181 | +590 | 🟡 |
| GP |  | 97006 CEDEX | Pointe-à-Pitre | 16.242200 | -61.534300 | 3578599 | 15181 | +590 | 🟡 |
| GP |  | 97007 CEDEX | Pointe-à-Pitre | 16.242200 | -61.534300 | 3578599 | 15181 | +590 | 🟡 |
| GP |  | 97008 CEDEX | Pointe-à-Pitre | 16.242200 | -61.534300 | 3578599 | 15181 | +590 | 🟡 |
| GP |  | 97009 CEDEX | Les Abymes | 16.271000 | -61.504500 | 3578959 | 53514 | +590 | 🟡 |
| GP |  | 97010 CEDEX | Pointe-à-Pitre | 16.242200 | -61.534300 | 3578599 | 15181 | +590 | 🟡 |

## Country navigation

- [Previous: Guinea (GN)](../../../africa/gn/README.md)
- [Next: Greece (GR)](../../../europe/south/gr/README.md)
