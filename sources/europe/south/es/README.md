# Spain postal sources

## Country navigation

- [Previous: Egypt (EG)](../../../africa/eg/README.md)
- [Next: Ethiopia (ET)](../../../africa/et/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [ES.zip](https://download.geonames.org/export/zip/ES.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for ES on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `ES`
- **Taxonomy folder:** `europe/south/es`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S, A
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
|  ES-INE | [INE callejero/CERA](https://www.ine.es) | CSV | municipality; province; pop | CC BY 4.0 | M  |
|  ES-CORREOS | [Correos](https://www.correos.es) | lookup | postcode | restricted | L  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Correos (`correos.es`, HTTP 200): no free official full dataset (the code-to-street file is a paid product). Open fallback: INE / CNIG; GN ES

## Licence and ingestion note

Do not scrape Correos. GN is CC BY

## Follow-up search

`Correos códigos postales datos abiertos CNIG`

## Current database snapshot

- Postal-code source observations: **37867**
- Unique observed postal-code keys: **11150**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **249**
- Telephone-area assignments: **1841**
- Statistical/reference places: **16283**
- Ranked leading-city candidates: **203824**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/ES.zip) / [gazetteer](https://download.geonames.org/export/dump/ES.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/ES/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Current postal-code format validation

- The retained normalized format is **five numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Spain)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country ES --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ES;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country ES --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ES;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries ES --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ES;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries ES --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries ES --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ES;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries ES --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ES;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_ES`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 37867 observations and 11150 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_ES].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| ES | ES-P | 01001 | Vitoria-Gasteiz | 42.849000 | -2.672400 | 01059 | 255423 | +34 | 🟢 |
| ES | ES-P | 01002 | Vitoria-Gasteiz | 42.852500 | -2.661000 | 01059 | 255423 | +34 | 🟢 |
| ES | ES-P | 01003 | Vitoria-Gasteiz | 42.845900 | -2.658200 | 01059 | 255423 | +34 | 🟢 |
| ES | ES-P | 01004 | Vitoria-Gasteiz | 42.844200 | -2.666700 | 01059 | 255423 | +34 | 🟢 |
| ES | ES-P | 01005 | Vitoria-Gasteiz | 42.843500 | -2.671500 | 01059 | 255423 | +34 | 🟢 |
| ES | ES-P | 01006 | Vitoria-Gasteiz | 42.837600 | -2.665500 | 01059 | 255423 | +34 | 🟢 |
| ES | ES-P | 01007 | Vitoria-Gasteiz | 42.832400 | -2.698200 | 01059 | 255423 | +34 | 🟢 |
| ES | ES-P | 01008 | Vitoria-Gasteiz | 42.847200 | -2.683300 | 01059 | 255423 | +34 | 🟢 |
| ES | ES-P | 01009 | Vitoria-Gasteiz | 42.853500 | -2.685000 | 01059 | 255423 | +34 | 🟢 |
| ES | ES-P | 01010 | Vitoria-Gasteiz | 42.854800 | -2.701700 | 01059 | 255423 | +34 | 🟢 |

## Country navigation

- [Previous: Egypt (EG)](../../../africa/eg/README.md)
- [Next: Ethiopia (ET)](../../../africa/et/README.md)
