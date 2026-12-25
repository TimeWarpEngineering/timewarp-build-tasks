# Architecture: observed and intended

Built from the snapshot in `scope.md`. Holds the observed and intended edges only. A proposed
diagram, if any finding justifies one, belongs in `proposed-architecture.md`.

## Observed

Solid arrows are references in this repository. The dotted arrow is a dependency declared by a
restored sibling package.

```mermaid
flowchart LR
  subgraph repo["timewarp-build-tasks repository"]
    Task["TimeWarp.Build.Tasks (task project, 2.0.1-beta.5)"]
    Tests["timewarp-build-tasks-tests"]
    Dev["dev CLI (runfile)"]
  end
  Published["TimeWarp.Build.Tasks 2.0.1-beta.4 (published)"]
  MSBuild["Microsoft.Build.Framework and Utilities.Core 18.12.2"]
  Jaribu["TimeWarp.Jaribu.TestingPlatform"]
  Amuru["TimeWarp.Amuru"]
  AmuruTools["TimeWarp.Amuru.Tools"]
  Nuru["TimeWarp.Nuru"]
  DevCli["TimeWarp.Nuru.DevCli (source package)"]
  Terminal["TimeWarp.Terminal"]

  Tests -->|E1| Task
  Tests -->|E2| Published
  Dev -->|E3| Published
  Task -->|E4| MSBuild
  Tests -->|E5| MSBuild
  Tests -->|E6| Jaribu
  Tests -->|E7| Amuru
  Dev -->|E8| Nuru
  Dev -->|E9| DevCli
  Dev -->|E10| Amuru
  Dev -->|E11| AmuruTools
  Dev -->|E12| Terminal
  Nuru -.->|E13| Published
```

| Edge | Evidence |
|------|----------|
| E1 | `tests/timewarp-build-tasks-tests/timewarp-build-tasks-tests.csproj:21` |
| E2 | `Directory.Build.props:31`, inherited through `tests/Directory.Build.props:3` |
| E3 | `Directory.Build.props:31`, inherited through `tools/dev-cli/Directory.Build.props:2` |
| E4 | `source/timewarp-build-tasks/timewarp-build-tasks.csproj:28-29`. On the diagram because `GitMetadataTask` publicly derives from `Microsoft.Build.Utilities.Task` (`git-metadata-task.cs:12`) |
| E5 | `timewarp-build-tasks-tests.csproj:16-17` |
| E6, E7 | `timewarp-build-tasks-tests.csproj:12`, `:14` |
| E8 to E12 | `tools/dev-cli/Directory.Build.props:34`, `:35`, `:36`, `:38`, `:39` |
| E13 | `~/.nuget/packages/timewarp.nuru/4.0.0-beta.28/timewarp.nuru.nuspec`: dependency on TimeWarp.Build.Tasks 2.0.1-beta.4, `include="All"` |

The task project removes the inherited reference to its own package
(`timewarp-build-tasks.csproj:27`), so it has no such edge. There are no `InternalsVisibleTo`,
`#:project`, or `#:package` edges. Off the diagram as third-party with no type in a public
signature: Shouldly and Microsoft.CodeAnalysis.BannedApiAnalyzers.

## Intended constraints

| Rule | Intent source | Holds today | Machine check |
|------|---------------|-------------|---------------|
| R1. The `Microsoft.Build.*` pins are not newer than MSBuild 18.12.2 | `Directory.Packages.props:8-10`; `.editorconfig:429-431`; tasks 010 and 029 | yes | Existing: `package-pin-currency.ceiling` caps the refresh. Whether the audit fails a hand-made bump past the ceiling was not checked |
| R2. The task project does not reference TimeWarp.Amuru | `timewarp-build-tasks.csproj:21` | yes | None. Proposed: a test on the project's observed edges |
| R3. The repo does not reference TimeWarp.SourceGenerators | `.editorconfig:426-428`; task 009 | yes | None. The audit check that would add the package is off; nothing rejects a manual add. Proposed |
| R4. The task project does not reference its own published package | `timewarp-build-tasks.csproj:26-27` | yes | Existing, per that comment: restore fails with NU1108 |
| R5. The package carries `build/` and `buildTransitive/` assets with exact package id casing, and no `lib/` | `timewarp-build-tasks.csproj:11-12`, `:38` | yes in the project file | Existing: `package.layout.cs:27-39` |
| R6. The packed package declares no dependencies | `timewarp-build-tasks.csproj:13` | yes: the 2.0.1-beta.4 nuspec lists none | None. The layout test does not read the nuspec. Proposed |
| R7. The task runs only in MSBuild on .NET 11 or later | `timewarp-build-tasks.props:14-22`; task 010 | yes | Existing at build time: error `TWBT0001`. No automated test |

## Observed against intended

- **Forbidden edges:** none against R1 to R7.
- **Cycles in the project graph:** none. E1 is the only project edge.
- **Cycles between repositories:** one is observed. This repo's dev CLI uses TimeWarp.Nuru (E8), which
  depends on the published TimeWarp.Build.Tasks (E13). The shipped package has no outgoing package
  edge, so the cycle runs through repository tooling and not through the package.
- **Transitive leaks:** none. `GitMetadataTask` exposes `Microsoft.Build.*` types, but the package has
  no `lib/`, so consumers cannot compile against it, and the MSBuild host supplies those assemblies.
  The one in-repo project that compiles against it references both packages itself (E5).

## Open questions

1. **Which reference wins in the test project?** E1 and E2 carry the same package id. Not verified:
   the checkout has no `project.assets.json`. It decides whether the published props stamp the test
   assembly. A restored `project.assets.json` for that project settles it. Owner: `tests`.
2. **How wide is the task 009 rule?** `.editorconfig:427` says Build Tasks has "no core-repo
   dependencies". Task 009's notes put the Nuru, Amuru, and Terminal pins out of scope because they
   serve the dev CLI. Task 019 later added Jaribu and Amuru to the tests. No source says whether the
   rule covers tests and tooling or only the shipped package and repo-wide analyzers. This is an
   evidence gap, not a forbidden edge. The rule would live in that `.editorconfig` comment or in an
   edge test. Owner: `ci-config`.

## Documentation compared last

- `AGENTS.md:5-8` matches R1, R2, R5, and R4.
- `readme.md:36-46` matches R7.
- `readme.md` does not describe the repository's internal structure, so there is nothing to compare
  with the diagram.
- Consumer-facing claims in `readme.md` are for the boundary reviewers to check.

Status: complete
