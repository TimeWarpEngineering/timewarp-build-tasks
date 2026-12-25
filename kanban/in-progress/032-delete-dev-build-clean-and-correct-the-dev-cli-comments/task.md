# Delete dev build --clean and correct the dev CLI comments

## Description

`dev build --clean` cleans Debug and then builds Release, so it cleans the wrong output. `dev clean` followed by `dev build` does the job. Two comments in the dev CLI also describe it wrongly.

## Checklist

- [x] Delete the option, `CleanAsync` and its call in `tools/dev-cli/endpoints/build-command.cs`
- [x] Correct the comments in `tools/dev-cli/dev.cs` and `global-usings.cs`, and copy the two telemetry lines from the ganda scaffold
- [x] `dev build`, `dev clean` and `dev --capabilities` work, and no document mentions the option

The matching change to the ganda scaffold is its own task. This one does not wait for it.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T2 of the repository review in timewarp-build-tasks task 030. Read `repo-review/recommendations.md` and the findings RR-dev-cli-01 and RR-dev-cli-03 in `repo-review/disposition.md` there first: they hold the evidence and the exact fix. The review looked at the code of 2026-12-23, so check that each place still looks the same.
