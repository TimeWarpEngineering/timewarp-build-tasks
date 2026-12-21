# Task 024 work

## Goal (implementer restatement)

- Move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2 (timewarp-flow blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`).
- Save the procedure script it pins by git blob (`tools-timewarp-path-migration.sh`, blob `0e503cd45e4fc1e161820052f57c73676cb2a9af`) to a file outside the checkout.
- Run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the edits its Allowed updates table permits, one commit, then post-checks Q1 to Q9 on it. Record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a stopping `paths-ignore` filter, a failed pre-check, or a stopping match under Allowed updates, change nothing and end Blocked, naming each path.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write a `### Migration evidence` section: the plan lines, then one line per check id with its kind and its result.
- Done when, on the merged default branch, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json` and `.timewarp/region-annotations-baseline.json` are all missing.
- Recheck first: test those conditions in the claimed worktree before changing anything.

## Review

- Round 1: Blocked — open M1
- Fix pass 2 (M1): reran the Q4 classification probes in the claimed worktree from the root and source/, with fresh probe commits from a separate scratch worktree; Q5 under `### Migration evidence` now records the claimed worktree separately from the scratch probe worktree. Every decision matched P5 and Q4, with no conflict warning. No product file changed.
- Round 2: Done
## Notes

- Recheck: `.timewarp/dev.jsonc` and `.timewarp/suppression-baseline.json` are tracked, the other four legacy paths are absent; `.tools/` does not exist. The task needs the change.
- `ttp apply` refused the tree while `work.md` was untracked, so `work.md` was committed first (3628cfd); the migration commit (995355a) holds only the two moves and the two allowed comment edits.
- The Q7 apply-only commit was built with `git commit-tree` from the index right after `ttp apply` (8c8192b, parent 3628cfd); it was never on the task branch.
- The empty `.timewarp/` directory stays on disk (git does not track directories); `.gitignore` keeps `/.timewarp/signals/`.

## Results

This moves the repository's TimeWarp tool config and Ganda audit baseline from `.timewarp/` to `.tools/timewarp/` under repo change spec tools-timewarp-paths revision 2. `.timewarp/dev.jsonc` becomes `.tools/timewarp/dev-cli/dev.jsonc` and `.timewarp/suppression-baseline.json` becomes `.tools/timewarp/ganda/audit/suppression-baseline.json`, both renamed at 100% with mode and bytes kept. The other four mapped files were never tracked. Two comments that named the old paths (`source/timewarp-build-tasks/timewarp-build-tasks.csproj`, `tools/dev-cli/endpoints/workflow-command.cs`) now name the canonical paths. No key, value or baseline entry changed, and there is no package bump and no release. DevCli still reads the `buildPaths` additions (`readme.md`, `assets/**`) from the new path, and the Ganda audit reads the suppression baseline from the new path.

### Migration evidence

Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161 (page blob cfcfe8af0b830cce7e33a44af5bdc19ac3c87198, procedure blob 0e503cd45e4fc1e161820052f57c73676cb2a9af saved to /tmp/ttp-timewarp-build-tasks.sh)
Plan:
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: missing => none
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: missing => none
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
Checks:
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac32d267826486346bf9ffc28bad68; merge-base --is-ancestor 23859d8d exit 0
- P2 ran: Directory.Packages.props pins TimeWarp.Nuru.DevCli 4.0.0-beta.26; tools/dev-cli uses the central pin
- P3 ran: origin/HEAD tracks .timewarp/dev.jsonc 100644 57c0670377ba359a4d032538a682b8b41c48a343 and .timewarp/suppression-baseline.json 100644 1f02c5821131da8cd304c532092f36907fd7ddaa; nothing under .tools
- P4 n/a: no ganda.jsonc is tracked
- P5 ran: ttp classify from root and source/ in a scratch detached worktree at 3628cfd: readme.md build ("Build path changed: readme.md"), assets/probe.txt build, kanban-only skip, kanban-only push build; no conflict warning, no "could not be read"
- P6 ran: ganda repo audit --verbose passes (41 passed, 1 advisory vscode-window-icon warning); analyzer-suppressions 42, none above the baseline; source-file-line-cap PASS; source-comments SKIP (off by config); region-annotations PASS
- P7 ran: ttp refs: source/timewarp-build-tasks/timewarp-build-tasks.csproj:21 comment names .timewarp/suppression-baseline.json; tools/dev-cli/endpoints/workflow-command.cs:14 comment names .timewarp/dev.jsonc
- P8 ran: ttp triggers exit 0; workflow.yml push and pull_request run for every legacy path (no-filter)
- P9 source review: both P7 matches are comments naming a moved path (replace with the canonical path); no `=> needs .tools/**` line; dev.jsonc buildPaths name neither namespace; no ganda.jsonc, so no worktree.onCreate
- Q1 ran: ttp check: both canonical files keep mode 100644 and their origin/HEAD blobs; check: pass
- Q2 ran: git diff -M --stat origin/HEAD...HEAD: both files renamed at 100% (0 line change); the two one-line comment edits; otherwise only kanban/ (task.md, work.md)
- Q3 n/a: no ganda.jsonc is tracked
- Q4 ran: ttp classify from root and source/ in a scratch detached worktree at 995355a: same decisions as P5 (readme build, assets build, kanban skip, kanban push build); no conflict warning
- Q5 ran: Q4 in the claimed worktree itself (linked worktree `task-024-move-time-warp-tool-config-and-ganda-audit`, git-dir `timewarp-build-tasks.git/worktrees/task-024-…`, branch task/024-…, tree at 95de2b0 with `.tools/timewarp/dev-cli/dev.jsonc`), `DEV=<claim>/bin/dev`, from the root and from source/. Probe commits were made in a separate scratch detached worktree (/tmp/ttp-q5-scratch.xxEF/wt, removed afterwards), never on the task branch: base 95de2b0 to 7e46f1a (readme.md) pull_request "Build path changed: readme.md. Full build." decision: build; to 7548ed3 (assets/probe.txt) pull_request "Build path changed: assets/probe.txt. Full build." decision: build; to 8cf0ef1 (kanban/ only) pull_request "changes only declared non-build paths. Skipping build and test." decision: skip, and as push "Event push is not a pull request. Full build." decision: build. Root and source/ gave identical results, the same decisions as P5 and Q4; no `exist and differ` conflict warning, no `could not be read`; the claim stayed clean. The clean-clone half is Q3, n/a with no ganda.jsonc
- Q6 ran: ganda repo audit --verbose passes; analyzer-suppressions 42, line-cap PASS, source-comments SKIP, region-annotations PASS, as P6 (only dev-audit moved from SKIP to PASS: the branch now changes build paths). Probe: `#pragma warning disable CA1822` appended to tools/dev-cli/endpoints/workflow-command.cs made analyzer-suppressions FAIL naming .tools/timewarp/ganda/audit/suppression-baseline.json; reverted, git status clean. No line-cap baseline, so no line-cap probe
- Q7 ran: ttp classify 3628cfd..8c8192b (apply result only) as pull_request "Build path changed: .timewarp/dev.jsonc" decision: build, as push decision: build, from root and source/; 995355a to a probe changing only .tools/timewarp/ganda/audit/suppression-baseline.json as pull_request: "Build path changed: .tools/timewarp/ganda/audit/suppression-baseline.json" decision: build
- Q8 ran: ttp triggers exit 0; workflow.yml push and pull_request run for every canonical path (no-filter); legacy decisions equal P8
- Q9 n/a: no ganda.jsonc, so no worktree.onCreate
- Q10 host: see the walk's audit and the pull request checks
- Q11 after merge: Flow 273

### Gates

- `./bin/dev build`: pass, 0 errors, 0 warnings
- `tests/timewarp-build-tasks-tests/package.layout.cs` and `tests/timewarp-build-tasks-tests/git-metadata-task.execute.cs` (they cover the project whose comment changed): not standalone runfiles (no `#if !JARIBU_MULTI` guard), and `./bin/dev test` takes no files parameter, so CI runs them
- `ganda repo audit --fix`: pass, 43 passed, 0 failed, 0 warnings; --fix changed no tracked file
- Fix pass 2 (work.md only): `./bin/dev build` pass, 0 errors, 0 warnings; no test file touched or named; `ganda repo audit --fix` pass, 43 passed, 0 failed, 0 warnings, --fix changed no tracked file

### How to validate

Smoke:
- `git ls-tree -r HEAD -- .timewarp .tools`
- `bash -c 'source /tmp/ttp-timewarp-build-tasks.sh && ttp check'` (procedure from timewarp-flow blob 0e503cd45e4fc1e161820052f57c73676cb2a9af)
- `git diff -M --stat origin/master...HEAD`
- `ganda repo audit`

Expect:
- Only `.tools/timewarp/dev-cli/dev.jsonc` and `.tools/timewarp/ganda/audit/suppression-baseline.json` are listed, with blobs 57c0670 and 1f02c58; none of the six legacy `.timewarp/` paths is tracked
- `check: pass`
- Two 100% renames and two one-line comment edits outside `kanban/`
- The audit passes and `analyzer-suppressions` reports 42 suppressions, none above the baseline
- On the pull request, CI runs its build jobs (the moved files are build paths)

### Review round 1

General review (effort 1) requests a fix pass for M1. One bug is open, with zero suggestions, nits, fixed findings or exceptions. Q5 records the scratch worktree only. The claimed worktree still needs the root and nested DevCli checks. The two moves preserve blob IDs and modes, and both comment updates follow revision 2.

See `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

### Review round 2

Clean after two rounds of general review at effort 1. M1 is fixed. Final counts are one fixed bug, zero open findings, zero suggestions, zero nits and zero exceptions. Q5 records identical decisions at the claim root and in `source/` with no conflict or read warnings. The three probe ranges each change only the stated path. The fix changed no product files.

See `review/review-framework.md`, `review/round-2/merged.md` and `review/round-2/verdict.json`.

## Session

- Round 2 general reviewer, Codex session 01a297cb-11a3-7750-8862-46a6bf2a870c, effort 1, uncapped. A read-only helper inspected the latest commit. The reviewer checked the full delta from c11a997.

- Round 1 general reviewer, Codex session 01a297c8-7383-7423-a160-d0fdf7a52572, effort 1, uncapped. A read-only search helper checked path references.

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 2eb2865d-a727-4a35-b5d3-b63b7aebcb4d, max-turns 500, Done — 2026-12-21T08:46:41Z
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T08:48:07Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 4e876df1-4d69-4fc4-8e76-fb9235443f4d, max-turns 500, Done — 2026-12-21T08:49:35Z
