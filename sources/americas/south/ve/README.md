# Venezuela postal sources

## Country navigation

- [Previous: St Vincent and the Grenadines (VC)](../../north/vc/README.md)
- [Next: British Virgin Islands (VG)](../../north/vg/README.md)


## Navigation

- [Up: South Americas index](../README.md)
- [Continent index](../../README.md)
- [Global source taxonomy](../../../README.md)

## Free/global reference sources

- **GeoNames postal baseline:** No ${iso}.zip is currently listed in the [GeoNames postal index](https://download.geonames.org/export/zip/); do not infer availability from `allCountries.zip`.
- **Geoapify:** no current country archive is listed for VE on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `VE`
- **Taxonomy folder:** `americas/south/ve`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `R`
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| ipostel | IPOSTEL | https://ipostel.gob.ve | html | P:l; S:-; L:-; T:-; N:- | unverified | L |
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/{CC}.zip | TSV zip | place; State candidate; lat/lon | CC BY 4.0 | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |
| osm-geofabrik | OpenStreetMap | https://download.geofabrik.de/ | PBF | addr:postcode; place; boundaries | ODbL | M |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

IPOSTEL (`ipostel.gob.ve`); GN missing

## Licence and ingestion note

unknown

## Follow-up search

`Ipostel código postal lista`

## Current database snapshot

- Canonical observations: **126**
- Unique postcodes: **126**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **126**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **5**
- Statistical/reference places: **243**
- Ranked leading-city candidates: **139**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/VE.zip) / [gazetteer](https://download.geonames.org/export/dump/VE.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/VE/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country VE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country VE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries VE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries VE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VE;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries VE --connection "Server=.\SQLEXPRESS;Database=PostalCodes_VE;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_VE`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 126 observations and 126 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

``sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_VE].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
``

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| VE | VE-G | 0241 | Municipio Libertador | 10.056111 | -68.135833 |  | 166166 |  | 🟡 |
| VE | VE-B | 0283 | Municipio Sir Artur McGregor | 9.191667 | -65.007500 |  | 9768 |  | 🟡 |
| VE | VE-A | 1010A | Caracas | 10.506111 | -66.914444 | 3646738 | 3000000 |  | 🟢 |
| VE | VE-A | 1011 | Caracas | 10.513837 | -66.894690 | 3646738 | 3000000 |  | 🟢 |
| VE | VE-D | 1030 | Colonia Tovar | 10.416667 | -67.283333 |  | 21000 |  | 🟡 |
| VE | VE-A | 1053 | Caracas | 10.490300 | -66.890700 | 3646738 | 3000000 |  | 🟢 |
| VE | VE-M | 1073 | Petare | 10.483333 | -66.816667 | 3630297 | 364684 |  | 🟢 |
| VE | VE-M | 1080 | Municipio Baruta | 10.428889 | -66.873056 |  | 240755 |  | 🟡 |
| VE | VE-X | 1160 | La Guaira | 10.600000 | -66.933056 | 3637721 | 25259 |  | 🟢 |
| VE | VE-X | 1165 | Caraballeda | 10.616700 | -66.850000 | 3646767 | 37824 |  | 🟢 |

## Country navigation

- [Previous: St Vincent and the Grenadines (VC)](../../north/vc/README.md)
- [Next: British Virgin Islands (VG)](../../north/vg/README.md)
