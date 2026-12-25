# Recommendations

- Written by: claude-opus-5-6 / d5b723d8-8a8d-4a81-8455-753c54c0879d (2026-12-23)
- Built from the 24 `Accept` and `Revise` rows of `disposition.md`, with its **Revised findings** texts.
- This list is a proposal. Nothing has been filed or changed.
- Paths outside this repo start with the repo name and mean its `master` checkout on this machine on
  2026-12-23.

## Left out

> Steven answered on 2026-12-25: see [decisions.md](decisions.md).

**RR-package-01** waits for Steven: should local builds across the org stop stamping commit metadata, and
should this package or the `ganda repo audit` baseline own that rule? The trade-off and a recommendation
are in `disposition.md`, **Escalated finding**. No task below depends on the answer.

## Candidate tasks (proposal only)

In dependency order. Tasks with no dependency are in the synthesis ranking order as far as that allows.

| # | Repo | Task | Depends on | Findings |
|---|------|------|------------|----------|
| T1 | this repo | Fix the dead package links and the transitive claim in the readme | none | RR-ci-config-01, RR-package-05 |
| T2 | this repo | Delete `dev build --clean` and correct the dev CLI comments | none | RR-dev-cli-01, RR-dev-cli-03 |
| T3 | timewarp-state | Read `CommitDate` as UTC | none | RR-package-04 |
| T4 | this repo | Split the release job out of CI and publish the tested package | none | RR-ci-config-02, RR-ci-config-05, RR-ci-config-08, RR-x-01 |
| T5 | this repo | Make the git metadata task's output consistent | T3 released | RR-package-02, RR-package-03, RR-package-04, RR-package-06, RR-tests-02, RR-tests-03, RR-x-02 |
| T6 | this repo | Test the MSBuild target that consumers run | T5 | RR-tests-01 |
| T7 | this repo | Enforce the code style rules in the build | none | RR-ci-config-03 |
| T8 | this repo | Correct two outdated audit overrides | T4 | RR-ci-config-04, RR-ci-config-07 |
| T9 | timewarp-ganda | Fix the dev CLI scaffold | none | RR-dev-cli-01, RR-dev-cli-03, RR-dev-cli-04 |
| T10 | this repo | Delete leftover build settings | T7, T9 | RR-package-07, RR-ci-config-06, RR-dev-cli-04, RR-tests-04 |
| T11 | timewarp-nuru | Ship shared `build` and `dotnet test` commands in TimeWarp.Nuru.DevCli | none | RR-dev-cli-02 |
| T12 | this repo | Replace the local build and test commands with the shared ones | T2, T11 released | RR-dev-cli-02 |
| T13 | timewarp-ganda | Add audit checks that stop three of these defects from returning | T1, T4, T7 | RR-ci-config-01, RR-ci-config-02, RR-ci-config-03 |

**Start with T1, T2, and T3.** T1 and T2 fix the only two Violations that happen in normal use. T3 is small
and unblocks T5.

## Decisions that come with a task

Picking up the task approves these:

- **T5** reverses two rules from task 021: the `"unknown"` hash, which Steven confirmed on 2026-12-09, and
  keeping the hash when only the date fails.
- **T6** adds about 4 s to a test suite that takes 0.5 s today. Task 019 asked for fast tests.
- **T8** fixes the wording of what the "no core-repo dependencies" rule covers.

## Task details

### T1. Fix the dead package links and the transitive claim in the readme

- Point `PackageProjectUrl` (`source/Directory.Build.props:10`) at the GitHub repository.
- In `readme.md`, delete the Documentation section and the sentence at `:98`, send `:96` to issues, and
  correct the license badge at `:3`.
- State at `readme.md:32` that transitive use is opt-in, and show the `PrivateAssets="none"` line. Record
  the reason at `timewarp-build-tasks.csproj:32-34`.
- **Done when** every link in the readme and the project URL opens. Users see the change only after the next
  release.

### T2. Delete `dev build --clean` and correct the dev CLI comments

- Delete the option, `CleanAsync`, and its call in `tools/dev-cli/endpoints/build-command.cs`. `dev clean`
  followed by `dev build` does the job.
- Fix the comments at `dev.cs:21-25` and `global-usings.cs:19`, and copy the two telemetry lines from the
  scaffold.
- This does not wait for T9. `ganda` does not rewrite a dev CLI file that has been changed locally
  (`timewarp-ganda/source/timewarp-ganda-audit/operations/dev-cli-operations.cs`, Design region).

### T3. Read `CommitDate` as UTC (timewarp-state)

- Parse with `CultureInfo.InvariantCulture` and `DateTimeStyles.AdjustToUniversal` at
  `source/timewarp-state-plus/extensions/assembly-extensions.cs:79`.
- Safe on its own: a value without a zone reads the same as today.
- **Done when** a test covers one value with `Z` and one without, and the change is released.

### T4. Split the release job out of CI and publish the tested package

- Follow the RR-ci-config-02 and RR-ci-config-05 texts in `disposition.md`. They set the permissions for each
  job, the rule for choosing the artifact, and the `paths-ignore` filter.
- In the same edit, replace the comment at `workflow.yml:48` with the real reason and update the three action
  versions.
- **Done when** a pull request run has no `id-token` permission, a `mode=probe` run passes, and the release
  job fails if the commit has no successful `push` or `mode=merge` run.
