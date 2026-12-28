## Session
- 2026-12-28, Codex resumed with the updated Nuru and Jaribu targets.

- 2026-12-28, Codex implementer, task 042.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-27T20:14:29Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-28T05:25:40Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 6ef14582-66c0-4872-a48d-8fb9f85862b0, max-turns 80, artifacts verdict.json — 2026-12-28T05:26:55Z

## Previous goal

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks.
- Filter: TimeWarp.*
- Outdated:
- TimeWarp.Amuru 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru.Tools 3.0.0-beta.18 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.10 -> 2.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
- Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo only.

## Previous attempt

Updated TimeWarp.Amuru and TimeWarp.Amuru.Tools to 3.0.0-beta.19 and TimeWarp.Terminal to 2.0.0-beta.11 for the dev CLI. The package version and both MSBuild pins are unchanged. The installed CLI builds the solution, but rebuilding the CLI fails on two Amuru API changes.

### Previous checks

- Smoke — `./bin/dev build` passed with 0 warnings and 0 errors. No production code or test files changed, so no targeted test files applied.
- Smoke — `dotnet run --file tools/dev-cli/dev.cs -- --capabilities` failed with CS1061 and CS1503.
- `ganda repo audit --fix` failed verify-build during CLI self-install with the same errors. 47 checks passed. The written-paths warning concerns the unmatched _Imports.cs pattern in .editorconfig.
- `ganda repo fix CS1061 --dry-run` proposed zero changes.
- `ganda repo fix CS1503 --dry-run` proposed zero changes.
- Expect — the CLI compiles, prints its capabilities and passes audit self-install with the refreshed pins.

### Compatibility findings

- CS1061 at tools/dev-cli/endpoints/workflow-command.cs:81. DotNetRunBuilder no longer provides WithFile. Migrating the local call requires expanding the package-only scope unless Amuru restores compatibility.
- CS1503 at TimeWarp.Nuru.DevCli 4.0.0-beta.31 content/any/build/build-command.cs:19. WithVerbosity now expects TimeWarp.Amuru.Verbosity and the package passes a string. The configured NuGet feed lists beta.31 as the latest DevCli version. A compatible DevCli release or restored Amuru compatibility is needed.

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks.
- Filter: TimeWarp.*
- Outdated:
- TimeWarp.Amuru 3.0.0-beta.18 -> 3.0.0-beta.20 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru.Tools 3.0.0-beta.18 -> 3.0.0-beta.20 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.10 -> 2.0.0-beta.11 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.31 -> 4.0.0-beta.33 (built for the new Amuru)
- TimeWarp.Jaribu packages, when pinned here: -> 1.0.0-beta.29
- Every outdated pin is dev-only. Bump them. The wave merges this task and does not release this repo. Change <Version> in source/Directory.Build.props only as the released-version check of `ganda repo audit --fix` writes it.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo, plus the calls in this repo's own dev CLI that the new Amuru breaks (for example `WithFile` on `DotNetRunBuilder` is gone).
- The Nuru pins, the version and the dev CLI edits were allowed on 2026-12-28, after Nuru 4.0.0-beta.33 was released.

## Results

Updated Amuru and Amuru.Tools to 3.0.0-beta.20, Terminal to 2.0.0-beta.11, Nuru and Nuru.DevCli to 4.0.0-beta.33, and Jaribu.TestingPlatform to 1.0.0-beta.29. The workflow now selects the dev runfile with `WithTarget(RunTarget.File(...))`. Removed four obsolete Jaribu `Proves` annotations without changing test registration or assertions. Both MSBuild pins remain at 18.12.2 and the package version stays at 2.0.1-beta.6.

### How to validate

- Smoke — `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed. `./bin/dev --capabilities` listed the workflow and file-based test routes.
- `./bin/dev build` initially reported CS0246 for the four annotations. After their removal it passed with 0 warnings and 0 errors.
- `ganda repo fix CS0246 --dry-run` proposed no changes. The beta.29 Jaribu assembly no longer defines ProvesAttribute.
- `tests/timewarp-build-tasks-tests/git-metadata-task.execute.cs` has no `#if !JARIBU_MULTI` guard. CI runs it as part of the test project.
- `ganda repo audit --fix` passed 47 checks with 0 failures and one advisory for the unmatched `[_Imports.cs]` pattern in .editorconfig at line 11.
- Expect — the CLI installs, the solution builds and packs, and CI discovers and passes all four GitMetadataTask.Execute cases.

### Review disposition

- Rounds: 1. Effort 1, roster: general (Claude, claude-opus-5-6).
- Final counts: bug 0, suggestion 0, nit 0. Open 0, wontfix 0.
- Disposition: clean.
- The diff also carries a one-word `BannedSymbols.txt` message change (`amuru` to `tw-amuru` skill name) from commit 10eade3.
- The reviewer did not run the build, tests or audit. The test run on Jaribu beta.29 is left to CI.
- Paths: `review/review-framework.md`, `review/round-1/`.

## Review

- Round 1: Done
