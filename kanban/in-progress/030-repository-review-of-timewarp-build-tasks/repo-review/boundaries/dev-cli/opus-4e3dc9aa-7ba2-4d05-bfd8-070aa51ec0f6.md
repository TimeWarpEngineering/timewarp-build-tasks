# Boundary `dev-cli`

- Reviewer: claude-opus-5-6 / 4e3dc9aa-7ba2-4d05-bfd8-070aa51ec0f6 (2026-12-23), one reviewer
- Scope: `tools/dev-cli/**`, `.tools/timewarp/dev-cli/dev.jsonc`, `.envrc`: 9 files, all read in full at
  the snapshot in `scope.md`
- Also read: the root props, `.editorconfig` by search, `workflow.yml`, the kitchens of tasks 006, 010,
  011, 013, and 019, the clean, self-install, audit, doctor, test, and config sources in the cached
  TimeWarp.Nuru.DevCli 4.0.0-beta.28, and parts of the timewarp-amuru, timewarp-nuru, and
  timewarp-ganda checkouts. The dev CLI files of other org repos were compared by hash or text search.
- Paths outside this repo start with the repo name and mean its `master` checkout on this machine on
  2026-12-23. CI logs were read with `gh` on the same day. None of that is part of the snapshot.

## Result

One Violation and three Opportunities, ranked by impact. No build, test, or audit was run in this
repository.

One targeted check ran. Suspected defect: `dev build --clean` does not clean what it then builds. Setup:
a scratch folder in `/tmp` with a one-class `net11.0` library and a `.slnx`, on SDK 11.0.101. Commands:
`dotnet build -c Release`, `dotnet clean`, `dotnet clean -c Release`, listing `bin` after each.
**Confirmed:** the Release DLL was still there after `dotnet clean` and gone after
`dotnet clean -c Release`. The scratch folder is deleted.

## RR-dev-cli-01

**Violation.** `dev build --clean` cleans the Debug output, then builds Release on top of the old Release
output.

- Location: `tools/dev-cli/endpoints/build-command.cs:65-68` (clean, no configuration) and `:76-80`
  (build, `Release`); the option is at `:15-16`
- Trigger (produced): run `dev build --clean` in a checkout that already has a Release build. `DotNet.Clean()`
  adds `--configuration` only when one is set, so `dotnet clean` uses its default, Debug.
- Impact: the option promises "Clean before building" and does not do it. The build can skip projects it
  considers up to date, so their warnings are not reported again. Two finished tasks used the command as
  proof: task 010 records "0 warnings, 0 errors" for the 2.0.0 release and lists it under "How to
  validate", and task 011 has it as a checklist item. Whether those checkouts already held Release output
  is not recorded. CI is not affected: `dev workflow` runs `dev clean`, which deletes the `bin` and `obj`
  folders.
- Fix: delete the `--clean` option, `CleanAsync`, and its call. `dev clean` followed by `dev build` does
  the job properly. If the option should stay, add `.WithConfiguration("Release")` to the clean call.
- Recurrence: this file is the `ganda` scaffold unchanged except for a final newline, so fix
  `timewarp-ganda/source/timewarp-ganda/templates/dev-cli/endpoints/build-command.cs.txt` too. Twenty other
  org repos also call `DotNet.Clean()` with no configuration in their build command. That count is a text
  search; their build steps were not checked.

## RR-dev-cli-02

**Opportunity.** `build`, `test`, and `workflow` are local copies of commands that many org repos share.

- Location: `tools/dev-cli/endpoints/build-command.cs`, `tools/dev-cli/endpoints/test-command.cs`,
  `tools/dev-cli/endpoints/workflow-command.cs`
- Trigger (produced): any fix to one of these commands. RR-dev-cli-01 needs the same edit in every copy.
- Impact:
  - `build-command.cs` is identical in 4 org repos and `test-command.cs` in 3, ignoring the final newline.
    Others are close variants.
  - Inside this repo, `FindRepoRoot` is written three times and the quiet-or-stream block twice
    (`build-command.cs:85-110`, `test-command.cs:64-86`).
  - `dev test` cannot run one class. `ganda`'s red CI check looks for an option named `class` on `test`
    (`timewarp-ganda/source/timewarp-ganda/services/red-ci-local-check.cs:403-422`). Without it, a failing
    test here is reported as not run locally.
- Fix: do this in TimeWarp.Nuru.DevCli, which already ships `clean`, `self-install`, and an opt-in `test`.
  1. Add a shared `build`, and a `dev test` runner for repos that use `dotnet test`. Today's only
     ready-made runner is for Jaribu runfiles, and 17 org repos call `DotNet.Test()` in their own command.
  2. Settle one option name first. The shared command has `--filter-class`; `ganda` looks for `--class`.
  3. Then delete `build-command.cs` and `test-command.cs` here.

  Writing a runner only for this repo would replace one local file with another, so it is not worth doing
  alone. `workflow` differs more between repos and can wait.
