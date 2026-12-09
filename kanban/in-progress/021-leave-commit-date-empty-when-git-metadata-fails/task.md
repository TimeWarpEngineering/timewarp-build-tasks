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

## Checklist

- [ ] Assign `CommitDate = string.Empty` on both failure paths, and drop `Using fallback values.` from the catch warning
- [ ] Point the non-repo test at an empty `CommitDate`
- [ ] `./bin/dev build` and `./bin/dev test` pass
- [ ] Leave the package version and the props file unchanged

## Session

- Created: 46361d7d-1263-47fc-933d-4588984a891a (2026-12-09)

## Notes

Post-019 review (Grok session `46361d7d-1263-47fc-933d-4588984a891a`). 019 is merged (PR #21). The success path, the invariant format, and the `"unknown"` hash sentinel are fine. This task is only the fabricated commit date.

Steven 2026-12-09: assign `CommitDate = string.Empty` on both failure paths rather than trusting the initializer, because a reused task instance would otherwise keep the previous date. Keep `CommitHash = "unknown"`. The catch warning keeps `Failed to retrieve git metadata` and drops the plural `Using fallback values.`
