## Goal (implementer restatement)

Delete dev build --clean and correct the dev CLI comments
- Delete the option, `CleanAsync` and its call in `tools/dev-cli/endpoints/build-command.cs`
- Correct the comments in `tools/dev-cli/dev.cs` and `global-usings.cs`, and copy the two telemetry lines from the ganda scaffold
- `dev build`, `dev clean` and `dev --capabilities` work, and no document mentions the option

## Session

2026-12-25 — Checked task 030 recommendation T2 and findings RR-dev-cli-01 and RR-dev-cli-03 against the current CLI and Ganda scaffold.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-25T15:25:51Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session ec6fd51a-cc04-4d80-bcf6-78e446c23a41, max-turns 80, artifacts verdict.json — 2026-12-25T15:26:45Z

## Results

Removed the build command’s clean option because it cleaned Debug output before building Release. Use `dev clean` followed by `dev build` for a clean Release build. Updated the shared endpoint and Mediator comments and copied the scaffold’s telemetry explanation.

### How to validate

- Smoke — Run `dotnet run --file tools/dev-cli/dev.cs -- self-install`, then `./bin/dev clean` and `./bin/dev build`. Expect the CLI to survive cleanup and both projects to build in Release. Passed with zero warnings and zero errors.
- Smoke — Run `./bin/dev --capabilities`. Expect a separate clean endpoint and only `--quiet` / `-q` on build. Verified in the JSON output.
- `git grep BuildCommand -- tests` found no covering test file. No tests changed.
- `git grep -e '--clean' -- . ':!kanban'` found no references in active documentation or code. Historical task records retain the original option name.
- `ganda repo audit --fix` passed all 43 checks with zero failures and zero warnings.

### Review

- Round 1, effort 1, roster: general. Findings: 0 bug, 0 suggestion, 0 nit; 0 open.
- Disposition: clean. Files: `review/review-framework.md`, `review/round-1/merged.md`.

## Review

- Round 1: Done
