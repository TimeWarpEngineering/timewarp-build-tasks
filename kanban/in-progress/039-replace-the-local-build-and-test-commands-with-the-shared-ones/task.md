# Replace the local build and test commands with the shared ones

## Description

`dev build` and `dev test` are local copies of commands that many of our repositories share. Use the shared ones from TimeWarp.Nuru.DevCli, as the first repository to do so.

## Depends on

- TimeWarpEngineering/timewarp-nuru#645

## Blocker

The Nuru change must also be in a released TimeWarp.Nuru.DevCli package.

## Checklist

- [ ] Update TimeWarp.Nuru.DevCli to the release that has the shared commands
- [ ] Delete `build-command.cs` and `test-command.cs` from `tools/dev-cli/endpoints/`, and what only they used
- [ ] `dev build` and `dev test` work, and one test class can be run alone
- [ ] CI still builds, tests and collects coverage
- [ ] Record in `work.md` what the next repository needs to know to switch

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T12 of the repository review in task 030, finding RR-dev-cli-02.

## Resume note

2026-12-26

```text
The blocker is gone: TimeWarp.Nuru and TimeWarp.Nuru.DevCli 4.0.0-beta.31 are on nuget.org (released 2026-12-26) and contain task 644 (TRACEPARENT) and task 645 (shared build and test commands). Update to that version as part of this task.
```
