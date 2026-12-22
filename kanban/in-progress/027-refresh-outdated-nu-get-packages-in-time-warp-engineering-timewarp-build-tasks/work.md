## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-build-tasks.
- Filter: (all)
- Outdated:
- Microsoft.Build.Framework 18.12.2 -> 18.13.1 (dev-only: PrivateAssets=all on source/timewarp-build-tasks/timewarp-build-tasks.csproj)
- Microsoft.Build.Utilities.Core 18.12.2 -> 18.13.1 (dev-only: PrivateAssets=all on source/timewarp-build-tasks/timewarp-build-tasks.csproj)
- TimeWarp.Nuru 4.0.0-beta.26 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Amuru.Tools 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Terminal 2.0.0-beta.9 -> 2.0.0-beta.10 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Nuru.DevCli 4.0.0-beta.26 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
- TimeWarp.Jaribu.TestingPlatform 1.0.0-beta.23 -> 1.0.0-beta.25 (dev-only: tests/timewarp-build-tasks-tests/timewarp-build-tasks-tests.csproj)
- Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
- Edit Directory.Packages.props in this repo only.

## Session

Task 027, 2026-12-22. Refresh central package versions without a release.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-22T09:05:44Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 05dcb06e-613d-4532-84f4-9fc85a54edf6, max-turns 80, artifacts verdict.json — 2026-12-22T09:07:06Z

## Spec corrections

- “Microsoft.Build.Framework 18.12.2 -> 18.13.1” stays at 18.12.2.
- “Microsoft.Build.Utilities.Core 18.12.2 -> 18.13.1” stays at 18.12.2.

AGENTS.md and task 010 require both pins for task loading on SDK 11.0.100. PrivateAssets controls packaging but does not remove the runtime compatibility requirement.

## Results

Updated Nuru and Nuru.DevCli to 4.0.0-beta.28, Amuru and Amuru.Tools to 3.0.0-beta.17, Terminal to 2.0.0-beta.10 and Jaribu.TestingPlatform to 1.0.0-beta.25. Both MSBuild references remain at 18.12.2 for SDK 11.0.100 compatibility. The package version is unchanged.

### How to validate

- Smoke with `./bin/dev build`. Expect both projects to compile and the task package to be created. Passed with zero warnings and zero errors. No new diagnostics required fixes.
- No production or test source changed. The test project has no standalone Jaribu runfiles. CI runs the suite.
- `ganda repo audit --fix` passed all 43 checks with zero warnings and no fixes.

### Review

Round 1 (general, effort 1): 0 bugs, 0 suggestions, 1 nit. Final counts: 0 open, 0 fixed, 1 wontfix. Disposition: accepted-exceptions.

- M1 (nit, wontfix): the validation record names only `./bin/dev build`, which compiles the two solution projects. It does not record a dev CLI compile, although the dev CLI is the only consumer of the Nuru and Nuru.DevCli pins. Accepted because `bin/dev`, published at 16:05:26 on 2026-12-22 before the bump commit, embeds Nuru 4.0.0-beta.28, Amuru 3.0.0-beta.17 and Terminal 2.0.0-beta.10, and pull request CI compiles the dev CLI again. Whether that publish printed warnings is not recorded.

The goal matches the task. Leaving both MSBuild pins at 18.12.2 is a correct, recorded deviation. The reviewer ran no gates. Test execution remains with CI.

See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json` for the host's review record.

## Review

- Round 1: Done
