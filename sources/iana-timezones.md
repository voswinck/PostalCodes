# IANA time-zone database

| Property | Value |
|---|---|
| Status | Candidate |
| Provider | IANA |
| Reference | https://www.iana.org/time-zones |
| Dataset | A versioned tzdb release and associated zone data |

## Intended use

Validate IANA zone identifiers and supply civil-time transition rules.

## Constraints

tzdb represents rules and representative locations. It does not provide global
timezone polygons. Assigning one zone per country is incorrect for many
multi-zone countries.

Use a postal-centroid point-in-polygon operation with a separately verified and
licensed boundary source. Record the boundary source release, coordinate
method and tzdb version.

## Adapter plan

Populate a reference table of IANA zones and versions, while a resolver stage
assigns timezone to observations with a published resolution. GeoNames `timezone`
can be retained as source-provided fallback metadata.
