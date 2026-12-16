# Eurostat NUTS and GISCO

| Property | Value |
|---|---|
| Status | Candidate |
| Provider | Eurostat |
| Classification | https://ec.europa.eu/eurostat/web/nuts/overview |
| GISCO | https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/territorial-units-statistics |
| Distribution API | https://gisco-services.ec.europa.eu/distribution/v2 |
| Scope | EU, selected associated/candidate countries and transitional series |

## Intended use

NUTS 1–3 are versioned statistical region keys. GISCO provides GeoJSON,
TopoJSON, SHP and other geometry formats. Eurostat also publishes postal-to-NUTS
correspondence products, subject to version and country availability.

## Constraints

- NUTS is not globally available.
- Every key must include the NUTS revision/year.
- A postal code can cross region boundaries.
- Correspondence quality and whether an association is point- or
  area-weighted must be recorded.

## Adapter plan

Implement a revisioned region table first. Then import verified correspondence
records into a many-to-many `PostalStatArea` table rather than one `StatKey`.
