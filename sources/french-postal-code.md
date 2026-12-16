# French Postal Code: commune × postcode GPS dataset

| Property | Value |
|---|---|
| Status | Implemented / preferred FR postal-point source |
| Source ID | `french-postal-code` |
| European Data Portal | https://data.europa.eu/data/datasets/5a2d54f288ee382771f2cf4f?locale=en |
| Data.gouv dataset | https://www.data.gouv.fr/datasets/5a2d54f288ee382771f2cf4f |
| Main resource | `cities` CSV, one row per commune and postal code |
| Verified resource snapshot | 2026-12-07 |
| Current rows | 35,510 |
| Licence | ODbL 1.0 |
| Producer | Stanislas Poisson; based on INSEE, La Poste, geo.api.gouv.fr and BAN |

## Fields incorporated

The adapter imports:

- stable dataset `id`;
- `commune_insee_code` as `StatKey`;
- commune name and La Poste delivery label;
- region and department codes;
- postal code;
- WGS84 latitude/longitude;
- `address_count`;
- `coordinate_source`;
- current rows only (`valid_to` is empty).

The point is the median of matching BAN address positions for 99.4% of rows.
Fallback sources are Nominatim/OpenStreetMap and commune centre. The source
snapshot currently resolves to:

- `ban`: 35,296 rows;
- `nominatim`: 178 rows;
- `commune_centre`: 36 rows.

`CoordinateAccuracy` is a compatibility indicator (`6` for BAN address median,
`4` for commune centre, `1` for Nominatim). The actual provenance remains in
`CoordinateSource`; never infer precision from `CoordinateAccuracy` alone.

## Relationship to official France references

This source is the preferred FR postal-point source because it gives a point for
the specific commune/postcode association rather than one GeoNames place point
or one commune-centre point shared by every postal association.

Membership and population still come from the official La Poste + INSEE
reference adapter:

1. this dataset supplies postal/commune coordinates and labels;
2. La Poste supplies authoritative current postal-to-INSEE membership;
3. INSEE COG supplies canonical identity and hierarchy;
4. INSEE legal population supplies commune/arrondissement population.

## Licence and attribution

The dataset is published under ODbL 1.0. Preserve source IDs and attribution,
and document derived-database share-alike implications before external
redistribution. Nominatim fallback points are attributed to OpenStreetMap
contributors under ODbL.

## Ingestion and consolidation

```powershell
dotnet run --project src\PostalCodes.Cli -- run --source french-postal-code --countries FR
dotnet run --project src\PostalCodes.Cli -- rank-cities --countries FR
```

Raw observations retain every commune×postcode association. The compatibility
view `geo.vwPostalCode` is consolidated to one row per country and postal code:
the preferred source, strongest candidate score and coordinate evidence select
one observation/leading city. Other municipalities remain visible in
`FollowUpCities` and in `geo.vwPostalCityRanking`; they are not deleted.
