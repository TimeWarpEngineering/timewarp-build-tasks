# Review framework — task 021

**Date:** 2026-12-09
**Host task:** kanban/in-progress/021-leave-commit-date-empty-when-git-metadata-fails/
**Diff scope:** branch `task/021-leave-commit-date-empty-when-git-metadata-fails` vs `master` (product files `source/timewarp-build-tasks/git-metadata-task.cs` and `tests/timewarp-build-tasks-tests/git-metadata-task.execute.cs`; commit `9c29ff5`)
**Plan / brief:** When `GitMetadataTask` cannot read a commit time, leave `CommitDate` empty instead of writing `DateTime.UtcNow`. Keep the `"unknown"` hash sentinel on the catch path. Do not change the packed props or `<Version>` `2.0.1-beta.2`.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle grok `01a2588d-6eae-7392-88f8-2c3c47eec13d`; implementer claude `5120760e-24af-413b-a3a0-7ff1d2bf72bd`

## Budget (by-diff)

- Lines changed: 147
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
