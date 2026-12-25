#region Purpose
// Proves the packed TimeWarp.Build.Tasks .nupkg has the layout NuGet auto-imports and the props wiring
// consumers rely on.
#endregion

#region Design
// Open the most recently modified package in the local feed. A restore-free project in a temporary
// git repository imports its build assets. One MSBuild process checks local, shipping and override
// cases through GetAssemblyAttributes, the SDK hook that consumes the metadata.
#endregion

namespace TimeWarp.Build.Tasks.Tests;

using System.IO.Compression;
using System.Linq;
using System.Reflection;

internal abstract class Package_Layout_Given_
{
  private const string PropsEntry = "build/TimeWarp.Build.Tasks.props";
  private const string TransitivePropsEntry = "buildTransitive/TimeWarp.Build.Tasks.props";

  [ModuleInitializer]
  internal static void Register() => RegisterTests<Package_Layout_Given_>();

  [KnownTautology("Reads the packed .nupkg; the subject is the pack output, not a production method.")]
  public static Task PackedPackage_Should_Contain_Build_And_BuildTransitive_Assets()
  {
    using ZipArchive archive = OpenNewestPackage();
    string[] entries = [.. archive.Entries.Select(entry => entry.FullName)];

    entries.ShouldContain(PropsEntry);
    entries.ShouldContain(TransitivePropsEntry);
    entries.ShouldContain("build/net11.0/TimeWarp.Build.Tasks.dll");
    entries.ShouldContain("buildTransitive/net11.0/TimeWarp.Build.Tasks.dll");
    entries.ShouldNotContain(entry => entry.StartsWith("lib/", StringComparison.Ordinal));
    ReadEntry(archive, TransitivePropsEntry).ShouldBe(ReadEntry(archive, PropsEntry));
    return Task.CompletedTask;
  }

  [KnownTautology("Exercises the packed MSBuild target through its consumer import.")]
  public static async Task PackedProps_Should_Default_To_Metadata_Only_For_Pack_Publish_And_CI()
  {
    DirectoryInfo root = Directory.CreateTempSubdirectory();
    try
    {
      string repository = root.CreateSubdirectory("consumer").FullName;
      string hash = await GitRepositoryFixture.CreateRepositoryAsync(repository, "consumer");
      using ZipArchive archive = OpenNewestPackage();
      archive.ExtractToDirectory(root.FullName);
      string project = Path.Combine(repository, "probe.proj");
      await File.WriteAllTextAsync(project, """
        <Project>
          <PropertyGroup>
            <!-- Isolate the simulated builds from the test runner's environment. -->
            <CI>false</CI>
            <ContinuousIntegrationBuild>false</ContinuousIntegrationBuild>
            <_IsPacking>false</_IsPacking>
            <_IsPublishing>false</_IsPublishing>
            <TimeWarpEnableGitMetadata />
            <IncludeSourceRevisionInInformationalVersion />
            <EnableSourceLink />
          </PropertyGroup>
          <Import Project="../build/TimeWarp.Build.Tasks.props" />
          <Target Name="GetAssemblyAttributes" />
          <Target Name="CheckDisabled" DependsOnTargets="GetAssemblyAttributes">
            <Error Condition="'@(AssemblyAttribute)' != ''" Text="Unexpected attributes for $(Case)" />
          </Target>
          <Target Name="CheckEnabled" DependsOnTargets="GetAssemblyAttributes">
            <Error Condition="'$(EnableSourceLink)' == 'false' Or '$(IncludeSourceRevisionInInformationalVersion)' == 'false'"
                   Text="SDK metadata disabled for $(Case)" />
            <WriteLinesToFile File="$(Case).txt" Overwrite="true"
                              Lines="@(AssemblyAttribute->'%(Identity)|%(_Parameter1)|%(_Parameter2)')" />
          </Target>
          <Target Name="Probe" DependsOnTargets="CheckDisabled">
            <Error Condition="'$(EnableSourceLink)' != 'false' Or '$(IncludeSourceRevisionInInformationalVersion)' != 'false'"
                   Text="Expected local SDK metadata to be disabled" />
            <MSBuild Projects="$(MSBuildProjectFullPath)" Targets="CheckEnabled" Properties="Case=pack;_IsPacking=true" />
            <MSBuild Projects="$(MSBuildProjectFullPath)" Targets="CheckEnabled" Properties="Case=publish;_IsPublishing=true" />
            <MSBuild Projects="$(MSBuildProjectFullPath)" Targets="CheckEnabled" Properties="Case=ci;CI=true" />
            <MSBuild Projects="$(MSBuildProjectFullPath)" Targets="CheckEnabled" Properties="Case=continuous;ContinuousIntegrationBuild=true" />
            <MSBuild Projects="$(MSBuildProjectFullPath)" Targets="CheckEnabled"
                     Properties="Case=override;TimeWarpEnableGitMetadata=true;EnableSourceLink=true;IncludeSourceRevisionInInformationalVersion=true" />
            <MSBuild Projects="$(MSBuildProjectFullPath)" Targets="CheckDisabled" Properties="Case=disabled;CI=true;TimeWarpEnableGitMetadata=false" />
            <MSBuild Projects="$(MSBuildProjectFullPath)" Targets="CheckDisabled" Properties="Case=design;CI=true;DesignTimeBuild=true" />
          </Target>
        </Project>
        """);

      CommandOutput output = await DotNet.MsBuild(project)
        .WithTarget("Probe")
        .WithWorkingDirectory(root.FullName)
        .WithNoValidation()
        .CaptureAsync();

      output.Success.ShouldBeTrue(output.Combined);
      foreach (string scenario in new[] { "pack", "publish", "ci", "continuous", "override" })
      {
        string[] attributes = await File.ReadAllLinesAsync(Path.Combine(repository, $"{scenario}.txt"));
        attributes.Length.ShouldBe(2);
        attributes.ShouldContain($"System.Reflection.AssemblyMetadataAttribute|CommitHash|{hash}");
        attributes.ShouldContain($"System.Reflection.AssemblyMetadataAttribute|CommitDate|{GitRepositoryFixture.ExpectedCommitDate}");
      }
    }
    finally
    {
      root.Delete(recursive: true);
    }
  }

  private static ZipArchive OpenNewestPackage()
  {
    string feed = typeof(Package_Layout_Given_).Assembly
      .GetCustomAttributes<AssemblyMetadataAttribute>()
      .Single(attribute => attribute.Key == "PackagesDirectory").Value!;

    FileInfo package = new DirectoryInfo(feed)
      .GetFiles("TimeWarp.Build.Tasks.*.nupkg")
      .OrderByDescending(file => file.LastWriteTimeUtc)
      .FirstOrDefault()
      ?? throw new FileNotFoundException($"No TimeWarp.Build.Tasks .nupkg in {feed}. Build the solution first.");

    return ZipFile.OpenRead(package.FullName);
  }

  private static string ReadEntry(ZipArchive archive, string entryName)
  {
    ZipArchiveEntry entry = archive.GetEntry(entryName) ?? throw new InvalidOperationException($"{entryName} is missing.");
    using StreamReader reader = new(entry.Open());
    return reader.ReadToEnd();
  }
}
