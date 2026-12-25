# Synthesis

- Written by: claude-opus-5-6 / 87b21efb-d7b7-4244-a482-8a7cb2ee574b (2026-12-23)
- Read: the four boundary files that `findings.md` links, and the cited code in the source checkout at
  the snapshot in `scope.md`. Other org repos and the NuGet cache were read where a claim depends on them.
  Paths outside this repo start with the repo name and mean its `master` checkout on this machine on
  2026-12-23.
- No build, test, or audit was run. The commands run were read-only: text searches, git reads, and one
  `gh run list`.

## Result

- 25 findings: 23 from the boundaries and 2 new cross-boundary ones (`RR-x-01`, `RR-x-02`). All are open.
- 4 are Violations. Two of those have constructed triggers and rank last.
- **No finding was merged.** Several share a file or a cause, but no two report the same defect. The
  groups below show which ones belong in one change.
- Six findings are corrected or extended here (**Corrections**). Challenge those as corrected.
- One model reviewed all four boundaries and wrote this file. Agreement between the files is not
  independent evidence.

## Ranking

Violations with a produced trigger come first, then Opportunities by the risk or code they remove, then
constructed triggers.

| Rank | ID | Kind | Why here |
|------|----|------|----------|
| 1 | RR-ci-config-01 | Violation | Dead links ship in the package metadata and readme, so every user gets them |
| 2 | RR-dev-cli-01 | Violation | `dev build --clean` leaves the Release output it claims to clean; finished tasks used it as proof |
| 3 | RR-ci-config-02 | Opportunity | Pull request jobs hold publish rights, and the published file is a rebuild of the tested one |
| 4 | RR-tests-01 | Opportunity | The target every consumer runs has no automated test |
| 5 | RR-package-01 | Opportunity | Rebuild cost in consuming repos; one repo already carries its own fix |
| 6 | RR-package-02 | Opportunity | The sentinel defeats the missing-hash handling in three org readers |
| 7 | RR-package-04 | Opportunity | The date does not say it is UTC, and two org repos display it |
| 8 | RR-package-03 | Opportunity | Two org sites work around a warning they cannot suppress by code |
| 9 | RR-ci-config-03 | Opportunity | Style rules marked as errors are never checked |
| 10 | RR-dev-cli-02 | Opportunity | Removes two local command files, after shared work in TimeWarp.Nuru.DevCli |
| 11 | RR-tests-02 | Opportunity | Two checks cannot fail for the mistakes they seem to cover |
| 12 | RR-package-06 | Opportunity | Deletes an untested branch and one git process per project |
| 13 | RR-ci-config-05 | Opportunity | 87 of 100 push runs built nothing new |
| 14 | RR-package-05 | Opportunity (drift, gap) | The readme promises transitive metadata that does not arrive by default |
| 15 | RR-ci-config-06 | Opportunity | Deletes duplicated build settings |
| 16 | RR-package-07 | Opportunity | Deletes unused symbol and SourceLink settings |
| 17 | RR-ci-config-04 | Opportunity | An audit check is off for a reason that is no longer true |
| 18 | RR-ci-config-07 | Opportunity (gap) | A dependency rule does not say what it covers |
| 19 | RR-dev-cli-04 | Opportunity | Deletes unused dev CLI settings |
| 20 | RR-dev-cli-03 | Opportunity (drift) | Three dev CLI comments are out of date |
| 21 | RR-x-01 | Opportunity (drift) | A workflow comment gives the wrong reason for a setting |
| 22 | RR-ci-config-08 | Opportunity | Old action versions; no effect today |
| 23 | RR-tests-04 | Opportunity | Deletes one line with no effect |
| 24 | RR-tests-03 | Violation, constructed | Test fixture can commit into another repository |
| 25 | RR-x-02 | Violation, constructed | The task can stamp another repository's commit |

## Root causes and shared changes

