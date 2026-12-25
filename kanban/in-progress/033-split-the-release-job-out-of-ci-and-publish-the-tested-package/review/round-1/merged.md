# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: e998255e4546beb6cc1e8db76d656bc280030236..60f1c8dc3fa3f7d95f2c4700cb96290e3e735be2
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: tools/dev-cli/endpoints/workflow-command.cs:15

Opportunity. The Design region says "workflow.yml runs the push and release build and publish steps". This change made that false: the release job builds nothing and publishes the package from a tested push or mode=merge run. Trigger (produced): anyone reading this file's Design region, which the review policy treats as an intent source. Impact: it states the rebuild-on-release behavior that this task removed, so a later edit could restore it. Fix: replace the last sentence with, for example, "workflow.yml builds and tests pushes and mode=merge dispatches, and its release job publishes the package one of those runs uploaded." The open task 032 branch does not touch this file, so there is no conflict. Recurrence: no check fits; this is comment text in one file.

## Reviewer summary

Round 1 review of task 033 at 60f1c8d found no bugs and one open suggestion (M1). The release job is split out correctly. `ci` has only `contents: read`. `release` has `contents: read`, `actions: read` and `id-token: write`, as task 030's disposition asks. It builds nothing: it picks a successful push or dispatch run at the same SHA, skips pull request runs and expired artifacts, checks the tag against <Version>, and fails when no package exists.

I also read the pinned DevCli 4.0.0-beta.28 `dev release` source. It tags the green commit itself, not the kanban-only HEAD, so the new `paths-ignore` filter and the same-SHA artifact lookup work together.

I checked the two recorded runs on GitHub. Probe run 51806908474 passed the OIDC login and skipped download and publish. Merge run 51806934622 built, tested and uploaded Packages-215. I ran no build, test, audit or hook. The download step's results come from the implementer's record; I did not repeat them.

M1: the Design region in `tools/dev-cli/endpoints/workflow-command.cs` still says `workflow.yml` runs a release build, which this change made false. It needs a one-sentence comment fix.

Remaining risk: the real publish path (download, login, push in one run) is proven only by the first real release, which the task leaves to Steven. I added a Review section to `work.md`, with the disposition pending the M1 fix.

## Reviewer detail

fix pass needed for open findings M1
