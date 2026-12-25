# Boundary `package`

- Reviewer: claude-opus-5-6 / 4ee0eb3f-eae2-42ca-8d61-3a1d03dce809 (2026-12-23), one reviewer
- Scope: `source/**`, 4 files, all read in full at the snapshot in `scope.md`
- Also read: `readme.md`, `Directory.Build.props`, `Directory.Packages.props`, `msbuild/repository.props`,
  `tests/**`, `workflow.yml`, the kitchens of tasks 010, 019, and 021, and the code in other org repos
  that reads this package's output. Paths outside this repo start with the repo name and mean its
  `master` checkout on this machine on 2026-12-23. Those checkouts are not part of the snapshot.

## Result

No Violation. Seven Opportunities, ranked by impact. No build, test, or audit ran in this repository.

One targeted check ran. Suspected bug: under `TreatWarningsAsErrors=true` the task's fallback warning
becomes an error, which would break the promise at `git-metadata-task.cs:71`. Command: `dotnet build`
of a one-class scratch project in `/tmp`, outside any git repository, importing the cached
2.0.1-beta.4 props, once with `-p:TreatWarningsAsErrors=false` and once with `true`, on SDK 11.0.101.
Those props match the reviewed file, and only the version line changed under `source/` since the commit
that package was built from. **Refuted:** both builds exited 0 with one warning. The scratch project is
deleted.

## RR-package-01

**Opportunity.** Every new commit forces every consuming project to recompile, and the package offers
only an on/off switch.

- Location: `source/timewarp-build-tasks/build/timewarp-build-tasks.props:11-13`, `:31-40`
- Trigger (produced): commit anything, then build locally. `CommitHash` and `CommitDate` change, so the
  generated assembly info changes in every project.
- Impact: evidence from timewarp-ganda task 863. Its `task.md:9` names this package as a cause, and
  `task.md:33` records 88 `dev-audit` runs over 30 s, 5h44m in total, from 2026-12-14 to 2026-12-17.
  That total has other causes too, so it is not the cost of this finding. ganda now carries its own
  rule in `timewarp-ganda/Directory.Build.props:32-43`: stamp only on publish, pack, and CI. No other
  org repo sets `TimeWarpEnableGitMetadata`. That they pay the same cost is a hypothesis. It is settled
  by building one twice with an empty commit in between and counting the rewritten assemblies.
- Fix: decide on one owner for "stamp only where a binary ships", then delete ganda's copy. Changing
  this package alone saves nothing: the SDK also writes `+<sha>` into `InformationalVersion` by default
  (`Microsoft.NET.GenerateAssemblyInfo.targets:39`), and ganda had to turn off that and SourceLink as
  well. The owner is either these props, defaulting all three properties when they are empty, or the
  shared `Directory.Build.props` baseline that `ganda repo audit` maintains.
- Watch: a repo that packs during `dotnet build` in CI needs a CI condition, or its shipped packages
  lose the metadata. This repo packs that way (`source/Directory.Build.props:33`) and does not set
  `ContinuousIntegrationBuild`.
- Recurrence: a consumer build test that builds, makes an empty commit, builds again, and expects no
  rewritten assembly.

## RR-package-02

**Opportunity.** Delete the `"unknown"` commit hash. A missing hash should be missing, as a missing date
already is.

- Location: `source/timewarp-build-tasks/git-metadata-task.cs:69`, documented at `:39`; stamped by
  `source/timewarp-build-tasks/build/timewarp-build-tasks.props:32-35`
- Trigger (produced): build outside a git repository, or before the first commit. The probe above
  stamped `AssemblyMetadata("CommitHash", "unknown")`.
- Impact: one failure has two encodings, a sentinel for the hash and absence for the date. Readers
  handle absence and not the sentinel:
  - `timewarp-source-generators/Directory.Build.props:81-83` raises a build error when `CommitHash` is
    not empty and there is no `CommitDate`. After a git failure that is always true, so the fallback
    fails that repo's build with "read commit unknown". Read from the code, not run.
  - `timewarp-ganda/source/timewarp-ganda/services/doctor/doctor-host-check.cs:127-138` has a clear
    "no CommitHash metadata" result, which the sentinel bypasses.
  - `timewarp-nuru/source/timewarp-nuru-mcp/tools/get-version-info-tool.cs:51-55` hides an empty hash
    and would print `Commit:  unknown`.
- Intent: task 021 kept the sentinel "so callers that expect a non-null hash do not break", and Steven
  confirmed it on 2026-12-09. A search of the org checkouts found no such caller. Every C# reader takes
  a nullable value, and none compares with `"unknown"`. This reopens a recorded decision, so the
  disposition should say so.
- Fix: assign `CommitHash = string.Empty` in the `catch`. The props already skip an empty value
  (`:32`). Update the XML documentation and the assertion at
  `tests/timewarp-build-tasks-tests/git-metadata-task.execute.cs:105`.
- Recurrence: that same test, asserting that both outputs are empty after a failure.

## RR-package-03

**Opportunity.** The two fallback warnings have no code, so a consumer cannot suppress them by code.

- Location: `source/timewarp-build-tasks/git-metadata-task.cs:58`, `:68`
- Trigger (produced): any build outside git, or in a repository with no commit yet. The probe printed
  `warning : Failed to retrieve git metadata: ...` with no code. Git's multi-line error also spilled
  onto a second `warning :` line.
- Impact: the package handles this state on purpose, yet every such project warns. MSBuild's
  `MSBuildWarningsAsMessages` selects by code, so the only way to silence it is to turn the metadata
  off. Two org sites work around it:
  - `timewarp-architecture/tools/dev-cli/endpoints/template-publish-smoke-command.cs:20-22`, `:422-449`
    runs `git init` and makes an empty commit, because "init alone still warns on empty repos".
  - `timewarp-nuru/skills/tw-nuru-migrate-system-commandline/SKILL.md:57-58` tells the reader to build
    inside a clone.
