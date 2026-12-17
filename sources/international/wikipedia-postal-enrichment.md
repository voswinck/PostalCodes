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

Only an exact postcode claim can create a confirmed Wikipedia/Wikidata postal
resolution. A Wikipedia page title alone is lower-confidence evidence and
cannot replace an official observation.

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
3. **MediaWiki API fallback**: `en.wikipedia.org/w/api.php` retrieves page
   extracts, coordinates and population prose for place confirmation.
4. Cached or already-persisted Wikimedia evidence is reused before a new
   request.

The fallback does not scrape every Wikipedia page or bypass rate limits.
Requests carry a descriptive User-Agent, are deduplicated by place, delayed
between calls and stopped by a country timeout.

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
