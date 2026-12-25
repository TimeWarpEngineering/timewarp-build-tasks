# Correct two outdated audit overrides

## Description

An override in `.editorconfig` says this repository has no test project. It has one. The comment on another override does not say what the "no core-repo dependencies" rule covers.

## Depends on

- 033

## Checklist

- [x] Check that the Jaribu test runner accepts the coverage flags without another package. The review did not verify this. If it does not, record that and stop before the next step
- [x] Delete the outdated override and run `ganda repo audit --fix`, which adds coverage collection to the workflow
- [x] Reword the other comment: the package, and the analyzers applied to every project, take no core-repo package. The dev CLI and the tests may
- [ ] The audit and CI pass

It follows the workflow split because the audit fix edits the same file.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T8 of the repository review in timewarp-build-tasks task 030. Read `repo-review/recommendations.md` and the findings RR-ci-config-04 and RR-ci-config-07 in `repo-review/disposition.md` there first: they hold the evidence and the exact fix. The review looked at the code of 2026-12-23, so check that each place still looks the same.

## Resume note

2026-12-25

```text
Resolved: add Microsoft.Testing.Extensions.CodeCoverage to the test project only, with its version in Directory.Packages.props. Nine other repositories of the organization already list it, including timewarp-jaribu and timewarp-multiavatar. Follow timewarp-multiavatar, whose workflow already collects coverage. The published package must not gain a dependency. Confirm that the coverage flags work, then go on with the rest of the checklist.
```
