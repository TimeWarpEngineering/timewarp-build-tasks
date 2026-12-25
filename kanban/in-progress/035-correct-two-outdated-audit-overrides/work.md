## Session

2026-12-25, task 035, implementer-codex.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-25T15:41:20Z

## Goal (implementer restatement)

Correct two outdated audit overrides
- Check that the Jaribu test runner accepts the coverage flags without another package. The review did not verify this. If it does not, record that and stop before the next step
- Delete the outdated override and run `ganda repo audit --fix`, which adds coverage collection to the workflow
- Reword the other comment: the package, and the analyzers applied to every project, take no core-repo package. The dev CLI and the tests may
- The audit and CI pass

## Notes

Task 030 recommendation T8 and findings RR-ci-config-04 and RR-ci-config-07 still match the two overrides. The workflow uses the Microsoft.Testing.Platform runner selected by global.json.

## Results

The Jaribu test project rejects both coverage options with its current dependencies. The runner asks for `Microsoft.Testing.Extensions.CodeCoverage`. The first checklist item requires stopping here, so both overrides and the workflow remain unchanged. The audit and CI are pending.

### How to validate

- Smoke — `./bin/dev build` passed with zero warnings and zero errors.
- Smoke — `dotnet test --configuration Release --no-build --coverage --coverage-output-format cobertura --list-tests` exited 5 before discovery. No tests ran.
- Expect — The runner reports unknown options for both flags and names the missing extension. Once the extension is available, repeat the probe and confirm discovery succeeds before changing the overrides.

## Blocked

2026-12-25: Add Microsoft.Testing.Extensions.CodeCoverage to the test project and confirm the coverage flags work before resuming task 035.
