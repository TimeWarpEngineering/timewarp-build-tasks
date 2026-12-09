# Round 2 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 5 | 0 |
| suggestion | 0 | 3 | 0 |
| nit | 0 | 2 | 0 |

Round 2 adds no findings. The counts are the round-1 findings, still fixed after re-verification.

## Resolved prior

### M1 — Severity: bug — Status: fixed
- File: source/timewarp-build-tasks/git-metadata-task.cs
- Re-verified: `WorkingDirectory` is set on `ProcessStartInfo` and the packed props pass `$(MSBuildProjectDirectory)`. The throwaway-repo test asserts that repository's hash.
- Source: general
- Disposition notes: Still fixed in round 2.

### M2 — Severity: bug — Status: fixed
- File: source/timewarp-build-tasks/git-metadata-task.cs
- Re-verified: parse and all three format sites use `CultureInfo.InvariantCulture`. The `fi-FI` and `ar-SA` cases expect `2020-01-02T03:04:05`.
- Source: general
- Disposition notes: Still fixed in round 2.

### M3 — Severity: bug — Status: fixed
- File: tests/timewarp-build-tasks-tests/timewarp-build-tasks-tests.csproj
- Re-verified: the Jaribu project is in the solution, `global.json` selects the Microsoft Testing Platform runner, and CI runs `dotnet test` (pull requests via `dev workflow`). Six fast tests cover the task and the packed layout.
- Source: general
- Disposition notes: Still fixed in round 2.

### M4 — Severity: bug — Status: fixed
- File: tools/dev-cli/endpoints/verify-samples-command.cs
- Re-verified: the stub is deleted. No product file references it.
- Source: general
- Disposition notes: Still fixed in round 2.

### M5 — Severity: bug — Status: fixed
- File: source/timewarp-build-tasks/.editorconfig
- Re-verified: the nested `root = true` file is deleted. The task source is under the repo root editorconfig.
- Source: general
- Disposition notes: Still fixed in round 2.

### M6 — Severity: suggestion — Status: fixed
- File: source/timewarp-build-tasks/git-metadata-task.cs
- Re-verified: stderr is read asynchronously before the stdout read and `WaitForExit`.
- Source: general
- Disposition notes: Still fixed in round 2.

### M7 — Severity: suggestion — Status: fixed
- File: source/timewarp-build-tasks/build/timewarp-build-tasks.props
- Re-verified: the target condition includes `'$(DesignTimeBuild)' != 'true'`. The packed props and the layout test both contain it.
- Source: general
- Disposition notes: Still fixed in round 2.

### M8 — Severity: suggestion — Status: fixed
- File: tools/dev-cli/source/Directory.Build.props
- Re-verified: the file and the empty directory are gone.
- Source: general
- Disposition notes: Still fixed in round 2.

### M9 — Severity: nit — Status: fixed
- File: AGENTS.md
- Re-verified: `claude.md` is deleted. `AGENTS.md` keeps the four repo invariants the requirement asked for.
- Source: general
- Disposition notes: Still fixed in round 2.

### M10 — Severity: nit — Status: fixed
- File: tools/dev-cli/endpoints/workflow-command.cs
- Re-verified: the three dev CLI files end with a newline, and `RunStepAsync` sets the repo root as the working directory.
- Source: general
- Disposition notes: Still fixed in round 2.

## Issues

None this round.

## Duplicates / conflicts

- Single reviewer (`general`). Round-1 text stays in `review/round-1/`. No overlapping new findings.

## Evidence

The review prompt listed no screenshots under `evidence/`. No screenshot was viewed.
