# Round 1 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 5 | 0 | 0 |
| suggestion | 3 | 0 | 0 |
| nit | 2 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: open
- File: source/timewarp-build-tasks/git-metadata-task.cs:63
- Description: `RunGitCommand` starts `git` without setting `WorkingDirectory`, and `GitMetadataTask` has no project-directory input wired from `source/timewarp-build-tasks/build/timewarp-build-tasks.props:23-26`. `git` therefore runs in MSBuild's host working directory instead of `$(MSBuildProjectDirectory)`: building from outside the repo falls back to `CommitHash="unknown"`, and building a project in another repo or git submodule silently embeds the wrong repository's commit hash and timestamp.
- Suggestion: Add an optional `WorkingDirectory` property on `GitMetadataTask`, pass `WorkingDirectory="$(MSBuildProjectDirectory)"` in `source/timewarp-build-tasks/build/timewarp-build-tasks.props`, and set `processStartInfo.WorkingDirectory` when non-empty.
- Source: general
- Disposition notes:

### M2 — Severity: bug — Status: open
- File: source/timewarp-build-tasks/git-metadata-task.cs:39
- Description: `CommitDate` is formatted using `.ToString("yyyy-MM-dd'T'HH:mm:ss")` without `CultureInfo.InvariantCulture` (lines 39-40, 45, 55), and `long.TryParse(unixTimeString, out long unixSeconds)` (line 37) uses the current culture. Under locales with non-colon time separators or non-Gregorian calendars (e.g., `fi-FI`, `ar-SA`), `CommitDate` is not valid ISO 8601.
- Suggestion: Pass `CultureInfo.InvariantCulture` to all three `ToString` calls and `NumberStyles.Integer, CultureInfo.InvariantCulture` to `long.TryParse`.
- Source: general
- Disposition notes:

### M3 — Severity: bug — Status: open
- File: tests/.gitkeep:1
- Description: The repository has zero automated tests (`tests/` holds only `.gitkeep` and `timewarp-build-tasks.slnx:14` includes only the task project). `tools/dev-cli/endpoints/test-command.cs:58-62` runs `dotnet test --configuration Release` over zero test projects and exits 0 (`"Tests completed successfully!"`), and `.github/workflows/workflow.yml:80-84` only runs `dotnet build --configuration Release` on `push`, `release`, and `workflow_dispatch`. Neither `GitMetadataTask` nor the packed `.nupkg` (`build/` + `buildTransitive/` auto-import, `AssemblyMetadataAttribute` injection, `TWBT0001` guard) is verified automatically.
- Suggestion: Add a test project under `tests/` (added to `timewarp-build-tasks.slnx` and executed by both `dev test` and CI) covering `GitMetadataTask` unit cases and a packed-package consumer integration test.
- Source: general
- Disposition notes: Owner direction (2026-12-09): keep tests fast and high-impact; validate the logic without slow or unnecessary test bloat.

### M4 — Severity: bug — Status: open
- File: tools/dev-cli/endpoints/verify-samples-command.cs:22
- Description: `VerifySamplesCommand.Handle` is an unimplemented `TODO` stub that unconditionally prints `"Samples verified successfully!"` and exits 0, while no `samples/` directory exists. (Silencing/no-op check.)
- Suggestion: Either add a minimal consumer sample under `samples/` and implement real build/verification logic, or remove the dead `verify-samples` command until samples exist.
- Source: general
- Disposition notes: Owner direction (2026-12-09): samples do not make sense for this library; verified `verify-samples` is not part of `TimeWarp.Nuru.DevCli`, so remove `verify-samples-command.cs`.

### M5 — Severity: bug — Status: open
- File: source/timewarp-build-tasks/.editorconfig:6
- Description: `source/timewarp-build-tasks/.editorconfig:6` declares `root = true`, stopping EditorConfig inheritance from the repository root `.editorconfig` (428 lines) for `source/timewarp-build-tasks/` and silently bypassing repo-wide analyzer/style rules under `TreatWarningsAsErrors=true` (for example trailing whitespace at `git-metadata-task.cs:62` and missing final newline at `git-metadata-task.cs:85`). *(Merge note: `general.md` also cited `using` directive placement on lines 2-4, but line 1 is a file-scoped namespace so those `using` directives are already inside the namespace; the `root = true` rule bypass itself is confirmed.)*
- Suggestion: Delete `source/timewarp-build-tasks/.editorconfig` (or drop `root = true` and redundant entries) so the root `.editorconfig` governs the task project, and fix any surfaced diagnostics/formatting in `git-metadata-task.cs`.
- Source: general
- Disposition notes:

