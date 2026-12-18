# Nigeria postal sources

## Country navigation

- [Previous: Norfolk Island (NF)](../../oceania/nf/README.md)
- [Next: Nicaragua (NI)](../../americas/central/ni/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for NG on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `NG`
- **Taxonomy folder:** `africa/ng`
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
|  NIPOST-DIGITAL | [NIPOST](https://postcode.gov.ng/) | API/web | 11-char building postcode; state letters | restricted/API key | medium  |
|  X-GNZ | [GeoNames](https://download.geonames.org/export/zip/{CC}.zip) | TSV zip | place; admin; latlon | CC BY 4.0 | high  |
|  X-GNG | [GeoNames gazetteer](https://download.geonames.org/export/dump/) | TSV zip | place; latlon; population | CC BY 4.0 | high  |
|  X-WD | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | medium  |
|  X-OSM | [OpenStreetMap](https://download.geofabrik.de/africa/) | PBF | addr:postcode; place; boundaries | ODbL | low  |

Candidates are cross-references, not blanket legal approval. No-source and restricted entries remain explicit blockers; do not scrape public finders without permission.

## Recommended starting point

NIPOST postcode (`nipost.gov.ng`); GN missing

## Licence and ingestion note

unknown

## Follow-up search

`NIPOST postcode list`

## Current database snapshot

- Postal-code source observations: **1609**
- Unique observed postal-code keys: **1609**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **1609**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **338**
- Statistical/reference places: **490**
- Ranked leading-city candidates: **4475**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/NG.zip) / [gazetteer](https://download.geonames.org/export/dump/NG.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/NG/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [GADM 4.1 fallback](https://gadm.org/download_country.html) - non-commercial restriction retained
- [Humanitarian Data Exchange admin boundaries](https://data.humdata.org/dataset/cod-ab) - dataset-specific licence
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country NG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country NG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries NG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries NG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NG;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries NG --connection "Server=.\SQLEXPRESS;Database=PostalCodes_NG;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_NG`.

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `341102`: [Achievers University](https://en.wikipedia.org/wiki/Achievers_University) -> [Owo](https://achievers.edu.ng/contact-us/); GeoNames place key `2325314`.
- `341104`: [Achievers University, Owo](http://www.wikidata.org/entity/Q129347521) -> [Owo](https://achievers.edu.ng/contact-us/); GeoNames place key `2325314`.
- `740272`: [Abubakar Tafawa Balewa University Laboratory](http://www.wikidata.org/entity/Q109667349) -> [Bauchi](https://www.wikidata.org/wiki/Q109667349); GeoNames place key `2347470`.
- `200005`: [University of Ibadan](https://en.wikipedia.org/wiki/University_of_Ibadan) -> [Ibadan](https://en.wikipedia.org/wiki/University_of_Ibadan); GeoNames place key `2339354`.
- `200255`: [Lead City University](https://en.wikipedia.org/wiki/Lead_City_University) -> [Ibadan](https://en.wikipedia.org/wiki/Lead_City_University); GeoNames place key `2339354`.
- `211271`: [Ajayi Crowther University](https://en.wikipedia.org/wiki/Ajayi_Crowther_University) -> [Oyo](https://www.wikidata.org/wiki/Q4699675); GeoNames place key `2325200`.
- `200212`: [Premier Hotel](https://en.wikipedia.org/wiki/Premier_Hotel) -> [Ibadan](https://en.wikipedia.org/wiki/Premier_Hotel); GeoNames place key `2339354`.
- `200261`: [First Technical University](http://www.wikidata.org/entity/Q90821503) -> [Ibadan](https://www.wikidata.org/wiki/Q90821503); GeoNames place key `2339354`.
- `340252`: [Federal University of Technology Akure](https://en.wikipedia.org/wiki/Federal_University_of_Technology_Akure) -> [Akure](https://en.wikipedia.org/wiki/Federal_University_of_Technology_Akure); GeoNames place key `2350841`.
- `700271`: [Bayero University Guest house](http://www.wikidata.org/entity/Q118724754) -> [Kano](https://www.wikidata.org/wiki/Q118724754); GeoNames place key `2335204`.
- `120101`: [Ijebu Ode](https://en.wikipedia.org/wiki/Ijebu_Ode) -> [Ijebu Ode](https://www.wikidata.org/wiki/Q1023726); GeoNames place key `2338400`.
- `520221`: [Uyo](https://en.wikipedia.org/wiki/Uyo) -> [Uyo](https://www.wikidata.org/wiki/Q1999000); GeoNames place key `2319480`.
- `660213`: [Jalingo](https://en.wikipedia.org/wiki/Jalingo) -> [Jalingo](https://www.wikidata.org/wiki/Q1023720); GeoNames place key `2336589`.

#### Current postal-code format validation

- The retained normalized formats are **legacy six numeric digits beginning with 1-9, or 11 alphanumeric characters beginning with two state letters** ([NIPOST](https://postcode.gov.ng/); [six-digit system](https://en.wikipedia.org/wiki/Postal_codes_in_Nigeria)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
- After filtering, 1,209 canonical keys remain from 1,609 raw observations; format compliance alone is not proof of assignment.

#### Postal-code evidence limitations

- The six-digit system is retained for historical observations even though Nigeria launched its 11-character digital system on 1 October 2026.
- The digital-code test is deliberately broad: its shape does not verify the state letters, remaining positions, assignment, or an observation's locality. No NIPOST digital postcodes have been independently imported.
- Wikidata institution postcode claims require independent verification; a plausible shape alone does not establish that a postcode is assigned to the institution.
- Some canonical cities still identify establishments or streets rather than localities; their postcode-to-locality associations require review before correction.
- Achievers University has conflicting Wikidata claims `341102` and `341104` ([first](https://www.wikidata.org/wiki/Q4673678), [second](https://www.wikidata.org/wiki/Q129347521)). An [authored journal affiliation](https://www.ovid.com/jnls/dm/fulltext/10.1097/dm-2024-00016~harnessing-ai-in-nursing-care-strategies-to-improve-patient) gives `341102` for its nursing department; this does not establish that `341104` is invalid for another part of the university. The official contact page confirms Owo but gives no postcode.
- The [Abubakar Tafawa Balewa University laboratory](https://www.wikidata.org/wiki/Q109667349) currently claims `740272`, while its cited street address contains `740101`. The original NCDC page returned HTTP 522; the exact facility postcode remains unverified. An earlier local observation contained `740211`.
- The reviewed Ijebu Ode (`120101`) and Uyo (`520221`) matches use GeoNames populated-place keys and estimates (360,000 and 436,606 respectively, with no stated year). Ijebu Ode's Wikidata population has no stated date and refers to an LGA item; Uyo's cites a [local-government-area source](https://www.citypopulation.de/en/nigeria/admin/akwa_ibom/NGA003031__uyo/). These matches do not independently verify the postcodes.
- For Jalingo (`660213`), Wikidata's uncited 2016 population equals the postcode. The canonical result instead uses the linked GeoNames populated-place estimate of 117,757, whose year is unspecified; it is not asserted to be current. The [local-government-area census and projections](https://www.citypopulation.de/en/nigeria/admin/taraba/NGA035007__jalingo/) refer to a different geography.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 1609 observations and 1609 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_NG].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| NG | NG-ED | 100000 | Omi Rooftop Benin | 6.293915 | 5.613735 |  |  |  | 🟡 |
| NG | NG-LA | 100001 | Lagos Mainland | 6.505900 | 3.378100 |  | 317980 |  | 🟡 |
| NG | NG-LA | 100011 | Ebute Ikorodu | 6.623217 | 3.573794 | 2344082 | 535619 |  | 🟢 |
| NG | NG-LA | 100213 | Shomolu | 6.532254 | 3.391711 | 2323090 | 154390 | +234 201 | 🟢 |
| NG | NG-OG | 100214 | Bato Chemical Laboratories Limited | 6.648201 | 3.401275 |  |  |  | 🟡 |
| NG | NG-LA | 100218 | Lagos | 6.513742 | 3.383820 | 2332459 | 15388000 | +234 201 | 🟢 |
| NG | NG-LA | 100225 | Abibuoko Street |  |  |  |  |  | 🟠 |
| NG | NG-LA | 100231 | Shomolu | 6.539200 | 3.384200 |  | 402992 |  | 🟡 |
| NG | NG-LA | 100232 | Narrative Landscape Press | 6.553409 | 3.367811 |  |  |  | 🟡 |
| NG | NG-LA | 100234 | Shomolu | 6.552560 | 3.387100 | 2323090 | 154390 | +234 201 | 🟢 |

## Country navigation

- [Previous: Norfolk Island (NF)](../../oceania/nf/README.md)
- [Next: Nicaragua (NI)](../../americas/central/ni/README.md)
