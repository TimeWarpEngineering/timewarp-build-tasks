## Goal (implementer restatement)

Enforce the code style rules in the build
- Set `EnforceCodeStyleInBuild` to `true` in the root `Directory.Build.props`
- Fix what the build then reports. The number is unknown until the first build. Do not hide a rule to make the build pass
- Decide whether to add Roslynator, and record the choice and reason in `work.md`. Without it the `RCS` lines in `.editorconfig` do nothing. The settings cleanup task needs this answer
- Build, tests and audit pass

## Session

2026-12-25 — Checked task 030 recommendation T7 and RR-ci-config-03. The root still sets TreatWarningsAsErrors and omits EnforceCodeStyleInBuild. Tests import the root defaults.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T15:44:13Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 31f6cd41-0421-4625-bae5-6cbf8e45fdde, max-turns 80, artifacts verdict.json — 2026-12-25T15:45:33Z

## Review

- Round 1: Done

## Notes

Leave Roslynator out. The SDK provides the IDE rules this build needs. Adding Roslynator would introduce a separate analyzer dependency and activate 34 RCS warning settings as errors across both projects. T10 can remove the inactive RCS settings. No rule was hidden or downgraded.

## Results

Enabled SDK code style enforcement in the root build defaults. Both the package and test projects inherit it with warnings treated as errors. The initial audit caught two IDE2003 violations when compiling the dev CLI. Added the required blank lines after the repository lookup guards in the build and test commands.

### How to validate

- Smoke — Run `dotnet msbuild <project> -getProperty:EnforceCodeStyleInBuild,TreatWarningsAsErrors` for each project in source and tests.
- Expect both values to be true. Confirmed for both projects.
- `./bin/dev build` passed with zero warnings and zero errors.
- `tests/timewarp-build-tasks-tests/git-metadata-task.execute.cs` compiled. No standalone `#if !JARIBU_MULTI` guard, so CI runs it.
- `tests/timewarp-build-tasks-tests/package.layout.cs` compiled. No standalone `#if !JARIBU_MULTI` guard, so CI runs it.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed after the spacing fixes. No tests reference `BuildCommand` or `TestCommand`.
- `ganda repo audit --fix` passed after the CLI fixes with 43 checks passed, zero failures and zero warnings.

### Review

- Round 1: effort 1, roster `general`, commit d9afc52. Findings: 0 bug, 0 suggestion, 0 nit; 0 open.
- The restatement matches the task. No misread.
- The recorded results compile the tests but do not run them. The pull request CI run is the first test run of this change, so the last checklist item stays open until it is green.
- Disposition: `clean`. Files: `review/review-framework.md`, `review/round-1/`.
