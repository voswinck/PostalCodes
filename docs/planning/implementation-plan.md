# Implementation plan

## Phase 1 — platform and baseline (implemented)

**Goal:** create the durable ingestion boundary and load a repeatable baseline.

- .NET solution split into core, SQL Server and CLI projects.
- Canonical record and adapter contract.
- Manifest validation and source discovery.
- GeoNames HTTP/ZIP adapter with cache and full-country archive handling.
- Run tracking, provenance, idempotent batches and ranked SQL view.
- Parser, normalization and manifest tests.
- Local run against `.\SQLEXPRESS/devdb`.

**Acceptance:** one-country smoke load, idempotent second run and documented
global baseline command.

## Phase 2 — source governance and country overlays

**Goal:** improve under-covered and restricted countries without obscuring
licence terms.

- Add source status (`verified`, `planned`, `restricted`, `retired`).
- Add archive snapshot version and SHA-256.
- Add official France La Poste adapter.
- Evaluate Census ZCTA as US geometry/supplement, not a ZIP-code replacement.
- Add explicit truncation/precision flags.
- Verify ONS/OS Code-Point, Australia POA and Netherlands BAG/PDOK policies.

**Acceptance:** at least one official overlay with automated field mapping,
licence metadata and before/after quality report.

## Phase 3 — administrative enrichment

**Goal:** convert provider codes into explicit, versioned systems.

- ISO 3166-1 country reference.
- ISO 3166-2 subdivision crosswalk after licence review of the chosen mirror.
- GeoNames/FIPS-to-ISO crosswalk.
- HASC crosswalk; Statoids only with documented/licensed use.
- Versioned NUTS and Eurostat postcode correspondence for European rows.
- Municipality/locality statistical imports with dated population geography.
- City-candidate ranking with exact-key, name, admin, spatial and population
  signals plus a review queue.
- Fuzzy matching review queue; never auto-accept ambiguous joins.

**Acceptance:** `StateISO` and `HASC` carry a documented code-system version and
unmatched rows are measurable. Every postal observation has a reproducible
leading-city candidate list or an explicit reason why none was generated.

## Phase 4 — population, timezone and telephony

- Import GeoNames country/gazetteer data for place population and timezone.
- Resolve postal-coordinate timezone with a versioned polygon source.
- Import libphonenumber country prefixes.
- Import NANPA NPA/NPA-NXX definitions and BNetzA Ortsnetz names/boundaries.
- Add `confidence` and `method` for every area-code mapping; preserve a set
  when postal and numbering boundaries overlap.
- Label place/city population separately from postal-area population.
- Refine telephone candidates by official polygon overlap before name/subdivision
  fallback and expose all overlays/follow-up matches.

**Acceptance:** enrichment has confidence/method fields; no country-only
timezone or population is presented as postal-level fact.

## Phase 5 — operationalization

- Scheduled host with concurrency, retry and incremental update policies.
- Snapshot retention and source checksums.
- Metrics and failed-row artifact storage.
- Docker support and CI validation, only after a supported deployment target is
  selected.

## Phase 6 — API

- ASP.NET Core read API and DTO contracts.
- Exact/postal/city lookup endpoints with pagination.
- Provenance and attribution endpoint.
- API versioning, authentication, rate limiting and deployment configuration.

## Definition of done per source

A source is production-ready only when it has:

- verified endpoint and stable adapter;
- documented format and parser tests;
- documented licence and redistribution rule;
- update cadence and snapshot strategy;
- explicit field mapping and unmapped fields;
- rejected-row policy;
- sample-country quality check;
- provenance and attribution in stored rows.
