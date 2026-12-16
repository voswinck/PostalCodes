# Official statistical-place sources

The statistical source determines what "population" means. It must include a
stable geographic key and reference year before it is allowed to rank a city.

## Europe

### Eurostat GISCO / territorial statistics

Priority for pan-European region-level matching. GISCO publishes NUTS and
administrative/statistical units in versioned geospatial formats:

- <https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units>
- <https://ec.europa.eu/eurostat/web/gisco/geodata/statistical-units/territorial-units-statistics>
- Distribution API: <https://gisco-services.ec.europa.eu/distribution/v2>

Eurostat also exposes bulk files and dissemination APIs for population/time
series. LAU (local administrative unit) downloads provide municipality-like
keys, but revision boundaries must be retained. NUTS alone is generally too
coarse to choose a city for a postal code.

### France — INSEE

INSEE's official geographic codes (COG) and population census products provide
commune-level keys:

- <https://www.insee.fr/fr/information/6800685>
- <https://www.insee.fr/fr/information/3539086>

The La Poste base already carries the INSEE commune key. Join this exact key to
the matching COG/census vintage before considering population-ranked
alternatives. New/merged communes and delegated communes require versioned
validity, not just string matching.

### Germany — Destatis

Destatis publishes municipal population and the official municipality key
(`Amtlicher Gemeindeschlüssel`, AGS):

- <https://www.destatis.de/DE/Themen/Laender-Regionen/Regionales/Gemeindeverzeichnis/_inhalt.html>
- <https://www.destatis.de/DE/Themen/Laender-Regionen/Regionales/Gemeindeverzeichnis/Administrativ/Administrative_Gliederung.html>

AGS matching is stronger than fuzzy German place-name matching. Berlin and
other city-states require special handling because municipality, district and
state geography can coincide.

Destatis's `Gemeindeverzeichnis` is published as monthly, quarterly and annual
GV-ISys files. The records include the official municipality key, municipality
name, administrative hierarchy, area, population and the PLZ of the
administrative seat. That PLZ is not a complete postcode-to-municipality
crosswalk and must not be used to assign all delivery postcodes.

[BKG VG250-EW](https://gdz.bkg.bund.de/index.php/default/verwaltungsgebiete-1-250-000-mit-einwohnerzahlen-stand-31-12-vg250-ew-31-12.html)
provides versioned German administrative polygons, municipality keys and
population under the Data Licence Germany attribution licence
`dl-de/by-2-0`. Prefer VG250-EW for German municipality geometry and population,
then join a postal provider's associations separately.

The German statistical portal's municipality administration workbook is a
useful official reference for the administrative seat itself:

https://www.statistikportal.de/sites/default/files/2026-05/20260131_Anschriften_der_Gemeinde_und_Stadtverwaltungen.xlsx

Use the sheet `Anschriften_31_01_2026`. The verified workbook is dated
31 January 2026 and describes municipality and city administrations with area
and population at 31 December 2024 (based on the 2022 Census). Relevant fields
are:

- `Amtlicher Regionalschlüssel (ARS)`;
- `Amtlicher Gemeindeschlüssel (AGS)`;
- `Gemeinde/Stadt` and `Verwaltungssitz`;
- administrative-seat `Straße`, `PLZ` and `Ort`;
- area and total/male/female population, plus population density;
- `Satzart` and `Textkennzeichen`, which distinguish state, district and
  municipality-level rows.

Filter to actual municipality records (`Satzart 60` in the verified snapshot)
before extracting localities. The worksheet repeats higher administrative
levels, including state and district rows without municipality AGS values.
Retain leading zeros in ARS, AGS and postal codes as strings.

This workbook is an enrichment and validation source, not an authoritative
postcode inventory. Its PLZ is the postcode of the municipality administration
seat only. It does not enumerate other valid postcodes in a municipality,
postal polygons, delivery localities or postcode populations. Administrative
email and street-address fields should be treated as contact metadata; only
persist contact values when a concrete product requirement exists.

No official open Deutsche Post postcode list was verified. Use GeoNames for the
open DE postal-place list while labelling it as non-authoritative; treat
Deutsche Post products as restricted until product-specific terms permit bulk
reuse. OSM-derived postcode polygon datasets are reference/fallback only because
they are community-derived and can carry ODbL share-alike obligations.

### Ireland — CSO

CSO Census 2022 publishes small-area population and age statistics and
versioned small-area geography. These units do not directly identify Eircode
routing keys. The sources, verified service fields, licensing caveats and
crosswalk requirements are documented in [eircode-cso-ie.md](../europe/north/ie/eircode-cso-ie.md).
Do not label small-area or principal-town population as routing-key population.

## United States

### US Census places and Gazetteer files

The US Census TIGER/Line Gazetteer and Places products expose incorporated
places, census-designated places, GEOID, state/county relationship and
population through Census/ACS products:

- <https://www.census.gov/geographies/reference-files/time-series/geo/gazetteer-files.html>
- <https://www.census.gov/geographies/mapping-files/time-series/geo/tiger-line-file.html>
- Census API: <https://api.census.gov/data.html>

Use `STATE + PLACE/GEOID`, not a free-text city name. ZCTA is a separate
geography and its population is not automatically city population. A postal
place label such as `Minneapolis` can have several nearby statistical places;
population is the tie-breaker only after state and name/spatial evidence.

Census ZCTA-to-place relationship files add versioned area-overlap evidence and
must retain all candidates rather than choose one by the largest overlapping
fraction alone. They are not USPS postal delivery assignments.

## United Kingdom

### ONS

ONS Open Geography and Census products provide official area codes and
population data:

- <https://geoportal.statistics.gov.uk/>
- ONS API catalogue: <https://ons-api.gov.uk/>

Keep the ONS code version and geography type (local authority, electoral ward,
built-up area, output area). Do not compare an ONS district directly to
Royal-Mail postal locality without a spatial or postal correspondence method.

## Ingestion contract

Every adapter must write:

```text
StatisticalSystem, StatKey, SourceVersion, Name, NormalizedName,
CountryIso, StateIso, Admin1Code, Admin2Code, Hasc,
Latitude, Longitude, Population, PopulationYear, PopulationGeography
```

The adapter must reject a population lacking reference year or geography. The
ranking engine may still ingest the place for exact-key/name matching, but
population score remains zero until both are known.

## Official-source precedence

1. Exact source-system key supplied by the postal provider.
2. Same-country/current-vintage national statistics key.
3. Eurostat/national spatial correspondence.
4. GeoNames place data.
5. Statoids historical/administrative reference only, where licensed.