| Group | Findings | What connects them |
|-------|----------|--------------------|
| A. Task output contract | RR-package-02, -03, -04, -06; RR-tests-02; RR-x-02 | All change `git-metadata-task.cs` or its test. One change and one beta release cover them |
| B. Target is untested | RR-tests-01; the proposed checks for R2 and R6 in `architecture.md` | The test that opens the package can also assert that the nuspec has no dependencies |
| C. Leftover settings | RR-package-07; RR-ci-config-06; RR-dev-cli-04; RR-tests-04 | Each line repeats a default or has no reader. One deletion change; each still needs its own verdict |
| D. Recorded reasons out of date | RR-ci-config-04, -07; RR-dev-cli-03; RR-x-01 | Comments that were true once or never said enough. All are text edits, except that RR-ci-config-04 turns a check back on |
| E. Public text | RR-ci-config-01; RR-package-05 | Both edit `readme.md`, which is packed, so the fix reaches users only with a release |
| F. Workflow | RR-ci-config-02, -05, -08; RR-x-01 | All edit `workflow.yml` |
| G. Fixed upstream first | RR-dev-cli-01 to -04; RR-ci-config-03 | The dev CLI files come from the `ganda` scaffold. A fix made only here returns with the next scaffold, and other repos keep the defect |

RR-package-01 stands alone. It needs a decision about who owns the rule, and most of the work is outside
this repo.

### Order that matters

1. RR-package-06 before RR-tests-02. The first deletes the parse-failure branch, which is one of the two
   places the second wants covered. The assertion on `engine.Errors` is still needed for the `catch`.
2. RR-package-02 and RR-tests-02 edit the same test, `git-metadata-task.execute.cs:91-109`.
3. RR-package-04 together with a timewarp-state change; see its correction below.
4. RR-ci-config-03 before the `RCS` part of RR-dev-cli-04. If Roslynator is added, those codes gain a use.
5. RR-dev-cli-01 now, without waiting for RR-dev-cli-02, which replaces the same file later.

## Corrections

Boundary files are frozen, so changes to their findings are recorded here. Everything not mentioned stands
as written.

### RR-ci-config-05

**The proposed fix would block releases. Use `paths-ignore: ['kanban/**']` instead of a `paths` allowlist.**

- `dev release` walks back from `HEAD` to the newest commit with a green run, and it may pass only commits
  that change nothing outside `kanban/`. Any other commit without a run ends the walk with a refusal
  (TimeWarp.Nuru.DevCli 4.0.0-beta.28, `content/any/services/release-guard.cs:58-71`, `:110`).
- An allowlist leaves out some paths outside `kanban/`. The one in
  `timewarp-terminal/.github/workflows/workflow.yml:16-28`, which the finding points to, omits
  `.editorconfig`. The push of `4cf771e` on 2026-12-23 changed only `.editorconfig`. Under that list it
  would have had no run, and a release from it would be refused until someone dispatched one by hand.
- Ignoring only `kanban/**` skips exactly the commits the walk may pass. It removes the 87 measured runs.
- The terminal workflow says it uses an allowlist so that a skipped push gets no run at all.
  `paths-ignore` has the same effect.

### RR-ci-config-02

**Compatible with RR-ci-config-05 as corrected.** The release job downloads the artifact of the tagged
commit. `dev release` tags only a commit whose run has a live `Packages-*` artifact
(`content/any/services/ci-run-promotion.cs`, Design region), so the artifact exists at tag time. Artifacts
expire, so an old tag needs a fresh run.

RR-tests-01 adds value here: its test would run against the file that is later published.

### RR-package-04

**Two repos display the value, and adding `Z` alone changes what both show.**

- `timewarp-state/source/timewarp-state-plus/extensions/assembly-extensions.cs:74-85` parses with
  `DateTime.TryParse` and no styles. Today that gives a time with no zone.
