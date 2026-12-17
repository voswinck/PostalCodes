# United States postal sources

## Country navigation

- [Previous: US Minor Outlying Islands (UM)](../../../oceania/um/README.md)
- [Next: Uruguay (UY)](../../south/uy/README.md)


## Free/global reference sources

- **GeoNames postal baseline:** [US.zip](https://download.geonames.org/export/zip/US.zip) — CC BY 4.0 with attribution; use the index-caveat checks from the [GeoNames source note](../../../international/geonames.md).
- **Geoapify free archive:** [country download portal](https://www.geoapify.com/data-share/postcodes/) — currently listed for this country; source-specific licence and attribution apply. See the [Geoapify source note](../../../international/geoapify-postal-codes.md).
- **DataHub:** [postal-code collection](https://datahub.io/collections/postal-codes-datasets) — useful as a global discovery/schema reference; verify the concrete country artifact and redistribution licence before use. See the [DataHub source note](../../../international/datahub-postal-codes.md).

- **ISO 3166-1 alpha-2:** `US`
- **Taxonomy folder:** `americas/north/us`
- **Postal system:** Active or referenced postal system
- **Wikipedia link status:** `O`
- **Granularity:** A (ZCTA), U (paid)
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
|  census-zcta-gaz | [US Census Bureau](https://www2.census.gov/geo/docs/maps-data/data/gazetteer/2025_Gazetteer/2025_Gaz_zcta_national.zip) | pipe-txt-zip | P:-; S:-; L:Y; T:-; N:- | public domain | H  |
|  census-zcta-place-rel | [US Census Bureau](https://www2.census.gov/geo/docs/maps-data/data/rel2020/zcta520/tab20_zcta520_place20_natl.txt) | pipe-txt | P:Y; S:d; L:-; T:-; N:- | public domain | H  |
|  acs-api | [US Census Bureau](https://api.census.gov/data/2023/acs/acs5?get=B01003_001E&for=zip%20code%20tabulation%20area:*) | json | P:-; S:-; L:-; T:-; N:Y | public domain | M  |
|  hud-usps-crosswalk | [HUD](https://www.huduser.gov/hudapi/public/usps) | json-api | P:Y; S:Y; L:-; T:-; N:- | HUD terms (check) | M  |
|  geonames-zip | [GeoNames](https://download.geonames.org/export/zip/US.zip) | tab-txt-zip | P:Y; S:Y; L:Y; T:-; N:- | CC BY 4.0 | H  |

Candidates are cross-references, not blanket legal approval. Public postal lookup pages remain lookup-only unless their terms permit bulk collection.

## Recommended starting point

USPS ZIP (no free full dataset); Census ZCTA boundaries (`census.gov`, HTTP 200); HUD USPS crosswalk; GN US

## Licence and ingestion note

Census data is public domain; USPS data is licensed

## Follow-up search

`Census ZCTA cartographic boundary files`

## Current database snapshot

- Postal-code source observations: **75143**
- Unique observed postal-code keys: **41499**
- Separate detail-tier rows: **0**
- Wikipedia/Wikidata resolutions: **0**
- Wikidata observations: **0**
- Google exact-postcode resolutions: **241**
- Telephone-area assignments: **68018**
- Statistical/reference places: **31734**
- Ranked leading-city candidates: **183161**
- Legacy country-specific DB objects: **0**
- Persisted sources: census-zcta,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,nanpa-npa,ravisorg-us-area-code-cities
- Persistence status: persisted

### Recursive quality research

The following resources were checked as the per-country discovery ceiling (maximum 20). Machine-readable files were downloaded, parsed and ingested where an adapter exists; HTML-only, blocked, commercial or licence-unclear resources remain explicitly non-persisted.

- [GeoNames postal archive](https://download.geonames.org/export/zip/US.zip) / [gazetteer](https://download.geonames.org/export/dump/US.zip) - CC BY 4.0
- [Wikidata P281 postcode claims](https://www.wikidata.org/wiki/Property:P281) - CC0
- [geoBoundaries ADM1 API](https://www.geoboundaries.org/api/current/gbOpen/) - licence retained per boundary dataset
- [libphonenumber geocoding](https://github.com/google/libphonenumber/tree/master/resources/geocoding) - Apache-2.0
- [OpenStreetMap Geofabrik](https://download.geofabrik.de/) - ODbL
- [HDX Common Operational Datasets](https://data.humdata.org/) - dataset-specific licence
- [World Bank population API](https://api.worldbank.org/v2/country/US/indicator/SP.POP.TOTL?format=json) - CC BY 4.0
- [Geoapify postal downloads](https://www.geoapify.com/download-postal-codes/) - service-specific terms
- [DataHub postal collections](https://datahub.io/collections/postal-codes-datasets) - concrete artifact terms required
- [NANPA NPA report](https://reports.nanpa.com/public/npa_report.csv) - public NANPA report
- [WorldPop population grids](https://www.worldpop.org/) - dataset-specific terms
- [geoBoundaries Americas](https://www.geoboundaries.org/) - open boundary dataset

#### Current postal-code format validation

- The retained normalized format is **five or nine numeric digits (ZIP and ZIP+4)** ([format reference](https://pe.usps.com/text/pub28/welcome.htm)).
- The canonical view excludes non-conforming keys, while source observations remain available for provenance and audit.
### Executed ingestion commands

- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-libphone-geocoding --country US --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\libphonenumber`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geoboundaries-state --country US --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geoboundaries`
- `dotnet run -c Release --project src\PostalCodes.Cli -- run --source census-zcta --countries US --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\census-zcta`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-global --countries US --connection "Server=.\SQLEXPRESS;Database=devdb;Integrated Security=True;TrustServerCertificate=True;"`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-geonames-places --countries US --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\geonames-places`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-nanpa-area-codes --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\nanpa`
- `dotnet run -c Release --project src\PostalCodes.Cli -- ingest-us-area-code-geolocation --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;" --cache cache\us-area-codes`
- `dotnet run -c Release --project src\PostalCodes.Cli -- rank-cities --countries US --connection "Server=.\SQLEXPRESS;Database=PostalCodes_US;Integrated Security=True;TrustServerCertificate=True;"`

Commands are reconstructed from persisted source IDs. Sources with no machine-readable result remain research attempts rather than invented data in `PostalCodes_US`.

## Implementation record

- Retrieval: Currently persisted sources include census-zcta,geoboundaries-adm1,geonames-global-baseline,geonames-places,libphonenumber-geocoding,nanpa-npa,ravisorg-us-area-code-cities.
- Parsing: Source-specific validation persists accepted records and rejects malformed rows where applicable.
- Test fixture: Global schema, source-catalogue and encoding tests remain authoritative; country source tests cover dedicated adapters.
- Live sample test: Completed against the local SQL Server country database with 75143 observations and 41499 unique postcodes.
- Quality note: Canonical winners remain field-level and provenance-backed; detail-tier records are excluded from the global postcode summary.

This entry reflects a verified local ingestion run. Publisher terms and update cadence remain part of source maintenance.

## Top 10 canonical postal-code records

Generated from:

```sql
SELECT TOP (10)
       [CountryIso], [StateIso], [PostalCode], [City],
       [Latitude], [Longitude], [StatKey], [Population],
       [InternationalAreaCode]
FROM [PostalCodes_US].[geo].[vwPostalCode]
ORDER BY [PostalCode], [ObservationId];
```

The final column is a deterministic completeness indicator generated from the displayed row: StateIso (2), city (2), coordinates (2), StatKey (1), population (1), and prefix/area code (1); 8+ = 🟢, 6-7 = 🟡, 4-5 = 🟠, below 4 = 🔴.

| CountryIso | StateIso | PostalCode | City | Latitude | Longitude | StatKey | Population | Prefix | &#x2713; |
|---|---|---|---|---|---|---|---|---|---|
| US | US-NY | 00501 | Holtsville | 40.815400 | -73.045100 | 5121163 | 19714 | +1 631 | 🟢 |
| US | US-NY | 00544 | Holtsville | 40.815400 | -73.045100 | 5121163 | 19714 | +1 631 | 🟢 |
| US | US-MA | 01001 | Agawam | 42.063696 | -72.626944 | 4928788 | 28761 | +1 413 | 🟢 |
| US | US-MA | 01002 | Amherst | 42.340380 | -72.496819 | 4929022 | 39833 | +1 413 | 🟢 |
| US | US-MA | 01003 | Amherst | 42.395656 | -72.521962 | 4929022 | 39833 | +1 413 | 🟢 |
| US | US-MA | 01004 | Amherst | 42.384500 | -72.513200 | 4929022 | 39833 | +1 413 | 🟢 |
| US | US-MA | 01005 | Barre | 42.422836 | -72.105084 | 4929785 | 1009 | +1 351 | 🟢 |
| US | US-MA | 01007 | Belchertown | 42.287243 | -72.402142 | 4930231 | 2899 | +1 413 | 🟢 |
| US | US-MA | 01008 | Blandford | 42.183704 | -72.969678 | 4930780 | 393 | +1 413 | 🟢 |
| US | US-MA | 01009 | Bondsville | 42.214980 | -72.344062 | 4930921 | 1812 | +1 413 | 🟢 |

## Country navigation

- [Previous: US Minor Outlying Islands (UM)](../../../oceania/um/README.md)
- [Next: Uruguay (UY)](../../south/uy/README.md)
