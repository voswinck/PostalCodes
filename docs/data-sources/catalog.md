# Postal and enrichment data sources

Last researched: 2026-12-11

The recursive global inventory and best-source research are indexed in the
[global coverage catalog](../../sources/international/global-coverage.md).
Country-specific starting points are in [the source taxonomy](../../sources/README.md).

## Selection rules

Preference is given to official public data, then reputable structured
datasets with a redistribution-compatible licence. A provider is never
substituted merely because it has a convenient schema: postal, statistical and
telephone boundaries are different geographies.

Status:

- **Ready**: implemented and runnable now.
- **Candidate**: suitable for a country or enrichment adapter after verification.
- **Restricted**: useful but unsuitable for an automatic open database without
  a separate licence or export boundary.
- **Reference**: useful for validation but not a bulk dependency.

## Priority matrix

| Source | Status | Scope | Primary fields | Licence / concern | Detail |
|---|---|---|---|---|---|
| Doogal UK postcode archive | Ready / statistical reference | GB active units | postcode, coordinate, district/ward, built-up area, OA, population, road | Reuse with attribution; review underlying source terms before public redistribution | [doogal.md](../../sources/europe/north/gb/doogal.md) |
| ONSPD February 2026 | Ready / UK supplement | GB, Northern Ireland, GG, JE, IM | postcode, coordinate, country/district/ward/OA codes | OGL except where otherwise stated; preserve OS/Royal Mail acknowledgements | [onspd.md](../../sources/europe/north/gb/onspd.md) |
| GeoNames postal dump | Ready | ~120 countries | country, code, place, admin 1–3, coordinates | CC BY 4.0; GB Royal Mail restriction | [geonames.md](../../sources/international/geonames.md) |
| Geoapify postal-code archives | Reference / selected-country baseline | FR, DE, NO, US currently | postcode geometry, point, country and upstream tags | Free download; ODbL/CC BY/source terms vary by country | [geoapify-postal-codes.md](../../sources/international/geoapify-postal-codes.md) |
| DataHub postal-code collection | Reference catalog | worldwide discovery; availability varies | GeoNames-style country/postcode/place/admin/coordinate schema | Collection is not blanket redistribution permission; verify each artifact | [datahub-postal-codes.md](../../sources/international/datahub-postal-codes.md) |
| GeoNames main dump | Candidate | global places | names, place population, timezone, hierarchy | CC BY 4.0 | [geonames-main.md](../../sources/international/geonames-main.md) |
| La Poste France + INSEE | Ready | FR | postal-code to INSEE commune associations, population and commune points | Licence Ouverte 2.0; many-to-many and no postal polygons | [la-poste-fr.md](../../sources/europe/west/fr/la-poste-fr.md) |
| Eircode routing keys + CSO census | Ready / point matches only | IE | routing-key points; CSO town boundaries and town population | CC BY 4.0 sources; authoritative routing-key correspondence unresolved | [eircode-cso-ie.md](../../sources/europe/north/ie/eircode-cso-ie.md) |
| French Postal Code / European portal | Ready | FR | commune×postcode IDs, BAN-derived WGS84 points and coordinate provenance | ODbL 1.0; preserve Nominatim/OpenStreetMap attribution | [french-postal-code.md](../../sources/europe/west/fr/french-postal-code.md) |
| US Census ZCTA | Candidate | US | ZCTA centroids/polygons and relationship files | public federal data; ZCTA is not USPS ZIP geography | [census-zcta.md](../../sources/americas/north/us/census-zcta.md) |
| Eurostat / national statistics offices | Planned | Europe + selected countries | municipality/region statistics keys and population | version and geography required | [official-statistics.md](../../sources/international/official-statistics.md) |
| Eurostat NUTS/GISCO | Candidate | EU/EFTA/etc. | region keys and boundaries; postcode correspondence | versioned; Europe only | [eurostat-nuts.md](../../sources/europe/international/eurostat-nuts.md) |
| libphonenumber | Candidate | global | E.164 country codes and numbering metadata | Apache 2.0; area geography is textual | [libphonenumber.md](../../sources/international/libphonenumber.md) |
| NANPA | Candidate | North America | NPA and NPA-NXX assignments | no postal mapping or area polygons | [nanpa.md](../../sources/americas/north/international/nanpa.md) |
| BNetzA | Ready / derived assignments only | Germany | Ortsnetz names and authoritative polygons | ingest polygons internally; expose attributed assignments | [bnetza.md](../../sources/europe/central/de/bnetza.md) |
| IANA tzdb | Candidate | global | timezone rules | timezone polygons need a separate source | [iana-timezones.md](../../sources/international/iana-timezones.md) |
| ISO 3166 | Reference | global | official country/subdivision identifiers | collection download is paid | [iso-3166.md](../../sources/international/iso-3166.md) |
| Statoids | Restricted | global admin history | HASC, old/current subdivision facts | copyrighted; commercial data sale | [statoids.md](../../sources/international/statoids.md) |
| Royal Mail postcode finder | Reference | GB | postcode locality and address verification | public finder terms; do not use for bulk PAF export | [royal-mail-postcode.md](../../sources/europe/north/gb/royal-mail-postcode.md) |
| Google Maps Geocoding | Restricted / implemented fallback | GB | exact-postcode post town for remaining NULL-city corrections | billed API; requires agreement permitting city-name storage, not open data | [google-geocoding.md](../../sources/international/google-geocoding.md) |
| Postal-codes.net | Ready / derived fallback | DE; reusable country client | municipality, Residents or labelled District population fallback for NULL-population postcodes | census-grid postcode estimates or separate district totals; preserve population geography | [postal-codes-net.md](../../sources/europe/central/de/postal-codes-net.md) |
| PLZ-PostleitzahlSuche.de | Reference / implemented fallback | DE | exact-postcode Ort for city-only correction of remaining NULL-population records | HELP Media AG public lookup; not an open bulk redistribution licence | [plz-postleitzahlsuche.md](../../sources/europe/central/de/plz-postleitzahlsuche.md) |
| Wikipedia enclave references | Ready / explicit verified aliases | Jungholz DE/87491, locality AT | municipality population/year, geographic identity and international telephone area code | Wikipedia CC BY-SA; preserve article attribution and separate telephone provenance | [wikipedia-enclaves.md](../../sources/europe/central/de/wikipedia-enclaves.md) |

