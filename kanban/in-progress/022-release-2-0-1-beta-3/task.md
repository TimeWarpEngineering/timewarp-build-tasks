# Release 2.0.1-beta.3

## Description

Ship the git-metadata behavior that is on master and is not in the published package. `v2.0.1-beta.2` is already the GitHub release and the NuGet package (2026-11-28). Master has since gained task 019 (git runs in the project directory, invariant commit dates, design-time builds skipped) and task 021 (a failed git read leaves `CommitDate` empty instead of writing the build time). `<Version>` is still `2.0.1-beta.2`, so those bits cannot be tagged.

This task is the version bump only. The tag and the NuGet push happen from a clean synced master after this merges and the master `CI/CD` run is green.

## Requirements

- In `source/Directory.Build.props`, change `<Version>` from `2.0.1-beta.2` to `2.0.1-beta.3`. That is the only product edit.
- Do not change `Directory.Packages.props`. The `TimeWarp.Build.Tasks` pin stays `2.0.1-beta.2` until the package is on the feed. A later consume task bumps it.
- Do not tag, do not run `dev release`, and do not dispatch the release workflow.
- `./bin/dev build` passes and packs `TimeWarp.Build.Tasks.2.0.1-beta.3.nupkg`.

## Checklist

- [ ] Bump `<Version>` to `2.0.1-beta.3`
- [ ] Leave the central `TimeWarp.Build.Tasks` pin at `2.0.1-beta.2`
- [ ] `./bin/dev build` packs `2.0.1-beta.3`
- [ ] No tag and no `dev release` from this branch

## Session

- Created: 46361d7d-1263-47fc-933d-4588984a891a (2026-12-09)

## Notes

Steven 2026-12-09: "do a release" after PR #22 merged. Next prerelease on the `2.0.1-beta.N` line is `2.0.1-beta.3`. Not a stable `2.0.2`.
