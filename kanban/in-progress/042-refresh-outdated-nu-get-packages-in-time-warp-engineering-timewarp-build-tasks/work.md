## Session

- 2026-12-28, Codex implementer, task 042.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-27T20:14:29Z

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks.
- Filter: TimeWarp.*
- Outdated:
- TimeWarp.Amuru 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru.Tools 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.10 -> 2.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
- Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo only.

## Results

Updated TimeWarp.Amuru and TimeWarp.Amuru.Tools to 3.0.0-beta.19 and TimeWarp.Terminal to 2.0.0-beta.11 for the dev CLI. The package version and both MSBuild pins are unchanged. The installed CLI builds the solution, but rebuilding the CLI fails on two Amuru API changes.

### How to validate

- Smoke — `./bin/dev build` passed with 0 warnings and 0 errors. No production code or test files changed, so no targeted test files applied.
- Smoke — `dotnet run --file tools/dev-cli/dev.cs -- --capabilities` failed with CS1061 and CS1503.
- `ganda repo audit --fix` failed verify-build during CLI self-install with the same errors. 47 checks passed. The written-paths warning concerns the unmatched _Imports.cs pattern in .editorconfig.
- `ganda repo fix CS1061 --dry-run` proposed zero changes.
- `ganda repo fix CS1503 --dry-run` proposed zero changes.
- Expect — the CLI compiles, prints its capabilities and passes audit self-install with the refreshed pins.

### Compatibility findings

- CS1061 at tools/dev-cli/endpoints/workflow-command.cs:81. DotNetRunBuilder no longer provides WithFile. Migrating the local call requires expanding the package-only scope unless Amuru restores compatibility.
- CS1503 at TimeWarp.Nuru.DevCli 4.0.0-beta.31 content/any/build/build-command.cs:19. WithVerbosity now expects TimeWarp.Amuru.Verbosity and the package passes a string. The configured NuGet feed lists beta.31 as the latest DevCli version. A compatible DevCli release or restored Amuru compatibility is needed.

## Blocked

2026-12-27: A compatible TimeWarp.Nuru.DevCli release is needed for CS1503, plus permission to migrate the local WithFile call for CS1061, or an Amuru release restoring compatibility with both APIs.
