# Peru postal sources

## Country navigation

- [Previous: Panama (PA)](../../central/pa/README.md)
- [Next: French Polynesia (PF)](../../../oceania/pf/README.md)


## Navigation

- [Up: South Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [PE.zip](https://download.geonames.org/export/zip/PE.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for PE on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `PE`
- **Taxonomy folder:** `americas/south/pe`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `O`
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
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/PE.zip | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | M |
| serpost | Serpost | https://www.serpost.com.pe | html | P:l; S:-; L:-; T:-; N:- | unverified | L |
| inei | INEI | https://www.inei.gob.pe | csv/xls | P:-; S:Y; L:-; T:-; N:Y | unverified | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Serpost (`serpost.com.pe`); GN PE

## Licence and ingestion note

GN CC BY

## Follow-up search

`Serpost código postal lista`

## Current database snapshot

- Canonical observations: **98764**
- Unique postcodes: **2685**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **1821**
- Google exact-postcode resolutions: **239**
- Telephone-area assignments: **580**
- Statistical/reference places: **11189**
- Ranked leading-city candidates: **94654**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/PE.zip) / [gazetteer](https://download.geonames.org/export/dump/PE.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/PE/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country PE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country PE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries PE --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries PE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries PE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries PE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_PE;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_PE`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 98764 observations and 2685 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_PE].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| PE | PE-AMA | 01000 | Huancas | -6.174113 | -77.865418 | 3696454 | 803 |  | 🟢 |
| PE | PE-AMA | 01001 | Chachapoyas | -6.230000 | -77.870000 | 3698540 | 32026 |  | 🟢 |
| PE | PE-AMA | 01100 | Santa Rosa | -6.042580 | -77.919300 | 6383085 | 58 |  | 🟢 |
| PE | PE-AMA | 01110 | Churuja | -6.019670 | -77.951750 | 3698056 | 248 |  | 🟢 |
| PE | PE-AMA | 01120 | San Carlos | -5.965970 | -77.945240 | 3692611 | 295 |  | 🟢 |
| PE | PE-AMA | 01130 | Alumbre | -5.945400 | -78.023400 |  |  | +51 | 🟢 |
| PE | PE-AMA | 01131 | Pedro Ruiz Gallo | -5.945940 | -77.977420 | 8030033 | 5602 |  | 🟢 |
| PE | PE-AMA | 01140 | Cuispes | -5.928550 | -77.944070 | 3697646 | 364 |  | 🟢 |
| PE | PE-AMA | 01150 | Florida ( Pomacochas) | -5.823600 | -77.959200 | 3697009 | 3570 | +51 | 🟢 |
| PE | PE-AMA | 01151 | Florida ( Pomacochas) | -5.826232 | -77.969236 | 3697009 | 3570 |  | 🟢 |

## Country navigation

- [Previous: Panama (PA)](../../central/pa/README.md)
- [Next: French Polynesia (PF)](../../../oceania/pf/README.md)