- The first real release is the full proof. Cutting it needs Steven's request.

### T5. Make the git metadata task's output consistent

Work in this order, because the later steps edit what the earlier ones leave:

1. Read both values with one `git log` call and delete the parse-failure branch (RR-package-06).
2. Leave `CommitHash` empty when git fails (RR-package-02).
3. Give the remaining warning a `TWBT` code and put git's error on one line (RR-package-03).
4. End `CommitDate` with `Z` (RR-package-04).
5. Remove the inherited git variables before starting git (RR-x-02).
6. In the tests, assert that no error is logged and use fixture dates that differ (RR-tests-02). Clear the
   git variables in `SetupOnce` (RR-tests-03). The RR-x-02 test sets `GIT_DIR` after that cleanup.

**Why T3 comes first:** until timewarp-state is released with its fix, a `Z` makes its version dialog show
local time. If T3 is delayed, T5 can go ahead without step 4.

### T6. Test the MSBuild target that consumers run

- Replace the text match at `tests/timewarp-build-tasks-tests/package.layout.cs:41-51` with a test that
  imports the packed props and runs the target. Correct the Design region at `:6-10`.
- Cover both attributes and the two off switches. Leave out `TWBT0001`, which needs an older SDK than CI
  installs.
- It follows T5 because both use the same fixture and the test pins T5's output. If T5 is delayed, T6 can go
  first and pin today's output.

### T7. Enforce the code style rules in the build

- Set `EnforceCodeStyleInBuild` to `true` in the root `Directory.Build.props` and fix what the build reports.
  The number of violations is unknown until that first build.
- Decide whether to add Roslynator. Without it the `RCS` lines in `.editorconfig` do nothing. T10 needs this
  answer.

### T8. Correct two outdated audit overrides

- Delete `.editorconfig:424-425` and run `ganda repo audit --fix` to add coverage collection. The fix edits
  `workflow.yml`, so this follows T4.
- Reword the comment at `.editorconfig:426-427` to say what the rule covers. Proposed: the package and the
  analyzers applied to every project take no core-repo package; the dev CLI and the tests may.
- **Check first:** whether the Jaribu test runner accepts the coverage flags without another package. This
  was not verified.

### T9. Fix the dev CLI scaffold (timewarp-ganda)

- In `source/timewarp-ganda/templates/dev-cli/`, make the T2 changes to the build command and the comments,
  and delete the four unused global usings.
- **Do not delete `TargetFramework` or the `RCS` codes from the scaffold.** This narrows the RR-dev-cli-04
  text, which says to change the scaffold first. Those lines are unused in this repo but not everywhere:
  - 10 org repos reference Roslynator in their root `Directory.Build.props`.
  - 13 of the 28 org repos with a dev CLI do not set `net11.0` in their root `Directory.Build.props`.

  Both counts are text searches made for this file.
- About 20 other repos have the same clean step in their own build command. They keep it until each is
  edited or moves to the shared command from T11.

### T10. Delete leftover build settings

- RR-package-07: the "Source Link Configuration" group and what goes with it, as listed in `disposition.md`.
- RR-ci-config-06: the duplicated names at `Directory.Build.props:4-14`. Switch the two `LocalNuGetFeed`
  readers to `PackagesDirectory` first.
- RR-dev-cli-04: the lines listed in `disposition.md`. Keep `GenerateDocumentationFile`. Keep the `RCS` codes
  if T7 adds Roslynator.
- RR-tests-04: `TestingPlatformDotnetTestSupport`.
- **Done when** the build and tests pass, and the nuspec's `repository` element is the same before and after.
  Remove `CS7035`, `NU1503`, and the ten `CA` codes only if a build without them passes.

### T11. Ship shared `build` and `dotnet test` commands (timewarp-nuru)

- Choose one option name first. TimeWarp.Nuru.DevCli uses `--filter-class`, and `ganda` looks for `--class`.
  If `--filter-class` wins, `ganda` needs a matching edit.
- Add a shared `build`, and a test runner for repos that use `dotnet test`. `workflow` can wait.
- timewarp-ganda task 117 (backlog) covers related sharing of `clean`, `self-install`, and `check-version`,
  but not these two commands. Read it before filing.

### T12. Replace the local build and test commands with the shared ones

- Delete `build-command.cs` and `test-command.cs`, and update the TimeWarp.Nuru.DevCli version.
- **Done when** `dev build` and `dev test` work and one test class can be run alone.

### T13. Add audit checks (timewarp-ganda)

- A job that a pull request can trigger must not have `id-token: write`.
- A repo with the TimeWarp `.editorconfig` must set `EnforceCodeStyleInBuild`.
- `PackageProjectUrl` must open. The existing `nuget-package-urls` check only requires a value.
- It follows T1, T4, and T7, so this repo passes from the start. Other repos will fail:
  timewarp-source-generators has the same single CI job, and the timewarp-nuru project page returned 404.

## Coverage of the findings

All 24 accepted or revised findings are in at least one task. The four too small for their own task are
attached as `disposition.md` asks: RR-tests-03 and RR-x-02 in T5, RR-ci-config-08 in T4, and RR-tests-04 in
T10.

No build, test, or audit was run for this file.

Status: complete
