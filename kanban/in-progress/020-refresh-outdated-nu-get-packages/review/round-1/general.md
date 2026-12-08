# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/020-refresh-outdated-nu-get-packages` vs merge-base `053ad1ab`. Product file: `Directory.Packages.props`. Checked against the original task and `## Goal (implementer restatement)`, plus `source/Directory.Build.props` `<Version>` and `tools/dev-cli/Directory.Build.props` package references.

## Summary

The change bumps the five dev-only TimeWarp pins to the versions the task names: Nuru and Nuru.DevCli `4.0.0-beta.21`, Amuru and Amuru.Tools `3.0.0-beta.12`, Terminal `2.0.0-beta.7`. The other central pins and the product `<Version>` `2.0.1-beta.2` are unchanged. Dev-cli references those packages without their own versions, so central package management is the only pin. The implementer recorded a clean self-install, `./bin/dev --help`, `./bin/dev build` (0 warnings, 0 errors), and `ganda nuget outdated` with zero outdated packages. No API edits were required, and the recorded results cover that. No issues.

## Issues

<!-- None. -->
