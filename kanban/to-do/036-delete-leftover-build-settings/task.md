# Delete leftover build settings

## Description

Several build settings have no effect or repeat a value that is already set.

## Depends on

- 034

## Blocker

The dev CLI part waits for timewarp-ganda task 932, which fixes the scaffold those lines came from.

## Checklist

- [ ] Delete the "Source Link Configuration" group and what goes with it, as listed under RR-package-07
- [ ] Switch the two `LocalNuGetFeed` readers to `PackagesDirectory`, then delete the duplicated names in the root `Directory.Build.props`
- [ ] Delete the dev CLI lines listed under RR-dev-cli-04. Keep `GenerateDocumentationFile`, `IDE0065` and the `IL` codes. Keep the `RCS` codes if Roslynator was added
- [ ] Delete `TestingPlatformDotnetTestSupport`
- [ ] Remove `CS7035`, `NU1503` and the ten `CA` codes only if a build without them passes
- [ ] Build and tests pass, and the `repository` element of the nuspec is the same before and after

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T10 of the repository review in timewarp-build-tasks task 030. Read `repo-review/recommendations.md` and the findings RR-package-07, RR-ci-config-06, RR-dev-cli-04 and RR-tests-04 in `repo-review/disposition.md` there first: they hold the evidence and the exact fix. The review looked at the code of 2026-12-23, so check that each place still looks the same.
