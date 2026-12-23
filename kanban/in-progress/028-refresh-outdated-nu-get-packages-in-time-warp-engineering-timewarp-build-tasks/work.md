## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks.
- Filter: (all)
- Outdated:
- Microsoft.Build.Framework 18.12.2 -> 18.13.1 (dev-only: PrivateAssets=all on source/timewarp-build-tasks/timewarp-build-tasks.csproj)
- Microsoft.Build.Utilities.Core 18.12.2 -> 18.13.1 (dev-only: PrivateAssets=all on source/timewarp-build-tasks/timewarp-build-tasks.csproj)
- Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo only.

### Resume note (2026-12-23)

- Task 029 merged in PR #29 with exact 18.12.2 ceilings for both Microsoft.Build pins to preserve the minimum SDK.
- Merge current origin/master into the existing task branch, retain 18.12.2 for both entries and run the ceiling-aware outdated selector against the original scope.
- Both proposed updates should now be excluded.
- If no compatible update remains, record the outcome and validation in work.md and use the supported board-only task closure on this same ID, preserving the existing task history.
- Keep applicable audit fixes, do not introduce any other version bump or release.

## Session

2026-12-23 — Checked both proposed updates against AGENTS.md, Directory.Packages.props and the task 010 and 027 records. Task 010 verified MSBuild 18.12.2 on the minimum supported SDK 11.0.100. Task 027 retained both pins for this reason. PrivateAssets controls dependency propagation, but the packaged task DLL must still load in the consumer's MSBuild host.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-23T00:06:59Z

- 2026-12-23 — Resumed after PR #29. Merged origin/master into the claim branch and kept the existing task 028 resume note in the only conflict. The ceilings resolve the previous blocker.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-23T01:05:21Z

## Initial assessment

Both proposed updates require MSBuild 18.13.1 references, above the repository's 18.12.2 ceiling. Excluding both would remove the entire deliverable. The task needs a scope decision before implementation.

### Initial checks

- Smoke — Compare the two task entries with the pin comment in Directory.Packages.props and run `dotnet msbuild -version`.
- Expect — Both pins match the minimum SDK's MSBuild 18.12.2. The local SDK 11.0.101 reported 18.12.4.57004, also below 18.13.1.
- Build, targeted tests and audit were not run because the compatibility constraint blocked the change before implementation.

## Previous blocker

2026-12-23: Revise task 028 to exclude the protected MSBuild pins, or explicitly approve raising the minimum supported SDK and updating the compatibility policy.

## Results

No product change: Task 029 caps Microsoft.Build.Framework and Microsoft.Build.Utilities.Core at 18.12.2 for compatibility with .NET SDK 11.0.100. The refresh found no eligible updates across all 11 packages. Both pins and the package version remain unchanged.

### How to validate

- Smoke — Run `ganda nuget outdated --dry-run --no-cache` without a package filter.
- Expect — Confirmed that both MSBuild packages selected 18.12.2 and deferred 18.13.1. All nine other packages were current.
- `./bin/dev build` passed with zero warnings and zero errors.
- No targeted tests applied because no production code or test files changed.
- `ganda repo audit --fix` passed 41 checks with zero failures, zero warnings and no edits.
