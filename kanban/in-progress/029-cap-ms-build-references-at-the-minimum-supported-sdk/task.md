# Cap MSBuild references at the minimum supported SDK

## Description

Package refresh task 028 parked because Microsoft.Build.Framework and Microsoft.Build.Utilities.Core 18.13.1 exceed the MSBuild 18.12.2 host in the minimum supported .NET SDK 11.0.100 (task 010). PrivateAssets controls package dependency flow but does not make a task DLL load in the older MSBuild host.

## Requirements

- Configure package-pin-currency.ceiling under [ganda.audit] in .editorconfig with exact entries Microsoft.Build.Framework=18.12.2 and Microsoft.Build.Utilities.Core=18.12.2. Explain the SDK constraint and cite task 029.
- Keep both central pins at 18.12.2 and verify the refresh selector excludes newer releases. Preserve ganda repo audit --fix changes. No discretionary version bump or release.
- Run repo audit and the applicable build gates. Record checks and outcomes in work.md.

## Checklist

- [ ] Add and verify the two exact ceilings.
- [ ] Run validation and record results.

## Session

- Created: 01a29ce8-2c45-7f13-b34a-5974f11b22ff (2026-12-23)

## Notes

[Additional context]
