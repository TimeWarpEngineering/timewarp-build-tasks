# Refresh outdated NuGet packages

## Description

Refresh the five outdated dev-only NuGet package pins reported by `ganda nuget outdated` in `Directory.Packages.props`:

- `TimeWarp.Nuru`: `4.0.0-beta.18` → `4.0.0-beta.21` (dev-only: `tools/dev-cli/Directory.Build.props`)
- `TimeWarp.Nuru.DevCli`: `4.0.0-beta.18` → `4.0.0-beta.21` (dev-only: `tools/dev-cli/Directory.Build.props`)
- `TimeWarp.Amuru`: `3.0.0-beta.11` → `3.0.0-beta.12` (dev-only: `tools/dev-cli/Directory.Build.props`)
- `TimeWarp.Amuru.Tools`: `3.0.0-beta.11` → `3.0.0-beta.12` (dev-only: `tools/dev-cli/Directory.Build.props`)
- `TimeWarp.Terminal`: `2.0.0-beta.3` → `2.0.0-beta.7` (dev-only: `tools/dev-cli/Directory.Build.props`)

All five outdated packages are dev-only (`tools/dev-cli`). Do not change `<Version>` in `source/Directory.Build.props` (`2.0.1-beta.2`).

## Requirements

- Update the five `PackageVersion` pins in `Directory.Packages.props` to the latest versions above (or any newer patch/prerelease reported by `ganda nuget outdated` at implementation time).
- Leave the remaining pins unchanged (`Microsoft.Build.Framework` 18.12.2, `Microsoft.Build.Utilities.Core` 18.12.2, `TimeWarp.Build.Tasks` 2.0.1-beta.2, `Microsoft.CodeAnalysis.BannedApiAnalyzers` 5.6.0).
- Keep `<Version>` in `source/Directory.Build.props` at `2.0.1-beta.2`.
- Rebuild `tools/dev-cli` (`dotnet run --file tools/dev-cli/dev.cs -- self-install`) to verify the bumped `TimeWarp.Nuru` / `TimeWarp.Nuru.DevCli` / `TimeWarp.Amuru` / `TimeWarp.Terminal` pins compile and run cleanly; fix any API changes in `tools/dev-cli/` if introduced by the bump.
- Verify `./bin/dev build`, `ganda nuget outdated` (0 outdated), and `ganda repo audit` pass cleanly.

## Checklist

- [ ] Bump the five outdated `PackageVersion` entries in `Directory.Packages.props`
- [ ] Run `dotnet run --file tools/dev-cli/dev.cs -- self-install` and `./bin/dev --help`
- [ ] Run `./bin/dev build` and confirm 0 warnings / 0 errors
- [ ] Run `ganda nuget outdated` and confirm 0 outdated packages
- [ ] Run `ganda repo audit` and record `## Results` / `### How to validate`

## Session

- Created: 2844233 (2026-12-08)
- Filed by: Antigravity (`agy`) session `441c043c-58d4-4d4f-af1b-949af1e242f1` (2026-12-09)

## Notes

- Checked via `ganda nuget outdated` on 2026-12-09 against `master` (`1834122`).
- `Microsoft.Build.Framework` and `Microsoft.Build.Utilities.Core` remain pinned to `18.12.2` to match .NET SDK 11.0.100 (Task 010).
