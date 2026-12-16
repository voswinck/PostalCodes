# GeoNames main gazetteer

| Property | Value |
|---|---|
| Status | Candidate |
| Provider | GeoNames |
| Bulk data | https://download.geonames.org/export/dump/ |
| Specification | https://download.geonames.org/export/dump/readme.txt |
| Licence | CC BY 4.0 |
| Frequency | Daily dumps; daily modification/delete files are published |

## Intended use

Populate place population, IANA timezone, alternate names, hierarchy and
administrative region names. Country-level information also contains reference
metadata such as calling prefixes.

`allCountries.zip` and the city-size extracts share fields including
`geonameid`, name, ASCII name, coordinates, feature class/code, country,
admin1–4, population, timezone and modification date.

## Constraints

- Population is attached to a gazetteer place, not a postal polygon.
- Postal rows do not expose a geonameid in the current ZIP schema; joining by
  names/admin codes can be ambiguous.
- Preserve `geonameid` in a place table and record matching confidence.
- Main-dump admin codes do not consistently use ISO 3166-2.

## Adapter plan

Create a `geonames-gazetteer` populater writing `geo.Place` and cross-reference
candidates. Run in two passes: stable place import, then reviewed/fuzzy
postal-to-place matching.
