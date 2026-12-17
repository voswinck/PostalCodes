# Czechia postal sources

## Country navigation

- [Previous: Cyprus (CY)](../../../asia/cy/README.md)
- [Next: Germany (DE)](../de/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [CZ.zip](https://download.geonames.org/export/zip/CZ.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for CZ on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `CZ`
- **Taxonomy folder:** `europe/central/cz`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S, U (via RUIAN)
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
| CZ-RUIAN | RUIAN VFR | https://vdp.cuzk.gov.cz/vdp/ruian/vymennyformat | XML/CSV | place; coords(S-JTSK); kraj | CC BY 4.0 (check) | M |
| CZ-POST | Czech Post PSC | https://www.ceskaposta.cz | CSV | place | unknown | L |
| G1 | GeoNames postal | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; latlon; admin | CC BY 4.0 | M |
| G2 | Eurostat TERCET postcode-NUTS | https://gisco-services.ec.europa.eu/tercet/flat-files | CSV zip | state via NUTS3 | verify current Eurostat terms | M |
| G3 | Wikidata SPARQL | https://query.wikidata.org/sparql | JSON API | iso3166-2; phone; population; coordinates | CC0 | M |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Česká pošta "Balíkovna/RUIAN" open dataset (`ceskaposta.cz`); RÚIAN via ČÚZK (`ruian.cuzk.cz`)

## Licence and ingestion note

RÚIAN is open data under CC BY 4.0 per ČÚZK, to confirm

## Follow-up search

`RÚIAN PSČ otevřená data ČÚZK`

## Current database snapshot

- Canonical observations: **15507**
- Unique postcodes: **2694**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **2**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **249**
- Telephone-area assignments: **151**
- Statistical/reference places: **12735**
- Ranked leading-city candidates: **64769**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/CZ.zip) / [gazetteer](https://download.geonames.org/export/dump/CZ.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/CZ/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country CZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country CZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries CZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries CZ --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries CZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CZ;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries CZ --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CZ;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_CZ`.

## Implementation record

- Retrieval: Persisted from eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 15507 observations and 2694 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_CZ].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| CZ | CZ-10 | 100 00 | Žižkov | 50.084700 | 14.509400 | 3061412 | 58267 | +420 2 | 🟢 |
| CZ | CZ-10 | 101 00 | Vršovice | 50.048000 | 14.462200 | 3062394 | 36836 | +420 2 | 🟢 |
| CZ | CZ-10 | 102 00 | Hostivař | 50.048600 | 14.524400 | 3075053 | 19161 | +420 2 | 🟢 |
| CZ | CZ-10 | 103 00 | Bohnice | 50.012900 | 14.604900 | 3079145 | 16444 | +420 2 | 🟢 |
| CZ | CZ-10 | 104 00 | Uhříněves | 50.051100 | 14.628100 | 3063708 | 10992 | +420 2 | 🟢 |
| CZ | CZ-10 | 106 00 | Záběhlice | 50.057300 | 14.503800 | 3062152 | 35228 | +420 2 | 🟢 |
| CZ | CZ-10 | 107 00 | Prague | 50.062500 | 14.594100 | 3067696 | 1165581 | +420 2 | 🟢 |
| CZ | CZ-10 | 108 00 | Malešice | 50.100000 | 14.516700 | 3071155 | 11237 | +420 2 | 🟢 |
| CZ | CZ-10 | 109 00 | Horní Měcholupy | 50.060400 | 14.557300 | 3075297 | 15303 | +420 | 🟢 |
| CZ | CZ-10 | 110 00 | Nové Město | 50.090200 | 14.416900 | 3069467 | 27105 | +420 2 | 🟢 |

## Country navigation

- [Previous: Cyprus (CY)](../../../asia/cy/README.md)
- [Next: Germany (DE)](../de/README.md)
