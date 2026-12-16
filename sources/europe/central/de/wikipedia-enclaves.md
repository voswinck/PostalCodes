# Wikipedia enclave postal aliases

## Scope and precedence

Only explicitly registered, verified cross-border postal aliases are imported.
The initial reference is [Jungholz](https://en.wikipedia.org/wiki/Jungholz),
an Austrian municipality with Austrian `A-6691` and German `D-87491` addresses.
`87498` is not its German postcode.

The output retains `CountryIso = DE` and `PostalCode = 87491` as a postal
namespace, as confirmed by the user. The separate indexed
`geo.WikipediaEnclaveEnrichment` table records `LocalityCountryIso = AT`,
`LocalityStateIso = AT-7`, and `LocalPostalCode = 6691`. At the user's request,
the postal view assigns `StateIso = DE-BY` specifically to `DE/87491`.
This is a postal-alias override, not the municipality's geographic state.
Its Austrian locality identity and country-key predicate pushdown are unchanged.

For registered aliases, Wikipedia city, municipality population/year/geography
and telephone data always outrank generic or scraped district estimates,
even if another source subsequently supplies population. Raw observations,
source IDs and unrelated fields are unchanged.

## Verified evidence

The Jungholz infobox lists population **301 as of 2018-01-01**. This is a
municipality population, not a postcode population or a current-year estimate.
Its domestic telephone area code is **05676**.
[Telephone numbers in Austria](https://en.wikipedia.org/wiki/Telephone_numbers_in_Austria)
supplies country code **+43** and domestic trunk prefix **0**. The importer
removes that trunk zero: `AreaCode = 5676`,
`InternationalAreaCode = +43 5676`, `CountryCallingCode = +43`.

Article title, geographic country, both postal aliases, geographic ISO region,
population reference year, total population and telephone fields must match
before anything is persisted. Missing/ambiguous/invalid evidence fails explicitly.
No article-name guessing or worldwide automatic enclave detection is performed;
additional aliases require verified references and appropriate parser support.

## Running and provenance

```powershell
dotnet run --project src\PostalCodes.Cli -- migrate
dotnet run --project src\PostalCodes.Cli -- ingest-wikipedia-enclaves
# Refresh both source pages:
dotnet run --project src\PostalCodes.Cli -- ingest-wikipedia-enclaves --force-download
```

Every run processes registered aliases present in raw observations, regardless
of existing population, and idempotently updates their evidence. HTML retrieval
uses the shared throttled/retried cache under `cache\wikipedia-enclaves`.
The locality article and telephone article have separate source URLs, SHA-256
content hashes and retrieval timestamps. The output source URL identifies the
locality article; full telephone provenance remains in the evidence table.

Wikipedia content is CC BY-SA; retain attribution and applicable share-alike
requirements when redistributing derived content. Population values are
source-dated historical facts, not a guarantee of current population.

The initial import and cached replay both matched Jungholz. Comparing all
10,815 DE output rows across all 26 columns found only the eight intended
population, telephone and provenance changes on 87491; all other rows were
unchanged. All DE rows now have population. The full DE query completed in
4.47 seconds, and 53 focused enclave/scraper tests passed.
