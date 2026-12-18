# Myanmar postal sources

## Country navigation

- [Previous: North Macedonia (MK)](../../europe/south/mk/README.md)
- [Next: Mongolia (MN)](../mn/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for MM on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `MM`
- **Taxonomy folder:** `asia/mm`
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
|  GN-DUMP | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TXT zip | place; admin; latlon; population | CC BY 4.0 | H  |
|  WIKIDATA-ISO | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO 3166-2; area code; population | CC0 | M  |
|  LIBPHONENUMBER | [libphonenumber](https://github.com/google/libphonenumber/tree/master/resources/geocoding) | metadata | prefix to place | Apache 2.0 | M  |
|  ITU-E164 | [ITU national numbering plans](https://www.itu.int/oth/T0202.aspx) | PDF/HTML | numbering plan | ITU terms | M  |
|  OSM | [OpenStreetMap](https://download.geofabrik.de/asia.html) | PBF | addr:postcode; place; boundaries | ODbL | L  |
|  MYANMAR-NET | [Myanmar Net postal directory](https://myanmars.info/postal-code.html) | HTML | township; quarter/village tract; postcode | all rights reserved; bulk reuse unverified | unverified |

Candidates are cross-references, not blanket legal approval. Lookup sites, rate-limited APIs and restricted national address databases are recorded but not scraped in bulk.

## Recommended starting point

Myanma Posts; no GN

## Licence and ingestion note

unknown

## Follow-up search

`Myanmar postal codes list`

## Current database snapshot

- Postal-code source observations: **63**
- Unique observed postal-code keys: **62**
- Separate detail-tier rows: **4038**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **54**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **21**
- Statistical/reference places: **610**
- Ranked leading-city candidates: **273**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,mm-wikipedia-townships-reviewed,myanmar-osm-addresses,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/MM.zip) / [gazetteer](https://download.geonames.org/export/dump/MM.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/MM/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [ITU numbering plans](https://www.itu.int/oth/T0202.aspx) - ITU reference terms
- [Countries/states/cities database](https://github.com/dr5hn/countries-states-cities-database) - ODbL
- [CLDR subdivisions](https://www.unicode.org/Public/cldr/) - Unicode licence

#### Current postal-code format validation

- The retained normalized format is **five or six ASCII digits pending confirmation of the 2026 transition** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Myanmar)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Myanmar postal directory and unresolved quality

- [Myanmar Net's directory](https://myanmars.info/postal-code.html) links 15 regional pages and claims a 2026 six-digit update; its [Mandalay table](https://myanmars.info/postal-code/mandalay.html) distinguishes township from quarter or village tract. Its footer states all rights reserved; bulk reuse permission and an authoritative source for the claimed change remain unverified. It has not been bulk imported.
- [Wikipedia](https://en.wikipedia.org/wiki/Postal_codes_in_Myanmar) describes a five-digit system and may be outdated. Preserve both claims for review; a shape match or a hotel-directory claim does not establish a current postcode.
- [Aungmyethazan Township](https://en.wikipedia.org/wiki/Aungmyethazan_Township) is part of the city of Mandalay. Its coordinates describe the township, not each quarter; do not copy them as precise postcode coordinates.
- A review-only [OpenStreetMap](https://www.openstreetmap.org/copyright) import on 18 December 2026 retained 4,038 postcode-tagged objects covering 340 distinct five- or six-ASCII-digit codes; 355 malformed tags were rejected. These are individual, unverified OSM claims, not postal-authority assignments or municipality boundaries. The detail tier stores OSM object links and node coordinates, but no inferred city, state, population or address; way and relation bounding-box centers are not stored. The OSM import did not change canonical rows. Data is © OpenStreetMap contributors, ODbL; attribution and applicable share-alike obligations must be respected when redistributing.
- Repeat the live detail import with `dotnet run --project src\PostalCodes.Cli -- run-detail --source myanmar-osm-addresses --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;"`. The adapter queries the Myanmar country area via Overpass, validates the entire response for errors and structural completeness before writing and does not normalize punctuation or non-ASCII digits. This cannot prove that the source itself is complete. Imports upsert objects but do not remove previously imported objects whose tags disappear; failed runs can also leave completed batches. Treat this tier as historical review evidence, check ingestion-run status and independently verify claims before use. `--archive` may instead supply an Overpass JSON response produced by the same query; also supply its actual retrieval time using `--retrieved-at` in .NET round-trip format.
- Seventeen hotel-to-locality associations have been reviewed; visible observations retain the hotel as address detail. Three Nay Pyi Taw observations use `MM-18` rather than `MM-04` based on their recorded coordinates and OpenStreetMap administrative boundaries. The linked GeoNames populations are undated populated-place estimates, not postcode populations. Underlying hotel-directory postcode claims remain unverified; for `11131`, an [OpenStreetMap reverse lookup](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=16.776886&lon=96.148090&zoom=10&addressdetails=1) reports `11141` for the containing area, which does not establish the hotel's postcode.
- Eight Wikipedia township observations (`11121`, `11191`, `11201`, `11231`, `11232`, `11241`, `11441`, `11451`) now use Yangon as their city and retain the township in `Suburb/Address`. Their linked GeoNames value is an undated city estimate, not the township or postcode population; the Wikipedia postcode claims still need postal-authority confirmation. Coordinates remain the source's township-level points, not postal-area centroids.
- Nine additional reviewed Wikipedia claims (`11141`-`11143`, `11161`-`11163`, `11171`, `11221`, `11222`) are imported from the cited article revisions by [reviewed-yangon-wikipedia.sql](reviewed-yangon-wikipedia.sql). Their city is Yangon, the source township is retained as address detail, and coordinates are deliberately unset. All except `11163` also appear on individual OSM objects, sometimes with conflicting locality labels. Neither source proves current postal assignment. Wikipedia attribution and applicable CC BY-SA terms must be respected when redistributing.
- Ten reviewed source observations are excluded while retained for audit: a hotel in Mae Sot, Thailand; a Wikipedia postcode range incorrectly joined into one key; a country abbreviation treated as a postcode; `07171`, whose [An Taw village](https://www.wikidata.org/wiki/Q13080230) observation was incorrectly matched to Pyay; `001111`, `11031`, `11101`, `11221` and `11401`, whose hotel coordinates conflict with other evidence; and `11111`, a Rakhine hotel claim conflicting with [Wikipedia's Yangon township postcode](https://en.wikipedia.org/wiki/Sanchaung_Township). The `11221` Hotel Dingar coordinates duplicate Hotel Hazel's Mandalay coordinates; the separately imported Wikipedia township claim remains visible. To reproduce this replacement, import the relevant Myanmar entry from [reviewed-observation-exclusions.json](../../international/reviewed-observation-exclusions.json) with `import-reviewed-exclusions`; importing that entire file also applies its reviews to other countries. The [Governor's Residence](https://governorsresidence.com/contact-us/) identifies its address in Dagon Township, but the recorded coordinates and `11401` claim conflict with [OpenStreetMap](https://nominatim.openstreetmap.org/search?format=jsonv2&q=Governor%27s%20Residence%20Yangon&limit=5&addressdetails=1). [OpenStreetMap](https://nominatim.openstreetmap.org/search?format=jsonv2&q=Hotel%20Hazel%20Mandalay&limit=5&addressdetails=1) locates Hotel Hazel away from its recorded position, while [Wikipedia](https://en.wikipedia.org/wiki/Kyeemyindaing_Township) lists `11101` for a Yangon township. An Taw is in Thandwe Township; its postcode and an appropriate village-level statistical match need independent verification. GeoNames' Thandwe population of 133,484 matches the [2014 township population](https://en.wikipedia.org/wiki/Thandwe_Township), not necessarily the town or village. The provisional five-or-six-digit filter excluded two additional malformed keys. The remaining records require further review; completeness indicators below are not validation or evidence of currency.
- The libphonenumber import no longer derives a prefix from an unselected city candidate. Refreshing Myanmar removed the Thanlyin match from `11231`, `11232`, and `11441`. Remaining libphonenumber values are low-confidence number-prefix matches, not proof of a universal city area code or current postcode.
- The `07172` Hilton Ngapali observation remains unresolved: [OpenStreetMap's reverse lookup](https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=18.449649&lon=94.309387&zoom=16&addressdetails=1) places its coordinate in a village within Thandwe municipality, while [Wikipedia](https://en.wikipedia.org/wiki/Ngapali_Beach) describes Ngapali Beach as separate from Thandwe town. The available GeoNames Thandwe population describes the wider township, and the Ngapali place is not established as the resort's village; neither is a safe statistical match. The postcode needs independent confirmation.
- The `05081` monastery observation still has an establishment name in `City`. Its [own address](https://paauksociety.org/contact-us/) identifies Pyin Oo Lwin Township and nearby villages, but does not establish that it lies in Pyin Oo Lwin town; assigning the town's population would therefore be misleading. A locality-level correction remains necessary.
- For `07182`, [Kyeintali town](https://en.wikipedia.org/w/index.php?title=Kyeintali&oldid=1376585013) reports 5,871 people in 2014. The cited [2014 census report, table 1](https://themimu.info/sites/themimu.info/files/documents/TspProfiles_Census_KyeintaliST_2014_ENG.pdf#page=17), instead gives 5,878 for the subtownship's three wards and 23,581 for the whole subtownship. The seven-person discrepancy and whether the ward total exactly represents the town require further investigation; neither figure has been attached as a verified town population. The GeoNames place record uses the subtownship figure and the wrong state.
- The stored GeoNames Yangon and Kalaw statistical records have incorrect state codes; the reviewed associations explicitly use `MM-06` and `MM-17` respectively. Do not generalize those fixes to unreviewed records.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country MM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country MM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries MM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_MM -E -C -b -i sources\asia\mm\reviewed-yangon-wikipedia.sql`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run-detail --source myanmar-osm-addresses --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries MM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries MM --connection "Server=.\SQLEXPRESS;Database=PostalCodes_MM;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_MM`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-places,libphonenumber-geocoding,mm-wikipedia-townships-reviewed,myanmar-osm-addresses,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 63 observations and 62 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_MM].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| MM | MM-04 | 00952 | Mandalay | 21.987440 | 96.111770 | 1311874 | 1208099 | +95 2422 | 🟢 |
| MM | MM-01 | 02309 | Monywa | 22.109606 | 95.138381 | 1308522 | 182011 | +95 71470 | 🟢 |
| MM | MM-04 | 05011 | Mandalay | 21.979700 | 96.086800 | 1311874 | 1208099 | +95 2422 | 🟢 |
| MM | MM-04 | 05021 | Mandalay | 21.981499 | 96.105860 | 1311874 | 1208099 | +95 2422 | 🟢 |
| MM | MM-04 | 05041 | Mandalay | 21.944022 | 96.093301 | 1311874 | 1208099 | +95 2422 | 🟢 |
| MM | MM-04 | 05081 | Tat-oo Dhamma Yeikthar |  |  |  |  |  | 🟠 |
| MM | MM-16 | 07162 | Maei | 19.341360 | 94.138488 |  |  |  | 🟡 |
| MM | MM-16 | 07172 | Hilton Ngapali Resort & Spa | 18.449649 | 94.309387 |  |  |  | 🟡 |
| MM | MM-16 | 07182 | Kyeintali | 18.006111 | 94.490000 |  |  |  | 🟡 |
| MM | MM-04 | 100101 | Mandalay | 21.991700 | 96.122850 | 1311874 | 1208099 | +95 2422 | 🟢 |

## Country navigation

- [Previous: North Macedonia (MK)](../../europe/south/mk/README.md)
- [Next: Mongolia (MN)](../mn/README.md)
