# Round 1 — general
**Date:** 2026-11-29
**Scope reviewed:** branch `task/018-refresh-outdated-nu-get-packages-in-time-warp` vs `master`
(`git diff master...HEAD`): `Directory.Packages.props` (1 line) plus the kitchen `task.md`.

## Summary

The change bumps four `PackageVersion` pins on the single long line in
`Directory.Packages.props`: `TimeWarp.Build.Tasks` 2.0.1-beta.1 -> 2.0.1-beta.2,
`TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` 3.0.0-beta.10 -> 3.0.0-beta.11, and
`TimeWarp.Terminal` 2.0.0-beta.2 -> 2.0.0-beta.3. A token-by-token read of the before and after
line shows no other edit: `Microsoft.CodeAnalysis.BannedApiAnalyzers` 5.6.0 (with its
PrivateAssets/IncludeAssets metadata), `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` 4.0.0-beta.18
are unchanged, and the Microsoft.Build pins outside the hunk are untouched.
`source/Directory.Build.props` `<Version>` is still `2.0.1-beta.2`, as the task requires.

Every acceptance criterion in the task matches the diff. The recorded `## Results` cover the
change: `./bin/dev build` PASS with 0 warnings, the dev CLI runfile restore lists each bumped
version, and `ganda repo audit --fix` PASS. No tests exist for these pins (`tests/` holds only
`.gitkeep`), and the record says so. The pin on `TimeWarp.Build.Tasks` 2.0.1-beta.2 equals this
repo's own packed version. That is not a restore cycle: the package project removes the
reference (`source/timewarp-build-tasks/timewarp-build-tasks.csproj:27`), and the recorded
restore resolved 2.0.1-beta.2 from the feed.

Risk is low. No issues.

## Issues

<!-- none -->
