# Leave the commit hash empty when git fails and tidy the git metadata task

## Description

When a build cannot read the git commit, `CommitHash` becomes `"unknown"`, which can pass for a real hash. `CommitDate` is already left empty in that case. The same task also starts git more often than it needs to, and gives a warning without a code.

## Checklist

Work in this order, because the later steps edit what the earlier ones leave:

- [ ] Read both values with one `git log` call and delete the parse-failure branch (RR-package-06)
- [ ] Leave `CommitHash` empty when git fails (RR-package-02). Update the documentation that names `unknown`
- [ ] Give the remaining warning a `TWBT` code and put git's error on one line (RR-package-03)
- [ ] End `CommitDate` with `Z` (RR-package-04), only if a timewarp-state release with its task 187 is out. Until then, its version dialog would show local time. If it is not out, leave this step out and file it as its own task
- [ ] Remove the inherited git variables before starting git (RR-x-02)
- [ ] In the tests, assert that no error is logged and use fixture dates that differ (RR-tests-02). Clear the git variables in `SetupOnce` (RR-tests-03). The RR-x-02 test sets `GIT_DIR` after that cleanup
- [ ] Build, tests and audit pass

## Constraints

- Steven, 2026-12-25: leave the hash empty. This replaces the rule from task 021 (2026-12-09) to keep `"unknown"`. The review found no code of ours that needs a value there, and timewarp-source-generators treats `"unknown"` as an error. Do not change that check here.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven approved filing this on 2026-12-25. It is recommendation T5 of the repository review in task 030. Read `repo-review/recommendations.md` and the findings RR-package-02, RR-package-03, RR-package-04, RR-package-06, RR-tests-02, RR-tests-03 and RR-x-02 in `repo-review/disposition.md` there first: they hold the evidence and the exact fix. Tasks 031 to 036 changed this repository after the review, so check that each place still looks the same.
