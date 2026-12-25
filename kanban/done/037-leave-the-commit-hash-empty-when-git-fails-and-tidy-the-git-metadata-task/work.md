## Goal (implementer restatement)

Leave the commit hash empty when git fails and tidy the git metadata task
- Read both values with one `git log` call and delete the parse-failure branch (RR-package-06)
- Leave `CommitHash` empty when git fails (RR-package-02). Update the documentation that names `unknown`
- Give the remaining warning a `TWBT` code and put git's error on one line (RR-package-03)
- End `CommitDate` with `Z` (RR-package-04), only if a timewarp-state release with its task 187 is out. Until then, its version dialog would show local time. If it is not out, leave this step out and file it as its own task
- Remove the inherited git variables before starting git (RR-x-02)
- In the tests, assert that no error is logged and use fixture dates that differ (RR-tests-02). Clear the git variables in `SetupOnce` (RR-tests-03). The RR-x-02 test sets `GIT_DIR` after that cleanup
- Build, tests and audit pass
- Steven, 2026-12-25: leave the hash empty. This replaces the rule from task 021 (2026-12-09) to keep `"unknown"`. The review found no code of ours that needs a value there, and timewarp-source-generators treats `"unknown"` as an error. Do not change that check here.

## Session

2026-12-26 · Task 037 implementation in the claimed worktree.

TimeWarp.State task 187 is still in to-do. Its latest prerelease was v12.0.0-beta.26. Published follow-up task 041 for RR-package-04 to avoid changing the version dialog's time display.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T17:09:28Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session e057059f-b6f0-4f0b-8527-d629a1e44de9, max-turns 80, artifacts verdict.json — 2026-12-25T17:11:04Z

## Results

GitMetadataTask reads the hash and committer timestamp together with one git log call. It ignores inherited repository variables so a build launched by a hook reads the project's repository. On failure it clears both outputs and logs one single-line TWBT0002 warning. The timestamp keeps its existing UTC format pending task 041.

### How to validate

- Smoke — Run the GitMetadataTask tests with a second repository selected by GIT_DIR and a fixture whose author and committer dates differ. Run the fallback case with populated outputs outside a repository.
- Expect — The project repository supplies the hash and UTC committer date across cultures. Failure clears both values, logs one coded warning and no errors, and returns success.
- `./bin/dev build` passed with zero warnings and errors after correcting IDE0008.
- `tests/timewarp-build-tasks-tests/git-metadata-task.execute.cs` is a compiled suite file without a standalone guard. `tests/timewarp-build-tasks-tests/bin/Release/net11.0/timewarp-build-tasks-tests --filter-class GitMetadataTask` passed all five cases.
- `tests/timewarp-build-tasks-tests/recording-build-engine.cs` is a compiled helper without a standalone guard. The same five cases exercised it. CI runs the full suite.
- `ganda repo audit --fix` passed all 44 checks with no warnings.

### Review

- Round 1, effort 1, roster `general` (Claude Opus 5.6). Reviewed 82c12f2.
- Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`.
- Files: `review/review-framework.md` and `review/round-1/merged.md`.

## Review

- Round 1: Done
