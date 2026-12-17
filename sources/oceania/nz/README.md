# New Zealand postal sources

## Country navigation

- [Previous: Nepal (NP)](../../asia/np/README.md)
- [Next: Oman (OM)](../../asia/om/README.md)


## Navigation

- [Up: Oceania index](../README.md)
- [Global source taxonomy](../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** [NZ.zip](https://download.geonames.org/export/zip/NZ.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for NZ on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `NZ`
- **Taxonomy folder:** `oceania/nz`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** U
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
| geonames-nz | GeoNames | https://download.geonames.org/export/zip/NZ.zip | TSV zip | postcode;place;admin;latlon | CC BY 4.0 | H |
| nzpost-finder | NZ Post | https://www.nzpost.co.nz/tools/address-postcode-finder | lookup | postcode;place | restricted lookup | H |
| linz-street-address | LINZ | https://data.linz.govt.nz/layer/53353-nz-street-address/ | GPKG/CSV/WFS | address coordinates;postcode field unverified | CC BY 4.0 to verify | L |
| geonames-postal | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |

Candidates are cross-references, not blanket legal approval. Inactive countries remain record-only; do not ingest conflicting GeoNames rows without an explicit correction rule.

## Recommended starting point

NZ Post (`nzpost.co.nz`) postcode finder; LINZ NZ Addresses; GN NZ

## Licence and ingestion note

LINZ address data is CC BY 4.0, to confirm; NZ Post file is licensed

## Follow-up search

`LINZ NZ addresses postcode open data`

## Current database snapshot

- Canonical observations: **2127**
- Unique postcodes: **1757**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **389**
- Google exact-postcode resolutions: **1**
- Telephone-area assignments: **502**
- Statistical/reference places: **877**
- Ranked leading-city candidates: **2857**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/NZ.zip) / [gazetteer](https://download.geonames.org/export/dump/NZ.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/NZ/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country NZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country NZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries NZ --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries NZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries NZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries NZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NZ;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_NZ`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 2127 observations and 1757 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_NZ].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| NZ | NZ-NTL | 0110 | Whangarei | -35.725000 | 174.323611 | 6230919 | 50900 | +64 943 | 🟢 |
| NZ | NZ-NTL | 0112 | Whangarei | -35.725000 | 174.323611 | 6230919 | 50900 | +64 943 | 🟢 |
| NZ | NZ-NTL | 0114 | Hikurangi | -35.599611 | 174.287056 | 2189978 | 1800 | +64 943 | 🟢 |
| NZ | NZ-NTL | 0116 | Ruakaka | -35.876079 | 174.455784 | 6231027 | 2910 | +64 943 | 🟢 |
| NZ | NZ-NTL | 0140 | Whangarei | -35.716116 | 174.318379 | 6230919 | 50900 | +64 943 | 🟢 |
| NZ | NZ-NTL | 0141 | Tikipunga | -35.684477 | 174.302789 | 6230839 | 8440 | +64 943 | 🟢 |
| NZ | NZ-NTL | 0142 | Sherwood Rise | -35.748700 | 174.359800 |  |  | +64 | 🟢 |
| NZ | NZ-NTL | 0143 | Whangarei | -35.744864 | 174.275713 | 6230919 | 50900 | +64 943 | 🟢 |
| NZ | NZ-NTL | 0144 | Tikipunga | -35.683559 | 174.328317 | 6230839 | 8440 | +64 943 | 🟢 |
| NZ | NZ-NTL | 0145 | Kensington | -35.710300 | 174.313500 |  |  | +64 | 🟢 |

## Country navigation

- [Previous: Nepal (NP)](../../asia/np/README.md)
- [Next: Oman (OM)](../../asia/om/README.md)
