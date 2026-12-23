## Goal (implementer restatement)

Cap MSBuild references at the minimum supported SDK
- Configure package-pin-currency.ceiling under [ganda.audit] in .editorconfig with exact entries Microsoft.Build.Framework=18.12.2 and Microsoft.Build.Utilities.Core=18.12.2. Explain the SDK constraint and cite task 029.
- Keep both central pins at 18.12.2 and verify the refresh selector excludes newer releases. Preserve ganda repo audit --fix changes. No discretionary version bump or release.
- Run repo audit and the applicable build gates. Record checks and outcomes in work.md.
- Add and verify the two exact ceilings.
- Run validation and record results.

## Session

- Implementation by Codex on 2026-12-23 in the task 029 worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-23T00:58:17Z

## Results

Package refresh now caps Microsoft.Build.Framework and Microsoft.Build.Utilities.Core at 18.12.2 so the task can load in the MSBuild host shipped with .NET SDK 11.0.100. Both central pins remain unchanged.

### How to validate

- Smoke — Run `ganda nuget outdated --package 'Microsoft.Build.*' --dry-run`.
- Expect — Both packages select 18.12.2 and defer incompatible 18.13.1. Confirmed for each package.
- `./bin/dev build` passed with zero warnings and zero errors.
- No production code or test files changed. The selector dry run covers this configuration change.
- `ganda repo audit --fix --verbose` passed with 42 checks passed, 5 skipped, zero failures and zero warnings. No files changed.
