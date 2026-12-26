## Session

2026-12-26 · Implement task 039 in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T00:50:43Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 49888756-aa7d-479c-97c5-135ea9377ba7, max-turns 120, artifacts verdict.json, disposition.md — 2026-12-26T00:52:14Z

## Goal (implementer restatement)

`dev build` and `dev test` are local copies of commands that many of our repositories share. Use the shared ones from TimeWarp.Nuru.DevCli, as the first repository to do so.
- Update TimeWarp.Nuru.DevCli to the release that has the shared commands
- Delete `build-command.cs` and `test-command.cs` from `tools/dev-cli/endpoints/`, and what only they used
- `dev build` and `dev test` work, and one test class can be run alone
- CI still builds, tests and collects coverage
- Record in `work.md` what the next repository needs to know to switch
The blocker is gone: TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.31 are on nuget.org (released 2026-12-26) and contain task 644 (TRACEPARENT) and task 645 (shared build and test commands). Update to that version as part of this task.

## Notes for the next repository

- Update both TimeWarp.Nuru and TimeWarp.Nuru.DevCli to 4.0.0-beta.31. Remove the local routes before enabling their replacements. Keep endpoint discovery.
- For a file-based CLI, put the three Compile items in [Directory.Build.targets](../../../tools/dev-cli/Directory.Build.targets). Directory.Build.props runs before NuGet defines NuruDevCliContentDirectory. An unconditional include there failed on first install because the SDK looked under tools/dev-cli/build. Guard the items until restore supplies the property.
- Compile build/build-command.cs and test/*.cs plus the runner for your test framework. This solution uses Jaribu on Microsoft.Testing.Platform, so register DotNetDevTestRunner in DevCli.DevTestRunners.ConfigureRunner. Jaribu runfile repos use the separate Jaribu runner instead.
- Reinstall the binary. Use --verbose for detailed builds. Check scripts for the removed local --quiet flags. Although the shared route advertises files, this runner supports class selection instead. Use a unique fully qualified class name because Jaribu matches substrings. The runner labels even filtered runs “full suite”, so verify the count.
- Keep the separate CI coverage invocation. The shared runner does not forward coverage switches.

## Results

Replaced the local build and test commands with TimeWarp.Nuru.DevCli 4.0.0-beta.31 and registered its .NET test runner. Developers can run one Jaribu class by name. Pull requests use the shared commands through the existing workflow. Push and merge builds retain the separate Release test step and Cobertura artifact upload.

### How to validate

- Smoke with `dotnet run --file tools/dev-cli/dev.cs -- self-install` and `./bin/dev --capabilities`. Installation passed and both routes appeared once.
- `./bin/dev build` passed with zero warnings and errors and produced the Release package.
- `./bin/dev test --filter-class TimeWarp.Build.Tasks.Tests.Package_Layout_Given_` passed both tests in tests/timewarp-build-tasks-tests/package.layout.cs. Expect exactly two tests. No tests directly reference the CLI types and the test project has no standalone runfile guard.
- Expect the PR workflow to run the unfiltered suite and a push or merge dispatch to upload artifacts/coverage/coverage.cobertura.xml. Verified the workflow wiring locally. CI runs those steps.
- `ganda repo audit --fix` passed all 44 checks with zero failures and warnings.

### Review disposition

- Round 1, effort 2, roster general: accepted-exceptions, 0 open. Counts: 1 nit wontfix (M1).
- M1: the change also pins TimeWarp.Build.Tasks 2.0.1-beta.5 and bumps this package to 2.0.1-beta.6. File times show the recorded solution build ran before both edits. CI builds and tests the final tree before merge.
- Files: [review-framework.md](review/review-framework.md), [disposition.md](review/disposition.md), and `review/round-1/merged.md`, which the host writes.

## Review

- Round 1: Done
