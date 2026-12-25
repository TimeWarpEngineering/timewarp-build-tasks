## Goal (implementer restatement)

Delete leftover build settings

- Delete the "Source Link Configuration" group and what goes with it, as listed under RR-package-07
- Switch the two `LocalNuGetFeed` readers to `PackagesDirectory`, then delete the duplicated names in the root `Directory.Build.props`
- Delete the dev CLI lines listed under RR-dev-cli-04. Keep `GenerateDocumentationFile`, `IDE0065` and the `IL` codes. Keep the `RCS` codes if Roslynator was added
- Delete `TestingPlatformDotnetTestSupport`
- Remove `CS7035`, `NU1503` and the ten `CA` codes only if a build without them passes
- Build and tests pass, and the `repository` element of the nuspec is the same before and after

## Session

- 2026-12-25 — Implemented task 036 in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T16:14:29Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session bdead907-a836-4fe4-aaca-9dbeeb4ed521, max-turns 80, artifacts verdict.json — 2026-12-25T16:16:12Z

## Spec corrections

- Original checklist item “Delete the "Source Link Configuration" group and what goes with it, as listed under RR-package-07”. Delete the group and move `PublishRepositoryUrl` to Package Metadata. Removing it dropped the branch attribute while preserving the commit. Restoring it made the full repository element identical.

## Results

The package build and layout tests now use the shared `PackagesDirectory` path. Removed duplicate paths, unused CLI imports, redundant build and test settings, and obsolete warning suppressions. Kept `PublishRepositoryUrl` so NuGet still records the branch in the package.

### How to validate

- Smoke with `dotnet run --file tools/dev-cli/dev.cs -- self-install`. Expect a successful AOT publish. Passed without the ten CA codes or the RCS codes. The repo has no Roslynator package.
- `./bin/dev build` passed before cleanup, after cleanup and after restoring branch metadata. The final build had zero warnings and errors without CS7035 or NU1503 suppressions.
- Compare `unzip -p artifacts/packages/*.nupkg '*.nuspec' | grep '<repository '` before and after at the same HEAD. Expect identical type, URL, branch and commit. The final diff was empty.
- `tests/timewarp-build-tasks-tests/package.layout.cs` has no standalone Jaribu guard. Ran `tests/timewarp-build-tasks-tests/bin/Release/net11.0/timewarp-build-tasks-tests --filter-class Package_Layout_Given_`. Both layout tests passed. CI runs the full suite.
- `ganda repo audit --fix` passed all 44 checks with zero warnings.

### Review disposition

- Clean. One round, effort 1, roster `general`, reviewed at 1440d99. No findings (0 bug, 0 suggestion, 0 nit).
- The `PublishRepositoryUrl` spec correction is right: `NuGet.Build.Tasks.Pack.targets:309` sets the branch only when that property is true.
- The full test suite was not run locally. CI on the pull request covers it.
- Files: `review/review-framework.md`, `review/round-1/`.

## Review

- Round 1: Done
