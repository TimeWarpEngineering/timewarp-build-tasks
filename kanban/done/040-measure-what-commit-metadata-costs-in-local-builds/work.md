## Session

- Implementation: task 040, 2026-12-26
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T18:09:36Z
- Review oracle: round 1, axis `general`, reviewer (claude, model claude-opus-5-6), 2026-12-26
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f95968dd-609b-4bba-b68e-d724f0ce1afa, max-turns 80, artifacts verdict.json — 2026-12-25T18:11:39Z

## Goal (implementer restatement)

Measure what commit metadata costs in local builds
- Take two repositories of ours, one small and one large, for example timewarp-terminal and timewarp-architecture. Work in temporary clones, never in their own checkouts
- In each, build once. Then time a build with no change, and a build after an empty commit. Repeat each at least three times and record all times in `work.md`
- **If the empty commit adds 5 seconds or more in either repository:** put the rule in this package, so that local builds leave the metadata out and publish, pack and CI keep it
- **If it does not:** change nothing, and write the result down as the reason
- If the rule is added: tests for a local build, a pack and a CI build, and the readme says what a local build contains
- Set each property only when it is empty. Test `CI` as well as `ContinuousIntegrationBuild`, because few of our repositories set the second one. Packages built in CI must keep their metadata.
- timewarp-state reads its hash from the `+<sha>` suffix, so local builds of its users would show no hash and no commit link. Say so in the release notes if the rule is added.
Other walks keep this machine busy. Compare build times by alternating the two variants over several runs and compare medians, so that load does not decide the result. Record the load average beside the numbers.

## Measurements

Temporary clones of timewarp-terminal (5af21a3601e426a9bbbf157545b36d3f5f9b29b5, 2 solution projects) and timewarp-architecture (f76ad31d5e3f436bbd5a0947d4c1a87c20157d3d, 55 solution projects) both used TimeWarp.Build.Tasks 2.0.1-beta.4 and SDK 11.0.101. Install each clone's CLI first. On the same 24-CPU host run one repository at a time. Time the complete `./bin/dev build` with a monotonic clock, including restore and repository checks. After one warm-up, alternate unchanged and empty-commit builds three times, running `git commit --allow-empty -m measure` before each empty-commit timer. All builds succeeded. Load averages are the 1, 5 and 15 minute values at start.

| Repository | Run | Build | Seconds | Load averages |
|---|---:|---|---:|---|
| terminal | 0 | warm | 11.779 | 47.18 / 48.12 / 39.82 |
| terminal | 1 | unchanged | 13.023 | 48.22 / 48.30 / 39.97 |
| terminal | 2 | empty | 13.560 | 50.83 / 48.86 / 40.29 |
| terminal | 3 | unchanged | 10.615 | 49.45 / 48.62 / 40.30 |
| terminal | 4 | empty | 16.065 | 47.30 / 48.19 / 40.25 |
| terminal | 5 | unchanged | 10.250 | 47.27 / 48.19 / 40.42 |
| terminal | 6 | empty | 14.231 | 43.72 / 47.40 / 40.24 |
| architecture | 0 | warm | 336.679 | 49.30 / 48.48 / 40.72 |
| architecture | 1 | unchanged | 89.077 | 51.10 / 51.68 / 44.98 |
| architecture | 2 | empty | 438.021 | 36.58 / 47.12 / 44.01 |
| architecture | 3 | unchanged | 87.948 | 40.92 / 53.51 / 49.41 |
| architecture | 4 | empty | 492.812 | 33.52 / 48.47 / 48.04 |
| architecture | 5 | unchanged | 254.931 | 58.65 / 60.54 / 54.38 |
| architecture | 6 | empty | 351.984 | 86.93 / 79.47 / 64.08 |

Excluding warm-ups, Terminal rose from 10.615 s to 14.231 s (+3.616 s) and Architecture from 89.077 s to 438.021 s (+348.944 s), comparing medians. Architecture crosses the 5 s threshold. Even its fastest empty-commit build exceeded its slowest unchanged build by 97.053 s. Generated assembly info contained the new commit hash in both clones. These end-to-end differences under variable shared load do not predict exact savings after the change. The below-threshold checklist branch does not apply.

## Results

An empty commit added 348.944 seconds to the median Architecture build and 3.616 seconds to Terminal. Because Architecture exceeded the five-second threshold, local builds now omit commit attributes, the SDK revision suffix and Source Link by default. Publish, pack and either CI flag retain metadata. Explicit settings still win. The readme and package release notes explain why local timewarp-state users lose the hash and commit link.

### How to validate

- Smoke: install the newly packed package into a .NET 11 project in a Git repository. Compare generated AssemblyInfo after a local build, pack, publish and builds with each CI flag separately.
- Expect: the local version has no revision suffix or CommitHash and CommitDate attributes. Each shipping case contains the current hash, date and version suffix. A local opt-in restores metadata.
- `./bin/dev build` passed with zero warnings and errors.
- `tests/timewarp-build-tasks-tests/package.layout.cs` has no standalone runfile guard. CI runs it in the suite. The compiled test executable `tests/timewarp-build-tasks-tests/bin/Release/net11.0/timewarp-build-tasks-tests --filter-class Package_Layout_Given_` passed both tests after fixing an invalid XML comment in the props.
- SDK consumer smoke passed with the local 2.0.1-beta.5 package. `dotnet msbuild -restore -p:Configuration=Release` produced version 1.0.0 with neither attribute. `dotnet pack --no-restore`, `dotnet publish --no-restore` and Release MSBuild with `-p:CI=true` or `-p:ContinuousIntegrationBuild=true` each produced both attributes and 1.0.0 plus the exact HEAD suffix.
- `ganda repo audit --fix` passed all 44 checks with zero warnings.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed d5550e0874b4f0105b0f074560552dc9673d9a7c. Findings: 0 bug, 0 suggestion, 0 nit. Disposition: `clean`.
- The goal restatement matches the task. No misread.
- One targeted check of the skipped-compile claim, which the record above did not cover: a throwaway one-class project with the packed 2.0.1-beta.5 was built, given an empty commit and built again. MSBuild skipped `CoreCompile`, the assembly timestamp did not change, and no Source Link file was written.
- Trail: `review/review-framework.md` and `review/round-1/` (written by the host).

## Review

- Round 1: Done
