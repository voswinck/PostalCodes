# Morocco postal sources

## Country navigation

- [Previous: Latvia (LV)](../../europe/north/lv/README.md)
- [Next: Monaco (MC)](../../europe/west/mc/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [MA.zip](https://download.geonames.org/export/zip/MA.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for MA on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `MA`
- **Taxonomy folder:** `africa/ma`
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

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  GN-MA | [GeoNames](https://download.geonames.org/export/zip/MA.zip) | TSV | 1325 unique; admin1 region 01-12 | CC BY 4.0 | medium  |
|  DGMA-AGENCIES | [Poste Maroc via data.gov.ma](https://data.gov.ma/data/api/3/action/package_show?id=code-postal-des-agences-barid-al-maghrib) | XLS/XLSX | agency postcodes | ODbL | medium  |
|  X-GNZ | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; admin; latlon | CC BY 4.0 | high  |
|  X-GNG | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TSV zip | place; latlon; population | CC BY 4.0 | high  |
|  X-WD | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | medium  |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

Barid Al-Maghrib; GN MA

## Licence and ingestion note

GN CC BY

## Follow-up search

`Barid Al-Maghrib code postal liste`

## Marrakech-area hotel locality

- `03759`: [Iberostar Waves Club Palmeraie Marrakech](https://www.wikidata.org/wiki/Q111409099) gives a rural Ouidane address. [OpenStreetMap](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=31.66394&lon=-7.89963&zoom=10&addressdetails=1) places the recorded coordinates in Al Ouidane, within Marrakech prefecture and `MA-07`. City is Al Ouidane and the hotel remains in the address field. The postcode association still requires postal-authority confirmation.
- [HCP's 2024 census spreadsheet](https://www.hcp.ma/file/242341/) identifies the rural commune with geographic code `73510201` and population 37,450. This is the commune population, not the hotel's or postcode's. The [French Wikipedia commune article, revision 226160708](https://fr.wikipedia.org/w/index.php?title=Al_Ouidane&oldid=226160708), cites 28,194 for 2014 and lists `41103` for the commune; it does not establish the hotel's postcode.
- [reviewed-hcp-2024.sql](reviewed-hcp-2024.sql) reproducibly imports the one reviewed HCP commune; its source version records the spreadsheet SHA-256.

```powershell
sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_MA -E -C -b -i sources\africa\ma\reviewed-hcp-2024.sql
```

Import the reviewed locality association afterwards with `import-reviewed-localities`.

## Current database snapshot

- Postal-code source observations: **1428**
- Unique observed postal-code keys: **1375**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **103**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **648**
- Statistical/reference places: **407**
- Ranked leading-city candidates: **11040**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,ma-hcp-2024-reviewed,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/MA.zip) / [gazetteer](https://download.geonames.org/export/dump/MA.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/MA/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
- [HCP 2024 census](https://www.hcp.ma/file/242341/) - one reviewed commune statistic; dataset reuse terms require separate verification

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `03759`: [Iberostar Waves Club Palmeraie Marrakech](http://www.wikidata.org/entity/Q111409099) -> [Al Ouidane](https://fr.wikipedia.org/w/index.php?title=Al_Ouidane&oldid=226160708); ma-hcp-2024-reviewed place key `73510201`.
- `10170`: [Embassy of Japan in Morocco](http://www.wikidata.org/entity/Q107644806) -> [Rabat](https://www.wikidata.org/w/index.php?title=Q107644806&oldid=2461485048); GeoNames place key `2538475`.

The Wikidata item gives a Rabat address and cites the embassy website, which was inaccessible during review. [OpenStreetMap](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=33.9809&lon=-6.84492&zoom=10&addressdetails=1) places its recorded headquarters coordinate in Rabat, `MA-04`. The GeoNames population is an undated city estimate; the postcode association requires postal-authority confirmation.

#### Current postal-code format validation

- The retained normalized format is **five ASCII digits** ([format reference](https://en.wikipedia.org/wiki/List_of_postal_codes)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
- On 18 December 2026 a transactional update excluded five non-five-digit canonical keys, retaining all five source observations. This format check does not establish that a five-digit code is assigned or current.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country MA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country MA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries MA --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries MA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries MA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries MA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MA;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_MA`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,ma-hcp-2024-reviewed,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 1428 observations and 1375 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_MA].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| MA | MA-07 | 03759 | Al Ouidane | 31.663940 | -7.899630 | 73510201 | 37450 |  | 🟢 |
| MA |  | 10000 | International Micro Services |  |  |  |  |  | 🔴 |
| MA | MA-04 | 10010 | Rabat | 34.015049 | -6.832720 | 2538475 | 1655753 | +212 5372 | 🟢 |
| MA | MA-04 | 10170 | Rabat |  |  | 2538475 | 1655753 |  | 🟡 |
| MA | MA-04 | 11000 | Salé | 34.045556 | -6.817778 |  | 945101 | +212 5378 | 🟢 |
| MA | MA-04 | 11022 | Bouknadel | 34.118500 | -6.738900 | 2535530 | 27577 | +212 5378 | 🟢 |
| MA | MA-04 | 11023 | Salé Al Jadida | 34.118500 | -6.738900 | 10920963 | 200000 | +212 5378 | 🟢 |
| MA | MA-04 | 11052 | Bouknadel | 34.118500 | -6.738900 | 2535530 | 27577 | +212 | 🟢 |
| MA |  | 11103 | Policy Center for the New South |  |  |  |  |  | 🔴 |
| MA | MA-04 | 12000 | Temara | 33.923367 | -6.907647 |  | 297098 |  | 🟡 |

## Country navigation

- [Previous: Latvia (LV)](../../europe/north/lv/README.md)
- [Next: Monaco (MC)](../../europe/west/mc/README.md)
