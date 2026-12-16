# Google Maps Geocoding fallback

This targeted fallback resolves GB records with NULL or invalid `City` in
`geo.RoyalMailPostcodeCity` after the Royal Mail correction run. Invalid
values contain a comma or slash, or end in ` ward` (case-insensitive).
The table retains its historical name but
Google-filled rows carry Google's endpoint in `SourceUrl` and a fresh
retrieval timestamp. Extraction versions, address fields and raw observations
are not changed. Existing valid cities are not replaced. The existing
`geo.vwPostalCode` applies these corrections to `City` and `LeadingCity`.

## Credentials and execution

Enable Geocoding API and billing in the Google Cloud project. Restrict the
key to Geocoding API and appropriate server IPs. Never commit or log the key.
On Windows the CLI reads `GOOGLE_GEOCODING_API_KEY` directly through
`Environment.GetEnvironmentVariable` with `EnvironmentVariableTarget.User`.
This stores the credential in the current user's Windows registry environment,
outside the repository, and avoids stale inherited terminal environments.
No credential file or `--google-key-file` option is supported.
On other platforms the process environment variable is used.
Windows environment variables are not encrypted secrets; software running
as that user can read them. Keep the API restrictions in place.
Run from the workspace root:

```powershell
dotnet run --project src\PostalCodes.Cli -- resolve-gb-google-cities `
  --google-storage-terms-confirmed
```

Optional `--limit` bounds the selected postcode count; requests may incur
charges, including transient retries. Successful writes commit individually,
making reruns resume remaining invalid or NULL cities. No-result or ambiguous
rows are reported and left unchanged. API denial, quota exhaustion and HTTP failures
stop the command explicitly without logging the key or full request URL.

## Matching

Requests use `<postcode>, UK`, `country:GB|postal_code:<postcode>` components,
and English names. Only non-partial results with the exact postcode and GB
country component qualify. Prefer `postal_town` over `locality`; do not use
county or other administrative names. Conflicting cities remain unresolved.
For `DN14 8JR`, a `postal_town` of `Goole` wins over a `locality` of
`Rawcliffe Bridge`. Cities containing commas or slashes, or ending in ` ward`,
are rejected. No coordinates, full response payloads or address details are cached.

## Storage and attribution

Google results are not open postal data. Standard terms restrict storing
city/address content to build a postal database; the coordinate caching
exception does not grant permission to store city names. This workflow
requires an agreement explicitly permitting that use, confirmed through
`--google-storage-terms-confirmed`. The user confirmed such entitlement for
the targeted 38-record run. This flag records an operator assertion, not a
licence grant. Apply the agreement's retention, attribution, display and
redistribution requirements to database access and exports.

- [Geocoding requests](https://developers.google.com/maps/documentation/geocoding/requests-geocoding)
- [Geocoding policies](https://developers.google.com/maps/documentation/geocoding/policies)
- [Google Maps Platform terms](https://cloud.google.com/maps-platform/terms)

## Verified run (2026-12-15)

All 38 initially unresolved postcodes were queried after billing activation.
Nine cities were persisted; 29 remained without an exact, unambiguous
qualifying result. An interrupted run was resumed successfully; previously
written Google cities were not queried again.

| Postcode | City |
|---|---|
| DN14 8JR | Goole |
| EH52 6QS | Broxburn |
| IV23 2PH | Garve |
| KA6 6PG | Ayr |
| KT14 6LN | West Byfleet |
| KT14 6LY | West Byfleet |
| OX7 4AH | Chipping Norton |
| OX7 4DW | Chipping Norton |
| SN3 6AQ | Swindon |

Database verification confirmed `DN14 8JR` projects `Goole` in both `City`
and `LeadingCity`, with Google provenance. The 5,489 existing Royal Mail
corrections retained their original checksum, including values and timestamps.
All 17 focused Google/Royal Mail tests passed, and the CLI compiled.
