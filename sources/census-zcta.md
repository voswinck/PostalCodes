# US Census ZIP Code Tabulation Areas

| Property | Value |
|---|---|
| Status | Candidate |
| Provider | US Census Bureau |
| Reference | https://www.census.gov/programs-surveys/geography/guidance/geo-areas/zctas.html |
| Scope | United States and territories represented by Census products |
| Intended fields | ZCTA code, population/geography attributes, polygon or centroid |

## Important distinction

ZCTAs are generalized areal representations built from Census blocks. They are
not USPS ZIP Codes. Not all valid ZIP Codes have a ZCTA; unique, PO-box and
other routes may be represented inconsistently. A 2020 block is assigned to one
ZCTA using the ZIP Code reported by the most addresses in that block.

Use ZCTA data as a geographic/population supplement keyed by the five-digit
ZCTA and a Census year. Do not overwrite a USPS/GeoNames ZIP point merely
because its first five characters match.

## Verified official products

- [ZCTA guidance](https://www.census.gov/programs-surveys/geography/guidance/geo-areas/zctas.html)
- [Gazetteer files](https://www.census.gov/geographies/reference-files/time-series/geo/gazetteer-files.html)
- [Relationship files](https://www.census.gov/geographies/reference-files/time-series/geo/relationship-files.2020.html)

The 2026 national ZCTA Gazetteer uses a pipe-delimited schema containing
`GEOID`, `GEOIDFQ`, land/water area and `INTPTLAT`/`INTPTLONG`. It is suitable
for a versioned ZCTA internal point but does not contain place names or
population.

The relationship files provide ZCTA-to-place and ZCTA-to-county associations
with partial-area fields. Use them as many-to-many spatial evidence; they do not
establish an official USPS ZIP-to-city mailing label.

## Adapter plan

Download a specific Census vintage's TIGER/Line and ACS product, document the
release, calculate only declared centroid and population fields, and retain
`GeographyType=ZCTA` on every row. Production use should isolate the geometry
import because SHP/ZIP and ACS CSV formats differ.

US source precedence is:

1. GeoNames for open postal-place labels until an appropriately licensed
   USPS-quality mapping is available.
2. Census ZCTA Gazetteer/TIGER for statistical centroids and boundaries.
3. Census relationship files for area-overlap candidates.
4. Census Places/Gazetteer and ACS for source-qualified statistical places and
   population.
5. USPS products only as restricted/reference data until reuse terms are
   explicitly verified.

Never expose a ZCTA centroid as a USPS postal centroid or Census ZCTA
population as a population belonging to the ZIP Code itself.
