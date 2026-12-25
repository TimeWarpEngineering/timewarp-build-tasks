# Disposition

- Written by: claude-opus-5-6 / 0602155f-bbcd-4479-a70d-c709c4270779 (2026-12-23). Every row below is this
  session's.
- Independence: this session raised none of the findings and wrote no challenge. It runs on the same model
  as the sessions that raised them. The challenger, grok-4.7, is a different model.
- Inputs: `findings.md`, `synthesis.md`, the four boundary files, and
  `challenge/round-1/grok-4.7-01a2a2da-5a03-7461-8b94-07f53a9c7f94.md`, called "round 1" below. Each
  finding's section there has the finding's ID as its heading.
- Paths outside this repo start with the repo name and mean its `master` checkout on this machine on
  2026-12-23.

## Result

| Verdict | Count | Findings |
|---------|-------|----------|
| Accept | 19 | every ID not listed below |
| Revise | 5 | RR-ci-config-02, RR-ci-config-05, RR-package-04, RR-package-07, RR-dev-cli-04 |
| Escalate | 1 | RR-package-01, reason `human` |
| Reject | 0 | |

Round 1 upheld all 25, so no verdict here overrules the challenger. Because a clean sweep is weak evidence
on its own, this session checked the source again before deciding; see **Checked here**. No finding was
refuted. Four fixes gained a condition that neither the synthesis nor round 1 states: RR-ci-config-02,
RR-ci-config-05, RR-package-04, and RR-dev-cli-04.

## Question for Steven

> Steven answered on 2026-12-25: see [decisions.md](decisions.md).

**RR-package-01:** should local builds across the org stop stamping commit metadata, and if so, should this
package or the `ganda repo audit` baseline own that rule? The row below has the trade-off and a
recommendation. Nothing else in this review waits for the answer.

Two accepted findings change something Steven decided or asked for. Picking up their tasks is the approval:

- RR-package-02 reverses "Keep `CommitHash = "unknown"`" (Steven, 2026-12-09, task 021 Notes).
- RR-tests-01 adds about 4 s to a suite that task 019 asked to keep fast.

## Verdicts

