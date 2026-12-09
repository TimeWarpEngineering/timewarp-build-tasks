# Refresh outdated NuGet packages

## Description

Refresh the five outdated dev-only NuGet package pins reported by `ganda nuget outdated` in `Directory.Packages.props`:

- `TimeWarp.Nuru`: `4.0.0-beta.18` → `4.0.0-beta.21` (dev-only: `tools/dev-cli/Directory.Build.props`)
- `TimeWarp.Nuru.DevCli`: `4.0.0-beta.18` → `4.0.0-beta.21` (dev-only: `tools/dev-cli/Directory.Build.props`)
- `TimeWarp.Amuru`: `3.0.0-beta.11` → `3.0.0-beta.12` (dev-only: `tools/dev-cli/Directory.Build.props`)
- `TimeWarp.Amuru.Tools`: `3.0.0-beta.11` → `3.0.0-beta.12` (dev-only: `tools/dev-cli/Directory.Build.props`)
- `TimeWarp.Terminal`: `2.0.0-beta.3` → `2.0.0-beta.7` (dev-only: `tools/dev-cli/Directory.Build.props`)

All five outdated packages are dev-only (`tools/dev-cli`). Do not change `<Version>` in `source/Directory.Build.props` (`2.0.1-beta.2`).

## Goal (implementer restatement)

Bump the five dev-only TimeWarp package pins (Nuru, Nuru.DevCli, Amuru, Amuru.Tools, Terminal) in
`Directory.Packages.props` to the newest versions `ganda nuget outdated` reports, without touching
the other pins or the product `<Version>` (2.0.1-beta.2).

Acceptance: the dev CLI self-installs and runs with the new pins (any API breaks in `tools/dev-cli/`
fixed), `./bin/dev build` is clean, and `ganda nuget outdated` reports 0 outdated packages.
Audit is run by the host audit step, not this pass.

## Requirements

- Update the five `PackageVersion` pins in `Directory.Packages.props` to the latest versions above (or any newer patch/prerelease reported by `ganda nuget outdated` at implementation time).
- Leave the remaining pins unchanged (`Microsoft.Build.Framework` 18.12.2, `Microsoft.Build.Utilities.Core` 18.12.2, `TimeWarp.Build.Tasks` 2.0.1-beta.2, `Microsoft.CodeAnalysis.BannedApiAnalyzers` 5.6.0).
- Keep `<Version>` in `source/Directory.Build.props` at `2.0.1-beta.2`.
- Rebuild `tools/dev-cli` (`dotnet run --file tools/dev-cli/dev.cs -- self-install`) to verify the bumped `TimeWarp.Nuru` / `TimeWarp.Nuru.DevCli` / `TimeWarp.Amuru` / `TimeWarp.Terminal` pins compile and run cleanly; fix any API changes in `tools/dev-cli/` if introduced by the bump.
- Verify `./bin/dev build`, `ganda nuget outdated` (0 outdated), and `ganda repo audit` pass cleanly.

## Checklist

- [x] Bump the five outdated `PackageVersion` entries in `Directory.Packages.props`
- [x] Run `dotnet run --file tools/dev-cli/dev.cs -- self-install` and `./bin/dev --help`
- [x] Run `./bin/dev build` and confirm 0 warnings / 0 errors
- [x] Run `ganda nuget outdated` and confirm 0 outdated packages
- [ ] Run `ganda repo audit` (host audit step) and record `## Results` / `### How to validate`

## Session

- Created: 2844233 (2026-12-08)
- Filed by: Antigravity (`agy`) session `441c043c-58d4-4d4f-af1b-949af1e242f1` (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 23f238ae-9edd-46cb-9e7a-2b1cc20ee27e, max-turns 500, Done — 2026-12-08T23:57:22Z
- Reviewer: grok session `01a25817-2bac-7e40-9640-e257e9a85844` (2026-12-09), effort 1, roster general
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25817-2bac-7e40-9640-e257e9a85844, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-08T23:59:52Z

## Review

- Round 1: Done

## Notes

- Checked via `ganda nuget outdated` on 2026-12-09 against `master` (`1834122`).
- `Microsoft.Build.Framework` and `Microsoft.Build.Utilities.Core` remain pinned to `18.12.2` to match .NET SDK 11.0.100 (Task 010).

## Results

Bumps the five dev-only TimeWarp package pins in `Directory.Packages.props` used by `tools/dev-cli`:
`TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` 4.0.0-beta.18 → 4.0.0-beta.21, `TimeWarp.Amuru` and
`TimeWarp.Amuru.Tools` 3.0.0-beta.11 → 3.0.0-beta.12, and `TimeWarp.Terminal` 2.0.0-beta.3 → 2.0.0-beta.7.
No API changes were needed in `tools/dev-cli/`. The other pins and the product `<Version>`
(`2.0.1-beta.2`) are unchanged, so the shipped `TimeWarp.Build.Tasks` package is unaffected.

### How to validate

Gates run in this pass:

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` — succeeded (dev CLI published to `./bin`)
- `./bin/dev --help` — exit 0, help renders
- `./bin/dev build` — Build succeeded, 0 Warning(s), 0 Error(s)
- `ganda nuget outdated` — "All packages are up to date!" (0 outdated)
- Tests: none run; the change edits only package pins for the dev CLI and the `tests/` folder has no test file covering it. CI runs the full suite.
- `./bin/dev deps check`: the dev CLI has no `deps` command; not run.
- `ganda repo audit`: owned by the host audit step.

Smoke: `dotnet run --file tools/dev-cli/dev.cs -- self-install && ./bin/dev --help && ./bin/dev build && ganda nuget outdated`

Expect: the dev CLI installs and prints help, the build reports 0 warnings / 0 errors, and
`ganda nuget outdated` reports all packages up to date.

### Review disposition

- Rounds: 1. Roster / effort: general, effort 1.
- Counts: bug 0 open / 0 fixed / 0 wontfix; suggestion 0; nit 0. Final open count: 0.
- Disposition: clean. No findings, no wontfix, no escalation.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
- The implementer restatement matches the original task (five named pins, other pins and product `<Version>` left alone, dev-cli self-install and a clean build, zero outdated). No misread.
