# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** Entire repository (`timewarp-build-tasks` at commit `1834122`)

## Summary

`timewarp-build-tasks` is a compact repository shipping `TimeWarp.Build.Tasks`, a `net11.0`-only MSBuild task NuGet package containing `GitMetadataTask` plus its auto-imported `.props`, supporting MSBuild props, GitHub Actions CI (`workflow.yml`), `.githooks/`, and a `tools/dev-cli` Nuru CLI. Overall risk is moderate: while the core MSBuild packaging layout and `TWBT0001` runtime guard are thoughtfully structured, there are real correctness bugs in `GitMetadataTask` (missing project working directory and culture-sensitive timestamp formatting), an `.editorconfig` `root = true` override that silently disables repo-wide rules on the shipped task project, zero automated tests with no-op verification paths (`dev test`, `dev verify-samples`), and minor stale scaffolding/docs.

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-build-tasks/git-metadata-task.cs:63
- Description: `RunGitCommand` starts `git` via `new ProcessStartInfo("git", arguments)` without setting `WorkingDirectory`, and `GitMetadataTask` (`source/timewarp-build-tasks/git-metadata-task.cs:9-21`) has no project-directory input parameter wired from `source/timewarp-build-tasks/build/timewarp-build-tasks.props:23-26`. Consequently `git` executes in the MSBuild host process's current working directory rather than `$(MSBuildProjectDirectory)`. Building a project from outside its repository falls back to `CommitHash="unknown"`, and building a project in a different repo or git submodule from another repo's root silently embeds the wrong repository's commit hash and timestamp into the compiled assembly.
- Suggestion: Add a `[Required]` or optional string property (e.g., `WorkingDirectory`) on `GitMetadataTask`, pass `WorkingDirectory="$(MSBuildProjectDirectory)"` in `source/timewarp-build-tasks/build/timewarp-build-tasks.props`, and assign `processStartInfo.WorkingDirectory` when non-empty.
- Status: open

### Issue 2 — Severity: bug
- File: source/timewarp-build-tasks/git-metadata-task.cs:39
- Description: `CommitDate` is formatted using `.ToString("yyyy-MM-dd'T'HH:mm:ss")` without `CultureInfo.InvariantCulture` (at lines 39-40, 45, and 55), and `long.TryParse(unixTimeString, out long unixSeconds)` on line 37 uses the current culture. In .NET custom date/time format strings, `:` is the culture-sensitive time separator rather than a literal colon and `yyyy` uses the current culture's calendar, so non-Gregorian or certain European locales (e.g., `fi-FI`, `ar-SA`) produce non-ISO-8601 values (such as `HH.mm.ss` or non-Gregorian years).
- Suggestion: Pass `CultureInfo.InvariantCulture` to all three `.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture)` calls and use `long.TryParse(unixTimeString, NumberStyles.Integer, CultureInfo.InvariantCulture, out long unixSeconds)`.
- Status: open

### Issue 3 — Severity: bug
- File: tests/.gitkeep:1
- Description: The repository has zero automated tests. `tests/` contains only `.gitkeep`, `timewarp-build-tasks.slnx:14` includes only the task project, `tools/dev-cli/endpoints/test-command.cs:58-62` runs `dotnet test --configuration Release` (which discovers zero test projects and exits 0 printing `"Tests completed successfully!"`), and `.github/workflows/workflow.yml:80-84` only runs `dotnet build --configuration Release` on `push`, `release`, and `workflow_dispatch` events. Neither `GitMetadataTask` (timestamp parsing, fallback handling, error paths) nor the packed `.nupkg` (`build/` and `buildTransitive/` auto-import, `CommitHash`/`CommitDate` injection, and `TWBT0001` guard) is verified by any automated test.
- Suggestion: Add a test project under `tests/` (included in `timewarp-build-tasks.slnx` and executed by CI as well as `dev test`) covering `GitMetadataTask` unit cases and an integration smoke test that restores/builds a consumer project against the packed `.nupkg` and verifies `AssemblyMetadataAttribute` and `TWBT0001`.
- Status: open

### Issue 4 — Severity: bug
- File: tools/dev-cli/endpoints/verify-samples-command.cs:22
- Description: `VerifySamplesCommand.Handle` (`tools/dev-cli/endpoints/verify-samples-command.cs:22-28`) is an unimplemented stub (`// TODO: Implement sample verification logic specific to this repo`) that unconditionally logs `"Samples verified successfully!"` and exits `0`, while no `samples/` directory exists in the repository (despite `Directory.Build.props:10` and `msbuild/repository.props:8` declaring `SamplesDirectory`).
- Suggestion: Either add a minimal consumer sample under `samples/` and implement real `dotnet build`/verification logic in `VerifySamplesCommand`, or remove the dead `verify-samples` command until samples exist so it cannot report false success.
- Status: open