In the synthesis ranking order.

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-ci-config-01 | Accept | Both URLs returned 404 again today, and the GitHub repository URL returned 200. `source/Directory.Build.props:10` and the packed `readme.md:87`, `:96`, `:98` carry them. Round 1: Uphold. |
| RR-dev-cli-01 | Accept | `build-command.cs:65-68` cleans with no configuration and `:76-80` builds Release. Take the deletion fix: `dev clean` already does the job. The `ganda` scaffold has the same lines and needs the same edit. Round 1: Uphold. |
| RR-ci-config-02 | Revise | The finding holds. The fix needs more permissions and a rule for choosing the artifact; see **Revised findings**. Round 1: Uphold. |
| RR-tests-01 | Accept | `package.layout.cs:47-49` only matches text, so the target every consumer runs is unproven. The measured cost is about 4 s, and task 019 names "target behavior" as a wanted test. Round 1: Uphold. |
| RR-package-01 | Escalate | Reason `human`. The facts are agreed; the owner and the behavior change are not decided. See **Escalated finding**. Round 1: Uphold, "the owner decision … still stand[s]". |
| RR-package-02 | Accept | Task 021 kept the sentinel "so callers that expect a non-null hash do not break". The raiser and round 1 found no such caller, and `timewarp-source-generators/Directory.Build.props:81-83` errors on the sentinel. The recorded reason is not supported, so the reversal is justified. Round 1: Uphold. |
| RR-package-04 | Revise | The finding holds. The fix spans two repos and has a safe order; see **Revised findings**. Round 1: Uphold. |
| RR-package-03 | Accept | `git-metadata-task.cs:58` and `:68` log with no code. Add one `TWBT` code for the `catch` warning, because RR-package-06 deletes the other. Git's error really is multi-line: a call outside a repository printed two lines here. Round 1: Uphold. |
| RR-ci-config-03 | Accept | SDK 11.0.101 defaults `EnforceCodeStyleInBuild` to false (`Microsoft.NET.Sdk.Analyzers.targets:99`), and nothing here sets it. `TreatWarningsAsErrors` is on, so the change must also fix whatever violations appear. Their number is unknown. Round 1: Uphold. |
| RR-dev-cli-02 | Accept | `ganda` looks for a `class` option on `dev test`; the shared command names it `filter-class` (`test-command.cs:42` in DevCli 4.0.0-beta.28). The work belongs in timewarp-nuru first, with the deletion here after it. The cross-repo copy counts were not recounted by round 1 or here. Round 1: Uphold. |
| RR-tests-02 | Accept | `Errors` is never read, and `git-metadata-task.execute.cs:127-128` gives both dates the same UTC instant. The proposed date with an offset is the same instant, so the expected value stays. Do it after RR-package-06. Round 1: Uphold. |
| RR-package-06 | Accept | One `git log -1 --no-show-signature --format="%H %ct"` returned both values here and exited 128 outside a repository, which the `catch` handles. It drops the task 021 rule that keeps the hash when only the date fails; with one call that state cannot occur. Round 1: Uphold. |
| RR-ci-config-05 | Revise | Uses the synthesis correction, `paths-ignore` instead of an allowlist, plus one limit; see **Revised findings**. Round 1: Uphold, "The boundary allowlist fix is not what is upheld." |
| RR-package-05 | Accept | `readme.md:32` promises what `timewarp-build-tasks.csproj:14` (`DevelopmentDependency`) prevents by default. Edit the readme and record the reason in the project file. The code stays. Round 1: Uphold. |
| RR-ci-config-06 | Accept | The names at `Directory.Build.props:6-11` are already set by `msbuild/repository.props`, and a search found no reader of `SolutionFile`. Switch the two `LocalNuGetFeed` readers to `PackagesDirectory` first. That `CS7035` and `NU1503` are unused is still a hypothesis; one build settles it. Round 1: Uphold. |
| RR-package-07 | Revise | Uses the synthesis correction: delete the whole group; see **Revised findings**. Round 1: Uphold. |
| RR-ci-config-04 | Accept | `.editorconfig:424` says there is no test project, and there is one. Take the first fix: delete both lines. The org rule is that the audit baseline applies unless an override has a valid reason, and this one no longer does. Round 1: Uphold. |
| RR-ci-config-07 | Accept | Task 009 put the dev CLI pins out of scope, so the narrow wording matches practice. It is a gap, not a Violation. Steven confirms the wording by picking up the task. Round 1: Uphold. |
| RR-dev-cli-04 | Revise | Uses the synthesis correction: keep `GenerateDocumentationFile`; see **Revised findings**. Round 1: Uphold. |
| RR-dev-cli-03 | Accept | `dev.cs:22-23` lists four endpoints, and its Design region does not mention Mediator, which `global-usings.cs:19` says it does. Fix the scaffold as well. Round 1: Uphold. |
| RR-x-01 | Accept | The task reads only `HEAD` (`git-metadata-task.cs:47-49`), so the comment at `workflow.yml:48` gives the wrong reason. The classifier's need for history rests on round 1's reading. Round 1: Uphold. |
| RR-ci-config-08 | Accept | `workflow.yml:46`, `:51`, and `:99` use `v4`; timewarp-jaribu runs the proposed versions. No effect today, so include it when the workflow is edited anyway. Round 1: Uphold. |
| RR-tests-04 | Accept | One line with no effect on the runner this repo selects in `global.json`. Rests on round 1's reading of the package targets. Round 1: Uphold. |
| RR-tests-03 | Accept | Constructed trigger, so it justifies no task of its own. Include it when the test file changes for the findings above. Round 1: Uphold. |
| RR-x-02 | Accept | Constructed trigger, same handling. The effect is real: with `GIT_DIR` pointing at timewarp-ganda, `git -C <this repo> rev-parse HEAD` printed timewarp-ganda's commit. Its test must set `GIT_DIR` after the RR-tests-03 cleanup, or the cleanup hides the defect. Round 1: Uphold. |

## Escalated finding

### RR-package-01

- **Agreed:** a new commit changes `CommitHash` and `CommitDate`, so every consuming project recompiles.
  timewarp-ganda already limits this to publish, pack, and CI, in its own `Directory.Build.props:32-43`.
- **Not known:** what the other repos lose to it. No build was timed outside timewarp-ganda.
- **Why it is Steven's call:** the rule changes what every local build in the org contains. For example,
  timewarp-state reads its hash from the `+<sha>` suffix (`assembly-extensions.cs:69-72`), so local builds
  of its consumers would show no hash and no commit link.

| Owner | For | Against |
|-------|-----|---------|
| This package's props | One definition. The `assembly-metadata` audit check already requires the package in every root props, so a version bump delivers it | A git metadata package would also change two SDK settings, the `+<sha>` suffix and SourceLink |
| `ganda repo audit` baseline | The rule is visible in each repo | One copy per repo, kept equal by the audit |

- **Recommendation:** first build one other repo twice with an empty commit in between, to see whether the
  cost is worth removing. If it is, put the rule in this package, because that keeps one owner for the fact.
