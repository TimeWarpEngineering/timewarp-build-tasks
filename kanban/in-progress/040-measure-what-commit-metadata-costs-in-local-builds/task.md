# Measure what commit metadata costs in local builds

## Description

This package puts the commit hash and date into every build. Each new commit changes them, so every project that uses the package compiles again, even when its code did not change. timewarp-ganda already limits this to publish, pack and CI. Nobody has measured what our other repositories lose.

## Checklist

- [x] Take two repositories of ours, one small and one large, for example timewarp-terminal and timewarp-architecture. Work in temporary clones, never in their own checkouts
- [x] In each, build once. Then time a build with no change, and a build after an empty commit. Repeat each at least three times and record all times in `work.md`
- [x] **If the empty commit adds 5 seconds or more in either repository:** put the rule in this package, so that local builds leave the metadata out and publish, pack and CI keep it
- [ ] **If it does not:** change nothing, and write the result down as the reason
- [x] If the rule is added: tests for a local build, a pack and a CI build, and the readme says what a local build contains

## Constraints

- Set each property only when it is empty. Test `CI` as well as `ContinuousIntegrationBuild`, because few of our repositories set the second one. Packages built in CI must keep their metadata.
- timewarp-state reads its hash from the `+<sha>` suffix, so local builds of its users would show no hash and no commit link. Say so in the release notes if the rule is added.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-25), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven decided on 2026-12-25 to measure first, and to put the rule in this package if the cost matters. The limit of 5 seconds was chosen when this card was written. It comes from finding RR-package-01 of the repository review in task 030: read "Escalated finding" in `repo-review/disposition.md` there.

## Resume note

2026-12-25

```text
Other walks keep this machine busy. Compare build times by alternating the two variants over several runs and compare medians, so that load does not decide the result. Record the load average beside the numbers.
```
