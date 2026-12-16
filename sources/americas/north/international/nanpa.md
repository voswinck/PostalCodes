# NANPA US/Canada area-code data

| Property | Value |
|---|---|
| Status | Implemented definitions; terms review remains |
| Authority | North American Numbering Plan Administrator |
| Report portal | https://www.nanpa.com/reports/npa-reports |
| NPA CSV | https://reports.nanpa.com/public/npa_report.csv |
| NPA-NXX portal | https://www.nanpa.com/reports/co-code-reports/cocodes_assign |
| Cadence | Reports publish a file date and NPA-NXX is documented as daily |

## Machine-readable content

`npa_report.csv` supplies NPA, assignability, location, country, in-service
status/date, time-zone code, overlay complex and parent NPA.

Utilized NPA-NXX files supply:

```text
State, NPA-NXX, OCN, Company, RateCenter, EffectiveDate, Use, AssignDate,
Initial/Growth, Pooled Code, In Service
```

The Central-North archive covers MN and contains 612-NXX rows with rate centre
`TWINCITIES`.

## Limitations

- Location in the NPA report is state/province, not a city.
- Rate centre is free text; NANPA publishes no rate-centre point or polygon.
- Wireless and VoIP assignments are not tied to the subscriber's physical
  location.
- Files are not complete routing/billing data.
- The NANPA redistribution licence/terms were not located in this pass and
  require review before public distribution.

## Recommended adapter

1. Import NPA definitions and splits/overlays.
2. Import NPA-NXX snapshots and preserve the provider rate-centre name.
3. Build a state-constrained, reviewed alias table from rate centre to cities.
4. Create candidate postal assignments, not authoritative one-to-one rows.
5. Promote to `high` only with a separately licensed spatial rate-centre layer.

## Implemented path

The CLI command `ingest-nanpa-area-codes` downloads and parses the live report.
It retains all active US/Canada definitions and maps NANP island territories to
their ISO-2 country values. Postcode assignments are created only where the NPA
applies country-wide; US and Canada remain unassigned because state/province
alone cannot establish a ZIP/FSA-to-NPA relationship.

Overlays are separate assignment rows. For example, Puerto Rico retains 787
and 939 as candidates rather than selecting one fabricated code.

Live test on 2026-12-16 loaded 476 active definitions. After importing the
complete PR/VI Census ZCTA datasets, the service created 270 country-wide
postcode assignments with zero rejected source rows.
