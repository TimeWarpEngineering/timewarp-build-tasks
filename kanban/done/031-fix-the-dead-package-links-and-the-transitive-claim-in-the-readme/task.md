# Fix the dead package links and the transitive claim in the readme

## Description

The package's project URL and three readme links return 404. The readme also says the package reaches transitive consumers, which `DevelopmentDependency` prevents by default.

## Checklist

- [x] Point `PackageProjectUrl` in `source/Directory.Build.props` at the GitHub repository
- [x] In `readme.md`, delete the Documentation section and the dead sentence, send the support link to issues, and correct the license badge
- [x] Say in `readme.md` that transitive use is opt-in, show the `PrivateAssets="none"` line, and record the reason in `timewarp-build-tasks.csproj`
- [x] Every link in the readme and the project URL opens

Users see the change after the next release. This task does not cut one.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T1 of the repository review in timewarp-build-tasks task 030. Read `repo-review/recommendations.md` and the findings RR-ci-config-01 and RR-package-05 in `repo-review/disposition.md` there first: they hold the evidence and the exact fix. The review looked at the code of 2026-12-23, so check that each place still looks the same.
