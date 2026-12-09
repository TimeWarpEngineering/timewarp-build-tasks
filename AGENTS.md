# AGENTS.md

Repo invariants that are not obvious from the code:

- `Microsoft.Build.Framework` and `Microsoft.Build.Utilities.Core` stay pinned to 18.12.2, the MSBuild in .NET SDK 11.0.100 (the minimum supported SDK). A task built against a newer MSBuild fails to load. Do not bump them with other packages.
- `git-metadata-task.cs` uses `ProcessStartInfo` (banned repo-wide, `RS0030`) on purpose. TimeWarp builds consume this package, so depending on TimeWarp.Amuru here could create a circular dependency.
- `source/timewarp-build-tasks/build/timewarp-build-tasks.props` is kebab-case on disk but packs as `build/TimeWarp.Build.Tasks.props` and `buildTransitive/TimeWarp.Build.Tasks.props`. NuGet only auto-imports `<PackageId>.props`.
- The root `Directory.Build.props` references the published `TimeWarp.Build.Tasks` package in every project; the task project removes that reference to avoid a restore cycle.
