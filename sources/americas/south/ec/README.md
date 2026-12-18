# Ecuador postal sources

## Country navigation

- [Previous: Algeria (DZ)](../../../africa/dz/README.md)
- [Next: Estonia (EE)](../../../europe/north/ee/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [EC.zip](https://download.geonames.org/export/zip/EC.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for EC on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `EC`
- **Taxonomy folder:** `americas/south/ec`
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
|  geonames-zip | [GeoNames](https://download.geonames.org/export/zip/EC.zip) | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | M  |
|  correos-ec | Correos del Ecuador | html | P:l; S:-; L:-; T:-; N:- | unverified | L  |
|  wikidata | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M  |
|  nanpa-npa | [NANPA](https://reports.nanpa.com/public/npa_report.csv) | CSV | North American telephone plan | verify terms | H  |
|  osm-geofabrik | [OpenStreetMap](https://download.geofabrik.de/) | PBF | addr:postcode; place; boundaries | ODbL | M  |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Correos del Ecuador; GN EC

## Licence and ingestion note

GN CC BY

## Follow-up search

`Correos del Ecuador código postal lista`

## Current database snapshot

- Postal-code source observations: **1373**
- Unique observed postal-code keys: **1361**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **12**
- Wikidata observations: **148**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **3**
- Statistical/reference places: **127**
- Ranked leading-city candidates: **312**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/EC.zip) / [gazetteer](https://download.geonames.org/export/dump/EC.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/EC/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset

#### Current postal-code format validation

- The retained normalized format is **six ASCII digits** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Ecuador)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Cotopaxi boundary review

- The reviewed [geoBoundaries ADM1 dataset](https://www.geoboundaries.org/api/current/gbOpen/ECU/ADM1/) labels its Cotopaxi feature `780006B34708550650195` as `EC-H`, but [ISO 3166-2:EC](https://en.wikipedia.org/wiki/ISO_3166-2:EC) identifies Cotopaxi as `EC-X` and Chimborazo as `EC-H`. The importer corrects only the reviewed feature ID, name and provider code.
- The cached geometry SHA-256 is `D54569C905A41FA51F5777FE4B13A9EEB58B38B5404065F9E3D71F3CE574185E`. Of 96 local `EC-H` boundary resolutions, the currently selected observations put 48 exclusively in the Cotopaxi polygon and 48 exclusively in Chimborazo. This tests the source polygons, not independent boundary accuracy or postal assignment.
- [reviewed-cotopaxi-state.sql](reviewed-cotopaxi-state.sql) corrects the 48 reviewed source resolutions, guarding the source run, selected observation IDs and coordinates; four corrected keys are malformed administrative identifiers excluded by the postcode view. In a full-row comparison, only the state changed on 44 of 1,236 remaining canonical rows. Original provider codes and source observations are retained. Run `sqlcmd -S ".\SQLEXPRESS" -d PostalCodes_EC -E -C -b -i sources\americas\south\ec\reviewed-cotopaxi-state.sql` from the repository root.
- The format change excluded 125 malformed canonical keys, many of them administrative identifiers, without deleting their observations. Six digits alone do not prove assignment. Other invalid state codes and city/locality semantics remain to be reviewed.

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country EC --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EC;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country EC --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EC;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries EC --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries EC --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EC;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries EC --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EC;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries EC --connection "Server=.\SQLEXPRESS;Database=PostalCodes_EC;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_EC`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 1373 observations and 1361 unique observed keys, including any keys excluded from the canonical view.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_EC].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| EC | EC-A | 010101 | Cuenca | -2.882222 | -79.004444 | 3658666 | 636996 |  | 🟢 |
| EC | EC-A | 010102 | Cuenca | -2.900520 | -78.988540 | 3658666 | 636996 |  | 🟢 |
| EC | EC-A | 010103 | Cuenca_Totorocoha | -2.890500 | -78.981800 |  |  | +593 | 🟡 |
| EC | EC-A | 010104 | Cuenca_Totorocoha | -2.901600 | -78.990300 |  |  | +593 | 🟡 |
| EC | EC-A | 010105 | Cuenca_Cañaribamba | -2.881000 | -79.011700 |  |  | +593 | 🟡 |
| EC | EC-A | 010106 | Cuenca_San Blas | -2.852300 | -79.015800 |  |  | +593 | 🟡 |
| EC | EC-A | 010107 | Cuenca_El Sagrario | -2.862900 | -78.984000 |  |  | +593 | 🟡 |
| EC | EC-A | 010108 | Baños, Azuay | -2.921639 | -79.064583 |  | 16851 |  | 🟡 |
| EC | EC-A | 010109 | Cuenca_Bellavista | -2.866500 | -78.933400 |  |  | +593 | 🟡 |
| EC | EC-A | 010110 | Cuenca_Bellavista | -2.863900 | -78.890200 |  |  | +593 | 🟡 |

## Country navigation

- [Previous: Algeria (DZ)](../../../africa/dz/README.md)
- [Next: Estonia (EE)](../../../europe/north/ee/README.md)
