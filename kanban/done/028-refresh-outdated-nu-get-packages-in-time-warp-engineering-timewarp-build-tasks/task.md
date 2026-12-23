# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks.
Filter: (all)
Outdated:
  Microsoft.Build.Framework 18.12.2 -> 18.13.1 (dev-only: PrivateAssets=all on source/timewarp-build-tasks/timewarp-build-tasks.csproj)
  Microsoft.Build.Utilities.Core 18.12.2 -> 18.13.1 (dev-only: PrivateAssets=all on source/timewarp-build-tasks/timewarp-build-tasks.csproj)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.

## Session

- Minted by ganda task wave run 20261223T000515Z-1aec6b
- Wave plan: dev-only, no release

## Resume note

2026-12-23

```text
Task 029 merged in PR #29 with exact 18.12.2 ceilings for both Microsoft.Build pins to preserve the minimum SDK. Merge current origin/master into the existing task branch, retain 18.12.2 for both entries and run the ceiling-aware outdated selector against the original scope. Both proposed updates should now be excluded. If no compatible update remains, record the outcome and validation in work.md and use the supported board-only task closure on this same ID, preserving the existing task history. Keep applicable audit fixes, do not introduce any other version bump or release.
```
