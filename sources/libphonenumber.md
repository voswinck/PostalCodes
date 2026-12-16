# Google libphonenumber

| Property | Value |
|---|---|
| Status | Candidate |
| Provider | Google libphonenumber project |
| Repository | https://github.com/google/libphonenumber |
| Metadata | `resources/PhoneNumberMetadata.xml` in the pinned release |
| Geocoder | Offline geocoder resources in the same project |
| Licence | Apache 2.0 |

## Intended fields

- ISO region to E.164 country calling code.
- National prefix and validation format.
- Geographic text associated with national number prefixes in the offline
  geocoder.

## Constraints

- A country calling code can map to multiple ISO countries.
- A parsed country code is not a postal relationship.
- The geocoder associates *number prefixes* with place descriptions. Its free
  text is not a versioned administrative or postal code system.
- The project data can change; pin and checksum a release tag.

## Adapter plan

Import calling code/region metadata first. Store area-code candidates in a
telephone geography table and match only prefixes with an explicit textual
crosswalk. Do not backfill the postal view from a country code alone.