- Recurrence: commands compiled from one package cannot drift.

## RR-dev-cli-03

**Opportunity, documentation drift.** Three dev CLI comments no longer match the code.

- Location: `tools/dev-cli/dev.cs:21-25`; `tools/dev-cli/global-usings.cs:19`
- Trigger (produced): read the files to learn what the CLI contains and why.
- Impact: small, but these regions are the only local record of intent:
  - `dev.cs:22-23` lists the shared endpoints as clean, self-install, check-version, and release. The
    package also adds `audit`, `doctor`, and the `benchmark` commands.
  - `global-usings.cs:19` sends the reader to the Design region of `dev.cs` for the Mediator note. That
    region does not mention Mediator.
  - `dev.cs:30` calls `UseTelemetry` with no reason given. The current `ganda` scaffold explains it: the
    `dev-cli-telemetry` audit check requires the call, and nothing is exported unless
    `OTEL_EXPORTER_OTLP_ENDPOINT` is set.
- Fix: say "shared endpoints come from TimeWarp.Nuru.DevCli" without a list. Cut the pointer at
  `global-usings.cs:19` to its first sentence. Copy the two telemetry lines from the scaffold.
- Recurrence: the scaffold has the same endpoint list and the same pointer. Fix them there as well.

## RR-dev-cli-04

**Opportunity.** Delete dev CLI settings that repeat a default or have no user.

- Location: `tools/dev-cli/Directory.Build.props:5-7`, `:12`, `:21-23`; `tools/dev-cli/global-usings.cs:12-14`,
  `:16`
- Trigger (produced): every build of the dev CLI.
- Impact: small. Each line looks like a decision that still matters:
  - `TargetFramework` (`:7`) repeats the root value, which the import at `:2` already brings in
    (`Directory.Build.props:21`).
  - `GenerateDocumentationFile` (`:23`) turns off something that is already off. Only
    `source/Directory.Build.props:14` turns it on, and the dev CLI does not import that file. The line guards
    against a later change to the root props.
  - `NoWarn` (`:12`) lists `RCS1046` and `RCS1194`, but no Roslynator analyzer is referenced (see
    RR-ci-config-03). It also lists ten `CA` codes that this repo never raises to a warning. That those are
    unneeded is a hypothesis; one build without them settles it.
  - Four global usings have no user in the dev CLI files, and the DevCli readme does not require them:
    `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `System.Xml.Linq`, and
    `System.Text.Json`. The package writes those namespaces out in full.
- Fix: delete them in the `ganda` scaffold first, then here. Keep the `IL` codes: they belong to the native
  AOT publish. Keep `GenerateDocumentationFile` if the guard is wanted, and say so in its comment.
- Recurrence: none proposed.

## Checked, no finding

- **Exit codes.** Handlers set `Environment.ExitCode` and return normally, while `dev.cs:41` returns
  the result of `RunAsync`. Nuru's generated code returns `Environment.ExitCode` after the handler, so a
  failed step fails the process.
- **Dependency injection.** The four registrations at `dev.cs:33-36` are the ones the DevCli readme lists.
- **Pull request pipeline time.** In four full runs from 2026-12-20 to 2026-12-22, compiling the runfile
  took 25 to 35 s, self-install 29 to 36 s, and build plus test 6 to 8 s. So the CLI is compiled twice to
  run a few seconds of work. Self-install is still worth its cost: it is the only automated proof that the
  native AOT publish works, and most pull requests here change package versions, which can break it.
- **The `clean` step in CI.** It finds no `bin` or `obj` folders on a fresh checkout and takes under 0.1 s.
  It matters for a local `dev workflow`.
- **Lead from `ci-config`: only pull requests compile the dev CLI.** True. `tools/` is a protected build
  root in the classifier, so every pull request that changes the CLI compiles it, and changes reach
  `master` through pull requests.
- **Skip rule.** `dev.jsonc` uses the key and path syntax that `PullRequestBuildConfig` reads. The last
  pull request (run 51214924310) changed two non-build paths and was skipped as intended.
- **`verify-samples`.** The command does nothing here, and task 019 removed it for that reason. The
  `dev-cli-capabilities` audit check requires it, so it came back. Dropping it means changing that check.
- **Rule on package references.** The dev CLI's TimeWarp packages are allowed as far as the sources say;
  RR-ci-config-07 covers the unclear wording.
- **`.envrc`.** One line that puts `bin` on the path. It matches the bootstrap steps in `dev.cs:12-15`.

## Leads for synthesis

These are not findings.

- RR-ci-config-03 and RR-dev-cli-04 share a cause: `RCS` settings with no Roslynator reference.
- RR-dev-cli-01, -02, -03, and -04 all come from the `ganda` scaffold. A candidate task here should name the
  matching change in timewarp-ganda or timewarp-nuru.
- RR-tests-01 proposes a slower test. A class filter on `dev test` (RR-dev-cli-02) would make it easier to
  run the fast tests alone.

Status: complete
