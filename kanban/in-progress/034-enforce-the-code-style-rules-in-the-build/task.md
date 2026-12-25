# Enforce the code style rules in the build

## Description

The build does not enforce the style rules in `.editorconfig`, because `EnforceCodeStyleInBuild` is off by default and nothing sets it.

## Checklist

- [x] Set `EnforceCodeStyleInBuild` to `true` in the root `Directory.Build.props`
- [x] Fix what the build then reports. The number is unknown until the first build. Do not hide a rule to make the build pass
- [x] Decide whether to add Roslynator, and record the choice and reason in `work.md`. Without it the `RCS` lines in `.editorconfig` do nothing. The settings cleanup task needs this answer
- [ ] Build, tests and audit pass

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T7 of the repository review in timewarp-build-tasks task 030. Read `repo-review/recommendations.md` and the findings RR-ci-config-03 in `repo-review/disposition.md` there first: they hold the evidence and the exact fix. The review looked at the code of 2026-12-23, so check that each place still looks the same.
