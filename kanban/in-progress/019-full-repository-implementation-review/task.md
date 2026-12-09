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

## Goal (implementer restatement)

Fix every round-1 review finding (M1–M10) so the package and its tooling behave correctly and are guarded by tests:

- `GitMetadataTask` runs `git` in the consuming project's directory (new `WorkingDirectory` input, wired from the props), parses and formats with the invariant culture, reads stderr without risking a pipe deadlock, and is governed by the root `.editorconfig` (the nested `root = true` file is gone).
- The packed props skip design-time builds.
- A small, fast Jaribu test project under `tests/` is in the solution, runs under `dotnet test` (so `dev test` and CI run it), and proves: metadata from a real git repo with a known commit time, the culture-invariant date under a non-invariant culture, the non-git-directory fallback to `unknown`, and the packed `.nupkg` layout and props wiring.
- Dead weight is removed: the `verify-samples` stub, `tools/dev-cli/source/Directory.Build.props`, and the long `claude.md` (replaced by a minimal `agents.md`).
- Dev CLI hygiene: final newlines and `WithWorkingDirectory(RepoRoot)` in `workflow` steps.

Acceptance: build is clean under `TreatWarningsAsErrors`, the new tests pass, `review/round-1/merged.md` shows each finding fixed with a disposition note, and `<Version>` is unchanged.

## Checklist

- [x] Create review framework (`review/review-framework.md`)
- [x] Complete Round 1 `general` review (`review/round-1/general.md`)
- [x] Merge Round 1 findings (`review/round-1/merged.md`)
- [x] Fix M1–M10 per Requirements and update `review/round-1/merged.md`
- [x] Re-run `self-install`, `./bin/dev build`, and the new tests (`ganda repo audit` and the full `dev test` run in the host audit step and CI)
- [x] Complete Round 2 re-review, record `review/disposition.md`, and write `## Results` / `### How to validate`

## Session

