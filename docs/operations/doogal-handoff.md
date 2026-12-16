# Doogal postcode work: UK statistical reference

## Current state

- `doogal-postcodes` is a lower-priority statistical reference at priority 110.
- `onspd-uk` is a lower-priority statistical reference at priority 120 and
  supplies `GY`, `IM`, `JE` and independent coverage of `BT`/Northern Ireland.
- Existing source winner priorities are unchanged. Doogal and ONSPD OA values
  override only `StatKey` in the canonical view.
- The downloaded archive is cached at
  `cache\doogal-postcodes\postcodes.zip` (257,212,211 bytes).
- The December 2026 local run imported 1,799,618 active postcode units with
  zero rejected records. Terminated rows are not published as current
  observations.
- The canonical observation imports built-up-area locality, coordinates,
  country/district/ward identity, OA21/OA11, 2011 postcode population and a
  single-valued road. The output labels population as postcode-level 2011
  census population.
- `BT` records in Northern Ireland remain `GB`/`GB-NIR`. Doogal supplies the
  preferred OA key, while an existing higher-priority source still wins the
  locality and coordinate row when present. ONSPD supplies the Crown
  Dependencies as `GG`, `JE` and `IM`.

## Commands

```powershell
dotnet run --project src\PostalCodes.Cli -- run `
  --source doogal-postcodes --countries GB `
  --archive cache\doogal-postcodes\postcodes.zip

dotnet run --project src\PostalCodes.Cli -- run `
  --source onspd-uk --countries GB,GG,JE,IM `
  --archive 'C:\Users\voswi\Downloads\ONSPD_FEB_2026.zip'
```

The separately retained `ingest-gb-doogal` command publishes the compact
road/OA/population enrichment table used by older correction workflows.

## Remaining enrichment

The bulk Doogal CSV does not contain Post Town. Resolving unresolved Royal Mail
and Google corrections from Doogal's postcode pages is a later, separately
reviewed enrichment and is not part of baseline completeness.

1. Use `resolve-gb-doogal-cities` only for unresolved candidates.
2. Preserve source URLs and hashes for returned pages.
3. Verify post-town conflicts and unchanged observations from other sources.
4. Review Doogal's FAQ, field descriptions and all underlying ONS/census/
   postcode/Wikipedia terms before public redistribution.