- **Conditions if the package owns it:** set each property only when it is empty. Test `CI` as well as
  `ContinuousIntegrationBuild`, because few org root props set the second one (this repo's do not), and
  packages built in CI must keep their metadata.

## Revised findings

These texts replace the fix in the boundary file. Location, trigger, impact, and recurrence stand as written
unless changed here. Recommendations use these texts.

### RR-ci-config-02

**Opportunity.** One CI job serves every mode. Split the release work out, so pull requests lose publish
rights and the tested package is the one that ships.

- `ci` keeps build, test, and upload, with `contents: read` only.
- `release` holds the break-glass check, login, probe, and publish, with `contents: read`,
  `id-token: write`, **and `actions: read`**. Listing permissions sets every unlisted one to none, and
  downloading an artifact from another run needs it. `timewarp-terminal/.github/workflows/workflow.yml:177-181`
  does the same.
- `release` builds nothing. It downloads `Packages-*` from the successful `push` or `mode=merge` run of the
  tagged commit, and fails when there is none. **It must not take one from a pull request run:** this
  workflow uploads there too (`workflow.yml:95-98`), and that package is built from a merge commit.
- `release` compares the tag with `<Version>`. Only a hand-made tag can differ, so this part has a
  constructed trigger.
- An expired artifact needs a new `mode=merge` run on that commit before the release.

### RR-ci-config-05

**Opportunity.** Kanban-only pushes to `master` rebuild and upload an unchanged package.

- Fix: add `paths-ignore: ['kanban/**']` to `push` only. Do not use an allowlist. `dev release` steps back
  only over commits that change nothing outside `kanban/`, so an allowlist would block a release after a
  push such as `4cf771e`, which changed only `.editorconfig`.
- **Limit:** `dev release` looks back at most 50 commits (`release-guard.cs:112` in DevCli 4.0.0-beta.28).
  Today each kanban push has its own run, so the limit never matters. With the filter, 50 kanban-only
  commits in a row would make it refuse. The longest such row in this repo's history is 12, so there is
  room.
- An artifact older than its 90-day retention also makes it refuse. In both cases a manual `mode=merge` run
  fixes it.

### RR-package-04

**Opportunity.** `CommitDate` is UTC but does not say so.

- Fix here: end the format with `'Z'` (`git-metadata-task.cs:14`) and update the XML documentation at `:30`
  and `ExpectedCommitDate` in the test.
- Fix in timewarp-state: parse with `CultureInfo.InvariantCulture` and `DateTimeStyles.AdjustToUniversal` at
  `source/timewarp-state-plus/extensions/assembly-extensions.cs:79`.
- **Order:** ship the timewarp-state change first. It leaves today's values without a zone unchanged, so it
  is safe on its own. The reverse order makes its version dialog show local time until it catches up.
- timewarp-architecture needs no edit. Its `K` format then prints `Z`.

### RR-package-07

**Opportunity.** Delete the whole "Source Link Configuration" group, `source/Directory.Build.props:22-28`.

- Delete with it: the `IncludeSymbols` override and its comment at `timewarp-build-tasks.csproj:16-17`, and
  the empty "SourceLink" comment at `Directory.Packages.props:14`. RR-ci-config-06 lists that comment too;
  delete it once.
- Nothing is lost. SDK 11.0.101 already sets `DebugType` and `EmbedUntrackedSources`, and `RepositoryUrl` is
  set at line 12. The nuspec commit does not depend on `PublishRepositoryUrl`
  (`NuGet.Build.Tasks.Pack.targets:307-308`).
- Verify by packing once and comparing the nuspec's `repository` element. No pack was run in this review.

### RR-dev-cli-04

**Opportunity.** Delete dev CLI settings that repeat a default or have no user.

- **Keep** `GenerateDocumentationFile` at `tools/dev-cli/Directory.Build.props:21-23`. Its comment records a
  real publish failure on .NET 11 RC2. Whether SDK 11.0.101 still has it is unknown.
- Keep `IDE0065` and the `IL` codes in `NoWarn`. RR-ci-config-03 would turn the IDE rules on.
- Delete `TargetFramework` and its comment at `:5-7`, `RCS1046` and `RCS1194` with the comment lines about
  `RCS1194` at `:10-11`, and the four global usings at `global-usings.cs:12-14` and `:16`.
- The ten `CA` codes are a hypothesis. Remove them only if one build without them passes.
- Do the `RCS` part after RR-ci-config-03 decides whether Roslynator is added. Change the `ganda` scaffold
  first, then this repo.

## Checked here

Read-only commands and source reads only. No build, test, audit, or pack was run.

- **Read again in the source checkout:** the task, the props, both `Directory.Build.props` files,
  `repository.props`, the workflow, `build-command.cs`, the task and package tests, and the dev CLI settings.
  Outside `kanban/`, nothing differs from the reviewed revision.
- **Read again elsewhere:** the release guard in DevCli 4.0.0-beta.28, the SDK 11.0.101 and NuGet pack
  targets, the commit metadata rules in timewarp-ganda and timewarp-source-generators, the date code in
  timewarp-state and timewarp-architecture, and the task 009, 019, and 021 records.
- **Not checked again, taken from round 1:** the pull request classifier (RR-x-01), the testing platform
  targets (RR-tests-04), and the readers of `"unknown"` in timewarp-ganda and timewarp-nuru
  (RR-package-02).

## For the recommendations unit

- Leave out RR-package-01 until its question is answered. No other finding depends on it.
- RR-tests-03, RR-x-02, RR-ci-config-08, and RR-tests-04 are too small for tasks of their own. Attach each to
  a task that already edits the same file.
- The order constraints are in `synthesis.md`, **Order that matters**, plus the RR-package-04 order above.

Status: complete