### M6 — Severity: suggestion — Status: open
- File: source/timewarp-build-tasks/git-metadata-task.cs:74
- Description: `RunGitCommand` reads `process.StandardOutput.ReadToEnd()` synchronously before `process.StandardError.ReadToEnd()` and `process.WaitForExit()` (lines 74-76), which can deadlock if `git` fills the OS stderr pipe buffer (e.g., with `GIT_TRACE` enabled).
- Suggestion: Read `StandardError` asynchronously (e.g., `Task<string> errorTask = process.StandardError.ReadToEndAsync()` or `BeginErrorReadLine()`) before reading `StandardOutput` and waiting for exit.
- Source: general
- Disposition notes:

### M7 — Severity: suggestion — Status: open
- File: source/timewarp-build-tasks/build/timewarp-build-tasks.props:12
- Description: `TimeWarpSetGitMetadata` runs on IDE background design-time builds (`DesignTimeBuild=true`) because its condition checks only `'$(TimeWarpEnableGitMetadata)' != 'false'`, spawning two `git` processes on every design-time evaluation.
- Suggestion: Guard with `Condition="'$(TimeWarpEnableGitMetadata)' != 'false' And '$(DesignTimeBuild)' != 'true'"`.
- Source: general
- Disposition notes:

### M8 — Severity: suggestion — Status: open
- File: tools/dev-cli/source/Directory.Build.props:1
- Description: `tools/dev-cli/source/Directory.Build.props` sits in an otherwise empty directory and contains stale template NuGet metadata (`<Version>1.0.0-beta.1</Version>`, `<Authors>TimeWarpEngineering</Authors>`, outdated `PackageProjectUrl`) conflicting with `source/Directory.Build.props`.
- Suggestion: Delete `tools/dev-cli/source/Directory.Build.props` and its empty `tools/dev-cli/source/` directory.
- Source: general
- Disposition notes:

### M9 — Severity: nit — Status: open
- File: claude.md:112
- Description: `claude.md` has stale package metadata: line 112 lists `PackageVersion: 2.0.0` (actual property is `<Version>2.0.1-beta.2</Version>` in `source/Directory.Build.props:9`), line 64 references `--version 2.0.0`, and line 120 states symbol packages are generated as `.snupkg` even though `source/timewarp-build-tasks/timewarp-build-tasks.csproj:17` sets `<IncludeSymbols>false</IncludeSymbols>`.
- Suggestion: Align `claude.md:64`, `claude.md:112`, and `claude.md:120` with `source/Directory.Build.props` and `timewarp-build-tasks.csproj`.
- Source: general
- Disposition notes: Owner direction (2026-12-09): replace bloated `claude.md` with a minimal `AGENTS.md` (or `agents.md` if audit requires lowercase) and delete `claude.md` since Claude Code 2.1.277+ (local 2.1.339) natively reads `AGENTS.md`. If `claude.md` is kept for any reason, it must contain only `@AGENTS.md`/`@agents.md`.

### M10 — Severity: nit — Status: open
- File: tools/dev-cli/endpoints/build-command.cs:112
- Description: `tools/dev-cli/endpoints/build-command.cs:112`, `tools/dev-cli/endpoints/test-command.cs:89`, and `tools/dev-cli/global-usings.cs:24` lack a trailing newline (`insert_final_newline = true` in `.editorconfig:26`). Also `tools/dev-cli/endpoints/workflow-command.cs:98-101` omits `.WithWorkingDirectory(RepoRoot)` in `RunStepAsync` unlike `SelfInstallAsync` on line 82.
- Suggestion: Add final newlines to those three files and add `.WithWorkingDirectory(RepoRoot)` to `RunStepAsync`.
- Source: general
- Disposition notes:

## Duplicates / conflicts

- Single reviewer (`general`); no duplicates to collapse. Verified `M5` note: file-scoped namespace on `git-metadata-task.cs:1` places lines 2-4 inside the namespace, so only the `root = true` EditorConfig cutoff and trailing whitespace / missing final newline remain under `M5`.
