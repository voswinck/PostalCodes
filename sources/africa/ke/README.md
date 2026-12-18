# Kenya postal sources

## Country navigation

- [Previous: Japan (JP)](../../asia/jp/README.md)
- [Next: Kyrgyzstan (KG)](../../asia/kg/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [KE.zip](https://download.geonames.org/export/zip/KE.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../international/geonames.md).
- **Geoapify:** no current country archive is listed for KE on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `KE`
- **Taxonomy folder:** `africa/ke`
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
|  GN-KE | [GeoNames](https://download.geonames.org/export/zip/KE.zip) | TSV | 890 rows/877 unique | CC BY 4.0 | medium  |
|  X-GNZ | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; admin; latlon | CC BY 4.0 | high  |
|  X-GNG | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TSV zip | place; latlon; population | CC BY 4.0 | high  |
|  X-WD | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | medium  |
|  X-OSM | [OpenStreetMap](https://download.geofabrik.de/africa/) | PBF | addr:postcode; place; boundaries | ODbL | low  |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

Posta Kenya; GN KE

## Licence and ingestion note

GN CC BY

## Follow-up search

`Posta Kenya postal codes list`

## Current database snapshot

- Postal-code source observations: **944**
- Unique observed postal-code keys: **891**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **54**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **93**
- Statistical/reference places: **335**
- Ranked leading-city candidates: **4273**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/KE.zip) / [gazetteer](https://download.geonames.org/export/dump/KE.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/KE/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `00621`: [Trademark Hotel](http://www.wikidata.org/entity/Q135652184) -> [Nairobi](https://www.trademark-hotel.com/contact/); GeoNames place key `184745`.
- `80302`: [Mpeketoni secondary school](http://www.wikidata.org/entity/Q136644439) -> [Mpeketoni](https://www.wikidata.org/wiki/Q136644439); GeoNames place key `10340477`.
- `00200`: [Institute of Advanced Technology](http://www.wikidata.org/entity/Q141783208) -> [Nairobi](https://www.wikidata.org/wiki/Q141783208); GeoNames place key `184745`.

#### Outstanding postal evidence

- For `80302`, the school observation is in Mpeketoni, Lamu County, while a GeoNames postal observation names Taveta. The postcode-to-place association needs independent verification.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country KE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country KE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries KE --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries KE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries KE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries KE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_KE;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_KE`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 944 observations and 891 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_KE].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| KE | KE-30 | 00100 | Nairobi | -1.286389 | 36.817222 | 184745 | 4397073 | +254 2 | 🟢 |
| KE | KE-30 | 00101 | Pumwani | -1.261500 | 36.790300 | 181501 | 29616 | +254 2 | 🟢 |
| KE | KE-30 | 00102 | Nairobi | -1.261500 | 36.790300 | 184745 | 4397073 | +254 2 | 🟢 |
| KE | KE-30 | 00200 | Nairobi | -1.282340 | 36.815740 | 184745 | 4397073 | +254 2 | 🟢 |
| KE | KE-10 | 00202 | Nairobi | -1.595000 | 36.650600 | 184745 | 4397073 | +254 | 🟢 |
| KE | KE-22 | 00204 | Athi River | -1.456300 | 36.978300 | 200787 | 81302 | +254 | 🟢 |
| KE | KE-10 | 00205 | Magadi | -1.901200 | 36.287000 | 188408 | 14529 | +254 | 🟢 |
| KE | KE-10 | 00206 | Kiserian | -1.427500 | 36.686500 | 191318 | 76903 | +254 | 🟢 |
| KE | KE-10 | 00207 | Ongata Rongai | -1.595000 | 36.650600 | 189723 | 172569 | +254 | 🟢 |
| KE | KE-10 | 00208 | Ngong |  |  | 183595 | 102323 |  | 🟡 |

## Country navigation

- [Previous: Japan (JP)](../../asia/jp/README.md)
- [Next: Kyrgyzstan (KG)](../../asia/kg/README.md)
