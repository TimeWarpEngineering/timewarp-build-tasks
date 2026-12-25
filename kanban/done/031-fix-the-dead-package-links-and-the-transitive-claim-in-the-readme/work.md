## Goal (implementer restatement)

Fix the dead package links and the transitive claim in the readme
- Point `PackageProjectUrl` in `source/Directory.Build.props` at the GitHub repository
- In `readme.md`, delete the Documentation section and the dead sentence, send the support link to issues, and correct the license badge
- Say in `readme.md` that transitive use is opt-in, show the `PrivateAssets="none"` line, and record the reason in `timewarp-build-tasks.csproj`
- Every link in the readme and the project URL opens
Users see the change after the next release. This task does not cut one.

## Session

- 2026-12-25 — Implement task 031 from task 030 recommendation T1.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T15:25:08Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session b9d9cd0f-c907-4b41-a6cc-de08067afaae, max-turns 80, artifacts verdict.json, disposition.md — 2026-12-25T15:27:25Z

## Results

The NuGet project link now opens the GitHub repository. The README directs contributors to issues, links the license badge to the Unlicense, and removes the dead documentation links. It shows package authors how to opt in to transitive metadata injection with `PrivateAssets="none"`. The project comment explains why both build folders ship. Package behavior is unchanged. These updates reach NuGet users with the next release.

### How to validate

- Smoke — Run `./bin/dev build` and inspect the resulting package in `artifacts/packages`. Expect the repository URL in the nuspec, the updated README, and both the task DLL and props in each build folder. Build passed with zero warnings and errors. A Python zipfile and XML check confirmed those contents, byte-identical README text and `developmentDependency=true`.
- Smoke — Follow each README link and image URL and the project URL with `curl -LsS`. Expect HTTP 200 after redirects. All 23 distinct URLs passed.
- No test files or executable code changed. No tests reference the README, PackageProjectUrl or DevelopmentDependency.
- `ganda repo audit --fix` passed all 43 checks with zero warnings.

### Review disposition

- Round 1, effort 1, roster `general` (claude-opus-5-6). Reviewed commit `b1a1be0`.
- Disposition: `accepted-exceptions`. Open 0, fixed 0, wontfix 1 (M1, nit).
- M1: `readme.md` and the project comment say `DevelopmentDependency` keeps the task private by default. That holds for `dotnet add package`, which writes `PrivateAssets="all"`. A hand-written reference with no `PrivateAssets` still reaches consumers. Constructed trigger: all 29 references found in org `master` checkouts set `PrivateAssets="all"`, so it does not block.
- The reviewer tested the documented opt-in with the published 2.0.0 package: a consumer of a library packed with `PrivateAssets="none"` received the `CommitHash` and `CommitDate` attributes.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Review

- Round 1: Done
