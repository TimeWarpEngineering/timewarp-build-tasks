# Review framework — task 022

**Date:** 2026-12-09
**Host task:** kanban/in-progress/022-release-2-0-1-beta-3/
**Diff scope:** branch `task/022-release-2-0-1-beta-3` vs `master` (merge-base `71ca34a`). Product file: `source/Directory.Build.props` (`<Version>` `2.0.1-beta.2` → `2.0.1-beta.3`). Kitchen move of this task from to-do to in-progress is the rest of the diff.
**Plan / brief:** Version bump only, so the git-metadata fixes already on master (tasks 019 and 021) can ship as `2.0.1-beta.3`. Leave the `TimeWarp.Build.Tasks` pin at `2.0.1-beta.2`. Do not tag, do not run `dev release`, and do not dispatch the release workflow. `./bin/dev build` is the recorded gate.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review grok `01a2589f-ab23-79d1-914d-ff8b8447f3bd`; implement claude `7148d8a5-5883-4317-9976-2a8f7e3adba5`

## Budget (by-diff)

- Lines changed: 92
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
