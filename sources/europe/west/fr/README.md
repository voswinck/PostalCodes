# France postal sources

## Country navigation

- [Previous: Faroe Islands (FO)](../../north/fo/README.md)
- [Next: United Kingdom (GB)](../../north/gb/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [FR.zip](https://download.geonames.org/export/zip/FR.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify free archive:** [country download portal](https://www.geoapify.com/data-share/postcodes/) — currently listed for this country; source-specific licence and attribution apply. See the [Geoapify source note](../../../international/geoapify-postal-codes.md).
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `FR`
- **Taxonomy folder:** `europe/west/fr`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** S (commune), U (BAN)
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

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  FR-LAPOSTE | [Base officielle des codes postaux](https://data.laposte.fr/data-fair/api/v1/datasets/laposte-hexasmal/raw) | CSV | postcode; commune; INSEE | Licence Ouverte v2 | H  |
|  G1 | [GeoNames postal](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; latlon; admin | CC BY 4.0 | M  |
|  G2 | [Eurostat TERCET postcode-NUTS](https://gisco-services.ec.europa.eu/tercet/flat-files) | CSV zip | state via NUTS3 | verify current Eurostat terms | M  |
|  G3 | [Wikidata SPARQL](https://query.wikidata.org/sparql) | JSON API | iso3166-2; phone; population; coordinates | CC0 | M  |
|  G4 | [Eurostat GISCO LAU](https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/local-administrative-units) | GeoJSON/CSV | population for place disambiguation | verify current Eurostat terms | M  |

Candidates are cross-references, not blanket legal approval. Shared and country-specific sources are selected by field; do not scrape public lookup pages in bulk.

## Recommended starting point

`https://www.data.gouv.fr/fr/datasets/base-officielle-des-codes-postaux/` (HTTP 200); La Poste dataset on the same portal; BAN (`adresse.data.gouv.fr`)

## Licence and ingestion note

Licence Ouverte / ODbL on the La Poste dataset, to confirm

## Follow-up search

`base officielle des codes postaux La Poste data.gouv`

## Current database snapshot

- Postal-code source observations: **86801**
- Unique observed postal-code keys: **20415**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **250**
- Telephone-area assignments: **5408**
- Statistical/reference places: **104424**
- Ranked leading-city candidates: **652412**
- Legacy country-specific DB objects: **0**
- Persisted sources: eurostat-lau-2023,fr-commune-references,french-postal-code,fr-telephone-zones,geoboundaries-adm1,geonames-global-baseline,geonames-places
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/FR.zip) / [gazetteer](https://download.geonames.org/export/dump/FR.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/FR/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [Eurostat/GISCO LAU 2023](https://gisco-services.ec.europa.eu/distribution/v2/lau/csv/LAU_RG_01M_2023_4326.csv) - Eurostat reuse
- [Eurostat TERCET postcode crosswalk](https://gisco-services.ec.europa.eu/tercet/flat-files) - Eurostat/GISCO reuse
- [NUTS classification](https://ec.europa.eu/eurostat/web/nuts) - Eurostat reuse

#### France CEDEX postal-code normalization

- French postal codes remain five numeric digits; CEDEX is a recipient/post-office label and belongs with the city name ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_France#CEDEX)).
- GeoNames ingestion now moves a trailing CEDEX label and optional numeric suffix into City, preserving the five-digit postcode and source-record lineage.
- Canonical City and LeadingCity preserve a CEDEX city label instead of replacing it with a municipality match.
- The refreshed French canonical view retains CEDEX on **14331** rows.
- The canonical view excludes non-five-digit French keys such as AIR, SP 07 and CITYSSIMO while retaining those raw source observations for audit.
- Re-ingesting the French GeoNames archive produced **14,332** CEDEX city observations and reduced duplicate canonical postcode keys from 20,419 to 20,415 before format filtering.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country FR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country FR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-eurostat-lau --countries FR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\eurostat-lau`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-fr-references --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\fr-commune-references`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source french-postal-code --countries FR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\french-postal-code`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-fr-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FR;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries FR --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries FR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries FR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_FR;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_FR`.

## Implementation record

- Retrieval: Currently persisted sources include eurostat-lau-2023,fr-commune-references,french-postal-code,fr-telephone-zones,geoboundaries-adm1,geonames-global-baseline,geonames-places.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 86801 observations and 20415 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_FR].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| FR | FR-ARA | 01000 | Bourg-en-Bresse | 46.203218 | 5.230194 | 01053 | 42372 | +33 5 | 🟢 |
| FR | FR-84 | 01001 | Bourg-en-Bresse CEDEX | 46.205700 | 5.225800 | 3031009 | 45340 | +33 | 🟢 |
| FR | FR-84 | 01002 | Bourg-en-Bresse CEDEX | 46.205700 | 5.225800 | 3031009 | 45340 | +33 | 🟢 |
| FR | FR-84 | 01003 | Bourg-en-Bresse CEDEX | 46.205700 | 5.225800 | 3031009 | 45340 | +33 | 🟢 |
| FR | FR-84 | 01004 | Bourg-en-Bresse CEDEX | 46.205700 | 5.225800 | 3031009 | 45340 | +33 | 🟢 |
| FR | FR-84 | 01005 | Bourg-en-Bresse CEDEX | 46.205700 | 5.225800 | 3031009 | 45340 | +33 | 🟢 |
| FR | FR-84 | 01006 | Bourg-en-Bresse CEDEX | 46.205700 | 5.225800 | 3031009 | 45340 | +33 | 🟢 |
| FR | FR-84 | 01007 | Bourg-en-Bresse CEDEX | 46.205700 | 5.225800 | 3031009 | 45340 | +33 | 🟢 |
| FR | FR-84 | 01008 | Bourg-en-Bresse CEDEX | 46.205700 | 5.225800 | 3031009 | 45340 | +33 | 🟢 |
| FR | FR-84 | 01009 | Bourg-en-Bresse CEDEX | 46.205700 | 5.225800 | 3031009 | 45340 | +33 | 🟢 |

## Country navigation

- [Previous: Faroe Islands (FO)](../../north/fo/README.md)
- [Next: United Kingdom (GB)](../../north/gb/README.md)
