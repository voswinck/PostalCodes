# Source-code geography

Country-specific implementations use the same geography taxonomy as
[`sources`](../sources/README.md):

```text
PostalCodes.Core/
  international/
  <continent>/<region>/<iso2>/

PostalCodes.SqlServer/
  international/
  <continent>/<region>/<iso2>/
```

The CLI remains in `PostalCodes.Cli` and registers adapters independently of
their physical paths. SDK-style projects include these folders recursively, so
moving implementation files does not change C# namespaces or assembly
contracts.

Keep shared parsing, ingestion, matching and persistence primitives in
`international`. Put country/territory-specific parsers, adapters and
ingestion services beneath the corresponding lowercase ISO 3166-1 alpha-2
folder. Prefer one country directory to contain a reusable implementation for
a closely related cross-country standard only when its ownership is clear.
