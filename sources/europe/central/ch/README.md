# Switzerland postal sources

## Country navigation

- [Previous: Cocos (Keeling) Islands (CC)](../../../asia/cc/README.md)
- [Next: Chile (CL)](../../../americas/south/cl/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [CH.zip](https://download.geonames.org/export/zip/CH.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for CH on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `CH`
- **Taxonomy folder:** `europe/central/ch`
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

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  CH-SWISSTOPO | [swisstopo Ortschaftenverzeichnis PLZ](https://data.geo.admin.ch/ch.swisstopo-vd.ortschaftenverzeichnis_plz/ortschaftenverzeichnis_plz/ortschaftenverzeichnis_plz_2056.csv.zip) | CSV zip | place; canton; coords(LV95) | OGD with attribution | H  |
|  CH-POST | [Swiss Post plz_verzeichnis](https://opendata.swiss/en/dataset/plz_verzeichnis) | CSV | place; canton | OGD | H  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

Swiss Post "Match" PLZ file (`post.ch`) and opendata.swiss PLZ dataset; GN CH

## Licence and ingestion note

Swiss Post publishes a free PLZ directory with terms, to confirm

## Follow-up search

`opendata.swiss PLZ Verzeichnis Post`

## Current database snapshot

- Postal-code source observations: **11888**
- Unique observed postal-code keys: **3419**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **3341**
- Google exact-postcode resolutions: **238**
- Telephone-area assignments: **664**
- Statistical/reference places: **7277**
- Ranked leading-city candidates: **52873**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,swisstopo-plz,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/CH.zip) / [gazetteer](https://download.geonames.org/export/dump/CH.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/CH/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### Current postal-code format validation

- The retained normalized format is **four numeric digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Switzerland)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country CH --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CH;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country CH --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CH;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries CH --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CH;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries CH --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries CH --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CH;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source swisstopo-plz --countries CH --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CH;Integrated Security=True;TrustServerCertificate=True;" --cache cache\swisstopo-plz`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries CH --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CH;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries CH --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CH;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_CH`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,swisstopo-plz,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 11888 observations and 3419 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_CH].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| CH | CH-VD | 1000 | Lausanne | 46.567488 | 6.680964 | 2659994 | 139111 | +41 21 | 🟢 |
| CH | CH-VD | 1001 | Lausanne | 46.533333 | 6.633333 | 2659994 | 139111 | +41 21 | 🟢 |
| CH | CH-VD | 1002 | Lausanne | 46.520556 | 6.634861 | 2659994 | 139111 | +41 21 | 🟢 |
| CH | CH-VD | 1003 | Lausanne | 46.520577 | 6.631877 | 2659994 | 139111 | +41 21 | 🟢 |
| CH | CH-VD | 1004 | Lausanne | 46.528291 | 6.618649 | 2659994 | 139111 | +41 21 | 🟢 |
| CH | CH-VD | 1005 | Lausanne | 46.520897 | 6.642754 | 2659994 | 139111 | +41 21 | 🟢 |
| CH | CH-VD | 1006 | Lausanne | 46.512854 | 6.633803 | 2659994 | 139111 | +41 21 | 🟢 |
| CH | CH-VD | 1007 | Lausanne | 46.517918 | 6.613555 | 2659994 | 139111 | +41 21 | 🟢 |
| CH | CH-VD | 1008 | Prilly | 46.545332 | 6.604381 | 2659136 | 10524 | +41 | 🟢 |
| CH | CH-VD | 1009 | Pully | 46.512521 | 6.660742 | 2659127 | 16263 | +41 | 🟢 |

## Country navigation

- [Previous: Cocos (Keeling) Islands (CC)](../../../asia/cc/README.md)
- [Next: Chile (CL)](../../../americas/south/cl/README.md)
