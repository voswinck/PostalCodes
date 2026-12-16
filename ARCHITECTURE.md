# Ingest architecture

## Goals

1. Re-run any source without duplicating observations.
2. Preserve the source value before normalization or enrichment.
3. Permit restricted and open data to coexist without contaminating exports.
4. Support downloadable archives, APIs and scrapers through the same orchestration.
5. Leave an auditable run and stable provenance for every API-ready row.

## Pipeline

```text
manifest -> adapter -> validation -> batch upsert -> source observation
                                      |
                                      +-> future crosswalk/enrichment stage
                                                    |
                                                    +-> ranked API view
```

- A `SourceManifest` contains operational metadata: adapter, URLs, country
  scope, licence and settings.
- An `ISourceAdapter` yields canonical `PostalCodeRecord` values. It owns
  transport, archive handling and source-specific parsing.
- `IngestionEngine` controls validation, batching, run accounting and failure
  reporting.
- `SqlServerIngestionRepository` creates the schema and performs transactional
  idempotent upserts.
- `GeographicMatcher` ranks versioned statistical places and area-code
  candidates from hard gates, identity evidence, spatial evidence and
  population tie-breaks.
- `SqlServerCityRankingService` replaces derived postal-city candidates from
  previously ingested official statistical places.
- `geo.vwPostalCode` applies configured source priority and consolidates to one
  row per country/postcode. It exposes one leading city while retaining
  alternatives in `FollowUpCities`; raw observations and ranked candidates stay
  many-to-many.

## Identity

Two identifiers are intentionally distinct:

- `SourceRecordKey` identifies one provider record and is stable only inside
  that provider.
- `PostalCodeNormalized` is a lookup key that removes spaces and punctuation.
  It is not globally unique and is not used as a primary key.

The GeoNames key is SHA-256 over the first nine source columns. Duplicated
postal codes remain separate observations when their place or administrative
context differs.

## Enrichment model

The canonical API view currently reads a single observation. Future enrichments
should join in a dedicated stage instead of silently overwriting raw values:

1. Administrative-code crosswalk (ISO 3166-2, GeoNames/FIPS, HASC).
2. Statistical-code crosswalk (NUTS, INSEE, ONS, etc.).
3. Postal-centroid population.
4. Point-in-timezone polygon assignment.
5. Telephone-numbering geography and postal overlap.

Every derived row must record its input observation(s), source version and
method. Population from a city is not population of a postal area. An area code
cannot be inferred reliably from administrative codes alone.

Telephone area definitions and their postal relationships are many-to-many.
`telephony.PostalAreaCodeAssignment` records the derivation method, confidence,
overlap and primary-display choice instead of forcing a single truth into the
postal observation.

## Failure behavior

- Fatal download/parse errors fail the run; already completed batches remain
  visible and the run records failure.
- Invalid records are counted and skipped without pretending the source was
  complete.
- Archives download to `.partial` and are renamed atomically.
- Source and licence errors are explicit; no successful fallback masks a
  restricted or failed source.

## Planned API

Do not expose database entities directly. A future ASP.NET Core API should map
`geo.vwPostalCode` into DTOs and provide:

- lookup by country and exact normalized postal code;
- paged city/state search;
- nearby-centroid query;
- version/provenance metadata;
- licence-aware projection and attribution fields.
