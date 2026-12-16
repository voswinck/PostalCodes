# ONS Postcode Directory February 2026

- **Provider:** Office for National Statistics
- **Dataset:** [ONS Postcode Directory (February 2026) for the UK](https://geoportal.statistics.gov.uk/datasets/ons-postcode-directory-february-2026-for-the-uk/about)
- **Licensing:** [ONS geography licences](https://www.ons.gov.uk/methodology/geography/licences)
- **Scope:** Great Britain, Northern Ireland, Guernsey (`GY`), Isle of Man
  (`IM`) and Jersey (`JE`)
- **Local role:** UK statistical-reference source and coverage fallback

The importer reads the ZIP's postcode-area CSVs directly. It excludes rows with
a termination date and retains postcode, latitude/longitude, country, district,
ward and 2021 Census output-area codes. ONSPD coordinates are omitted when the
archive's grid indicator is `9`, including placeholder Crown Dependency
coordinates.

The three Crown Dependencies use their ISO countries (`GG`, `JE`, `IM`).
Northern Ireland is represented as country `GB`, state `GB-NIR`. This allows
`BT` postcodes to participate in the same postcode view as the rest of GB while
preserving Northern Ireland identity.

ONSPD does not replace an existing higher-priority locality or coordinate
source. Its OA value is used as a statistical-key fallback when Doogal does not
supply one.

```powershell
dotnet run --project src\PostalCodes.Cli -- run `
  --source onspd-uk --countries GB,GG,JE,IM `
  --archive 'C:\Users\voswi\Downloads\ONSPD_FEB_2026.zip'
```

ONSPD is open geospatial data under OGL except where otherwise stated. Preserve
the archive's Office for National Statistics, Ordnance Survey and Royal Mail
copyright/database acknowledgements and any postcode-product terms supplied
with the dataset.
