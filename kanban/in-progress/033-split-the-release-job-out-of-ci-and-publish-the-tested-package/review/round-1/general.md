# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: e998255e4546beb6cc1e8db76d656bc280030236..60f1c8dc3fa3f7d95f2c4700cb96290e3e735be2
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: tools/dev-cli/endpoints/workflow-command.cs:15

Opportunity. The Design region says "workflow.yml runs the push and release build and publish steps". This change made that false: the release job builds nothing and publishes the package from a tested push or mode=merge run. Trigger (produced): anyone reading this file's Design region, which the review policy treats as an intent source. Impact: it states the rebuild-on-release behavior that this task removed, so a later edit could restore it. Fix: replace the last sentence with, for example, "workflow.yml builds and tests pushes and mode=merge dispatches, and its release job publishes the package one of those runs uploaded." The open task 032 branch does not touch this file, so there is no conflict. Recurrence: no check fits; this is comment text in one file.

## Reviewer notes

Reviewed the workflow diff against the task, the implementer restatement, and the RR-ci-config-02, RR-ci-config-05, RR-ci-config-08 and RR-x-01 rows in task 030's disposition. The restatement matches the task, so there is no misread.

Permissions: `ci` has `contents: read` only, so pull request runs cannot get an OIDC token. `release` has the three permissions the disposition lists.

Job conditions: pull request, push and mode=merge go to `ci`. Release events, mode=release and mode=probe go to `release`. The confirm check still runs first. `inputs.mode != 'probe'` is true on a release event, so download and publish run there.

Artifact choice: the step filters by head SHA, success status and event, skips runs with no live artifact (such as probes), requires the exact versioned nupkg, and throws when nothing matches. Native command failures stop the step.

Consumer check: the pinned DevCli 4.0.0-beta.28 release guard tags the newest green commit behind kanban-only commits, so the tag's SHA is one that has a run. The `Packages-<run number>` name it looks for is kept.

Action versions: checkout v7, setup-dotnet v6 and upload-artifact v7 match the current major releases.

Recorded gates: the build, audit, probe run and merge run cover the change. I confirmed both runs and the uploaded artifact on GitHub.

Conclusion: the workflow is correct. The one open item is a Design region sentence this change made stale (M1).
