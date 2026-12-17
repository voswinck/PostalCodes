# Greenland postal sources

## Country navigation

- [Previous: Gibraltar (GI)](../../../europe/south/gi/README.md)
- [Next: Guinea (GN)](../../../africa/gn/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [GL.zip](https://download.geonames.org/export/zip/GL.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for GL on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `GL`
- **Taxonomy folder:** `americas/north/gl`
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/GL.zip | tab-txt-zip | P:Y; S:p; L:p(anomaly 2412); T:-; N:- | CC BY 4.0 | M |
| post-greenland | Post Greenland | https://post.gl | html | P:l; S:-; L:-; T:-; N:- | unverified | L |
| statbank-greenland | Statistics Greenland | https://bank.stat.gl/ | px-web | P:-; S:-; L:-; T:-; N:Y | unverified | M |
| wikidata | Wikidata | https://query.wikidata.org/sparql | JSON API | ISO-3166-2; telephone; population; coordinates | CC0 | M |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | CSV | North American telephone plan | verify terms | H |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Post Greenland (`post.gl`); GN GL

## Licence and ingestion note

GN CC BY

## Follow-up search

`Post Greenland postnumre`

## Current database snapshot

- Canonical observations: **56**
- Unique postcodes: **38**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **18**
- Wikidata observations: **23**
- Google exact-postcode resolutions: **0**
- Telephone-area assignments: **26**
- Statistical/reference places: **94**
- Ranked leading-city candidates: **28**
- Legacy country-specific DB objects: **0**
- Persisted sources: geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/GL.zip) / [gazetteer](https://download.geonames.org/export/dump/GL.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/GL/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country GL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country GL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries GL --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries GL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries GL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GL;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries GL --connection "Server=.\SQLEXPRESS;Database=PostalCodes_GL;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_GL`.

## Implementation record

- Retrieval: Persisted from geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 56 observations and 38 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_GL].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| GL |  | 2412 | Santa Claus/Julemanden | 90.000000 | 0.000000 |  |  | +299 | 🟠 |
| GL | GL-SM | 3900 | Nuuk | 66.000000 | -40.000000 | 3421319 | 14798 | +299 31 | 🟢 |
| GL |  | 3900NUUK | Kalaallit Nunaata Radioa |  |  |  |  |  | 🔴 |
| GL | GL-AV | 3905 | Nuussuaq | 74.116700 | -57.066700 | 3422300 | 181 | +299 | 🟢 |
| GL | GL-QE | 3910 | Kangerlussuaq | 67.008611 | -50.689167 | 3419714 | 508 | +299 84 | 🟢 |
| GL | GL-QE | 3911 | Sisimiut | 66.500000 | -48.000000 | 3419842 | 5227 | +299 85 | 🟢 |
| GL | GL-QE | 3912 | Maniitsoq | 66.500000 | -48.000000 | 3421982 | 2534 | +299 81 | 🟢 |
| GL | GL-SM | 3913 | Tasiilaq | 65.615000 | -37.641000 | 3424607 | 1985 | +299 98 | 🟢 |
| GL | GL-SM | 3913TASIILAQ | Tiilerilaaq | 65.888889 | -37.779167 |  | 96 |  | 🟡 |
| GL |  | 3915 | Kulusuk | 65.566700 | -37.183300 | 3422225 | 241 | +299 | 🟡 |

## Country navigation

- [Previous: Gibraltar (GI)](../../../europe/south/gi/README.md)
- [Next: Guinea (GN)](../../../africa/gn/README.md)
