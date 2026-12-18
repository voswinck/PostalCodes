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

| ID | Source | Format | Fields | Licence | Confidence |
|---|---|---|---|---|---|
|  statcan-fsa | [Statistics Canada](https://www12.statcan.gc.ca/census-recensement/2021/geo/sip-pis/boundary-limites/files-fichiers/lfsa000b21a_e.zip) | shapefile-zip | P:-; S:d; L:d(centroid); T:-; N:- | Open Government Licence-Canada (unverified) | M  |
|  geonames-zip | [GeoNames](https://download.geonames.org/export/zip/CA.zip) | tab-txt-zip | P:Y; S:Y; L:Y; T:-; N:- | CC BY 4.0 | H  |
|  nanpa-npa | [NANPA](https://reports.nanpa.com/public/npa_report.csv) | csv | P:-; S:-; L:-; T:p(province-level); N:- | terms unverified | H  |
|  canadapost | [Canada Post](https://www.canadapost-postescanada.ca) | commercial | P:r; S:r; L:r; T:-; N:- | restricted | H  |
|  fsa-letter-rule | derived | rule | P:-; S:d; L:-; T:-; N:- | n/a | H  |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

Canada Post (`canadapost.ca`) PCCF/postal database is commercial. Open fallback: Statistics Canada FSA boundaries (`www12.statcan.gc.ca`, 403 to my probe); GN CA, first part only

## Licence and ingestion note

Statistics Canada Open Licence for FSA boundaries; do not scrape Canada Post

## Follow-up search

`Statistics Canada forward sortation area boundary file`

## Current database snapshot

- Postal-code source observations: **43662**
- Unique observed postal-code keys: **41398**
- Separate detail-tier rows: **935807**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **6880**
- Google exact-postcode resolutions: **1**
- Telephone-area assignments: **34573**
- Statistical/reference places: **10641**
- Ranked leading-city candidates: **118637**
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
- The dedolist postal file yielded 35,131 de-duplicated six-character candidates; 35,125 passed strict national format validation, and six were rejected.
- The dedolist postal adapter is ingested as a primary observation source so its validated postal codes participate in the canonical view.
- The refreshed canonical view has 39633 codes, StateIso on 39633, local area codes on 31974, StatKeys on 27601, and population on 2013.
- The user-provided official 2021 CBF archives were ingested directly: provinces/territories, census subdivisions, population centres, FSAs and dissemination areas.
- Statistics Canada's page still protects automated direct downloads with Cloudflare, but the supplied official archives avoided scraping or token reuse and provided the intended machine-readable source.
- The canonical view only exposes six-character Canadian postal codes matching the national letter-digit pattern ([format reference](https://en.wikipedia.org/wiki/Postal_codes_in_Canada#Format)); malformed source observations remain available for audit.

#### Reviewed institution and locality matches

These are evidence-backed matches for the source observations, not claims that the whole postcode belongs to an institution. Population refers to the linked locality, not the postcode area.

- `B2G2W5`: [Angus L. Macdonald Library](http://www.wikidata.org/entity/Q123196191) -> [Antigonish](https://www.wikidata.org/wiki/Q123196191); GeoNames place key `5886182`.
- `B2N1X5`: [Little White Schoolhouse Museum](http://www.wikidata.org/entity/Q136913354) -> [Truro](https://novascotia.com/listing/little-white-schoolhouse-museum/); GeoNames place key `6169587`.
- `B3J2T9`: [Natural Sciences Library](http://www.wikidata.org/entity/Q136881698) -> [Halifax](https://www.wikidata.org/wiki/Q136881698); GeoNames place key `6324729`.
- `B4P2R6`: [Acadia University Performing Arts](http://www.wikidata.org/entity/Q129448446) -> [Wolfville](https://www.wikidata.org/wiki/Q129448446); GeoNames place key `6183858`.
- `E2A1B5`: [Bathurst Public Library](http://www.wikidata.org/entity/Q140393012) -> [Bathurst](https://www.wikidata.org/wiki/Q140393012); GeoNames place key `6696259`.
- `E3N2J6`: [Campbellton Centennial Library](http://www.wikidata.org/entity/Q140394084) -> [Campbellton](https://www.wikidata.org/wiki/Q140394084); GeoNames place key `6696258`.

#### Reviewed observation exclusions

These source observations are retained for audit but excluded from the canonical view.

- `B3J1G9`: The hotel's official current address uses B3J 2L2, conflicting with this Wikidata postcode claim; this observation is excluded pending verification, not the postcode itself. [Evidence](https://lordnelsonhotel.ca/contact/).
- `E1W0E1`: The Wikidata entity conflates the Canadian hotel with the Belgian Château Charle-Albert, including Belgian coordinates; this observation is excluded pending correction, not the postcode itself. [Evidence](https://fr.wikipedia.org/wiki/Ch%C3%A2teau_Charle-Albert).

### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-ca-area-code-geolocation --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\ca-area-codes`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source dedolist-ca-postal --countries CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\dedolist-ca-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run-detail --source geonames-ca-full-detail --countries CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\detail\geonames-ca-full-detail`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries CA --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-nanpa-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\nanpa`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-statcan-boundaries --directory cache\statcan-boundaries --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source wikidata-postal --countries CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;" --cache cache\wikidata-postal`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries CA --connection "Server=.\SQLEXPRESS;Database=PostalCodes_CA;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_CA`.

## Implementation record

- Retrieval: Currently persisted sources include dedolist-ca-area-codes,dedolist-ca-postal,geonames-ca-full-detail,geonames-global-baseline,geonames-places,libphonenumber-geocoding,nanpa-npa,statcan-2021-boundaries,wikidata-postal.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 43662 observations and 41398 unique postcodes.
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

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| CA | CA-NL | A0A1A0 | Fermeuse | 46.967500 | -52.959000 | 1001136 |  | +1 709 | 🟢 |
| CA | CA-NL | A0A1B0 | Avondale | 47.425400 | -53.175000 | 1001464 |  | +1 709 | 🟢 |
| CA | CA-NL | A0A1C0 | Bay Bulls | 47.283800 | -52.835700 | 1001557 |  | +1 709 | 🟢 |
| CA | CA-NL | A0A1E0 | Bay de Verde | 48.106900 | -52.912200 | 1001347 |  | +1 709 | 🟢 |
| CA | CA-NL | A0A1G0 | Bay Roberts | 47.425400 | -53.175000 | 1001409 |  | +1 709 | 🟢 |
| CA | CA-NL | A0A1H0 | Bell Island Front | 47.641200 | -52.942000 |  |  | +1 709 | 🟡 |
| CA | CA-NL | A0A1K0 | Brigus | 47.089000 | -52.956300 | 1001446 |  | +1 709 | 🟢 |
| CA | CA-NL | A0A1L0 | Broad Cove Bdv | 47.855900 | -53.098100 |  |  | +1 709 | 🟡 |
| CA | CA-NL | A0A1M0 | Burnt Point Bdv | 47.982600 | -53.005000 |  |  | +1 709 | 🟡 |
| CA | CA-NL | A0A1N0 | Calvert | 47.089000 | -52.956300 |  |  | +1 709 | 🟡 |

## Country navigation

- [Previous: Belarus (BY)](../../../europe/east/by/README.md)
- [Next: Cocos (Keeling) Islands (CC)](../../../asia/cc/README.md)
