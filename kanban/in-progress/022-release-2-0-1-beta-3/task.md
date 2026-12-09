# Release 2.0.1-beta.3

## Description

Ship the git-metadata behavior that is on master and is not in the published package. `v2.0.1-beta.2` is already the GitHub release and the NuGet package (2026-11-28). Master has since gained task 019 (git runs in the project directory, invariant commit dates, design-time builds skipped) and task 021 (a failed git read leaves `CommitDate` empty instead of writing the build time). `<Version>` is still `2.0.1-beta.2`, so those bits cannot be tagged.

This task is the version bump only. The tag and the NuGet push happen from a clean synced master after this merges and the master `CI/CD` run is green.

## Requirements

- In `source/Directory.Build.props`, change `<Version>` from `2.0.1-beta.2` to `2.0.1-beta.3`. That is the only product edit.
- Do not change `Directory.Packages.props`. The `TimeWarp.Build.Tasks` pin stays `2.0.1-beta.2` until the package is on the feed. A later consume task bumps it.
- Do not tag, do not run `dev release`, and do not dispatch the release workflow.
- `./bin/dev build` passes and packs `TimeWarp.Build.Tasks.2.0.1-beta.3.nupkg`.

## Goal (implementer restatement)

Bump the package version so the git-metadata fixes from tasks 019 and 021 (already on master) can ship as the next prerelease. The only product edit is `<Version>` in `source/Directory.Build.props`: `2.0.1-beta.2` becomes `2.0.1-beta.3`.

Acceptance:
- `source/Directory.Build.props` says `2.0.1-beta.3`; no other product file changes.
- `Directory.Packages.props` still pins `TimeWarp.Build.Tasks` at `2.0.1-beta.2` (the new package is not on the feed yet).
- `./bin/dev build` passes and produces `TimeWarp.Build.Tasks.2.0.1-beta.3.nupkg`.
- No tag, no `dev release`, no release workflow dispatch from this branch.

## Checklist

- [x] Bump `<Version>` to `2.0.1-beta.3`
- [x] Leave the central `TimeWarp.Build.Tasks` pin at `2.0.1-beta.2`
- [x] `./bin/dev build` packs `2.0.1-beta.3`
- [x] No tag and no `dev release` from this branch

## Session

- Created: 46361d7d-1263-47fc-933d-4588984a891a (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 7148d8a5-5883-4317-9976-2a8f7e3adba5, max-turns 500, Done — 2026-12-09T02:26:26Z
- Reviewer: grok session 01a2589f-ab23-79d1-914d-ff8b8447f3bd (2026-12-09), effort 1, roster general
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2589f-ab23-79d1-914d-ff8b8447f3bd, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T02:28:30Z

## Results

Bumps the package version from `2.0.1-beta.2` to `2.0.1-beta.3` in `source/Directory.Build.props` so the git-metadata changes on master (task 019: git runs in the project directory, invariant commit dates, design-time builds skipped; task 021: a failed git read leaves `CommitDate` empty) can be released as the next prerelease. No other product file changes. The central `TimeWarp.Build.Tasks` pin in `Directory.Packages.props` stays at `2.0.1-beta.2` until the new package is on the feed. No tag was created and `dev release` was not run; the release happens from a clean synced master after this merges and master CI/CD is green.

Gates:
- `./bin/dev build`: passed, 0 warnings, 0 errors; packed `artifacts/packages/TimeWarp.Build.Tasks.2.0.1-beta.3.nupkg`.
- Tests: no test file was added or edited, and no test references the package version (grep of `tests/` for `2.0.1` found only generated `obj/` output). CI runs the full suite.
- `./bin/dev deps check`: not run; no package reference changed.

### How to validate

Smoke:
1. `./bin/dev build`
2. `ls artifacts/packages/`
3. `grep -n TimeWarp.Build.Tasks\" Directory.Packages.props`

Expect:
1. Build succeeds with 0 warnings and 0 errors.
2. `TimeWarp.Build.Tasks.2.0.1-beta.3.nupkg` is present.
3. The central pin still reads `Version="2.0.1-beta.2"`.

### Review disposition

- Rounds: 1. Roster / effort: general, effort 1.
- Counts: bug 0 open / 0 fixed / 0 wontfix; suggestion 0; nit 0. Final open count: 0.
- Disposition: clean. No findings, no wontfix, no escalation.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
- The implementer restatement matches the original task (version bump only, pin left at `2.0.1-beta.2`, no tag and no `dev release`). No misread.

## Review

- Round 1: Done

## Notes

Steven 2026-12-09: "do a release" after PR #22 merged. Next prerelease on the `2.0.1-beta.N` line is `2.0.1-beta.3`. Not a stable `2.0.2`.
