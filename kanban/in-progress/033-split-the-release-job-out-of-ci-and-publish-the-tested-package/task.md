# Split the release job out of CI and publish the tested package

## Description

One CI job serves pull requests and releases, so a pull request run also gets `id-token: write`, the permission used to publish. A release also builds the package again instead of publishing the one that CI tested.

## Checklist

- [x] Give the release its own job, with the permissions per job that `disposition.md` lists
- [x] Publish the package from the successful `push` or `mode=merge` run of the same commit, by the artifact rule in `disposition.md`. Fail when there is none
- [x] Add `paths-ignore: ['kanban/**']` to `push` only, not an allowlist. Leave `pull_request` without a filter: the one-workflow CI standard (ganda 655) needs every pull request to report a check
- [x] Replace the wrong reason in the comment on fetching history, and update the three action versions
- [x] A pull request run has no `id-token` permission
- [x] A `mode=probe` run passes

The first real release is the full proof. Do not cut one for this task: that needs Steven's request.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T4 of the repository review in timewarp-build-tasks task 030. Read `repo-review/recommendations.md` and the findings RR-ci-config-02, RR-ci-config-05, RR-ci-config-08 and RR-x-01 in `repo-review/disposition.md` there first: they hold the evidence and the exact fix. The review looked at the code of 2026-12-23, so check that each place still looks the same.
