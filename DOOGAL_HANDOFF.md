# Doogal postcode work: paused

The user reported that the processes were killed by malware detection. Do not
retry or bypass the protection until the detection has been investigated and
the user authorizes continuation.

## Requested outcome

- Resolve the GB postcodes still unresolved after Royal Mail and Google using
  the Doogal `Post Town` field; retain source provenance.
- Import the full Doogal postcode ZIP. Use a single-valued `Roads` field only
  when the existing `Suburb/Address` is missing.
- Prefer the 2021 census output-area code for `StatKey`, falling back to the
  2011 output-area code and then existing values.
- Use Doogal's postcode population only when existing population is missing;
  identify it as the 2011 census postcode population.

The user confirmed these precedence rules.

## State at pause

- The source ZIP was downloaded to `cache\doogal-postcodes\postcodes.zip`
  (257,212,211 bytes). It contains a roughly 2.18 GB `postcodes.csv`.
- SQL migration ran against the configured database. It added
  `geo.DoogalPostcodeCity`, `geo.DoogalPostcodeEnrichment`, and
  `geo.DoogalPostcodeSnapshot`, and updated `geo.vwPostalCode`.
- At the last successful check, four Doogal post towns were persisted:
  `AB32 7BN`, `AB38 7AL`, `AB42 4PD`, and `AB42 5SG`. There were 271
  original NULL-city Royal Mail correction rows; the Doogal results are
  stored separately rather than modifying those rows.
- The full CSV import was stopped while running. Its completion and any
  published snapshot have **not** been verified. The implementation stages
  data in a connection-local temporary table and publishes it transactionally;
  check the database before deciding whether to rerun.
- The CLI build succeeded, and six focused Doogal parser tests passed.
  The full import, all historic lookups, and view-level integration behavior
  have not been verified. The Doogal work is incomplete.
- The earlier run's unresolved list remains in
  `C:\Users\voswiti\.copilot\session-state\150b59f2-9bb9-443c-9c84-55361900b7f2\files\gb-city-progress.log`.

## Changes to review

- `src\PostalCodes.Core\DoogalPostcodeParser.cs` and
  `src\PostalCodes.Core\DoogalPostcodeClient.cs`
- `src\PostalCodes.SqlServer\DoogalCityCorrectionService.cs`,
  `src\PostalCodes.SqlServer\DoogalPostcodeIngestionService.cs`, and
  `src\PostalCodes.SqlServer\Database\Schema.sql`
- `src\PostalCodes.Cli\Program.cs` and
  `tests\PostalCodes.Tests\DoogalPostcodeParserTests.cs`

## Resume checklist

1. Investigate the endpoint protection alert; obtain authorization before
   executing the affected tools again. Do not disable or work around it.
2. Verify current database contents, snapshot metadata, pending postcodes,
   process status, and the archive's integrity. Check for any partial work.
3. Review the parser and source mappings against the complete archive, including
   malformed records, duplicate normalized postcodes, missing output areas,
   population values, and quoted/multiline CSV fields. Test snapshot rollback.
4. Finish the full import and historic lookup, then validate actual output-view
   precedence and provenance, including `WF3 1SG` and unchanged records from
   other countries. Report resolved and unresolved counts.
5. Add source documentation and attribution. Doogal's
   [FAQ](https://www.doogal.co.uk/PostcodeFAQ) says data can be reused with
   relevant attribution and identifies ONS, census and Wikipedia sources;
   verify all underlying terms and attribution for the fields actually used.
   The [field descriptions](https://www.doogal.co.uk/PostcodeCsvFields) define
   `Roads`, census output areas and the 2011 postcode population.
6. Document how to obtain and refresh the ZIP, rerun the two CLI commands,
   recover from failure, and rerun focused and integration tests.
