# Canada postal sources

## Country navigation

- [Previous: Belarus (BY)](../../../europe/east/by/README.md)
- [Next: Cocos (Keeling) Islands (CC)](../../../asia/cc/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [CA.zip](https://download.geonames.org/export/zip/CA.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify:** no current country archive is listed for CA on the [download page](https://www.geoapify.com/download-postal-codes/); keep the global service as a monitored reference.
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `CA`
- **Taxonomy folder:** `americas/north/ca`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `A`
- **Granularity:** A (FSA), U (paid)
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

| ID | Source | Access | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|---|
| statcan-fsa | Statistics Canada | https://www12.statcan.gc.ca/census-recensement/2021/geo/sip-pis/boundary-limites/files-fichiers/lfsa000b21a_e.zip | shapefile-zip | P:-; S:d; L:d(centroid); T:-; N:- | Open Government Licence-Canada (unverified) | M |
| geonames-zip | GeoNames | https://download.geonames.org/export/zip/CA.zip | tab-txt-zip | P:Y; S:Y; L:Y; T:-; N:- | CC BY 4.0 | H |
| nanpa-npa | NANPA | https://reports.nanpa.com/public/npa_report.csv | csv | P:-; S:-; L:-; T:p(province-level); N:- | terms unverified | H |
| canadapost | Canada Post | https://www.canadapost-postescanada.ca | commercial | P:r; S:r; L:r; T:-; N:- | restricted | H |
| fsa-letter-rule | derived | n/a | rule | P:-; S:d; L:-; T:-; N:- | n/a | H |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Canada Post (`canadapost.ca`) PCCF/postal database is commercial. Open fallback: Statistics Canada FSA boundaries (`www12.statcan.gc.ca`, 403 to my probe); GN CA, first part only

## Licence and ingestion note

Statistics Canada Open Licence for FSA boundaries; do not scrape Canada Post

## Follow-up search

`Statistics Canada forward sortation area boundary file`

## Current database snapshot

- Canonical observations: **8537**
- Unique postcodes: **8246**
- Separate detail-tier rows: **935807**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **6880**
- Google exact-postcode resolutions: **1**
- Telephone-area assignments: **7050**
- Statistical/reference places: **10641**
- Ranked leading-city candidates: **47764**
- Legacy country-specific DB objects: **0**
- Persisted sources: dedolist-ca-area-codes,dedolist-ca-postal,geonames-ca-full-detail,geonames-global-baseline,geonames-places,libphonenumber-geocoding,nanpa-npa,statcan-2021-boundaries,wikidata-postal
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/CA.zip) / [gazetteer](https://download.geonames.org/export/dump/CA.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/CA/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset
- [Canada Post FSA listing PDF](https://www.canadapost-postescanada.ca/scp/doc/fr/soutien/bc/stpn/liste-des-rta-avril-2022.pdf) - official April 2022 facility reference
- [Statistics Canada postal-city gist](https://gist.github.com/skylarmt/4bb1e1c09ca7479fce86b30116f4e346) - description/code; no machine-readable payload found
- [dedolist Canadian postal codes](https://github.com/dedolist/open-data/tree/master/data/business/postal-codes-canada) - repository terms retained
- [dedolist Canadian area codes](https://github.com/dedolist/open-data/tree/master/data/business/area-codes-canada) - repository terms retained
- [Statistics Canada FSA boundary/statistics guide](https://www150.statcan.gc.ca/n1/pub/92-179-g/92-179-g2021001-eng.htm) - official Open Licence; official archives supplied by user
- [Statistics Canada 2021 FSA boundary file](https://www12.statcan.gc.ca/census-recensement/2021/geo/sip-pis/boundary-limites/files-fichiers/lfsa000b21a_e.zip) - official shapefile; ingested from supplied archive

#### Canada source comparison

- The dedolist postal CSV and JSON each contain 62,196 rows and normalize to the same record set.
- The area-code CSV and JSON each contain 675 rows. CSV was selected because the JSON file contains mojibake in Quebec/Cote names.
- The dedolist postal file yielded 35,131 valid, de-duplicated six-character postal codes after rejecting malformed rows.
- The user-provided official 2021 CBF archives were ingested directly: provinces/territories, census subdivisions, population centres, FSAs and dissemination areas.
- Statistics Canada's page still protects automated direct downloads with Cloudflare, but the supplied official archives avoided scraping or token reuse and provided the intended machine-readable source.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-ca-area-code-geolocation --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\ca-area-codes`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run-detail --source dedolist-ca-postal --countries CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\detail\dedolist-ca-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run-detail --source geonames-ca-full-detail --countries CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\detail\geonames-ca-full-detail`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries CA --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-nanpa-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\nanpa`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-statcan-boundaries --directory cache\statcan-boundaries --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;"`

The commands were executed in this pass. Persisted source IDs are listed above; sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_CA`.

## Implementation record

- Retrieval: Persisted from dedolist-ca-area-codes,dedolist-ca-postal,geonames-ca-full-detail,geonames-global-baseline,geonames-places,libphonenumber-geocoding,nanpa-npa,statcan-2021-boundaries,wikidata-postal; this run supersedes prior research-only status.
- Parsing: The registered adapter validated and persisted the recorded observations without rejected rows.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 8537 observations and 8246 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_CA].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The Quality check is a deterministic completeness emoji generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and international area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | InternationalAreaCode | Quality check |
|---|---|---|---|---|---|---|---|---|---|
| CA |  | 05673 | Northern Forest Canoe Trail | 43.925000 | -74.477900 |  |  | +1 343 | 🟠 |
| CA | CA-AB | 13750 | Woodcroft | 53.566858 | -113.558450 | 6184075 | 2598 | +1 587 | 🟢 |
| CA | CA-ON | 15531 | Amherstburg | 42.100138 | -83.100400 | 5884472 | 13910 | +1 226 | 🟢 |
| CA | CA-QC | 23194 | Chisasibi | 53.833333 | -78.993889 | 5921588 | 5397 |  | 🟢 |
| CA | CA-QC | 2423027 | Q125918955 |  |  |  |  |  | 🟠 |
| CA | CA-ON | 2712359 | Sagamok | 46.158200 | -82.100720 | 3557071 |  | +1 705 | 🟢 |
| CA | CA-NT | 32409 | Sand Hills | 71.755250 | -124.245760 |  |  |  | 🟡 |
| CA | CA-ON | 3340033499 | Pickering | 43.906944 | -79.130833 | 6104111 | 91771 | +1 289 | 🟢 |
| CA | CA-NB | 5B | Saint Andrews | 45.073989 | -67.052089 | 6137411 | 2048 | +1 506 | 🟢 |
| CA | CA-QC | 6128 | Dollard-Des Ormeaux | 45.507896 | -73.809639 | 5940956 | 48930 | +1 418 | 🟢 |

## Country navigation

- [Previous: Belarus (BY)](../../../europe/east/by/README.md)
- [Next: Cocos (Keeling) Islands (CC)](../../../asia/cc/README.md)