- timewarp-architecture formats that same value with the `K` specifier
  (`source/container-apps/web/projects/web-spa/features/application/modals/assembly-info/assembly-info-text.cs:48`).
  `K` prints nothing for a time with no zone, so its copied text shows a UTC time with no marker.
- With `Z` in the data and no other change, `TryParse` converts to local time. `K` would then print the
  viewer's offset: a correct instant, but no longer UTC.
- Fix: release `Z` here, and change timewarp-state to `DateTimeStyles.AdjustToUniversal`. timewarp-architecture
  then prints `Z` with no edit.

### RR-package-01

**Two effects for whoever owns the rule.**

- timewarp-state reads its commit hash from the `+<sha>` suffix of `InformationalVersion`
  (`assembly-extensions.cs:69-72`), not from this package. Turning that suffix off for local builds
  also empties the hash and commit link that local builds of its consumers show.
- The finding warns that this repo's packages could lose metadata. Its package DLL never had
  `CommitHash`: `timewarp-build-tasks.csproj:27` removes the reference to the published package. Only the
  `+<sha>` suffix is at stake here.

### RR-package-07

**Delete the whole "Source Link Configuration" group, not two lines of it.** Location:
`source/Directory.Build.props:22-28`. The package ships no PDB, and the other three settings add nothing
either:

- `EmbedUntrackedSources` affects only the PDB, and SDK 11.0.101 already turns it on
  (`Microsoft.NET.Sdk.SourceLink.targets:24`).
- `DebugType` repeats the SDK default (`Microsoft.NET.Sdk.props:98`).
- `PublishRepositoryUrl` fills in `RepositoryUrl` only when it is empty, and line 12 sets it. It can also
  write a branch name, but the published 2.0.1-beta.4 nuspec has none.

The nuspec's `repository` element, with its commit, does not depend on this group
(`NuGet.Build.Tasks.Pack.targets:305-310`). The `IncludeSymbols` override at
`timewarp-build-tasks.csproj:16-17` goes with the group. So does the empty "SourceLink" comment at
`Directory.Packages.props:14`, which RR-ci-config-06 lists. Read from the SDK files; no pack was run.

### RR-dev-cli-04

**Keep `GenerateDocumentationFile` (`tools/dev-cli/Directory.Build.props:21-23`).** The finding asks for a
comment that gives its reason. The comment is there: a recorded AOT publish failure (`MSB3030`) on .NET 11
RC2, and that the line overrides any root setting. Whether SDK 11.0.101 still fails is unknown. The rest of
the finding stands. `TargetFramework` at `:7` has a stated reason too, but the root value already meets it.

## Disagreements and risks checked

- **RR-ci-config-03 and projects without a documentation file.** Turning on code style in the build can
  raise `EnableGenerateDocumentationFile` when `IDE0005` is set to a warning. `.editorconfig` does not set
  `IDE0005`, so the dev CLI and test projects should not hit it. The number of other violations is still
  unknown.
- **RR-ci-config-06 and `RepositoryRoot`.** Deleting the property group changes the value to one that
  contains `msbuild/../` (`msbuild/repository.props:5`). Its readers are `source/Directory.Build.props:36`,
  `:40-41`, and the test project at `:21` and `:28`. MSBuild and `DirectoryInfo` accept such paths. One
  build confirms it.
- **RR-package-06 timing.** The boundary file timed `rev-list`, while its fix uses `git log`. Timed here with
  the proposed `git log` command over 50 runs: 7.2 ms for one call against 12.9 ms for the two current
  calls. The claim holds.
- **RR-package-02 and its strongest consumer.** The condition at
  `timewarp-source-generators/Directory.Build.props:81-83` fails the build when the hash is set and the date
  is not. The `"unknown"` fallback meets it. The comment at `:64-65` limits the check to a target that "read
  a commit", so the sentinel causes a false error. Building that repo outside git is needed to see it, and no
  org machine or workflow was found doing that. The finding stays an Opportunity, and it still reopens
  Steven's decision in task 021.
