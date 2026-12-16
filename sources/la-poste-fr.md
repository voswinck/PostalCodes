# La Poste official French postal base

| Property | Value |
|---|---|
| Status | Implemented |
| Provider | La Poste / French open-data portal |
| Dataset | https://www.data.gouv.fr/datasets/base-officielle-des-codes-postaux |
| Supplied resource | https://www.data.gouv.fr/api/1/datasets/r/008a2dda-2c60-4b63-b910-998f6f818089 |
| Canonical raw endpoint | https://data.laposte.fr/data-fair/api/v1/datasets/laposte-hexasmal/raw |
| Centroid attachment | https://data.laposte.fr/data-fair/api/v1/datasets/laposte-hexasmal/metadata-attachments/base-officielle-codes-postaux.csv |
| Dataset metadata | https://data.laposte.fr/data-fair/api/v1/datasets/laposte-hexasmal |
| Licence | Licence Ouverte / Open Licence 2.0 |
| Verified snapshot | 2026-12-08; semiannual declared frequency |
| Coverage | Metropolitan France, overseas departments and collectivities, and Monaco |
| Primary value | Official postal-code to commune mapping |

The supplied data.gouv.fr resource redirects to La Poste's `019HexaSmal.csv`.
The raw snapshot verified on 2026-12-11 has 39,192 data rows, 35,007 distinct
INSEE commune codes and 6,328 distinct postal codes.

## Raw file format

The fields are:

```text
#Code_commune_INSEE;Nom_de_la_commune;Code_postal;Libellé_d_acheminement;Ligne_5
```

Use semicolon-delimited parsing and preserve every field as a string. The HTTP
content type claims UTF-8, but the verified file uses Windows-1252 bytes,
including byte `0xE9` for the `é` in the header. Decode as Windows-1252 on .NET
after registering `CodePagesEncodingProvider`; do not rely on the response
charset. Strip the leading `#` from the first header column.

`Ligne_5` contains an associated hamlet or delegated-commune name. It is an
association attribute, not an identity field. Some associations are duplicated
with different labels, including rows whose `Ligne_5` is `NAPT`.

## Many-to-many mapping examples

The file is authoritative for the postal-to-commune association, not for one
display city per postal code:

```text
01081;CHAMPFROMIER;01410;CHAMPFROMIER;
01104;CHEZERY FORENS;01410;CHEZERY FORENS;
01210;LELEX;01410;LELEX;
01247;MIJOUX;01410;MIJOUX;
39274;LAJOUX;01410;LAJOUX;

01148;DORTAN;01590;DORTAN;
39102;CHANCIA;01590;CHANCIA;
39283;LAVANCIA EPERCY;01590;LAVANCIA EPERCY;
```

Thus `01410` has five communes and `01590` has three. The same mapping also shows
the reverse relationship: Chézery-Forens (`01104`) has both `01200` and `01410`.
Postal codes need not stay within the department implied by their prefix:
Lajoux, Chancia and Lavancia-Epercy are Jura communes (`39`) with `01` postal
prefixes.

`01410` is also itself an INSEE commune code. Parsers and lookups must select by
column name rather than searching for a value anywhere in a row.

## Coordinates and polygons

The raw mapping contains no coordinates. La Poste also publishes the separate
comma-delimited UTF-8 centroid attachment, which adds:

```text
_geopoint,latitude,longitude
```

These are **commune centroids derived from commune contours**, not postal-code
centroids. Every commune associated with a postcode receives its own commune
coordinate. Keep the coordinate type as `commune-centroid`; never label it as
the location of the postal area.

La Poste explicitly states that geographical contours of postal codes are not
provided as open data. No postal-code polygon or postcode-level population
should be inferred from this source.

## Enrichment precedence

| Field | Preferred source |
|---|---|
| Postal code ↔ commune membership | La Poste `hexasmal` |
| Canonical commune code and hierarchy | [INSEE COG](https://www.insee.fr/fr/information/6800685) |
| Canonical commune name | INSEE COG display name |
| Delivery wording | La Poste `Libellé_d_acheminement` and `Ligne_5` |
| Department, region and arrondissement | INSEE COG |
| Commune geometry | [IGN Admin Express](https://geoservices.ign.fr/adminexpress), aligned to the same COG vintage |
| Commune population | Matching INSEE legal-population release and year |
| Address evidence | [BAN](https://adresse.data.gouv.fr/donnees-nationales) as corroboration, not postal membership authority |
| Fallback only | GeoNames postal rows |

The currently verified COG source is the annual 2026 commune file:

https://www.insee.fr/fr/statistiques/fichier/8740222/v_commune_2026.csv

Preserve the COG millésime. Merged, new and delegated communes must be matched
by the validity period rather than by name alone.

`geo.api.gouv.fr` is useful for ad-hoc verification because it returns commune
centre, population and all postcodes, but it is a rolling API without a source
version suitable for repeatable ingestion.

## Quality and snapshot controls

At every download, retain:

- data.gouv.fr resource URL and final La Poste URL;
- HTTP `Last-Modified` and `ETag` when supplied;
- raw byte length and SHA-256;
- the data.gouv analysis checksum when available;
- source licence and retrieval timestamp;
- La Poste metadata `dataUpdatedAt`;
- COG and Admin Express versions used for enrichment.

The verified data.gouv metadata checksum is SHA-1
`b67874c5287fc6411f157a5b3f4195aba4ef5fce`; it matched the downloaded
2026-12-08 snapshot.

## Relationship to GeoNames

For France, GeoNames is a different grain: place-name rows with estimated points,
not commune-keyed postal assignments. It contains more rows but has no INSEE
identity and cannot be joined exactly. Its place names can also differ from
official commune names.

Use La Poste for membership and INSEE COG for identity. Retain GeoNames only for:

- alternative labels matched with confidence;
- fallback postcodes demonstrably absent from the La Poste snapshot;
- comparison during migration.

Do not use GeoNames coordinates to replace a commune centroid without recording
that this changes geography and quality.

## Implemented importer

Run:

```powershell
dotnet run --project src\PostalCodes.Cli -- ingest-fr-references
dotnet run --project src\PostalCodes.Cli -- rank-cities --countries FR
```

The importer downloads La Poste's raw Windows-1252 CSV, its coordinate
attachment, COG 2026 and overseas COG, and the INSEE 2023 population-reference
zip. It writes one `stats.StatisticalPlace` row per official INSEE code and one
many-to-many `stats.StatisticalPlacePostalCode` row per postcode/commune pair.
Official postal associations receive `Relationship=official-postal-commune`.

INSEE `PMUN` is attached to the matching commune or arrondissement with
`PopulationYear=2023` and explicit `PopulationGeography`. Missing 2023
population, notably Mayotte and overseas collectivities, remains `NULL` rather
than zero. La Poste rows without a COG record remain visible as unjoined
fallback places and are counted by the importer.

City ranking gives official postal evidence enough weight to retain cross-region
postcodes even when GeoNames administrative fields would otherwise conflict.
The full 01410 and 01590 candidate sets are therefore preserved.

Acceptance checks for the 2026-12-08 snapshot:

- load all 39,192 raw rows;
- `01410` resolves to `{01081,01104,01210,01247,39274}`;
- `01590` resolves to `{01148,39102,39283}`;
- commune `01104` retains both `01200` and `01410`;
- leading-zero and Corsican `2A`/`2B` codes remain strings;
- no commune centroid is labelled as a postal centroid;
- all unmatched COG joins are reported, not silently discarded.
