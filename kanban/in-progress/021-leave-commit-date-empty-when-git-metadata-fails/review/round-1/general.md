# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/021-leave-commit-date-empty-when-git-metadata-fails` vs `master`. Product diff is `source/timewarp-build-tasks/git-metadata-task.cs` and `tests/timewarp-build-tasks-tests/git-metadata-task.execute.cs` (commit `9c29ff5`). Props and `<Version>` were checked as unchanged.

## Summary

`GitMetadataTask.Execute` no longer stamps `DateTime.UtcNow` when git metadata cannot be read. The `long.TryParse` failure branch keeps the hash from `rev-parse`, logs `Failed to parse git timestamp`, and assigns `CommitDate = string.Empty`. The catch path still sets `CommitHash = "unknown"`, assigns `CommitDate = string.Empty`, returns true, and logs `Failed to retrieve git metadata` without `Using fallback values.` The `Execute` XML doc matches that contract. The non-repo test presets a stale `CommitDate` and asserts it is cleared, along with the unknown hash, a true result, and one warning containing `Failed to retrieve git metadata`. The repository test and the `fi-FI` / `ar-SA` test still expect `2020-01-02T03:04:05`. The packed props still skip an empty `CommitDate`, and `source/Directory.Build.props` is still `2.0.1-beta.2`. The implementer restatement matches the original task. Recorded gates cover the change: `./bin/dev build` passed, and the built test host filtered to `GitMetadataTask_Execute_Given_` passed 4/4. No full build, test, or audit was re-run for this review.

## Issues

<!-- None. -->
