# Round 2 — general
**Date:** 2026-12-09
**Scope reviewed:** Branch `task/019-full-repository-implementation-review` vs `master` (M1–M10 fix). Re-verified each round-1 finding against the current sources and the recorded `## Results`. Scanned the fix delta for new defects.

## Summary

The fix matches the task. `GitMetadataTask` runs git in the directory the props pass, parses and formats the commit time with the invariant culture, and drains stderr before it blocks on stdout. Design-time builds skip the target. The nested `.editorconfig`, the `verify-samples` stub, the empty `tools/dev-cli/source/` props, and `claude.md` are gone. A six-test Jaribu project covers the throwaway repository, `fi-FI` and `ar-SA` formatting, the non-git fallback, and the packed nupkg. The recorded build and `dotnet test` runs cover that change. No new issues.

Gates were not re-run. The implementer recorded `./bin/dev build` (0 warnings, 0 errors), `dotnet test --configuration Release --no-build` (6/6), and the direct test-project run (6/6). `ganda repo audit` and the full `./bin/dev test` stay with the host audit node and CI, as the results say. `dev test` is `dotnet test -c Release` at the repo root (`tools/dev-cli/endpoints/test-command.cs`), which is the command they recorded with `--no-build` after that build.

## Re-verified

- **M1 — fixed.** `WorkingDirectory` is a public input (`source/timewarp-build-tasks/git-metadata-task.cs`). `RunGitCommand` sets `ProcessStartInfo.WorkingDirectory` when it is non-empty. The props pass `WorkingDirectory="$(MSBuildProjectDirectory)"`. `GitRepositoryWorkingDirectory_Should_Read_That_Repository` builds a throwaway repo outside this checkout and asserts that repo's hash and `2020-01-02T03:04:05`.
- **M2 — fixed.** `long.TryParse` uses `NumberStyles.Integer` and `CultureInfo.InvariantCulture`. All three `ToString` calls use `CommitDateFormat` and `CultureInfo.InvariantCulture`. `NonInvariantCulture_Should_Format_Iso8601` sets `CurrentCulture` to `fi-FI` and `ar-SA` and expects the same ISO string.
- **M3 — fixed.** `tests/timewarp-build-tasks-tests` is in `timewarp-build-tasks.slnx`. Root `global.json` selects the Microsoft Testing Platform runner. `workflow.yml` runs `dotnet test --configuration Release --no-build` on push, release, and non-probe dispatch. Pull requests run `dev workflow`, which calls `dev test`. The six tests are the four `GitMetadataTask_Execute_Given_` cases (two of them are the culture inputs) and the two package-layout cases. That matches the owner direction: fast checks of the task and of the packed layout, without a second consumer build.
- **M4 — fixed.** `tools/dev-cli/endpoints/verify-samples-command.cs` is deleted. No product file still references `verify-samples`.
- **M5 — fixed.** `source/timewarp-build-tasks/.editorconfig` is deleted. `git-metadata-task.cs` keeps its usings inside the file-scoped namespace and the diff no longer lacks a final newline.
- **M6 — fixed.** `StandardError.ReadToEndAsync()` starts before `StandardOutput.ReadToEnd()` and `WaitForExit()`.
- **M7 — fixed.** `TimeWarpSetGitMetadata` requires `'$(DesignTimeBuild)' != 'true'` as well as the enable flag. The packed `build/TimeWarp.Build.Tasks.props` in `artifacts/packages/TimeWarp.Build.Tasks.2.0.1-beta.2.nupkg` contains that condition and the `WorkingDirectory` attribute. The package-layout test asserts both.
- **M8 — fixed.** `tools/dev-cli/source/` is gone.
- **M9 — fixed.** `claude.md` is deleted and removed from the solution. `AGENTS.md` is four bullets: the MSBuild 18.12.2 pin, the `RS0030` reason, the props pack path, and the self-reference removal. `<Version>` in `source/Directory.Build.props` is still `2.0.1-beta.2`.
- **M10 — fixed.** `build-command.cs`, `test-command.cs`, and `global-usings.cs` end with a newline. `RunStepAsync` calls `.WithWorkingDirectory(RepoRoot)`.

The on-disk nupkg lists `build/` and `buildTransitive/` props and `net11.0/TimeWarp.Build.Tasks.dll`, and it has no `lib/` entry. That inspection read the artifact already produced by the recorded build. It was not a build, a test run, or an audit.

## Issues

None.
