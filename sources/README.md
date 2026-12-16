# Postal source taxonomy

## Geographic indexes

- [Africa](africa/README.md)
- [Americas](americas/README.md)
- [Asia](asia/README.md)
- [Europe](europe/README.md)
- [Oceania](oceania/README.md)
- [International](international/README.md)

Source records and manifests are organized by geography:

```text
sources/
  international/
  africa/
    <iso2>/
  americas/
    north/<iso2>/
    central/<iso2>/
    south/<iso2>/
    international/
  asia/
    <iso2>/
  europe/
    north/<iso2>/
    south/<iso2>/
    central/<iso2>/
    east/<iso2>/
    west/<iso2>/
    international/
  oceania/
    <iso2>/
```

`<iso2>` is the lowercase ISO 3166-1 alpha-2 identifier. Use `international`
for cross-country sources and `europe/international` for European Union or
other Europe-wide sources.

Africa is included because the requested outcome is global, even though the
initial continent examples omitted it. Americas has an `international` folder
for datasets or numbering systems that cover multiple North, Central, or South
American countries.

Each country directory should contain:

1. a country-level `README.md` describing the official postal authority,
   delivery-unit coverage, geographic coverage, format, licence and update
   cadence;
2. one `*.yml` manifest per independently ingestible source;
3. supporting source notes for boundaries, names, population, statistics and
   telephone data;
4. source-specific tests in the test project.

Manifests are discovered recursively under `sources\`. Start from an official
postal operator or national statistics/geospatial agency. If full postcodes are
restricted, record the official area/boundary product and use an openly
redistributable postcode fallback with an explicit provenance boundary.

See [the researched global coverage catalog](international/global-coverage.md)
and [the country inventory CSV](international/country-inventory.csv). The active/reference inventory contains 187 ISO 3166-1 alpha-2 entries.
Sixty-one territories from the Wikipedia-derived 248-entry research inventory
were removed because they have no active postal-code system and no verified
ingestible postal dataset. The broader historical research remains available
in the global coverage report, but it is not linked as a country folder.

The current machine-readable rollout state is in
[implementation-status.csv](international/implementation-status.csv). A
country is `tested-implemented` only after a parser/adapter and live sample
test exist. `blocked` means the researched official source is restricted,
API-keyed, lookup-only, not machine-readable, or unavailable; this is not
silently treated as implementation. No-system entries are `no-postal-system`.