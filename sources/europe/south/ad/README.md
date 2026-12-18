# Andorra postal sources

## Country navigation

- Previous: none
- [Next: Afghanistan (AF)](../../../asia/af/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [AD.zip](https://download.geonames.org/export/zip/AD.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AD on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AD`
- **Taxonomy folder:** `europe/south/ad`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A (parish)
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
|  AD-GN | [GeoNames AD](https://download.geonames.org/export/zip/AD.zip) | TSV | place | CC BY 4.0 | M  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |
|  G4 | [Eurostat GISCO LAU](https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units) | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

GN AD; Andorra Post (`correus.ad`)

## Licence and ingestion note

GN CC BY

## Follow-up search

`Andorra codi postal parròquia llista`

## Current database snapshot

- Postal-code source observations: **15**
- Unique observed postal-code keys: **8**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **7**
- Wikidata observations: **8**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **0**
- Statistical/reference places: **46**
- Ranked leading-city candidates: **18**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/AD.zip) / [gazetteer](https://download.geonames.org/export/dump/AD.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/AD/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `AD400`: [La Massana](https://en.wikipedia.org/wiki/La_Massana) -> [la Massana](https://ca.wikipedia.org/wiki/La_Massana); GeoNames place key `3040132`.
- `AD400`: [La Massana](https://download.geonames.org/export/zip/AD.zip) -> [la Massana](https://ca.wikipedia.org/wiki/La_Massana); GeoNames place key `3040132`.

#### Current postal-code format validation

- The retained normalized format is **AD followed by three ASCII digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Andorra)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### La Massana parish and malformed source key

- For `AD400`, GeoNames identifies La Massana as `AD-04`; [OpenStreetMap's reverse lookup](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=42.544167&lon=1.516389&zoom=10&addressdetails=1) confirms the recorded Wikipedia coordinate is in the same parish. The earlier geoBoundaries result `AD-05` conflicts with those sources and the [ISO parish mapping](https://en.wikipedia.org/wiki/ISO_3166-2:AD). The GeoNames population is an undated populated-place estimate, not the parish or postal-area population.
- The [Catalan Ràdio Valira article](https://ca.wikipedia.org/w/index.php?oldid=37877270) identifies an institution, not a town. Its source observation contains reversed key `200AD`; the view excludes that malformed key without asserting an automatic correction to `AD200` and retains the observation.
- [Andorra's numbering plan](https://en.wikipedia.org/wiki/Telephone_numbers_in_Andorra) describes a country code of `+376` and non-geographic number ranges, not parish-specific area codes; an empty area-code assignment should not be filled from the fixed-line leading digits.
- On 18 December 2026 the view deployment compared all eight prior rows and column metadata: only `AD400` state changed and `200AD` was excluded, leaving seven canonical rows.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country AD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AD;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country AD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AD;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries AD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AD;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries AD --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries AD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AD;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries AD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AD;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries AD --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AD;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_AD`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 15 observations and 8 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_AD].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| AD | AD-02 | AD100 | Canillo | 42.566378 | 1.600940 | 3041204 | 3292 |  | 🟢 |
| AD | AD-03 | AD200 | Encamp | 42.536111 | 1.582778 | 3040686 | 11223 |  | 🟢 |
| AD | AD-05 | AD300 | Ordino | 42.555000 | 1.533056 | 3039678 | 3066 |  | 🟢 |
| AD | AD-04 | AD400 | la Massana | 42.544167 | 1.516389 | 3040132 | 7211 |  | 🟢 |
| AD | AD-07 | AD500 | Andorra la Vella | 42.507222 | 1.522222 | 3041563 | 20430 |  | 🟢 |
| AD | AD-06 | AD600 | Sant Julià de Lòria | 42.470000 | 1.490000 | 3039163 | 8022 |  | 🟢 |
| AD | AD-08 | AD700 | les Escaldes | 42.508889 | 1.540833 | 3040051 | 15853 |  | 🟢 |

## Country navigation

- Previous: none
- [Next: Afghanistan (AF)](../../../asia/af/README.md)