- **RR-dev-cli-01 upstream.** The `ganda` template calls `DotNet.Clean()` with no configuration at
  `timewarp-ganda/source/timewarp-ganda/templates/dev-cli/endpoints/build-command.cs.txt:65-68`. Confirmed.

## Cross-boundary findings

## RR-x-01

**Opportunity, documentation drift.** The workflow says it fetches full history for git metadata. The
history is for the pull request classifier.

- Location: `.github/workflows/workflow.yml:48`; `source/timewarp-build-tasks/git-metadata-task.cs:47-49`;
  `tools/dev-cli/endpoints/workflow-command.cs:42`
- Trigger (produced): read the comment before changing the checkout step, as RR-ci-config-02 and
  RR-ci-config-08 both require.
- Impact: the task reads only `HEAD`, so the comment suggests a shallow checkout is safe. It is not for pull
  requests. The classifier runs `git diff base...head`, which needs the shared history. Without it the diff
  fails, and every pull request gets a full build
  (`content/any/services/pull-request-build-classifier.cs:50-51`, `:170`). CI would stay green, so nobody
  would notice the lost skip rule.
- Fix: replace the comment with the real reason, as `timewarp-multiavatar/.github/workflows/workflow.yml:60`
  does. Push and dispatch runs need no history, and neither does the publish step today. Check that again if
  the release job from RR-ci-config-02 gains an ancestor check.
- Recurrence: none proposed; it is one comment.

## RR-x-02

**Violation, constructed.** With `GIT_DIR` set in the environment, the task stamps that repository's commit
instead of the project's.

- Location: `source/timewarp-build-tasks/git-metadata-task.cs:80-91`; the contract is at `:16-20` and at
  `source/timewarp-build-tasks/build/timewarp-build-tasks.props:24-26`
- Trigger (constructed): a process that exports `GIT_DIR` for one repository builds a project in another.
  Git exports it to hooks. For a hook that builds its own repository the result is still correct. No org
  hook or tool that builds a different repository was found.
- Impact: the assembly carries a real but wrong commit, with no warning. The contract says the metadata
  "comes from the repository that contains the project". Checked with a read-only command: `GIT_DIR` pointing
  at this repo and `git -C <timewarp-nuru> rev-parse HEAD` printed this repo's commit.
- Fix: remove `GIT_DIR`, `GIT_WORK_TREE`, `GIT_INDEX_FILE`, `GIT_COMMON_DIR`, and `GIT_PREFIX` from
  `processStartInfo.Environment` before starting git. That is the list RR-tests-03 uses.
- Relation to RR-tests-03: same variable, different code. The tests-03 fix clears it for the whole test
  process, which would hide this defect from the tests.
- Recurrence: a test that sets `GIT_DIR` to a second fixture repository and expects the first one's hash.

## Architecture

No finding changes a project or package edge. The observed diagram in `architecture.md` stays valid, and its
two open questions are answered:

1. The project reference wins over the published package in the test project (`boundaries/tests`, Checked).
   Read from NuGet's code, not from a restore.
2. No source says how wide the task 009 rule is. RR-ci-config-07 records that gap.

## Coverage

Every tracked file outside `kanban/` was read in full, except the 4 images in `assets/`, which were checked
for type, size, and use. This step added no area and changes no row in `coverage.md`.

## For the challenger

- All 25 findings need a verdict in round 1. A challenger on a model other than claude-opus-5-6 gives the
  strongest check.
- The sessions that cannot challenge their own findings are listed in the Reviewer column of
  `findings.md`. This session raised `RR-x-01` and `RR-x-02` and wrote the corrections.
- Not run, and worth attacking first: the `paths-ignore` fix for RR-ci-config-05, the SourceLink group in
  RR-package-07, and any claim marked as a hypothesis in its boundary file.

Status: complete
