# GeoNames postal-code dump

- **Source ID:** `geonames-postal`
- **Provider:** GeoNames
- **Kind:** public bulk download
- **Adapter:** `geonames-postal`
- **Data:** `https://download.geonames.org/export/zip/`
- **Format/specification:** `https://download.geonames.org/export/zip/readme.txt`
- **Licence:** Creative Commons Attribution 4.0
- **Required attribution:** GeoNames geographical database, <https://www.geonames.org/>

## What this source provides

Country ISO, postal code, place, administrative levels 1–3, estimated WGS84
latitude/longitude, GeoNames coordinate accuracy, and a country calling prefix
from GeoNames `countryInfo.txt`.

The source does **not** provide HASC, statistical keys, postal-level population,
national telephone area codes, or guaranteed ISO administrative codes.
The country population in `countryInfo.txt` is intentionally not copied to
postal rows.

## Known restrictions

- GB full postal data contains Royal Mail copyright/database-right material and
  is excluded by default.
- GeoNames provides truncated postal codes for several countries. See
  [data source catalog](../../docs/data-sources/catalog.md).
- Coordinates are modelled for many rows. Preserve `CoordinateAccuracy`;
  values are 1 (estimated), 4 (GeoNames feature) or 6 (address/shape centroid).
- Administrative codes are not consistently ISO 3166-2 or HASC.

## Commands

```powershell
dotnet run --project src\PostalCodes.Cli -- migrate
dotnet run --project src\PostalCodes.Cli -- run --source geonames-postal --countries US,DE
```

To reload a cached archive:

```powershell
dotnet run --project src\PostalCodes.Cli -- run --source geonames-postal `
  --countries US --force-download
```

Downloaded archives are cached below `cache\geonames-postal` unless `--cache`
is supplied. The ingestion is idempotent for GeoNames `SourceRecordKey`.
