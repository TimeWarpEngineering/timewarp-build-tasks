## Session

2026-12-25, task 035, implementer-codex.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-25T15:41:20Z

2026-12-25, resumed with the approved test-only coverage dependency.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T15:48:58Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 0f388bec-1c8f-4d3c-9667-11a67181a899, max-turns 80, artifacts verdict.json, disposition.md — 2026-12-25T15:50:50Z

## Goal (implementer restatement)

Correct two outdated audit overrides
- Check that the Jaribu test runner accepts the coverage flags without another package. The review did not verify this. If it does not, record that and stop before the next step
- Delete the outdated override and run `ganda repo audit --fix`, which adds coverage collection to the workflow
- Reword the other comment: the package, and the analyzers applied to every project, take no core-repo package. The dev CLI and the tests may
- The audit and CI pass
- Add Microsoft.Testing.Extensions.CodeCoverage to the test project only, with its version in Directory.Packages.props.
- Follow timewarp-multiavatar, whose workflow already collects coverage.
- The published package must not gain a dependency.
- Confirm that the coverage flags work, then go on with the rest of the checklist.

## Review

- Round 1: Done

## Notes

Task 030 recommendation T8 and findings RR-ci-config-04 and RR-ci-config-07 still match the two overrides. The workflow uses the Microsoft.Testing.Platform runner selected by global.json.

## Blocked

2026-12-25: Add Microsoft.Testing.Extensions.CodeCoverage to the test project and confirm the coverage flags work before resuming task 035.

Resolved on 2026-12-25 by the resume note. The original probe exited 5 because Jaribu lacked the coverage extension. With the test-only extension, `dotnet test --configuration Release --no-build --coverage --coverage-output-format cobertura --list-tests` discovered six tests.

## Spec corrections

- “Delete the outdated override and run `ganda repo audit --fix`, which adds coverage collection to the workflow” — the audit added only the artifact upload. Added collection flags to the existing non-PR test step following timewarp-multiavatar. Revalidated after the audit updated package pins.

## Results

Removed the obsolete coverage exemption and enabled Cobertura collection and upload on non-PR builds. The coverage extension is confined to the test project. Clarified that the package and project-wide analyzers must avoid core-repo dependencies, while tests and the dev CLI may use them.

### How to validate

- Smoke — `./bin/dev build` passed with zero warnings and errors. The built package's nuspec contains no package dependencies.
- Smoke — For each filter below, run `dotnet test --configuration Release --no-build --results-directory artifacts/coverage --coverage --coverage-output-format cobertura --coverage-output coverage.cobertura.xml` with that filter. Both files use the Jaribu test project and lack a standalone runfile guard.
- `package.layout.cs` with `--filter-class Package_Layout` passed both tests.
- `git-metadata-task.execute.cs` with `--filter-method GitRepositoryWorkingDirectory` passed one test.
- Expect — After the Git metadata test, `artifacts/coverage/coverage.cobertura.xml` contains a TimeWarp.Build.Tasks package with covered lines. Verified locally.
- `ganda repo audit --fix` passed all 44 checks with no warnings.
- Expect — PR CI passes and the next successful non-PR build uploads the coverage artifact. Hosted CI is pending the host's PR step.

### Review disposition

- Rounds: 1. Effort 1, roster: general (claude-opus-5-6).
- Final counts: bug 0, suggestion 0, nit 1 (`wontfix`). Open: 0.
- Disposition: accepted-exceptions. M1: the coverage pin sits under the MSBuild pin comment in `Directory.Packages.props`. The audit ceiling names only the two MSBuild packages, so nothing behaves wrongly.
- Not covered before merge: pull request CI runs the tests without the coverage flags. The first full run with coverage is the push to master.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/disposition.md`.
