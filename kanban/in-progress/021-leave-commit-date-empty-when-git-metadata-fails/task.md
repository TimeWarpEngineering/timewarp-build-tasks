# Leave commit date empty when git metadata fails

## Description

When `GitMetadataTask` cannot read a commit time, it writes `DateTime.UtcNow` into `CommitDate`. The packed props inject any non-empty value as `AssemblyMetadata("CommitDate")`, so a failed git read stamps the assembly with the build time and calls it the commit time.

Task 019 kept that fallback. Its brief required the three `ToString` calls, and `NonRepositoryWorkingDirectory_Should_Fall_Back_To_Unknown` only checks that the string parses. A hardcoded date would pass. The success path from 019 stays: git runs in `WorkingDirectory`, and a real commit time is formatted with `CultureInfo.InvariantCulture`.

## Requirements

In `source/timewarp-build-tasks/git-metadata-task.cs`:

- On the `long.TryParse` failure branch, assign `CommitDate = string.Empty`. Do not rely on the property initializer: a host or a test can reuse the task instance, and a previous run may already have set `CommitDate`. Keep the hash that `rev-parse` already returned.
- On the `catch` path, keep `CommitHash = "unknown"`. That sentinel stays so callers that expect a non-null hash do not break. Assign `CommitDate = string.Empty` here too, for the same reuse reason.
- Delete both `UtcNow` writes. No other placeholder date.
- The catch warning at the `Failed to retrieve git metadata` log must keep that phrase. Drop the plural `Using fallback values.` The parse-failure warning (`Failed to parse git timestamp`) stays.
- Update the XML doc on `Execute` so it no longer says the date falls back to a placeholder value. The hash sentinel stays; the date is omitted.

Do not change `source/timewarp-build-tasks/build/timewarp-build-tasks.props`. `'$(CommitDate)' != ''` already skips the attribute.

In `tests/timewarp-build-tasks-tests/git-metadata-task.execute.cs`:

- `NonRepositoryWorkingDirectory_Should_Fall_Back_To_Unknown` must assert `CommitDate` is `string.Empty`, not that it parses.
- Keep the hash assertion (`"unknown"`), `Execute` returning true, and the single warning. The warning assertion must still match `Failed to retrieve git metadata`, and it must not require `Using fallback values.`
- Leave the throwaway-repo test and the `fi-FI` / `ar-SA` test asserting `2020-01-02T03:04:05`.

`<Version>` in `source/Directory.Build.props` stays `2.0.1-beta.2`. Do not release. The failure contract changes in source only; the published package is unchanged until a later release task. 019 already deferred the `WorkingDirectory` and design-time changes the same way.

## Goal (implementer restatement)

When `GitMetadataTask` cannot get a real commit time, it must not invent one. Both failure paths (an unparseable `%ct` output, and any exception such as "not a git repository") must explicitly set `CommitDate` to `string.Empty` so a reused task instance cannot leak an earlier date, and the packed props then skip the `CommitDate` assembly attribute.

Acceptance criteria:

- No `DateTime.UtcNow` (or any placeholder date) remains in `git-metadata-task.cs`.
- Parse-failure path: keeps the hash from `rev-parse`, sets `CommitDate = string.Empty`, keeps the `Failed to parse git timestamp` warning.
- Catch path: `CommitHash = "unknown"`, `CommitDate = string.Empty`, warning still says `Failed to retrieve git metadata` and no longer says `Using fallback values.`
- `Execute` XML doc says the hash falls back to `unknown` and the date is left empty.
- The non-repo test asserts `CommitDate` is empty (and still asserts `unknown` hash, `true` result, single warning containing `Failed to retrieve git metadata`). The repo and culture tests are unchanged.
- The props file and `<Version>` (`2.0.1-beta.2`) are untouched; no release.

## Checklist

- [x] Assign `CommitDate = string.Empty` on both failure paths, and drop `Using fallback values.` from the catch warning
- [x] Point the non-repo test at an empty `CommitDate`
- [x] `./bin/dev build` passes; the `GitMetadataTask_Execute_Given_` class passes (full `./bin/dev test` runs in CI)
- [x] Leave the package version and the props file unchanged

## Results

`GitMetadataTask` no longer makes up a commit date when git metadata cannot be read. Previously both failure paths wrote `DateTime.UtcNow`, so the packed props stamped the build time into `AssemblyMetadata("CommitDate")`. Now the timestamp-parse failure keeps the `rev-parse` hash and sets `CommitDate = string.Empty`. The catch path sets `CommitHash = "unknown"` and `CommitDate = string.Empty`. Both paths assign the empty string explicitly, so a reused task instance cannot keep an earlier date. The props already skip the attribute when `CommitDate` is empty. The catch warning still says `Failed to retrieve git metadata` but no longer says `Using fallback values.` The `Execute` XML doc now describes this. The non-repo test now gives the task a stale `CommitDate` before it runs and asserts that `CommitDate` ends up empty. The props file and `<Version>` (`2.0.1-beta.2`) are unchanged. Nothing is released.

Gates:

- `./bin/dev build` — passed.
- `tests/timewarp-build-tasks-tests/git-metadata-task.execute.cs` — not a standalone runfile (it is part of `timewarp-build-tasks-tests.csproj`, no `#if !JARIBU_MULTI` guard), and `./bin/dev test` takes no file argument. Ran the built test host filtered to this class: `tests/timewarp-build-tasks-tests/bin/Release/net11.0/timewarp-build-tasks-tests --filter-class GitMetadataTask_Execute_Given_` — passed, 4/4 (repository, fi-FI, ar-SA, non-repository). CI runs the full suite.
- `./bin/dev deps check` — not applicable (no package reference changed, and the dev CLI has no such command).

Review disposition: clean. Round 1, effort 1, roster general (grok session `01a2588d-6eae-7392-88f8-2c3c47eec13d`). Counts: bug 0 open / 0 fixed / 0 wontfix, suggestion 0, nit 0. No wontfix and no escalation. The implementer restatement matches the original task; no misread. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

Smoke: `./bin/dev build`, then `tests/timewarp-build-tasks-tests/bin/Release/net11.0/timewarp-build-tasks-tests --filter-class GitMetadataTask_Execute_Given_`.

Expect: 4 tests pass. `NonRepositoryWorkingDirectory_Should_Fall_Back_To_Unknown` sees `CommitHash == "unknown"`, `CommitDate == ""` (even though it was preset to a date), and one warning that contains `Failed to retrieve git metadata`. `grep UtcNow source/timewarp-build-tasks/git-metadata-task.cs` prints nothing.

## Session

- Created: 46361d7d-1263-47fc-933d-4588984a891a (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 5120760e-24af-413b-a3a0-7ff1d2bf72bd, max-turns 500, Done — 2026-12-09T02:06:30Z
- Reviewer: grok session 01a2588d-6eae-7392-88f8-2c3c47eec13d (2026-12-09), effort 1, roster general, round 1, disposition clean
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a2588d-6eae-7392-88f8-2c3c47eec13d, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T02:09:33Z

## Review

- Round 1: Done

## Notes

Post-019 review (Grok session `46361d7d-1263-47fc-933d-4588984a891a`). 019 is merged (PR #21). The success path, the invariant format, and the `"unknown"` hash sentinel are fine. This task is only the fabricated commit date.

Steven 2026-12-09: assign `CommitDate = string.Empty` on both failure paths rather than trusting the initializer, because a reused task instance would otherwise keep the previous date. Keep `CommitHash = "unknown"`. The catch warning keeps `Failed to retrieve git metadata` and drops the plural `Using fallback values.`
