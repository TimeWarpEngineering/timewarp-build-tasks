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

## Results

The NuGet project link now opens the GitHub repository. The README directs contributors to issues, links the license badge to the Unlicense, and removes the dead documentation links. It shows package authors how to opt in to transitive metadata injection with `PrivateAssets="none"`. The project comment explains why both build folders ship. Package behavior is unchanged. These updates reach NuGet users with the next release.

### How to validate

- Smoke — Run `./bin/dev build` and inspect the resulting package in `artifacts/packages`. Expect the repository URL in the nuspec, the updated README, and both the task DLL and props in each build folder. Build passed with zero warnings and errors. A Python zipfile and XML check confirmed those contents, byte-identical README text and `developmentDependency=true`.
- Smoke — Follow each README link and image URL and the project URL with `curl -LsS`. Expect HTTP 200 after redirects. All 23 distinct URLs passed.
- No test files or executable code changed. No tests reference the README, PackageProjectUrl or DevelopmentDependency.
- `ganda repo audit --fix` passed all 43 checks with zero warnings.
