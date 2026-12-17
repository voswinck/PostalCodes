# French Guiana postal sources

## Country navigation

- [Previous: Georgia (GE)](../../../asia/ge/README.md)
- [Next: Guernsey (GG)](../../../europe/north/gg/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [GF.zip](https://download.geonames.org/export/zip/GF.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for GF on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `GF`
- **Taxonomy folder:** `americas/south/gf`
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
| geo-api-gouv | Etalab | https://geo.api.gouv.fr/communes?codePostal=97300 | json-api | P:Y; S:d; L:Y; T:-; N:Y | Licence Ouverte | H |
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/GF.zip | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | H |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

La Poste base, 973xx; GN GF

## Licence and ingestion note

see FR

## Follow-up search

`see FR`

## Current database snapshot

- Canonical observations: **102**
- Unique postcodes: **77**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **2**
- Telephone-area assignments: **0**
- Statistical/reference places: **23**
- Ranked leading-city candidates: **122**
- Legacy country-specific DB objects: **0**
- Persisted sources: french-postal-code,geonames-global-baseline,geonames-places
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/GF.zip) / [gazetteer](https://download.geonames.org/export/dump/GF.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/GF/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country GF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country GF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source french-postal-code --countries GF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\french-postal-code`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries GF --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries GF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GF;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries GF --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GF;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_GF`.

## Implementation record

- Retrieval: Persisted from french-postal-code,geonames-global-baseline,geonames-places; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 102 observations and 77 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_GF].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| GF |  | 97300 | Cayenne | 4.934596 | -52.318401 | 3382160 | 61550 | +594 | 🟡 |
| GF |  | 97305 CEDEX | Cayenne | 4.933300 | -52.333300 | 3382160 | 61550 | +594 | 🟡 |
| GF |  | 97306 CEDEX | Cayenne | 4.933300 | -52.333300 | 3382160 | 61550 | +594 | 🟡 |
| GF |  | 97307 CEDEX | Cayenne | 4.933300 | -52.333300 | 3382160 | 61550 | +594 | 🟡 |
| GF |  | 97308 CEDEX | Cayenne | 4.933300 | -52.333300 | 3382160 | 61550 | +594 | 🟡 |
| GF |  | 97309 CEDEX | Cayenne | 4.933300 | -52.333300 | 3382160 | 61550 | +594 | 🟡 |
| GF |  | 97310 | Kourou | 5.162474 | -52.646803 | 3381303 | 24029 | +594 | 🟡 |
| GF |  | 97311 | Roura | 4.724013 | -52.350712 | 3380450 | 2229 | +594 | 🟡 |
| GF |  | 97312 | Saint-Georges | 4.824822 | -53.288082 | 3380402 | 2742 | +594 | 🟡 |
| GF |  | 97313 | Saint-Georges | 3.894362 | -51.801859 | 3380402 | 2742 | +594 | 🟡 |

## Country navigation

- [Previous: Georgia (GE)](../../../asia/ge/README.md)
- [Next: Guernsey (GG)](../../../europe/north/gg/README.md)
