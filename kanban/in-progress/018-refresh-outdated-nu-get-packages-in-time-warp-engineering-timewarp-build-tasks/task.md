# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks.
Filter: TimeWarp.*
Outdated:
  TimeWarp.Build.Tasks 2.0.1-beta.1 -> 2.0.1-beta.2 (dev-only: this repo produces this package)
  TimeWarp.Amuru 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.10 -> 3.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Terminal 2.0.0-beta.2 -> 2.0.0-beta.3 (dev-only: tools/dev-cli/Directory.Build.props)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
Edit Directory.Packages.props in this repo only.

## Goal (implementer restatement)

Bring the four outdated dev-only TimeWarp pins in `Directory.Packages.props` up to the
versions the wave listed. The dev CLI is the only consumer of these pins. This wave
merges the bump and does not ship a new package, so the packed `<Version>` stays put.

Acceptance criteria:
- `TimeWarp.Build.Tasks` is `2.0.1-beta.2`.
- `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` are `3.0.0-beta.11`.
- `TimeWarp.Terminal` is `2.0.0-beta.3`.
- Every other `PackageVersion` in `Directory.Packages.props` stays as it is.
- `<Version>` in `source/Directory.Build.props` stays `2.0.1-beta.2`.
- `./bin/dev build` and `ganda repo audit` pass on those pins.

## Session

- Minted by ganda task wave run 20261128T223459Z-6b848e
- Bumped the four dev-only pins in `Directory.Packages.props`. `<Version>` in
  `source/Directory.Build.props` stayed `2.0.1-beta.2`.
- Boy-scout: `vscode-window-icon` was a fixable warning (`.vscode/settings.json` missing).
  `ganda repo audit --fix` wrote that file. It is gitignored, so the commit has no settings change.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T22:43:32Z
- Review oracle: claude (Opus 5.5, claude-opus-5-5), effort 1, roster general, round 1, turn cap 80, session not reported — disposition clean, 2026-11-29
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session dbb9392a-dc82-4d39-a843-a3454e7d9327, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-11-28T22:44:45Z

## Results

- `Directory.Packages.props`: `TimeWarp.Build.Tasks` 2.0.1-beta.1 -> 2.0.1-beta.2;
  `TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` 3.0.0-beta.10 -> 3.0.0-beta.11;
  `TimeWarp.Terminal` 2.0.0-beta.2 -> 2.0.0-beta.3.
- Other pins unchanged: `Microsoft.Build.Framework` and `Microsoft.Build.Utilities.Core` 18.12.2,
  `Microsoft.CodeAnalysis.BannedApiAnalyzers` 5.6.0, `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli`
  4.0.0-beta.18.
- `source/Directory.Build.props` `<Version>` remains `2.0.1-beta.2`.

### Gates

- `./bin/dev build`: PASS (0 warnings, 0 errors). Packed `artifacts/packages/TimeWarp.Build.Tasks.2.0.1-beta.2.nupkg`.
- Test files: none added or edited. `tests/` holds only `.gitkeep`, and nothing covers these pins. Full `./bin/dev test` left to CI.
- `dotnet run --file tools/dev-cli/dev.cs -- --help`: PASS. The runfile restored `TimeWarp.Amuru` 3.0.0-beta.11, `TimeWarp.Amuru.Tools` 3.0.0-beta.11, `TimeWarp.Build.Tasks` 2.0.1-beta.2, `TimeWarp.Terminal` 2.0.0-beta.3, and left `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` at 4.0.0-beta.18.
- `ganda repo audit`: first run exit 0 with advisory `vscode-window-icon` (warning, fixable). `ganda repo audit --fix`: PASS (41 passed, 0 failed, 0 warnings).

### How to validate

Smoke:

```bash
./bin/dev build
dotnet run --file tools/dev-cli/dev.cs -- --help
```

Expect: build reports 0 warnings and 0 errors and packs `TimeWarp.Build.Tasks.2.0.1-beta.2.nupkg`.
The dev CLI prints its help. Its restore uses `TimeWarp.Amuru` 3.0.0-beta.11,
`TimeWarp.Amuru.Tools` 3.0.0-beta.11, `TimeWarp.Build.Tasks` 2.0.1-beta.2, and
`TimeWarp.Terminal` 2.0.0-beta.3. `<Version>` in `source/Directory.Build.props` stays
`2.0.1-beta.2`.

### Review

- Rounds: 1. Effort 1, roster `general`.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. No findings, no wontfix, no escalations.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`,
  `review/disposition.md`.
- The reviewer ran no gates and no targeted command. It relied on the recorded build, dev CLI
  restore, and audit results above.

## Learnings

- Restatement imprecision (minor misread, no effect on the diff): the Goal says "The dev CLI is
  the only consumer of these pins." That holds for `TimeWarp.Amuru`, `TimeWarp.Amuru.Tools`, and
  `TimeWarp.Terminal`. `TimeWarp.Build.Tasks` is different. The root `Directory.Build.props` adds
  it as a `PrivateAssets="all"` build-time reference to every project except the package project
  itself, which removes it. It is still dev-only, because nothing ships with it as a dependency,
  but the dev CLI is not its only consumer. The task's own wording ("this repo produces this
  package") was accurate.

## Review

- Round 1: Done
