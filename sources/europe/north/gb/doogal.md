# Doogal UK postcode archive

- **Provider:** Doogal
- **Primary archive:** <https://www.doogal.co.uk/files/postcodes.zip>
- **Documentation:** <https://www.doogal.co.uk/PostcodeFAQ>
- **Scope:** active UK postcode units available in the Doogal archive
- **Local role:** UK statistical-reference source

The ZIP is streamed from `postcodes.csv`; it is not duplicated as an
uncompressed 2 GB file in the repository. The importer stores active postcode
units with coordinates, country, district and ward identity, built-up-area
locality, Census output area, postcode population and a single-valued road.
Terminated postcodes are retained only in the source archive and are not
published as current observations.

The FAQ-derived archive coverage excludes `GY`, `IM` and `JE`. These are supplied
by ONSPD February 2026. Northern Ireland is also
cross-checked through ONSPD, which uses `N92000002`/`GB-NIR`.

Doogal observations do not replace an existing higher-priority locality or
coordinate source. Their OA value is used as the canonical UK statistical key.

The bulk CSV has no Post Town field. `Built up area` is a locality fallback, not
a Royal Mail post-town assertion. The separate Doogal page correction workflow
can supply Post Town values for unresolved corrections after the baseline has
been imported.

```powershell
dotnet run --project src\PostalCodes.Cli -- run `
  --source doogal-postcodes --countries GB `
  --archive cache\doogal-postcodes\postcodes.zip
```

Doogal's FAQ describes reuse with attribution and names underlying ONS, census,
postcode and Wikipedia sources. Preserve the recorded attribution and review
all underlying terms before public redistribution.