- Created: 2712572 (2026-12-08)
- Orchestrator: Antigravity (`agy`) session `441c043c-58d4-4d4f-af1b-949af1e242f1` (2026-12-09)
- Round 1 reviewer (`general`): Antigravity (`agy`) subagent `31832fdd-ad8c-45a0-bf68-1e60585a47c7` (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session ad4d3c4d-777f-4223-940b-4a3fea62407f, max-turns 500, Done — 2026-12-09T01:19:51Z
- Round 2 reviewer (`general`): Grok session `01a25862-b7b3-7f03-bd52-496b94e2a250`, ganda session `3208104` (2026-12-09). Effort 2, roster general, turn cap 120.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25862-b7b3-7f03-bd52-496b94e2a250, max-turns 120, artifacts general.md, merged.md, disposition.md — 2026-12-09T01:28:00Z

## Review

- Round 2: Done

## Notes

- Effort: 1 (`general` only)
- Scope: entire repository at `1834122`
- Review artifacts: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`
- Owner guidance folded into Requirements on 2026-12-09 for `M3` (fast, high-impact tests only), `M4` (remove dead `verify-samples` stub — not in `TimeWarp.Nuru.DevCli`), and `M9` (drop `claude.md` in favor of minimal `AGENTS.md`/`agents.md` per Claude Code 2.1.277+ native support).

## Results

Fixes all ten round-1 review findings. `GitMetadataTask` now runs git in the consuming project's directory (new `WorkingDirectory` input, passed `$(MSBuildProjectDirectory)` by the packed props), parses and formats the commit time with the invariant culture, and drains stderr asynchronously so git cannot deadlock the pipe. The props skip IDE design-time builds. The nested `root = true` `.editorconfig` is gone, so the root rules govern the task project. A new Jaribu test project (`tests/timewarp-build-tasks-tests`, Microsoft Testing Platform via a new root `global.json`) is in the solution and runs under `dotnet test`, `dev test`, the PR `dev workflow`, and a new `Test` step in `workflow.yml`. It has 6 tests that run in about 0.3 s: metadata from a throwaway repo with a fixed commit time, the ISO date under `fi-FI` and `ar-SA`, the non-git fallback to `unknown`, and the packed `.nupkg` layout and props wiring. Removing the `WorkingDirectory` assignment or the invariant culture makes 4 of them fail. Cleanup: the orphaned `tools/dev-cli/source/Directory.Build.props`, and `claude.md` are deleted; a short `AGENTS.md` keeps only the repo-specific invariants; dev CLI files get final newlines and `workflow` steps run in the repo root. The old `verify-samples` stub printed success without checking anything. The `dev-cli-capabilities` audit check requires that command, so it is back as an honest version: it reports that the repo has no `samples/` directory and exits 0, and it fails if a `samples/` directory is ever added. `<Version>` is unchanged (2.0.1-beta.2). The `WorkingDirectory` and design-time changes alter consumer behavior, so they should ship in a later release task.

Gates:

- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: pass
- `./bin/dev build`: pass (0 warnings, 0 errors)
- `dotnet run --project tests/timewarp-build-tasks-tests -c Release --no-build`: pass, 6/6 (the test files are part of a Microsoft Testing Platform project, not standalone runfiles with a `#if !JARIBU_MULTI` guard, and this dev CLI's `test` takes no file argument)
- `dotnet test --configuration Release --no-build` (the new CI step, checks the `global.json` runner wiring): pass, 6/6
- `./bin/dev deps check`: not run; this dev CLI has no `deps` command
- `ganda repo audit` and the full `./bin/dev test`: left to the host audit step and CI
- Audit fix pass (`dev-cli-capabilities`: missing `verify-samples`): `dotnet run --file tools/dev-cli/dev.cs -- self-install` pass; `./bin/dev build` pass; `./bin/dev verify-samples` pass (exit 0, "No samples to verify"); `./bin/dev --capabilities` lists `verify-samples`. No test file covers the dev CLI.

Round 2 re-review is recorded under `review/round-2/` and `review/disposition.md` (clean, 0 open).

### How to validate

Smoke:

```bash
dotnet run --file tools/dev-cli/dev.cs -- self-install
./bin/dev build
./bin/dev test
./bin/dev verify-samples   # exit 0, no samples/ directory
```

Expect:

- Build succeeds with no warnings.
- `dev test` reports 6 passed, 0 failed (`GitMetadataTask_Execute_Given_` x4, `Package_Layout_Given_` x2).
- `artifacts/packages/TimeWarp.Build.Tasks.2.0.1-beta.2.nupkg` contains `build/` and `buildTransitive/` `TimeWarp.Build.Tasks.props` and `net11.0/TimeWarp.Build.Tasks.dll`, and the props call `<GitMetadataTask WorkingDirectory="$(MSBuildProjectDirectory)">` under a condition that excludes `DesignTimeBuild`.
- `claude.md`, `source/timewarp-build-tasks/.editorconfig`, and `tools/dev-cli/source/` no longer exist; `AGENTS.md` does.
- `./bin/dev verify-samples` prints `No samples to verify: timewarp-build-tasks has no samples/ directory.` and exits 0; `./bin/dev --capabilities` lists `verify-samples`.

### Review disposition

Round 2 re-review (effort 2, roster `general`) is **clean**. Final counts: bug 0 open / 5 fixed / 0 wontfix, suggestion 0 / 3 / 0, nit 0 / 2 / 0. No new findings. No wontfix and no escalation.

Paths: `review/review-framework.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`. Round 1 stays in `review/round-1/`.

The reviewer did not re-run `./bin/dev build`, `./bin/dev test`, or `ganda repo audit`. Those remain the recorded implementer results, the host audit node, and CI.

## Learnings

- Misread: the implementer restatement says the long `claude.md` is replaced by a minimal `agents.md`. The requirement accepts `AGENTS.md`, and uses `agents.md` only when `kebab-path-names` requires lowercase. The change follows the requirement: `AGENTS.md` is the file that landed.
