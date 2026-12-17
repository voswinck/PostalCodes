# Greece postal sources

## Country navigation

- [Previous: Guadeloupe (GP)](../../../americas/north/gp/README.md)
- [Next: South Georgia (GS)](../../../americas/south/gs/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for GR on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `GR`
- **Taxonomy folder:** `europe/south/gr`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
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

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  GR-ELTA | [ELTA](https://www.elta.gr) | lookup | postcode | lookup-only | L  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |
|  G4 | [Eurostat GISCO LAU](https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units) | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

ELTA (`elta.gr`) and ELSTAT; no GN

## Licence and ingestion note

unknown

## Follow-up search

`ΕΛΤΑ ταχυδρομικοί κώδικες λίστα`

## Current database snapshot

- Postal-code source observations: **2228**
- Unique observed postal-code keys: **1378**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **1187**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **341**
- Statistical/reference places: **7264**
- Ranked leading-city candidates: **4174**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,tercet-gr-postal,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/GR.zip) / [gazetteer](https://download.geonames.org/export/dump/GR.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/GR/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country GR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country GR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries GR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries GR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source tercet-gr-postal --countries GR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\tercet-gr-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries GR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries GR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GR;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_GR`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-places,libphonenumber-geocoding,tercet-gr-postal,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 2228 observations and 1378 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_GR].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| GR | TR-09 | 09256 | Didim | 37.376917 | 27.266813 |  | 85055 |  | 🟡 |
| GR | GR-AT | 1040010699 | Athens | 37.984167 | 23.728056 | 264371 | 664046 |  | 🟢 |
| GR |  | 10431 |  |  |  | EL303 |  | +30 | 🔴 |
| GR |  | 10432 | ITX Hellas |  |  |  |  |  | 🔴 |
| GR | GR-AT | 10433 | Papaleonardou Apartment Building | 37.990757 | 23.730834 |  |  |  | 🟡 |
| GR | GR-AT | 10434 | Apartment building at Patision 64 & Heyden | 37.992662 | 23.731680 |  |  |  | 🟡 |
| GR | GR-AT | 10435 | Athens | 37.980900 | 23.712500 | 264371 | 664046 |  | 🟢 |
| GR |  | 10436 |  |  |  | EL303 |  | +30 | 🔴 |
| GR | GR-AT | 10437 | Theatro Stathmos | 37.986637 | 23.720516 |  |  |  | 🟡 |
| GR | GR-AT | 10438 | National Conservatory of Athens | 37.987404 | 23.725629 |  |  |  | 🟡 |

## Country navigation

- [Previous: Guadeloupe (GP)](../../../americas/north/gp/README.md)
- [Next: South Georgia (GS)](../../../americas/south/gs/README.md)
