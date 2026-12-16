# PLZ-PostleitzahlSuche.de city fallback

The city-only fallback queries
`https://www.plz-postleitzahlsuche.de/plzinfo.cfm?parm=<PostCode>`.
The service may redirect to the same page with a `bundesland` parameter.
Five-digit German postcodes retain leading zeros.

The parser reads the immediate Bootstrap cells in `div.row-fluid` rows:
`PLZ:` identifies the exact postcode and `Ort:` supplies the city.
`Bundesland:` is not used as a city. When `Land:` is present it must be
`Deutschland`. Missing PLZ/Ort values remain unmatched; mismatched postcodes,
foreign-country pages and conflicting values fail explicitly.

## Run

```powershell
dotnet run --project src\PostalCodes.Cli -- migrate
dotnet run --project src\PostalCodes.Cli -- resolve-de-plz-cities
```

Only DE postcodes whose projected `Population` is still NULL are selected.
Matching city names are stored separately in `geo.PlzPostleitzahlCity`,
with lookup status, URL, retrieval timestamp and response hash.
`geo.vwPostalCode` overrides both `City` and `LeadingCity` for these
still-NULL-population records. No population, coordinates, state codes or
raw observations are changed. If another source later supplies population,
the city-only fallback no longer overrides that record.

Requests reuse the shared HTML reference client: sequential requests,
250-ms minimum spacing, three attempts for HTTP 429/5xx, atomic HTML cache,
and a 30-second HTTP timeout. Cache location:
`cache\plz-postleitzahlsuche`. Committed attempts are skipped on reruns;
`--force-download` rechecks still-NULL-population records. Optional `--limit`
restricts the selected postcode count.

The indexed `(CountryIso, PostalCodeNormalized)` lookup preserves one output
row per postcode. The view retains country filtering on the postcode keys,
before winner selection, to avoid the earlier DE performance regression.

## Source and use limits

This is a HELP Media AG reference source, not an official postal inventory.
The robots file checked on 2026-12-15 does not disallow `plzinfo.cfm`.
The site advertises commercial postcode lists; public lookup availability
does not grant a bulk redistribution licence. Keep provenance and review
site terms/licensing before exports or expanding this targeted correction
workflow. Do not interpret an Ort result as a municipality identifier or
population estimate.

- [Example: 01264 Dresden](https://www.plz-postleitzahlsuche.de/plzinfo.cfm?parm=01264)
- [Robots](https://www.plz-postleitzahlsuche.de/robots.txt)
- [Previous municipality/Residents fallback](postal-codes-net.md)

## Initial city-only run (2026-12-15)

All 247 DE postcodes still missing population were attempted:
134 exact-postcode Ort values matched and 113 lacked a matching PLZ/Ort
result. Some unavailable codes redirect to the site's home page, which is
correctly treated as unmatched rather than assigning a state or unrelated
place name.

Verified samples include `01264` -> `Dresden`, `04083` -> `Leipzig` and
`87491` -> `Jungholz`, applied to both city columns. Population remains NULL
for all 247 records. The full 10,815-row DE output was compared against its
pre-import snapshot across all 26 columns: only the matched city columns and
their source URL/retrieval timestamp changed. All other values were preserved,
and zero eligible postcodes remained unattempted.

The exact DE view query completed in 4.572 seconds after enrichment, retaining
the country-key predicate-pushdown improvement. The CLI built without warnings
or errors, and all 31 focused PLZ/shared-client regression tests passed.

The subsequent postal-codes.net District population retry filled 246 of those
population gaps. Its municipality/population evidence now takes precedence
over this city-only fallback. `87491` still has NULL population and retains
the PLZ lookup's `Jungholz` city. See
[district fallback results](postal-codes-net.md#district-fallback-retry-2026-12-15).
