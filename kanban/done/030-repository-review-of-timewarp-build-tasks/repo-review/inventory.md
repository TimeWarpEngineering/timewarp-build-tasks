# Inventory

Read from the source checkout at the snapshot in `scope.md`. Every tracked file outside `kanban/`
was listed. The code, manifests, workflow, and dev CLI were read in full. `.editorconfig` and
`.gitignore` were searched, not read in full. This is an inventory, not a review: no findings are
raised here.

## Projects and packages

| Unit | Kind | Manifest | Target | Packable |
|------|------|----------|--------|----------|
| `TimeWarp.Build.Tasks` | MSBuild task library, the one shipped package | `source/timewarp-build-tasks/timewarp-build-tasks.csproj` | `net11.0` (`Directory.Build.props:21`) | yes, version `2.0.1-beta.5` (`source/Directory.Build.props:9`) |
| `timewarp-build-tasks-tests` | Jaribu test executable | `tests/timewarp-build-tasks-tests/timewarp-build-tasks-tests.csproj` | `net11.0` | no (`tests/Directory.Build.props:6`) |
| `dev` | Runfile CLI, published AOT to `bin/dev` | `tools/dev-cli/dev.cs` with `tools/dev-cli/Directory.Build.props` | `net11.0` | no |

- Solution: `timewarp-build-tasks.slnx` holds the first two. The runfile is not in it.
- Shared build files: root `Directory.Build.props` (imports `msbuild/repository.props`),
  `Directory.Packages.props` (central versions), and one `Directory.Build.props` each under
  `source/`, `tests/`, and `tools/dev-cli/`.
- `global.json` selects the Microsoft Testing Platform runner. It pins no SDK version.
- There are no `#:project` or `#:package` lines, no `InternalsVisibleTo`, and no non-.NET manifest.

### Central versions (`Directory.Packages.props`)

| Package | Version | Used by |
|---------|---------|---------|
| Microsoft.Build.Framework, Microsoft.Build.Utilities.Core | 18.12.2 | task project, tests |
| TimeWarp.Build.Tasks | 2.0.1-beta.4 | every project except the task project |
| Microsoft.CodeAnalysis.BannedApiAnalyzers | 5.6.0 | every project |
| TimeWarp.Nuru, TimeWarp.Nuru.DevCli | 4.0.0-beta.28 | dev CLI |
| TimeWarp.Amuru | 3.0.0-beta.17 | dev CLI, tests |
| TimeWarp.Amuru.Tools | 3.0.0-beta.17 | dev CLI |
| TimeWarp.Terminal | 2.0.0-beta.10 | dev CLI |
| TimeWarp.Jaribu.TestingPlatform | 1.0.0-beta.25 | tests |
| Shouldly | 4.3.0 | tests |

## Ownership

| Responsibility | Owner | Source |
|----------------|-------|--------|
| Run git, return commit hash and UTC commit date, fall back without failing the build | `GitMetadataTask` | `source/timewarp-build-tasks/git-metadata-task.cs:12-108` |
| Decide when the task runs, reject unsupported MSBuild hosts (`TWBT0001`), write the assembly attributes | target `TimeWarpSetGitMetadata` | `source/timewarp-build-tasks/build/timewarp-build-tasks.props:11-41` |
| Package layout and casing | task project | `source/timewarp-build-tasks/timewarp-build-tasks.csproj:33-41` |
| Package version and metadata | `source/Directory.Build.props` | lines 6-20 |
| Repository paths | `msbuild/repository.props:3-14`, and again in root `Directory.Build.props:5-14` | two owners for the shared names |
| Pull request build decision | `PullRequestBuildClassifier` (from TimeWarp.Nuru.DevCli), with repo additions in `.tools/timewarp/dev-cli/dev.jsonc:7-12` | `tools/dev-cli/endpoints/workflow-command.cs:8-15` |
| Pull request pipeline | `WorkflowCommand` | `tools/dev-cli/endpoints/workflow-command.cs` |
| Push, release, and dispatch pipeline, NuGet publish | `.github/workflows/workflow.yml:80-112` | same file |

