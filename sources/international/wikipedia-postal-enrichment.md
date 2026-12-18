# Wikipedia and Wikidata postal enrichment

## Priority

Wikipedia/Wikidata is preferred over Google and commercial fallback sources for
place verification:

1. exact official/open postcode source;
2. Wikidata `P281` postcode claim confirmed with a Wikipedia page;
3. Wikidata `P281` / postcode claim;
4. Google exact-postcode geocoding fallback;
5. Wikipedia place-page confirmation for an existing high-confidence place
   candidate.

This is the intended priority, not a guarantee of the legacy global-quality
workflow. Its Wikipedia fallback can associate the original raw postcode with
a same-title page without independently proving the article identity or an
exact postal claim; it may extract population from introductory text without a
verified geography or reference year. Do not treat those records as verified
article-field matches or rerun that fallback as a safe global article scan.

## Retrieval layers

1. **SPARQL Query Service**: targeted POST queries with explicit prefixes and
   at most 50 postcode values per request. A 45-second timeout prevents one
   slow country from blocking the run.
2. **Wikidata EntityData fallback**: `wbsearchentities` locates candidate
   places and `Special:EntityData/{QID}.json` verifies:
   - `P281` exact postal code;
   - `P625` coordinates;
   - `P1082` population;
   - an English Wikipedia sitelink.
3. **Legacy MediaWiki fallback**: `en.wikipedia.org/w/api.php` retrieves page
   extracts and coordinates. A name match alone does not confirm the place,
   postcode or population geography.

The fallback is not the review-only scanner described below and does not
systematically read article infobox postal and telephone fields.

## Review-only article scan

```powershell
dotnet run --project src\PostalCodes.Cli -- scan-wikipedia-articles `
  --output cache\wikipedia-review-20261218 `
  --connection "Server=.\SQLEXPRESS;Database=master;Integrated Security=True;TrustServerCertificate=True;"
```

Omit `--countries` to examine all available `PostalCodes_XX` databases, or
specify a comma-separated subset such as `--countries CV,NG`. This reads
existing HTTPS English Wikipedia article links in postal observations only;
it does not discover unlinked articles, search other language editions, or
scan every locality. Observation URLs pointing directly to Wikidata are not
Wikipedia article links. Country databases with no eligible links still receive
an empty completed file.

On 18 December 2026, the local linked-article pass completed for 193 country
databases: 60,067 article links representing 64,404 observations. All article
responses were retrieved but remain unverified; 47 databases had no eligible
links. The per-country JSONL files and `country-summary.csv` are in the output
directory. These figures do not represent all localities or verified matches.

The scanner groups links by country and fetches articles serially in batches,
with a one-second minimum delay, a descriptive user agent, compression, `maxlag`
and bounded retries. Each `<country>.jsonl` has a scan header, article records
and a completion record. A country file is published only after the country
finishes; completed files are retained and validated on rerun, so use a new
output directory for a fresh scan. A failed or unavailable country database is
reported and retried on the next run; other countries continue.

Each article record includes its title, page and revision IDs, revision URL,
Wikidata item when present, coordinates and simple infobox field values. It
also records source observation identifiers and existing postal, state,
statistical and telephone values. Normalized-name agreement and distance are
review signals, **not identity or country verification**: a municipality,
district, island or business can have a matching name and nearby coordinates.
Lists, ranges, historical codes, template-derived values and different
administrative levels need contextual review. Complex infobox values are
omitted rather than interpreted; no absent value is evidence that the article
does not contain it.

The output is review-only and is not imported into the canonical database.
Verify place type, country, subdivision, source provenance and the relationship
between a locality, a postcode and a numbering area independently before
publishing any change. Never replace a reviewed locality or attach another
place's population to fill a gap. Wikipedia article content has different
[attribution and reuse terms](https://en.wikipedia.org/wiki/Wikipedia:Reusing_Wikipedia_content)
from Wikidata's CC0 structured data; the output records article and revision
links for attribution and auditing.

For example, the [Ijebu-Ode article](https://en.wikipedia.org/wiki/Ijebu_Ode)
places `120101` in an `area_code` infobox field, while the
[Nigerian numbering-plan article](https://en.wikipedia.org/wiki/Telephone_numbers_in_Nigeria)
lists `02037` for Ijebu-Ode and describes the 2023 fixed-line prefix change.
This illustrates why an infobox field name and a numeric-looking value are not
enough to publish a telephone assignment.

For a separately researched locality correction, add an evidence-backed entry
to [reviewed-localities.json](reviewed-localities.json) and use
`import-reviewed-localities`. That importer requires an unambiguous original
observation and a matching existing statistical place, and rejects conflicting
reviewed matches. It does not import unreviewed scan output or establish that a
postcode or telephone prefix applies to every address in a locality.
When the reviewed source city is only another spelling of the locality, set
`suppressSourceCityAsAddress` to `true` to avoid presenting that spelling as
an address. Existing explicit address fields are unaffected.

## Multilingual locality discovery

```powershell
dotnet run --project src\PostalCodes.Cli -- discover-wikipedia-localities `
  --output cache\wikipedia-discovery-20261218 `
  --connection "Server=.\SQLEXPRESS;Database=master;Integrated Security=True;TrustServerCertificate=True;"
```

Omit `--countries` for all country databases or specify a subset, for example
`--countries CV,FR`. The discovery pass examines existing Wikipedia and Wikidata
observation URLs and primary statistical candidates linked to GeoNames IDs
(`P1566`) or French INSEE municipality IDs (`P374`). It uses batched Wikidata
identifier queries and sitelinks to discover article editions, then retrieves
article revisions serially. English and the computer's country-specific locale
languages are used as *discovery hints*, not an authoritative list of official
languages; other editions, unsupported statistical sources and localities
without these identifiers are not covered. Infobox extraction recognizes only
a small set of simple English, French, German and Spanish field names; empty
fields do not establish that an article lacks information.

Each country directory contains a manifest and independently resumable,
input-hashed JSONL batches. Only batches listed in a manifest with
`complete: true` belong to its completed run. Mappings can be absent or
ambiguous: Wikidata identifiers, article names and existing primary candidate
matches are *not* identity, postcode or locality proofs. Each record retains
its input observations, original article when available, Wikidata entity and
revision, linked article revisions and raw field candidates. It also retains
observation and statistical-place population context, entity-ID agreement,
name agreement and distances as review signals, not proof. The identifier
query and entity revision are separate requests and are not an atomic snapshot.
Review country, entity type, locality and statistical geography against
independent sources before applying any change. Output remains review-only.

For example, the Portuguese [João Teves article](https://pt.wikipedia.org/wiki/Jo%C3%A3o_Teves)
identifies São Lourenço dos Órgãos as its municipality. The English article and
Wikidata entity link the same place to GeoNames `8441167`; this supports a
reviewed locality and `CV-SO` state correction, not an independent confirmation
of postal code `7425` or of an undated population estimate.

## Scores

| Source | Precision score |
|---|---:|
| Exact Wikidata P281 + Wikipedia confirmation | 110 |
| Exact Google postcode match | 100 |
| Wikidata P281 | 85 |
| Wikipedia place-page confirmation without exact P281 | 75 |

Population is used only to disambiguate multiple plausible places and retains
the source URL, geography and year where available. It is not assigned as a
postcode population.
