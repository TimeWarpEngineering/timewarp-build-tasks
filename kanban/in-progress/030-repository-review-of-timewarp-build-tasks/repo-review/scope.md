# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-build-tasks
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-build-tasks/master (branch master)
- Host task: 030 (kanban/to-do/030-repository-review-of-timewarp-build-tasks)

## Snapshot identity

- Reviewed revision: a72f06ca613f3a427ab4b4f67573fdeed04d0057
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/030-repository-review-of-timewarp-build-tasks
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-build-tasks/task-030-repository-review-of-timewarp-build-tasks at 395fc218f57a269b54fa1c29ec625abe28ec3baa

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## Boundaries

46 tracked files outside `kanban/`, each in exactly one boundary. Paths are relative to the source
checkout. Review them in this order (highest risk first), one unit each.

| Order | Slug | Paths | Files | Why this order |
|-------|------|-------|-------|----------------|
| 1 | `package` | `source/**` | 4 | The shipped product. Its props and task run inside every consumer's build |
| 2 | `ci-config` | `.github/`, `.githooks/`, `.editorconfig`, `.gitignore`, `.vscode/`, `.tools/timewarp/ganda/`, root `Directory.Build.props`, `Directory.Packages.props`, `msbuild/`, `global.json`, `BannedSymbols.txt`, `timewarp-build-tasks.slnx`, `assets/`, `documentation/`, `skills/`, `readme.md`, `AGENTS.md`, `glossary.md`, `license` | 27 | Builds, tests, and publishes the package; holds the version pins and all documentation |
| 3 | `tests` | `tests/**` | 6 | The only executable proof of the package's behavior and layout |
| 4 | `dev-cli` | `tools/dev-cli/**`, `.tools/timewarp/dev-cli/dev.jsonc`, `.envrc` | 9 | Developer and pull request pipeline tool; not shipped |

Neighbours a reviewer may read: any file above, and the restored sibling packages under
`~/.nuget/packages` (read only) when a finding depends on what they contain.

Excluded: `kanban/**` is task history, not reviewed code. Read it only as an intent source, through
`ganda why <path>[:line]`.

## Budgets

The limits are in `state.md`. The plan uses 4 of 6 boundary reviews. The largest boundary has 27
files against a limit of 40, so no boundary needs sampling. The two spare reviews can give
`package` a second reviewer on another model.

## Notes for units

- The source checkout's `HEAD` is a later commit than the reviewed revision. The only path that
  differs is the host `task.md`, inside the excluded host folder, so the reviewed code is unchanged.
- The source checkout has no `artifacts/` and no `obj/`. No build, restore, or test was run.

Status: complete
