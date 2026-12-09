# Review framework — task 019

**Date:** 2026-12-09
**Host task:** kanban/to-do/019-full-repository-implementation-review/
**Diff scope:** Entire repository (`timewarp-build-tasks` at commit `1834122`, excluding historical `kanban/done/*`)
**Plan / brief:** Human-requested full-repository implementation review of `timewarp-build-tasks` (MSBuild task assembly, packaging/props, `tools/dev-cli`, CI workflow, repo configuration, and docs)
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** orchestrator `agy:441c043c-58d4-4d4f-af1b-949af1e242f1`, general reviewer `agy:31832fdd-ad8c-45a0-bf68-1e60585a47c7`

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to
  the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the
  command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
