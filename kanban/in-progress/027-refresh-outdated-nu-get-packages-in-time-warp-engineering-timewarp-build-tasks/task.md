# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks.
Filter: (all)
Outdated:
  Microsoft.Build.Framework 18.12.2 -> 18.13.1 (dev-only: PrivateAssets=all on source/timewarp-build-tasks/timewarp-build-tasks.csproj)
  Microsoft.Build.Utilities.Core 18.12.2 -> 18.13.1 (dev-only: PrivateAssets=all on source/timewarp-build-tasks/timewarp-build-tasks.csproj)
  TimeWarp.Nuru 4.0.0-beta.26 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Terminal 2.0.0-beta.9 -> 2.0.0-beta.10 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.26 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Jaribu.TestingPlatform 1.0.0-beta.23 -> 1.0.0-beta.25 (dev-only: tests/timewarp-build-tasks-tests/timewarp-build-tasks-tests.csproj)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.

## Session

- Minted by ganda task wave run 20261222T090300Z-9eb0b2
- Wave plan: dev-only, no release
