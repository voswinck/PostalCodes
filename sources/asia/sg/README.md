# Singapore postal sources

## Country navigation

- [Previous: Sweden (SE)](../../europe/north/se/README.md)
- [Next: Saint Helena (SH)](../../africa/sh/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [SG.zip](https://download.geonames.org/export/zip/SG.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for SG on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `SG`
- **Taxonomy folder:** `asia/sg`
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

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  GN-ZIP | [GeoNames SG](https://download.geonames.org/export/zip/SG.zip) | tsv | postcode;street;lat;lon | CC BY 4.0 | M  |
|  ONEMAP | [OneMap search API](https://www.onemap.gov.sg/apidocs/) | json API | SEARCHVAL;POSTAL;LATITUDE;LONGITUDE | SG Open Data Licence (unverified) | M  |
|  GN-DUMP | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TXT zip | place; admin; latlon; population | CC BY 4.0 | H  |
|  WIKIDATA-ISO | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO 3166-2; area code; population | CC0 | M  |
|  LIBPHONENUMBER | [libphonenumber](https://github.com/google/libphonenumber/tree/master/resources/geocoding) | metadata | prefix to place | Apache 2.0 | M  |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Singapore Post (`singpost.com`); data.gov.sg / OneMap; GN SG

## Licence and ingestion note

data.gov.sg Singapore Open Data Licence, verify; `mti.gov.sg` returned 200

## Follow-up search

`OneMap SG postal code open data`

## Current database snapshot

- Postal-code source observations: **121728**
- Unique observed postal-code keys: **121157**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **574**
- Google exact-postcode resolutions: **17**
- Telephone-area assignments: **0**
- Statistical/reference places: **133**
- Ranked leading-city candidates: **875911**
- Legacy country-specific DB objects: **0**
- Persisted sources: geonames-global-baseline,geonames-places,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/SG.zip) / [gazetteer](https://download.geonames.org/export/dump/SG.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/SG/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence

#### Current postal-code format validation

- The retained normalized format is **six numeric digits; older district formats are obsolete** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Singapore)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country SG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country SG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries SG --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries SG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries SG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries SG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_SG;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_SG`.

## Implementation record

- Retrieval: Currently persisted sources include geonames-global-baseline,geonames-places,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 121728 observations and 121157 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_SG].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| SG |  | 009567 | The Barracks Hotel Sentosa by Far East Hospitality | 1.252839 | 103.820740 |  |  |  | 🟠 |
| SG |  | 018906 | Straits Boulevard | 1.275800 | 103.849600 |  |  | +65 | 🟠 |
| SG |  | 018907 | Straits Boulevard | 1.274900 | 103.851700 |  |  | +65 | 🟠 |
| SG |  | 018910 | Margaret Drive | 1.279600 | 103.869000 | 13118122 | 24160 | +65 | 🟡 |
| SG |  | 018915 | Central Boulevard | 1.273700 | 103.860100 |  |  | +65 | 🟠 |
| SG |  | 018916 | Central Boulevard | 1.279800 | 103.851500 |  |  | +65 | 🟠 |
| SG |  | 018925 | Park Street | 1.276400 | 103.854600 |  |  | +65 | 🟠 |
| SG |  | 018926 | Park Street | 1.276300 | 103.855400 |  |  | +65 | 🟠 |
| SG |  | 018927 | Park Street | 1.275200 | 103.853700 |  |  | +65 | 🟠 |
| SG |  | 018928 | Park Street | 1.277700 | 103.850300 |  |  | +65 | 🟠 |

## Country navigation

- [Previous: Sweden (SE)](../../europe/north/se/README.md)
- [Next: Saint Helena (SH)](../../africa/sh/README.md)