- Fix: give the warning a code in the existing `TWBT` series, for example `TWBT0002`, and put git's
  error on one line. RR-package-06 removes the other warning.
- Recurrence: `RecordingBuildEngine` records the warning code, and the non-repository test asserts it.

## RR-package-04

**Opportunity.** `CommitDate` is UTC but does not say so.

- Location: `source/timewarp-build-tasks/git-metadata-task.cs:14`, `:53-54`
- Trigger (produced): every successful build. The value looks like `2020-01-02T03:04:05`. ISO 8601 reads
  a time with no designator as local time.
- Impact: only the XML documentation at `:30` says UTC. That file is not packed, and `readme.md` does
  not mention the zone. `timewarp-state/source/timewarp-state-plus/extensions/assembly-extensions.cs:74-85`
  calls `DateTime.TryParse`, which yields `Kind.Unspecified`, so converting it to local or universal
  time gives a wrong instant away from UTC. No org code was found doing that conversion today.
- Fix: end the format with `'Z'`. In the same wave, have timewarp-state parse to `DateTimeOffset` or
  pass `DateTimeStyles.AdjustToUniversal`. With `Z`, plain `TryParse` converts to local time, which
  would change what its version dialog shows.
- Recurrence: `ExpectedCommitDate` in `git-metadata-task.execute.cs:20` pins the suffix.

## RR-package-05

**Opportunity, documentation drift and evidence gap.** The readme says the package applies transitively
by default. It does not.

- Location: `readme.md:32`, against `source/timewarp-build-tasks/timewarp-build-tasks.csproj:14`
- Trigger (produced): follow `readme.md:50-52`. The package is a `DevelopmentDependency`, so
  `dotnet add package` writes `PrivateAssets=all`, and nothing flows to projects downstream.
- Impact: a reader expects metadata that does not arrive. Flow is opt-in: `timewarp-nuru.csproj:27-28`
  sets `PrivateAssets="none"` with a comment saying why. Of the TimeWarp packages in this machine's
  NuGet cache, checked at one version each, only TimeWarp.Nuru declares this dependency.
- Code verdict: valid. Packing `buildTransitive/` is deliberate (commit `af3b04a`) and Nuru uses it.
- Evidence gap: no Design region, comment, or kitchen found says why the package is both a development
  dependency and transitive.
- Fix: state the opt-in at `readme.md:32` and show the `PrivateAssets="none"` line. Record the reason in
  the comment at `timewarp-build-tasks.csproj:32-34`.
- Recurrence: none proposed; it is one sentence.

## RR-package-06

**Opportunity.** One git call can return both values. That also removes a branch no test covers.

- Location: `source/timewarp-build-tasks/git-metadata-task.cs:47-61`
- Trigger (produced, rare): `HEAD` moves between `rev-parse` and `log`, for example a commit during a
  build. The hash and the date then describe different commits.
- Impact: small. Measured on this machine over 50 iterations: 11.9 ms for the two calls, 7.7 ms for one
  `rev-list` call. The saving is about 4 ms per project and target framework.
- Fix: run `git log -1 --no-show-signature --format="%H %ct"` once and split on the space. Let
  unexpected output throw into the existing `catch`, then delete the parse-failure branch at `:56-61`.
  This changes a rule from task 021, which keeps the hash when only the date fails. With one call the
  two values succeed or fail together.
- Recurrence: none needed; the split state can no longer occur.

## RR-package-07

**Opportunity.** Delete symbol-package settings that nothing uses.

- Location: `source/Directory.Build.props:25-26`; `source/timewarp-build-tasks/timewarp-build-tasks.csproj:16-17`
- Trigger (produced): every pack. The shared props set `IncludeSymbols=true` and
  `SymbolPackageFormat=snupkg`, and the only project under `source/` sets `IncludeSymbols=false`.
- Impact: two files disagree about one fact. Task 019 already had to correct documentation that
  described `.snupkg` output.
- Fix: delete both lines from the shared props and the override from the project. `IncludeSymbols` is
  off by default.
- Recurrence: none proposed.

## Checked, no finding

- **Failure paths.** Both failure paths assign the date explicitly, stderr is drained while stdout is
  read, and a missing `git` executable reaches the `catch`.
- **Hook order.** `BeforeTargets` names both SDK targets, and MSBuild runs the target once per project
  instance, so the attributes are not duplicated.
- **Unsupported hosts.** The `TWBT0001` condition covers .NET Framework MSBuild and older runtimes, and
  the disabled and design-time cases skip it. Read from the props; task 010 recorded a simulated run.
- **Package layout.** Rules R2 and R4 to R7 of `architecture.md` hold in the project file and props.
- **Accepted exception.** `ProcessStartInfo` with `RS0030` suppressed has a stated reason
  (`timewarp-build-tasks.csproj:21`) and is not raised.

## Leads for other boundaries

These are not findings. The owning unit decides.

- `tests`: `GitAsync` in `git-metadata-task.execute.cs:119-134` clears git config but not an inherited
  `GIT_DIR`. timewarp-architecture task 574 guards `git init` against exactly that
  (`tools/dev-cli/services/git-new-repo.cs:33`). Whether any org hook runs these tests with `GIT_DIR`
  set was not checked.
- `tests`: no automated test builds a consumer. RR-package-01 needs one.
- `ci-config`: `Directory.Packages.props:14` is a "SourceLink" comment with nothing under it.

Status: complete
