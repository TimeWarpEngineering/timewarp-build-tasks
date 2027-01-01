[![Stars](https://img.shields.io/github/stars/TimeWarpEngineering/timewarp-build-tasks?logo=github)](https://github.com/TimeWarpEngineering/timewarp-build-tasks)
[![Forks](https://img.shields.io/github/forks/TimeWarpEngineering/timewarp-build-tasks)](https://github.com/TimeWarpEngineering/timewarp-build-tasks)
[![License](https://img.shields.io/github/license/TimeWarpEngineering/timewarp-build-tasks.svg?style=flat-square&logo=github)](https://unlicense.org)
[![Issues Open](https://img.shields.io/github/issues/TimeWarpEngineering/timewarp-build-tasks.svg?logo=github)](https://github.com/TimeWarpEngineering/timewarp-build-tasks/issues)

[![nuget](https://img.shields.io/nuget/v/TimeWarp.Build.Tasks?logo=nuget)](https://www.nuget.org/packages/TimeWarp.Build.Tasks/)
[![nuget](https://img.shields.io/nuget/dt/TimeWarp.Build.Tasks?logo=nuget)](https://www.nuget.org/packages/TimeWarp.Build.Tasks/)

[![Twitter](https://img.shields.io/twitter/url?style=social&url=https%3A%2F%2Fgithub.com%2FTimeWarpEngineering%2Ftimewarp-build-tasks)](https://twitter.com/intent/tweet?url=https://github.com/TimeWarpEngineering/timewarp-build-tasks)
[![Dotnet](https://img.shields.io/badge/dotnet-11.0-blue)](https://dotnet.microsoft.com)

[![Discord](https://img.shields.io/discord/715274085940199487?logo=discord)](https://discord.gg/7F4bS2T)
[![Twitter](https://img.shields.io/twitter/follow/StevenTCramer.svg)](https://twitter.com/intent/follow?screen_name=StevenTCramer)
[![Twitter](https://img.shields.io/twitter/follow/TheFreezeTeam1.svg)](https://twitter.com/intent/follow?screen_name=TheFreezeTeam1)

<img src="https://raw.githubusercontent.com/TimeWarpEngineering/timewarpengineering.github.io/refs/heads/master/images/LogoNoMarginNoShadow.svg" alt="logo" height="120" style="float: right" />

# TimeWarp.Build.Tasks

**TimeWarp.Build.Tasks** is an MSBuild tasks library that provides build-time automation for .NET projects. The library automatically injects git metadata (commit hash and timestamp) into your assemblies during publish, pack and CI builds, enabling better traceability and versioning in production deployments.

This build-time dependency integrates seamlessly into your build pipeline without adding runtime overhead, making it ideal for CI/CD workflows and production builds where tracking exact source versions is critical.

## Give a Star! :star:

If you find this project useful, please give it a star. Thanks!

## Features

- **Automatic Git Metadata Injection** - Embeds the commit hash and timestamp on publish, pack and CI
- **Build-Time Only** - No runtime dependencies or performance impact
- **Transitive use is opt-in** - Package authors can enable metadata injection for their consumers.
- **Configurable** - Can be disabled per-project with `TimeWarpEnableGitMetadata=false`
- **Fallback Handling** - Gracefully handles non-git repositories without breaking builds

## Requirements

From **2.0.0** the task assembly targets `net11.0` only:

- **.NET 11 SDK or later**, building with the `dotnet` CLI (`dotnet build`, `dotnet pack`, ...).
- **Not supported:** Visual Studio and `MSBuild.exe` (.NET Framework MSBuild), and older .NET SDKs.
  When metadata injection is enabled, the package stops the build with error `TWBT0001` that names this requirement.
  Use **TimeWarp.Build.Tasks 1.x** if you still build with them, or set
  `TimeWarpEnableGitMetadata=false` for those builds.

The consuming project may target any framework; the requirement is on the MSBuild that runs the build.

## Installation

```console
dotnet add package TimeWarp.Build.Tasks
```

Check out the latest NuGet packages on the [TimeWarp Enterprises NuGet page](https://www.nuget.org/profiles/TimeWarp.Enterprises).

* [TimeWarp.Build.Tasks](https://www.nuget.org/packages/TimeWarp.Build.Tasks/) [![nuget](https://img.shields.io/nuget/v/TimeWarp.Build.Tasks?logo=nuget)](https://www.nuget.org/packages/TimeWarp.Build.Tasks/)

### Opting in to transitive use

By default, `DevelopmentDependency` keeps the task private to the project that references it.
To run the task in projects that consume your NuGet package, set `PrivateAssets="none"`
on your existing reference, keeping the version you installed:

```xml
<PackageReference Include="TimeWarp.Build.Tasks" Version="2.0.0" PrivateAssets="none" />
```

## Usage

A local `dotnet build` omits the `CommitHash` and `CommitDate` assembly attributes,
the SDK's `+<sha>` informational version suffix and the Source Link map by default.
This lets unchanged projects skip compilation after a commit. Without the suffix,
timewarp-state shows no hash or commit link.

`dotnet publish`, `dotnet pack` and builds with `CI=true` or
`ContinuousIntegrationBuild=true` keep metadata by default. A command with
`--no-build` reuses the existing assembly, so build with a CI flag first if you
need metadata in that artifact. Packages generated during an ordinary local
build also use that build's assembly.

To opt back in locally, set any of these properties independently in your project:

```xml
<PropertyGroup>
  <TimeWarpEnableGitMetadata>true</TimeWarpEnableGitMetadata>
  <IncludeSourceRevisionInInformationalVersion>true</IncludeSourceRevisionInInformationalVersion>
  <EnableSourceLink>true</EnableSourceLink>
</PropertyGroup>
```

`CommitDate` records the Git committer timestamp in UTC. The trailing `Z` marks UTC, as in `2020-01-02T03:04:05Z`.

If git cannot read the commit, the task logs warning `TWBT0002` and leaves both outputs empty. The build omits both metadata attributes.

Access the metadata at runtime:

```csharp
using System.Reflection;

var assembly = typeof(Program).Assembly;
var commitHash = assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
    .FirstOrDefault(a => a.Key == "CommitHash")?.Value;
var commitDate = assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
    .FirstOrDefault(a => a.Key == "CommitDate")?.Value;

Console.WriteLine($"Built from commit: {commitHash}");
Console.WriteLine($"Commit date: {commitDate}");
```

### Disabling Git Metadata

To disable automatic git metadata injection for a specific project:

```xml
<PropertyGroup>
  <TimeWarpEnableGitMetadata>false</TimeWarpEnableGitMetadata>
</PropertyGroup>
```

## Unlicense

[![License](https://img.shields.io/github/license/TimeWarpEngineering/timewarp-build-tasks.svg?style=flat-square&logo=github)](https://unlicense.org)
This project is licensed under the [Unlicense](https://unlicense.org).

## Contributing

Your contributions are welcome! Before starting any work, please open an [issue](https://github.com/TimeWarpEngineering/timewarp-build-tasks/issues).

## Contact

If you have an issue and don't receive a timely response, feel free to reach out on our [Discord server](https://discord.gg/A55JARGKKP).

[![Discord](https://img.shields.io/discord/715274085940199487?logo=discord)](https://discord.gg/7F4bS2T)
