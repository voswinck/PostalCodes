# Indonesia postal sources

## Country navigation

- [Previous: Hungary (HU)](../../europe/central/hu/README.md)
- [Next: Ireland (IE)](../../europe/north/ie/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [ID.zip](https://download.geonames.org/export/zip/ID.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for ID on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `ID`
- **Taxonomy folder:** `asia/id`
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
|  GN-ZIP | [GeoNames ID](https://download.geonames.org/export/zip/ID.zip) | tsv | postcode;kelurahan;admin1;lat;lon | CC BY 4.0 | M  |
|  GN-DUMP | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TXT zip | place; admin; latlon; population | CC BY 4.0 | H  |
|  WIKIDATA-ISO | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO 3166-2; area code; population | CC0 | M  |
|  LIBPHONENUMBER | [libphonenumber](https://github.com/google/libphonenumber/tree/master/resources/geocoding) | metadata | prefix to place | Apache 2.0 | M  |
|  ITU-E164 | [ITU national numbering plans](https://www.itu.int/oth/T0202.aspx) | PDF/HTML | numbering plan | ITU terms | M  |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Pos Indonesia (`posindonesia.co.id`); GN ID; BPS

## Licence and ingestion note

GN CC BY

## Follow-up search

`Pos Indonesia kode pos database`

## Current database snapshot

- Postal-code source observations: **85683**
- Unique observed postal-code keys: **9142**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **3749**
- Wikidata observations: **4625**
- Google exact-postcode resolutions: **177**
- Telephone-area assignments: **1720**
- Statistical/reference places: **552**
- Ranked leading-city candidates: **15368**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/ID.zip) / [gazetteer](https://download.geonames.org/export/dump/ID.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/ID/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence

#### Current postal-code format validation

- The retained normalized format is **five numeric digits beginning with 1-9** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Indonesia)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `10120`: [Amaris Hotel Juanda - Jakarta](http://www.wikidata.org/entity/Q115795487) -> [Jakarta](https://www.wikidata.org/wiki/Q115795487); GeoNames place key `1642911`.
- `10140`: [RedDoorz Plus @ Cideng Barat](http://www.wikidata.org/entity/Q111138877) -> [Jakarta](https://www.wikidata.org/wiki/Q111138877); GeoNames place key `1642911`.
- `10150`: [Nite & Day Jakarta Roxy](http://www.wikidata.org/entity/Q111138561) -> [Jakarta](https://www.wikidata.org/wiki/Q111138561); GeoNames place key `1642911`.
- `10160`: [CAN’S Gallery](http://www.wikidata.org/entity/Q109745117) -> [Jakarta](https://www.wikidata.org/wiki/Q109745117); GeoNames place key `1642911`.
- `10220`: [Ayana Midplaza Jakarta Hotel](http://www.wikidata.org/entity/Q111138527) -> [Jakarta](https://www.ayana.com/jakarta/ayana-midplaza-jakarta/); GeoNames place key `1642911`.
- `10230`: [All Seasons Jakarta Thamrin](http://www.wikidata.org/entity/Q111138803) -> [Jakarta](https://all.accor.com/hotel/8307/index.en.shtml); GeoNames place key `1642911`.
- `10240`: [Ana Hotel Jakarta Thamrin](http://www.wikidata.org/entity/Q111138782) -> [Jakarta](https://www.wikidata.org/wiki/Q111138782); GeoNames place key `1642911`.

#### Reviewed observation exclusions

These source observations are retained for audit but excluded from the canonical view.

- `10110`: The hotel has competing Wikidata postcode claims 10110 and 12780, and its Pancoran address conflicts with the GeoNames Gambir observation for 10110; this hotel observation is excluded pending verification, not the postcode. [Evidence](https://www.wikidata.org/wiki/Q111138662).

#### Statistical geography

- The reviewed Jakarta GeoNames population describes Jakarta as a whole, not the smaller Central Jakarta administrative city or a postcode area.
- `10210` still exposes a securities company as City; its specific postcode-to-locality association needs independent verification.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country ID --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ID;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country ID --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ID;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries ID --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries ID --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ID;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries ID --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ID;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries ID --connection "Server=.\SQLEXPRESS;Database=PostalCodes_ID;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_ID`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 85683 observations and 9142 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_ID].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| ID | ID-JK | 10020 | Jakarta | -6.210172 | 106.821218 | 1642911 | 8540121 |  | 🟢 |
| ID | ID-JK | 10110 | Gambir | -6.177800 | 106.826900 |  |  | +62 | 🟡 |
| ID | ID-JK | 10120 | Jakarta | -6.167000 | 106.829000 | 1642911 | 8540121 |  | 🟢 |
| ID | ID-JK | 10130 | Harmoni | -6.162692 | 106.819920 |  |  |  | 🟡 |
| ID | ID-JK | 10140 | Jakarta | -6.164747 | 106.810164 | 1642911 | 8540121 |  | 🟢 |
| ID | ID-JK | 10150 | Jakarta | -6.167303 | 106.808433 | 1642911 | 8540121 |  | 🟢 |
| ID | ID-JK | 10160 | Jakarta | -6.175345 | 106.817157 | 1642911 | 8540121 |  | 🟢 |
| ID | ID-JK | 10210 | BRI Danareksa Sekuritas |  |  |  |  |  | 🟠 |
| ID | ID-JK | 10220 | Jakarta | -6.208900 | 106.819730 | 1642911 | 8540121 |  | 🟢 |
| ID | ID-JK | 10230 | Jakarta | -6.201414 | 106.822153 | 1642911 | 8540121 |  | 🟢 |

## Country navigation

- [Previous: Hungary (HU)](../../europe/central/hu/README.md)
- [Next: Ireland (IE)](../../europe/north/ie/README.md)
