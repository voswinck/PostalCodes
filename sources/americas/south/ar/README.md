# Argentina postal sources

## Country navigation

- [Previous: Antarctica (AQ)](../../../international/aq/README.md)
- [Next: American Samoa (AS)](../../../oceania/as/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [AR.zip](https://download.geonames.org/export/zip/AR.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for AR on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `AR`
- **Taxonomy folder:** `americas/south/ar`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A (CP), U (CPA)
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
|  geonames-zip | [GeoNames](https://download.geonames.org/export/zip/AR.zip) | tab-txt-zip | P:Y; S:p; L:Y; T:-; N:- | CC BY 4.0 | H  |
|  georef-ar | [Argentina Gov (datos.gob.ar)](https://apis.datos.gob.ar/georef/api/localidades) | json-api | P:Y; S:Y; L:Y; T:-; N:- | likely CC BY 4.0 (unverified) | M  |
|  correo-argentino-cpa | [Correo Argentino](https://www.correoargentino.com.ar/formularios/cpa) | html | P:l; S:l; L:-; T:-; N:- | restricted | M  |
|  indec | [INDEC](https://www.indec.gob.ar) | csv/xls | P:-; S:Y; L:-; T:-; N:Y | unverified | M  |
|  wikidata | [Wikidata](https://query.wikidata.org/sparql) | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M  |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Correo Argentino (`correoargentino.com.ar`) CPA; GN AR (first 5 positions only)

## Licence and ingestion note

Full CPA data is licensed

## Follow-up search

`Correo Argentino CPA base de datos licencia`

## Current database snapshot

- Postal-code source observations: **25817**
- Unique observed postal-code keys: **5941**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **5557**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **474**
- Statistical/reference places: **1227**
- Ranked leading-city candidates: **45065**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,ign-ar-provincia,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/AR.zip) / [gazetteer](https://download.geonames.org/export/dump/AR.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/AR/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `C1022AAB`: [Salón Imperio del Hotel Savoy](http://www.wikidata.org/entity/Q56826729) -> [Buenos Aires](https://www.wikidata.org/wiki/Q56826729); GeoNames place key `3435910`.
- `C1129AAA`: [Bar del Alvear Palace Hotel](http://www.wikidata.org/entity/Q56826349) -> [Buenos Aires](https://www.wikidata.org/wiki/Q56826349); GeoNames place key `3435910`.
- `C1426BMC`: [Embassy of Germany, Buenos Aires](http://www.wikidata.org/entity/Q58270639) -> [Buenos Aires](https://www.wikidata.org/wiki/Q58270639); GeoNames place key `3435910`.
- `C1042`: [Museo Beatle](http://www.wikidata.org/entity/Q30084628) -> [Buenos Aires](https://www.wikidata.org/wiki/Q30084628); GeoNames place key `3435910`.
- `C1042AAP`: [Museo Beatle](http://www.wikidata.org/entity/Q30084628) -> [Buenos Aires](https://www.wikidata.org/wiki/Q30084628); GeoNames place key `3435910`.
- `C1058AAJ`: [Museo de Informática de la República Argentina](http://www.wikidata.org/entity/Q16609930) -> [Buenos Aires](https://www.wikidata.org/wiki/Q16609930); GeoNames place key `3435910`.
- `C1065`: [Buenos Aires Museo](http://www.wikidata.org/entity/Q2835568) -> [Buenos Aires](https://www.wikidata.org/wiki/Q2835568); GeoNames place key `3435910`.
- `C1065AAA`: [Buenos Aires Museo](http://www.wikidata.org/entity/Q2835568) -> [Buenos Aires](https://www.wikidata.org/wiki/Q2835568); GeoNames place key `3435910`.
- `C1104AJN`: [Iser Museo](http://www.wikidata.org/entity/Q84515711) -> [Buenos Aires](https://www.wikidata.org/wiki/Q84515711); GeoNames place key `3435910`.
- `C1147AAO`: [Museo de Arte Contemporáneo Buenos Aires](https://en.wikipedia.org/wiki/Museum_of_Contemporary_Art_of_Buenos_Aires) -> [Buenos Aires](https://en.wikipedia.org/wiki/Museum_of_Contemporary_Art_of_Buenos_Aires); GeoNames place key `3435910`.
- `C1215ACM`: [Museo Carlos Gardel, Buenos Aires](http://www.wikidata.org/entity/Q21480852) -> [Buenos Aires](https://www.wikidata.org/wiki/Q21480852); GeoNames place key `3435910`.
- `C1405ALD`: [Museo de Esculturas Luis Perlotti](http://www.wikidata.org/entity/Q21573457) -> [Buenos Aires](https://www.wikidata.org/wiki/Q21573457); GeoNames place key `3435910`.
- `C1425ASC`: [Museo del Libro y de la Lengua Horacio González](http://www.wikidata.org/entity/Q20639610) -> [Buenos Aires](https://www.wikidata.org/wiki/Q20639610); GeoNames place key `3435910`.
- `C1431AQG`: [Museo Histórico Cornelio de Saavedra](http://www.wikidata.org/entity/Q9046839) -> [Buenos Aires](https://www.wikidata.org/wiki/Q9046839); GeoNames place key `3435910`.
- `A4400EFB`: [Museo de Arte Contemporáneo de Salta](http://www.wikidata.org/entity/Q6033843) -> [Salta](https://www.wikidata.org/wiki/Q6033843); GeoNames place key `3838233`.
- `B1642`: [Library Museum and Municipal Historical Archive of San Isidro Dr. Horacio Beccar Varela](http://www.wikidata.org/entity/Q84501523) -> [San Isidro](https://www.wikidata.org/wiki/Q84501523); GeoNames place key `3428992`.
- `B1642DMD`: [Library Museum and Municipal Historical Archive of San Isidro Dr. Horacio Beccar Varela](http://www.wikidata.org/entity/Q84501523) -> [San Isidro](https://www.wikidata.org/wiki/Q84501523); GeoNames place key `3428992`.
- `B1648DVN`: [museo en Tigre, Buenos Aires, Argentina](http://www.wikidata.org/entity/Q60829976) -> [Tigre](https://www.wikidata.org/wiki/Q60829976); GeoNames place key `3427761`.
- `B1900AVK`: [Museo de Bellas Artes](http://www.wikidata.org/entity/Q18416994) -> [La Plata](https://www.wikidata.org/wiki/Q18416994); GeoNames place key `3432043`.
- `B7600HJB`: [Museo Municipal de Ciencias Naturales Lorenzo Scaglia](http://www.wikidata.org/entity/Q84504617) -> [Mar del Plata](https://www.wikidata.org/wiki/Q84504617); GeoNames place key `3430863`.
- `B7635`: [Museo de Ciencias Naturales Gesué Pedro Noseda](http://www.wikidata.org/entity/Q84504862) -> [Lobería](https://www.wikidata.org/wiki/Q84504862); GeoNames place key `3431321`.
- `B7635BWC`: [Museo de Ciencias Naturales Gesué Pedro Noseda](http://www.wikidata.org/entity/Q84504862) -> [Lobería](https://www.wikidata.org/wiki/Q84504862); GeoNames place key `3431321`.
- `B8000`: [Museo de Arte Contemporáneo de Bahía Blanca](http://www.wikidata.org/entity/Q18221293) -> [Bahía Blanca](https://www.wikidata.org/wiki/Q18221293); GeoNames place key `3865086`.
- `B8000HQJ`: [Museo de Arte Contemporáneo de Bahía Blanca](http://www.wikidata.org/entity/Q18221293) -> [Bahía Blanca](https://www.wikidata.org/wiki/Q18221293); GeoNames place key `3865086`.

#### Current postal-code format validation

- The retained normalized format is **NNNN, ANNNN, or ANNNNAAA; the four-digit base remains in use** ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Argentina)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.

#### Boundary source correction

- In [geoBoundaries ARG-ADM1-28365195](https://www.geoboundaries.org/api/current/gbOpen/ARG/ADM1/), the Buenos Aires Province and Entre Ríos polygon labels are swapped, and La Rioja is labelled `La Roja`. The importer corrects only the identified features when their original labels and missing ISO codes match; other versions retain their own labels.
- Province resolution uses both coordinates from the same highest-priority non-excluded observation. Reprocessing replaces stale derived geoBoundaries resolutions without deleting source observations.
- The refreshed local snapshot contains 4,852 geoBoundaries postcode-state resolutions; this is not an authoritative postcode-to-province directory.
- The official IGN province import produced 5,923 state resolutions from 5,929 eligible postcode observations in the local snapshot; geoBoundaries resolutions and raw observations are retained. The canonical view applies IGN only while the matching observation and coordinates remain unchanged.
- Boundary-based state assignments remain provisional: some conflict with the province indicated by a letter-prefixed postcode, including Buenos Aires Province localities assigned to the autonomous city. Do not treat either signal alone as definitive; compare an authoritative boundary and postal directory before changing those records.
- Argentina's [Georef location API](https://apis.datos.gob.ar/georef/api/ubicacion?lat=-34.5202&lon=-58.5522) identifies the San Isidro example as Buenos Aires Province. The [IGN province WFS](https://www.ign.gob.ar/NuestrasActividades/InformacionGeoespacial/CapasSIG) offers official EPSG:4326 polygons; its [capabilities](https://wms.ign.gob.ar/geoserver/ign/ows?service=WFS&version=1.1.0&request=GetCapabilities) state that its published information may be freely reused under Law 27,275, without naming a separate licence.
- `B1603ALO` and `B1650KNA` need coordinate review: the institutional addresses indicate Buenos Aires Province, but the recorded coordinates fall in the autonomous city. Do not override based on postcode letters alone.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-argentina-ign-state --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\ign-argentina`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries AR --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries AR --connection "Server=.\SQLEXPRESS;Database=PostalCodes_AR;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_AR`.

## Implementation record

- Retrieval: Currently persisted sources include geoboundaries-adm1,geonames-global-baseline,geonames-places,ign-ar-provincia,libphonenumber-geocoding,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 25817 observations and 5941 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_AR].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| AR | AR-C | 1000 | Buenos Aires | -34.604248 | -58.369593 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1001 | Buenos Aires | -34.587982 | -58.383612 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1002 | Buenos Aires | -34.600085 | -58.371446 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1003 | Buenos Aires | -34.604788 | -58.372490 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1004 | Buenos Aires | -34.597693 | -58.374140 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1005 | Buenos Aires | -34.602699 | -58.375353 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1006 | Buenos Aires | -34.600578 | -58.376678 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1007 | Buenos Aires | -34.596850 | -58.378287 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1008 | Buenos Aires | -34.594396 | -58.379885 | 3435910 | 2891082 |  | 🟢 |
| AR | AR-C | 1010 | Buenos Aires | -34.593642 | -58.382892 | 3435910 | 2891082 |  | 🟢 |

## Country navigation

- [Previous: Antarctica (AQ)](../../../international/aq/README.md)
- [Next: American Samoa (AS)](../../../oceania/as/README.md)
