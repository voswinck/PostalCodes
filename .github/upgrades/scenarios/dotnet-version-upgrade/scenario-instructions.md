# .NET Version Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: .NET 10 (LTS)

## User Preferences
### Technical Preferences
- Complete and validate the .NET 10 framework upgrade before beginning any France-data enrichment work.
- Package changes are limited to what is required for .NET 10 compatibility.
- Preserve existing behavior and avoid unrelated modifications.

### Custom Instructions
#### After Framework Upgrade
- Implement France La Poste official postal-to-INSEE associations.
- Add INSEE COG and census-population statistical city ranking.
- Add commune geometry and centroid enrichment.
- Prefer official/open data from data.gouv.fr: Base Officielle des Codes Postaux joined with INSEE census population; also consider data.europa.eu.
- Digiatlas is only permissible after its licence is verified and found suitable; it must not be assumed open.
- Treat PostcodeWorld and Simplemaps as restricted reference-only sources.
- After upgrade validation, perform FR work only within the remaining authorized workflow scope; report any continuation scope left for a parent task.

## Upgrade Options

### Strategy
- Upgrade Strategy: All-at-Once

### Project Structure
- Package Management: Per-Project (defer CPM to post-migration)

### Compatibility
- Unsupported Packages: Resolve Inline

### Reliability
- Test Coverage: Skip

## Strategy
**Selected**: All-At-Once
**Rationale**: Four SDK-style projects already target modern .NET 8, with a shallow dependency graph and no binary or source-incompatible APIs, so the migration can be performed as one atomic net10.0 upgrade.

### Execution Constraints
- Upgrade all four projects together as one atomic operation; do not introduce dependency-tier ordering or intermediate migration phases.
- Retarget every project to net10.0 while preserving existing behavior, and limit package changes to versions or removals required for net10.0 compatibility.
- Retain per-project package management; do not introduce Central Package Management during the migration. Once projects are SDK-style and on a single TFM, CPM can be added without migration-time VersionOverride friction.
- Resolve framework-provided or otherwise unsupported package references inline; review the assessment's behavioral `Uri` notices for applicability without treating them as automatic fixes or creating new test-baseline work.
- After code changes, restore, build the whole solution with zero errors, and run the existing applicable test suite. No generated test baseline is required.
