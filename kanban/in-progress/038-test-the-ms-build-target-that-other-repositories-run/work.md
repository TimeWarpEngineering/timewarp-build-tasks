## Goal (implementer restatement)

Test the MSBuild target that other repositories run
- Replace the text match in `tests/timewarp-build-tasks-tests/package.layout.cs` with a test that imports the packed props and runs the target. Correct that file's Design region
- Cover both attributes and the two off switches. Leave out `TWBT0001`, which needs an older SDK than CI installs
- Build, tests and audit pass
- The review measured about 4 seconds of extra test time. Task 019 asked to keep this suite fast, so say in `work.md` what it really adds.
- It follows task 037 because both use the same fixture and this test pins that task's output.

## Session

2026-12-26 · Implementing task 038 after task 037. Read T6 and RR-tests-01.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T17:18:01Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 66532ea4-d411-4e4d-bf1b-8a2845ff4d70, max-turns 80, artifacts verdict.json — 2026-12-25T17:19:33Z

## Results

The package test imports the packed props in a temporary Git repository and invokes GetAssemblyAttributes in one MSBuild process. It checks the exact hash and UTC committer date from the shared fixture and verifies that each off switch suppresses both attributes. The new case took 3.788 seconds including setup and cleanup on this machine, about 3.8 seconds of extra coverage compared with the former string checks. The archive layout case took 43 ms. TWBT0001 requires an older SDK and remains outside this test.

### Review

- Round 1, effort 1, roster `general`: 0 bugs, 0 suggestions, 0 nits. Disposition: `clean`.
- The goal restatement matches the task. No misread.
- Reviewed from the diff and the recorded results. The reviewer did not rerun the build, tests, or audit.
- Paths: `review/review-framework.md`, `review/round-1/merged.md` (written by the host).

### How to validate

- Smoke — Build the package and run the compiled test executable below with each class filter in sequence. The test files have no standalone JARIBU_MULTI guard. CI runs the full suite.
- Expect — The normal consumer gets exactly two AssemblyMetadataAttribute items with the fixture HEAD and 2020-01-02T03:04:05. TimeWarpEnableGitMetadata=false and DesignTimeBuild=true independently leave the item list empty.
- `./bin/dev build` passed with zero warnings and errors after switching to Amuru.Tools DotNet.MsBuild for AMURU0001.
- `package.layout.cs` — `tests/timewarp-build-tasks-tests/bin/Release/net11.0/timewarp-build-tasks-tests --filter-class Package_Layout --output Detailed` passed both cases in 4.084 seconds.
- `git-metadata-task.execute.cs` — `tests/timewarp-build-tasks-tests/bin/Release/net11.0/timewarp-build-tasks-tests --filter-class GitMetadataTask` passed five cases in 357 ms.
- `git-repository-fixture.cs` — Compiled helper exercised by both filtered runs.
- `ganda repo audit --fix` passed all 44 checks with zero warnings.

## Review

- Round 1: Done
