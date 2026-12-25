# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 62ef0493aac90a95eed59b1f634d8c4f463fd1ba..d5550e0874b4f0105b0f074560552dc9673d9a7c
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

No findings.

## Reviewer summary

Round 1 review of task 040 is clean, with no findings. The package props now turn off CommitHash/CommitDate, the +sha version suffix and Source Link for local builds, each only when the property is empty. Publish, pack, CI=true and ContinuousIntegrationBuild=true keep them. The recorded medians support adding the rule: an empty commit added 348.944 s in timewarp-architecture and 3.616 s in timewarp-terminal, against a 5 s threshold. I recomputed both from the table.

I ran one targeted check, because the record showed the attributes were gone but not that compilation is actually skipped after a commit. In a throwaway one-class project using the packed 2.0.1-beta.5, I built, made an empty commit and built again. MSBuild skipped CoreCompile, the assembly timestamp did not change, and no Source Link file was written. I did not run the full build, tests or audit; the implementer recorded the build, both package layout tests, the SDK consumer smoke and the audit as passing.

The review disposition is in work.md under Results, unstaged for the host. Follow-up to expect: once other repositories take this version, their local builds show no commit hash, date or link unless they opt back in. This is documented in the readme and release notes.