`git-metadata-task.cs` and the packed props have no Purpose or Design region. The test and dev CLI
sources do. The task's intent is in its XML documentation, the props and csproj comments, and the
kitchens of tasks 010 and 019.

## Public surface

- **NuGet package** `TimeWarp.Build.Tasks`: `build/` and `buildTransitive/` each hold
  `TimeWarp.Build.Tasks.props` and `net11.0/TimeWarp.Build.Tasks.dll`. There is no `lib/`, and
  dependencies are suppressed (`timewarp-build-tasks.csproj:12-14`).
- **MSBuild contract for consumers:** property `TimeWarpEnableGitMetadata`; target
  `TimeWarpSetGitMetadata`; properties `CommitHash` and `CommitDate`, set by the target; assembly
  metadata keys `CommitHash` and `CommitDate`; error code `TWBT0001`.
- **Public type:** `TimeWarp.Build.Tasks.GitMetadataTask`, with `WorkingDirectory` (input),
  `CommitHash`, and `CommitDate` (outputs).
- **Dev CLI routes defined here:** `build`, `test`, `verify-samples`, `workflow`. `DiscoverEndpoints()`
  also picks up the endpoints compiled in from TimeWarp.Nuru.DevCli (`audit`, `check-version`,
  `clean`, `doctor`, `release`, `self-install`, and the benchmark commands).
- There are no HTTP endpoints and no consumer templates.

## Generated and packed output

- Props rename: `build/timewarp-build-tasks.props` packs as `TimeWarp.Build.Tasks.props` in both
  folders (`timewarp-build-tasks.csproj:38-40`).
- The target emits two `AssemblyMetadataAttribute` items into the consumer's generated assembly info
  (`timewarp-build-tasks.props:31-40`).
- The repo authors no source generator or analyzer. It consumes BannedApiAnalyzers in every project
  and the Nuru generator in the dev CLI.
- TimeWarp.Nuru.DevCli ships source. Its `build/TimeWarp.Nuru.DevCli.props` compiles
  `content/any/endpoints/*.cs` and `content/any/services/*.cs` into `dev`.

## Tests

| File | Covers |
|------|--------|
| `git-metadata-task.execute.cs` | `Execute()`: hash and date from a throwaway repository, ISO date under `fi-FI` and `ar-SA`, fallback outside a repository |
| `package.layout.cs` | Entries of the newest `.nupkg` in the local feed, and three expected strings in the packed props |
| `recording-build-engine.cs` | `IBuildEngine` test double |

Not covered by an automated test: the target running in a real consumer build, the `TWBT0001` error,
the timestamp parse-failure branch, and the four dev CLI commands. Task 010 recorded a manual
consumer build and a simulated `TWBT0001` run in its `## Results`; this review did not repeat them.

## CI and release

- One workflow, `.github/workflows/workflow.yml`: `pull_request`, `push` to `master`, `release`, and
  `workflow_dispatch` (`merge`, `release`, `probe`).
- Pull requests run `dev workflow`. Other events run `dotnet build` and `dotnet test` directly.
- Publishing uses NuGet Trusted Publishing and pushes `artifacts/packages/*.nupkg`.

## Facts for boundary reviewers to weigh

These are observations with locations, not findings. The owning boundary decides.

| Boundary | Observation |
|----------|-------------|
| `ci-config` | `.editorconfig:424` gives "no test project" as the reason coverage is off. `tests/` holds one, in the solution |
| `ci-config` | `Directory.Build.props:6-11` sets six names that `msbuild/repository.props:4-12` already set |
| `tests` | The test project has a `ProjectReference` to the task project and inherits a `PackageReference` with the same package id (see `architecture.md`, open question 1) |
| `dev-cli` | `global-usings.cs:19` points to the Design region of `dev.cs` for the Mediator note. That region (`dev.cs:21-25`) does not mention Mediator |
| `package` | `readme.md:32` promises transitive application. The package is marked `DevelopmentDependency` (`timewarp-build-tasks.csproj:14`) and also packs `buildTransitive/` |

Status: complete
