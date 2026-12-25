# Test the MSBuild target that other repositories run

## Description

The tests only look for text in the packed MSBuild files. Nothing proves that the target works when another repository runs it.

## Depends on

- 037

## Checklist

- [ ] Replace the text match in `tests/timewarp-build-tasks-tests/package.layout.cs` with a test that imports the packed props and runs the target. Correct that file's Design region
- [ ] Cover both attributes and the two off switches. Leave out `TWBT0001`, which needs an older SDK than CI installs
- [ ] Build, tests and audit pass

## Constraints

- The review measured about 4 seconds of extra test time. Task 019 asked to keep this suite fast, so say in `work.md` what it really adds.
- It follows task 037 because both use the same fixture and this test pins that task's output.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T6 of the repository review in task 030. Read `repo-review/recommendations.md` and the findings RR-tests-01 in `repo-review/disposition.md` there first: they hold the evidence and the exact fix. Tasks 031 to 036 changed this repository after the review, so check that each place still looks the same.
