# Full repository implementation review

## Description

Human-requested `tw-implementation-review` (effort 1: `general`) covering the entire `timewarp-build-tasks` repository at commit `1834122`: MSBuild task implementation and packaging, `tools/dev-cli`, GitHub Actions CI/CD workflow, repository configuration, and documentation.

Round 1 findings (`M1`–`M10`) are recorded in `review/round-1/merged.md`. This task owns fixing `M1`–`M10` per the owner guidance below through final re-review and `review/disposition.md`.

## Depends on

- 020

## Requirements

Address all 10 findings from `review/round-1/merged.md` on this task branch:

1. **M1 (`bug`) — WorkingDirectory for `GitMetadataTask`:**
   - Add an optional `WorkingDirectory` input property on `GitMetadataTask` (`source/timewarp-build-tasks/git-metadata-task.cs`) and set `processStartInfo.WorkingDirectory` when non-empty.
   - Pass `WorkingDirectory="$(MSBuildProjectDirectory)"` in `source/timewarp-build-tasks/build/timewarp-build-tasks.props`.
2. **M2 (`bug`) — InvariantCulture parsing/formatting:**
   - Use `NumberStyles.Integer, CultureInfo.InvariantCulture` in `long.TryParse` and `CultureInfo.InvariantCulture` in all three `ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture)` calls in `git-metadata-task.cs`.
3. **M3 (`bug`) — Fast, high-impact automated tests:**
   - Add a focused, fast test project under `tests/` (included in `timewarp-build-tasks.slnx` and executed by `dev test` and `.github/workflows/workflow.yml`).
   - Owner direction: keep the test suite **fast and high-impact** — validate the core logic without slow bloat or filler tests (e.g., `GitMetadataTask` execution against a real repo directory, `WorkingDirectory` honoring a different/non-git directory fallback to `"unknown"`, timestamp/culture-invariant formatting, and a fast verification of the packed `.nupkg` layout/props or target behavior).
4. **M4 (`bug`) — Remove dead `verify-samples` stub:**
   - Verified `verify-samples` is **not** part of `TimeWarp.Nuru.DevCli` (it is a local stub in `tools/dev-cli/endpoints/verify-samples-command.cs`).
   - Samples do not make sense in this repo (consumers can inspect other TimeWarp repos). Remove `tools/dev-cli/endpoints/verify-samples-command.cs` and rebuild `tools/dev-cli` (`self-install`).
5. **M5 (`bug`) — Remove `source/timewarp-build-tasks/.editorconfig` `root = true` override:**
   - Delete `source/timewarp-build-tasks/.editorconfig` so the repo root `.editorconfig` governs `source/timewarp-build-tasks/` under `TreatWarningsAsErrors=true`.
   - Fix any diagnostics or formatting surfaced in `source/timewarp-build-tasks/git-metadata-task.cs` (including trailing whitespace on line 62 and final newline).
6. **M6 (`suggestion`) — Avoid stdout/stderr pipe deadlock in `RunGitCommand`:**
   - Read `StandardError` asynchronously (e.g. `ReadToEndAsync` or `BeginErrorReadLine`) before reading `StandardOutput` and waiting for exit.
7. **M7 (`suggestion`) — Skip design-time builds in `timewarp-build-tasks.props`:**
   - Condition `TimeWarpSetGitMetadata` with `'$(TimeWarpEnableGitMetadata)' != 'false' And '$(DesignTimeBuild)' != 'true'`.
8. **M8 (`suggestion`) — Remove orphaned `tools/dev-cli/source/Directory.Build.props`:**
   - Delete `tools/dev-cli/source/Directory.Build.props` and the empty `tools/dev-cli/source/` directory.
9. **M9 (`nit`) — Replace bloated `claude.md` with minimal `agents.md` / `AGENTS.md`:**
   - Claude Code natively reads `AGENTS.md` as of 2.1.277 (local install is 2.1.339) when `CLAUDE.md` is absent.
   - Delete `claude.md` (and remove it from `timewarp-build-tasks.slnx`) and replace it with a **minimal** `AGENTS.md` (or `agents.md` if `ganda repo audit`'s `kebab-path-names` requires lowercase — verify with `ganda repo audit`; if `claude.md` must exist for any reason, it must contain only `@AGENTS.md` / `@agents.md`).
   - Keep it tiny: only repo-specific invariants that are not immediately obvious from reading the few files (e.g., `Microsoft.Build.*` pinned to SDK 11.0.100's 18.12.2, `RS0030` circular-dependency note, and `build/timewarp-build-tasks.props` packed as `TimeWarp.Build.Tasks.props`). Do not bloat it.
10. **M10 (`nit`) — Dev CLI hygiene:**
    - Add final newlines to `tools/dev-cli/endpoints/build-command.cs`, `tools/dev-cli/endpoints/test-command.cs`, and `tools/dev-cli/global-usings.cs`.
    - Add `.WithWorkingDirectory(RepoRoot)` to `RunStepAsync` in `tools/dev-cli/endpoints/workflow-command.cs`.

### Gates & Review Continuity

- Update statuses and disposition notes on `review/round-1/merged.md` as findings are fixed; never clobber `review/round-1/general.md`.
- Re-run `dotnet run --file tools/dev-cli/dev.cs -- self-install`, `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` (0 failures).
- Keep `<Version>` in `source/Directory.Build.props` unchanged unless a release bump is requested; note if any behavior change warrants a separate release task later.

## Checklist

- [x] Create review framework (`review/review-framework.md`)
- [x] Complete Round 1 `general` review (`review/round-1/general.md`)
- [x] Merge Round 1 findings (`review/round-1/merged.md`)
- [ ] Fix M1–M10 per Requirements and update `review/round-1/merged.md`
- [ ] Re-run `self-install`, `./bin/dev build`, `./bin/dev test`, and `ganda repo audit`
- [ ] Complete Round 2 re-review, record `review/disposition.md`, and write `## Results` / `### How to validate`

## Session

- Created: 2712572 (2026-12-08)
- Orchestrator: Antigravity (`agy`) session `441c043c-58d4-4d4f-af1b-949af1e242f1` (2026-12-09)
- Round 1 reviewer (`general`): Antigravity (`agy`) subagent `31832fdd-ad8c-45a0-bf68-1e60585a47c7` (2026-12-09)

## Notes

- Effort: 1 (`general` only)
- Scope: entire repository at `1834122`
- Review artifacts: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`
- Owner guidance folded into Requirements on 2026-12-09 for `M3` (fast, high-impact tests only), `M4` (remove dead `verify-samples` stub — not in `TimeWarp.Nuru.DevCli`), and `M9` (drop `claude.md` in favor of minimal `AGENTS.md`/`agents.md` per Claude Code 2.1.277+ native support).
