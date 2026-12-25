## Session

- Implementation: Codex (2026-12-25)
- Fix pass 2 (2026-12-25) — Address M1 by documenting which runs build the release package.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T15:27:21Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 2dd3bb72-255c-402c-a2cd-3646345e37fe, max-turns 80, artifacts verdict.json — 2026-12-25T15:28:53Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-25T15:30:57Z

## Goal (implementer restatement)

- Split the release job out of CI and publish the tested package
- Give the release its own job, with the permissions per job that `disposition.md` lists
- Publish the package from the successful `push` or `mode=merge` run of the same commit, by the artifact rule in `disposition.md`. Fail when there is none
- Add `paths-ignore: ['kanban/**']` to `push` only, not an allowlist. Leave `pull_request` without a filter: the one-workflow CI standard (ganda 655) needs every pull request to report a check
- Replace the wrong reason in the comment on fetching history, and update the three action versions
- A pull request run has no `id-token` permission
- A `mode=probe` run passes
The first real release is the full proof. Do not cut one for this task: that needs Steven's request.

- Compare the tag with `<Version>`. Exclude pull request runs and expired artifacts.

## Results

CI now grants only read access to repository contents. The release job checks the tag against the source version and downloads the exact package from a successful push or merge dispatch at the same SHA. Only merge dispatches upload packages among manual runs. Kanban-only pushes skip CI, while every PR still reports a check.

### How to validate

- Smoke — Inspect the PR job permissions and run workflow.yml with mode=probe on the branch.
- Expect — CI has contents read only. The probe exchanges OIDC credentials and skips download and publish.
- Smoke — Run the download step against a green master push, a mismatched tag and a SHA without a CI package.
- Expect — Only the matching tag and successful build supply a package. A missing or expired artifact requires mode=merge on that commit.
- `./bin/dev build` passed with zero warnings and errors.
- No test files or production types changed. Parsed the YAML and checked CI permissions and PR filters. The download script retrieved TimeWarp.Build.Tasks.2.0.1-beta.5 from a green master run and rejected v9.
- The PowerShell step also rejected c395e26 while its push was still in progress. The first audit required PowerShell, so the step now uses the workflow default shell.
- `ganda repo audit --fix` passed all 43 checks after conversion.
- [Probe run](https://github.com/TimeWarpEngineering/timewarp-build-tasks/actions/runs/51806908474) passed OIDC login and skipped CI and publish.
- On dcc022a the download step failed with no tested package after the probe. The [merge run](https://github.com/TimeWarpEngineering/timewarp-build-tasks/actions/runs/51806934622) then built, tested and uploaded the package, and the same download step succeeded.
- PR permissions were checked in the workflow definition. The host opens the PR later. The first real release remains the end-to-end publishing check.

### Fix pass 2

- Resolved M1 in the Design comment of `WorkflowCommand`. Checked the description against the CI and release jobs in `workflow.yml`.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` succeeded.
- `./bin/dev build` passed with zero warnings and errors.
- No tests applied. Only comments changed, M1 named no test, and no tests reference `WorkflowCommand`.
- `ganda repo audit --fix` passed with 42 checks passing, zero failures and one warning about the separate active task 031.

### Review

- Round 1: effort 1, roster `general`, commit 60f1c8d. One open suggestion (M1), no bugs, no nits. M1 went to a fix pass.
- M1: at round 1 the Design region in `tools/dev-cli/endpoints/workflow-command.cs` still said `workflow.yml` ran a release build.
- The restatement matches the task. No misread.
- Round 2: effort 1, roster `general`, commit ee91e44. M1 is fixed in 58b01d7. No new findings.
- Final counts: 0 open, 1 fixed (suggestion), 0 wontfix. Disposition: `clean`.
- Files: `review/review-framework.md`, `review/round-1/`, `review/round-2/`.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
