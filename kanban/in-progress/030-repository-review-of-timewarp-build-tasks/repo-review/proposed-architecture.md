# Proposed architecture

- Written by: claude-opus-5-6 / d5b723d8-8a8d-4a81-8455-753c54c0879d (2026-12-23)
- Task numbers refer to `recommendations.md`.

## Projects and packages

**No change proposed.** No accepted finding adds, removes, or reverses an edge, so the observed diagram in
`architecture.md` is also the proposed one. T12 moves two commands into TimeWarp.Nuru.DevCli, which the dev
CLI already references (E9).

The open question on RR-package-01 does not change an edge either, whichever owner Steven picks.

## CI workflow (proposed)

The one structural change is in `.github/workflows/workflow.yml` (RR-ci-config-02 and RR-ci-config-05, task
T4). Today a single `ci` job serves every trigger, holds the publish right, and builds the package again at
release time.

```mermaid
flowchart LR
  PR["pull request"] --> CI
  Push["push to master, except kanban-only"] --> CI
  Merge["manual run, mode=merge"] --> CI
  CI["ci job: build, test, upload<br/>contents: read"]
  CI -->|"push and mode=merge runs only"| Artifact["Packages-* artifact"]
  Rel["release published"] --> Release
  Manual["manual run, mode=release or probe"] --> Release
  Artifact -->|"same commit as the tag"| Release
  Release["release job: check, log in, publish<br/>contents: read, id-token: write, actions: read"]
  Release --> NuGet["NuGet.org"]
```

- Pull request runs also upload an artifact. The diagram leaves it out because the release job must never use
  it.
- A `mode=probe` run stops after the login. It downloads and publishes nothing.

## Checks for rules that hold today

`architecture.md` lists three intended rules that no machine check covers. They hold today, so they are not
tasks. The tests could enforce them if someone wants that:

| Rule | Possible check |
|------|----------------|
| R2. The task project does not reference TimeWarp.Amuru | A test on the project's references. It could reject every TimeWarp package, which would also enforce the RR-ci-config-07 wording |
| R3. The repo does not reference TimeWarp.SourceGenerators | The same kind of test, on the root props and package versions |
| R6. The package declares no dependencies | An assertion on the nuspec, in the test class that T6 edits |

Status: complete