## Wikipedia and Wikidata

[Wikidata](https://www.wikidata.org/wiki/Wikidata:Data_access) supplies structured
claims under CC0. The global `wikidata-postal` adapter reads its postal-code
property, P281; an English Wikipedia URL on an observation is an entity link,
not evidence that the article was parsed. Some country-specific adapters do
read actual Wikipedia articles, but there is no general locality-infobox
ingestion covering all countries. A review-only scan of existing article links
is available; see [Wikipedia postal enrichment](../../sources/international/wikipedia-postal-enrichment.md).

Wikipedia articles can add locally written names, postal information, telephone
prefixes and administrative context, but their infoboxes may contain ranges,
several values, templates, outdated information or a larger administrative
area rather than the desired town. A locality-wide value does not establish
which postcode serves a particular address, or which telephone prefix serves
an entire postcode. Article content has different
[reuse and attribution requirements](https://en.wikipedia.org/wiki/Wikipedia:Reusing_Wikipedia_content)
from Wikidata. Record the article language, title, revision and URL separately
from the Wikidata item, and verify any third-party source and licence.

A read-only reconnaissance inspected 193 local country databases and selected
one existing English Wikipedia-linked observation in 139 of them. The 139
articles were retrieved, but some represent districts or states rather than a
municipality. This convenience sample is not a country-wide article scan,
identity verification, or proof that any value is suitable for import; the
other 54 databases had no candidate under that selection.

Before any bulk article enrichment, match the entity, country, administrative
geography and place type independently, preserve conflicting evidence for
review, and do not replace trusted postal or statistics associations solely
from a same-name page. The existing global-quality Wikipedia fallback searches
by an English title and can attach the original postcode and introductory-text
population without proving that identity; it is not a verified article-field
rescan. A future importer should use the
[MediaWiki API etiquette](https://www.mediawiki.org/wiki/API:Etiquette), cache
revisions, and prefer bulk dumps for large-scale work.

## Country-specific gaps to address next

| Country/region | Better target than generic GeoNames | Required review |
|---|---|---|
| France | La Poste official postal base + INSEE COG + IGN Admin Express | implement many-to-many associations; no open postal polygons |
| United States | Census ZCTA + place relationship files; GeoNames for postal-place labels | ZCTA is not equivalent to ZIP; no verified open USPS-quality mapping |
| United Kingdom | Existing location/locality winners + Doogal/ONSPD statistical keys | preserve attribution and review embedded Royal Mail/OS/NRS/LPS terms |
| Canada | Statistics Canada FSA geography or licensed Canada Post | full postal codes are restricted |
| Australia | ABS POA geography | POA is aggregate postal area, not address route |
| Netherlands | PDOK BAG Extract | verify current BAG licence and use the complete Extract, not a partial API export |
| Europe | GISCO/NUTS and TERCET correspondence | NUTS revision and coverage |
| Germany | GeoNames postal list + BKG VG250-EW + Destatis/statistical-portal municipality data | no verified open Deutsche Post postcode registry; administrative-seat PLZ is not a postal mapping |
| Ireland | GeoNames routing-key points + CSO small-area census | no verified open authoritative routing-key-to-small-area crosswalk; do not treat points as polygons |

## Field-to-source rule

| Output field | Safe primary rule |
|---|---|
| CountryISO | ISO 3166-1 alpha-2 from the provider/country source |
| StateISO | ISO 3166-2 only through a versioned crosswalk; never relabel arbitrary GeoNames/FIPS codes |
| PostalCode | Preserve provider spelling; also store a formatting-neutral normalized key |
| City | Provider delivery/place name, not necessarily municipality |
| Suburb/Address | Only from a national address or structured postal source |
| Latitude/Longitude | Preserve source coordinate and accuracy/method |
| HASC | Only from a reviewed/licensed crosswalk; do not derive by removing punctuation from another code |
| HascRegionName | Same crosswalk version as HASC |
| StatKey | A source-system-qualified key such as INSEE, NUTS, ONS |
| Population | Explicit geography and reference year required |
| TimeZone | Assign at representative coordinate with a versioned method |
| CountryCallingCode | libphonenumber/ITU country-code metadata |
| AreaCode | Numbering-plan/prefix geography only; avoid inferred/admin joins |

Area-code relationship and method details are specified in
[area-codes.md](../../sources/international/area-codes.md).

## Critical quality constraints

1. GeoNames does not provide full postal codes for CL, CN, IE, MT, AR and BR,
   and generic archives truncate CA and NL. A precision flag is required before
   replacing a partial row with a full country overlay.
2. One postal code may map to many localities/administrative units and one
   locality may map to many postal codes.
3. GeoNames admin1 uses mixed FIPS/ISO semantics by country.
4. Postal-coordinate population is usually unavailable. A city population is
   not postal-area population and must not be relabelled.
5. Timezone rules and timezone polygons are separate concerns.
6. Country calling codes can serve multiple ISO regions (`+1`, `+7`, `+44`).
7. Calling area codes describe a numbering plan, not a postal or state boundary.
8. HASC and Statoids data require a legal/licensing decision.
9. Source snapshots and checksums are needed before daily production refreshes.
10. Restricted providers must not leak through the public API or future exports.
11. A leading city must be selected from versioned, source-qualified
    statistical places. Population alone cannot override country, state,
    administrative, key or spatial evidence.
12. Follow-up cities must remain visible in rank order rather than being
    discarded during deduplication.
13. A postcode-to-locality relationship is not necessarily one-to-one. Preserve
     all official associations and their source-qualified locality IDs.
14. Do not relabel a commune or ZCTA centroid as a postcode centroid.
15. A postal prefix or an INSEE/administrative-code value are not
     interchangeable just because they have the same text.
16. DigiAtlas postcode/population products may be useful for comparison but are
     not assumed open; verify commercial/GIS redistribution terms before use.
     PostcodeWorld and Simplemaps remain reference-only and must not become a
     silent source for the official France ingestion path.
17. `geo.vwPostalCode` is a one-row-per-country/postcode compatibility
     projection. Raw observations and ranked postal-city candidates remain
     many-to-many; the consolidation must never delete follow-up localities.
18. For UK statistical keys, Doogal OA is preferred over ONSPD OA. Existing
     licensed/locality/coordinate winner precedence remains unchanged, while
     ONSPD supplies otherwise uncovered GY, IM, JE and BT/Northern Ireland rows.

## Verification sources

- GeoNames postal directory: <https://download.geonames.org/export/zip/>
- GeoNames postal specification: <https://download.geonames.org/export/zip/readme.txt>
- GeoNames dump specification: <https://download.geonames.org/export/dump/readme.txt>
- France: <https://www.data.gouv.fr/datasets/base-officielle-des-codes-postaux>
- US Census ZCTA: <https://www.census.gov/programs-surveys/geography/guidance/geo-areas/zctas.html>
- Eurostat NUTS: <https://ec.europa.eu/eurostat/web/nuts/overview>
- libphonenumber: <https://github.com/google/libphonenumber>
- IANA time zones: <https://www.iana.org/time-zones>
- ISO 3166: <https://www.iso.org/iso-3166-country-codes.html>
- Statoids: <https://www.statoids.com/>