### Issue 5 — Severity: bug
- File: source/timewarp-build-tasks/.editorconfig:6
- Description: `source/timewarp-build-tasks/.editorconfig:6` declares `root = true`, stopping `.editorconfig` lookup at `source/timewarp-build-tasks/` and preventing `git-metadata-task.cs` and `timewarp-build-tasks.csproj` from inheriting the repository root `.editorconfig` (lines 1-428). As a result, violations in `source/timewarp-build-tasks/git-metadata-task.cs` are silently bypassed under `TreatWarningsAsErrors=true`—specifically `using` directives outside the namespace (lines 2-4, violating root `.editorconfig:166` `csharp_using_directive_placement = inside_namespace:warning`) and trailing whitespace on line 62 (violating root `.editorconfig:34` `trim_trailing_whitespace = true`).
- Suggestion: Delete `source/timewarp-build-tasks/.editorconfig` (or remove `root = true` and redundant rules) so the root `.editorconfig` applies, and move the `using` directives in `source/timewarp-build-tasks/git-metadata-task.cs` inside the namespace and trim trailing whitespace on line 62.
- Status: open

### Issue 6 — Severity: suggestion
- File: source/timewarp-build-tasks/git-metadata-task.cs:74
- Description: `RunGitCommand` reads `process.StandardOutput.ReadToEnd()` synchronously before `process.StandardError.ReadToEnd()` and `process.WaitForExit()` (`source/timewarp-build-tasks/git-metadata-task.cs:74-76`). If `git` writes more than the OS pipe buffer to stderr (for example when `GIT_TRACE` or verbose git hook diagnostics are active), the child process can block on stderr while the parent blocks waiting for stdout EOF.
- Suggestion: Read `StandardError` asynchronously (e.g., via `process.BeginErrorReadLine()` or `Task<string> errorTask = process.StandardError.ReadToEndAsync()`) before reading `StandardOutput.ReadToEnd()` and calling `process.WaitForExit()`.
- Status: open

### Issue 7 — Severity: suggestion
- File: source/timewarp-build-tasks/build/timewarp-build-tasks.props:12
- Description: `TimeWarpSetGitMetadata` is conditioned only on `'$(TimeWarpEnableGitMetadata)' != 'false'` (`source/timewarp-build-tasks/build/timewarp-build-tasks.props:12`), so IDE background design-time builds (`DesignTimeBuild=true`) running on the .NET 11 SDK also execute `GitMetadataTask` and spawn two `git` processes on every design-time evaluation.
- Suggestion: Update the target condition to `Condition="'$(TimeWarpEnableGitMetadata)' != 'false' And '$(DesignTimeBuild)' != 'true'"`.
- Status: open

### Issue 8 — Severity: suggestion
- File: tools/dev-cli/source/Directory.Build.props:1
- Description: `tools/dev-cli/source/Directory.Build.props` sits inside an otherwise empty `tools/dev-cli/source/` directory with no `.cs` or `.csproj` files, and contains stale template NuGet metadata (`<Version>1.0.0-beta.1</Version>` at line 7, `<Authors>TimeWarpEngineering</Authors>` at line 8, `<PackageProjectUrl>https://timewarp.software/projects/timewarp-build-tasks/</PackageProjectUrl>` at line 9) that conflicts with `source/Directory.Build.props:6-20`.
- Suggestion: Delete `tools/dev-cli/source/Directory.Build.props` (and the empty `tools/dev-cli/source/` directory).
- Status: open

### Issue 9 — Severity: nit
- File: claude.md:112
- Description: `claude.md` contains stale package metadata statements: line 112 states `PackageVersion: 2.0.0 (defined in source/Directory.Build.props)` whereas `source/Directory.Build.props:9` uses `<Version>2.0.1-beta.2</Version>` (not `PackageVersion`), and line 120 states `Symbol packages generated as .snupkg format` whereas `source/timewarp-build-tasks/timewarp-build-tasks.csproj:17` explicitly disables symbol packages with `<IncludeSymbols>false</IncludeSymbols>`.
- Suggestion: Update `claude.md:112` and `claude.md:120` (and the example version on line 64) to match `source/Directory.Build.props` and `timewarp-build-tasks.csproj`.
- Status: open

### Issue 10 — Severity: nit
- File: tools/dev-cli/endpoints/build-command.cs:112
- Description: `tools/dev-cli/endpoints/build-command.cs:112`, `tools/dev-cli/endpoints/test-command.cs:89`, and `tools/dev-cli/global-usings.cs:24` are missing a trailing newline (`insert_final_newline = true` in `.editorconfig:26`). Additionally, `tools/dev-cli/endpoints/workflow-command.cs:98-101` omits `.WithWorkingDirectory(RepoRoot)` in `RunStepAsync` unlike `SelfInstallAsync` on line 82.
- Suggestion: Add trailing newlines to those three files and add `.WithWorkingDirectory(RepoRoot)` to `RunStepAsync` in `tools/dev-cli/endpoints/workflow-command.cs`.
- Status: open
