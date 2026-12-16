# Statoids and HASC

| Property | Value |
|---|---|
| Status | Restricted / reference |
| Provider | Gwillim Law / Shirley Law Usry |
| Reference | https://www.statoids.com/ |
| Data sale notice | https://www.statoids.com/datasale.html |
| Example | https://statoids.com/yaf.html |

## Intended fields

HASC and provider tabulations of subdivisions, alternative/historic names,
codes, historical population and administrative notes.

Population on a Statoids page is useful as historical context only. It must not
compete with a dated national statistical-office population in city ranking
unless no current official source exists and a lawful local import has been
approved. Add `PopulationYear` and `PopulationGeography` to any licensed record
so a historic province total cannot outrank a municipality total.

## Licence and policy

The website is copyrighted and offers a commercial data sale. Unrestricted web
scraping, copying or redistribution is **not assumed to be permitted**.

No automatic scraper is registered for this source. Manual observation may be
used for conceptual verification, but do not place copied rows in the database
or public API unless the applicable terms and a licence for the intended use
are approved.

## Safe alternatives

- Build a reviewed ISO 3166-2/national-code crosswalk.
- Generate no HASC where evidence is incomplete.
- Purchase Statoids data if HASC completeness and its historic model are
  explicitly required.
- Use official national/Eurostat statistics, keyed by a versioned statistical
  identifier, to determine leading-city population rank.

## Adapter gate

A future adapter must require a licence confirmation parameter and a clearly
documented local/licensed input path. It must not fetch and bulk-copy public
HTML pages by default.

## Role in a scrape run

If licensed, import Statoids into a HASC crosswalk table—not directly into
`PostalCityCandidate`. A match may use its subdivision/HASC and historic alias
as evidence, while population, primary-city and area-code ranking require a
current authoritative statistical or telecommunications source.
