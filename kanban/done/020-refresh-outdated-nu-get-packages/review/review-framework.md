# Review framework — task 020

**Date:** 2026-12-09
**Host task:** kanban/in-progress/020-refresh-outdated-nu-get-packages/
**Diff scope:** branch `task/020-refresh-outdated-nu-get-packages` vs merge-base `053ad1ab` (master). Product change is `Directory.Packages.props` only (five dev-cli TimeWarp package pins). Kitchen: task move plus `## Results`.
**Plan / brief:** Bump the five outdated dev-only pins (Nuru, Nuru.DevCli, Amuru, Amuru.Tools, Terminal) to the versions in the task. Leave the other pins and `source/Directory.Build.props` `<Version>` `2.0.1-beta.2` unchanged. Fix any dev-cli API breaks. Build, outdated, and self-install are recorded by the implementer. Audit stays with the host audit node.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** reviewer grok `01a25817-2bac-7e40-9640-e257e9a85844` (2026-12-09). Implementer claude `23f238ae-9edd-46cb-9e7a-2b1cc20ee27e`.

## Budget (by-diff)

- Lines changed: 116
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
