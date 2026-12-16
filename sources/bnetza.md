# German Bundesnetzagentur area codes

| Property | Value |
|---|---|
| Status | Ready / derived assignments only |
| Authority | Bundesnetzagentur (BNetzA) |
| Overview | https://www.bundesnetzagentur.de/DE/Fachthemen/Telekommunikation/Nummerierung/ONRufnr/start.html |
| Prefix directory and boundaries | https://www.bundesnetzagentur.de/DE/Fachthemen/Telekommunikation/Nummerierung/ONRufnr/Einteilung_ONB/start.html |
| Prefix CSV archive | https://www.bundesnetzagentur.de/DE/Fachthemen/Telekommunikation/Nummerierung/ONRufnr/_DL/Vorwahlverzeichnis_ONB.zip.zip?__blob=publicationFile&v=1 |
| Current geospatial product | `Aktuelle_Grenzen_10082026.zip`, discovered from the landing page |
| Boundary version | 2026-08-10 |

## Machine-readable content

- A semicolon CSV maps `Ortsnetzkennzahl;Ortsnetzname;KennzeichenAktiv`.
  The code is stored without the national `0`; Berlin is `30`.
- A date-versioned shapefile maps `ONB_NUMMER` to local-network polygons.
- The verified boundary package has 5,201 polygon records and an
  `ONB_NUMMER` character field.
- The verified 2026 package is DHDN/Gauss-Krüger zone 3 rather than WGS84.
- Boundary changes are published after local-network changes; scrape the
  landing page for the current dated URL rather than hard-coding one release.

## Recommended adapter

1. Discover, pin and archive both the CSV and dated shapefile.
2. Reproject polygons using a tested DHDN transformation.
3. Join postal centroids to polygons and record
   `method=centroid-in-polygon`.
4. If a postal polygon is available, compute percentage overlap and retain
   all affected area codes.
5. Use a nearest-polygon fallback only with `low` confidence.
6. Keep `30`; derive the national form `030` in presentation code.

BNetzA says the GIS data are available free of charge according to the
copyright notice in its imprint. It requires use of BNetzA's GIS data for
systematically correct allocation of local-network numbers. To avoid
redistributing the source geometries, ingest the polygons internally and expose
only derived area-code assignments with source/version evidence and
attribution.

Run:

```powershell
dotnet run --project src\PostalCodes.Cli -- ingest-de-area-codes
```
