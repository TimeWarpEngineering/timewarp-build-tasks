#region Purpose
// Proves the packed TimeWarp.Build.Tasks .nupkg has the layout NuGet auto-imports and the props wiring
// consumers rely on.
#endregion

#region Design
// Reads the newest TimeWarp.Build.Tasks.*.nupkg in the local feed. The task project packs on every
// build (GeneratePackageOnBuild) and this project references it, so the newest file is this build's.
// Checking the archive is fast; a full consumer build would cost a restore and a second build.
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

  [KnownTautology("Reads the packed .nupkg; the subject is the pack output, not a production method.")]
  public static Task PackedProps_Should_Pass_ProjectDirectory_And_Skip_DesignTimeBuilds()
  {
    using ZipArchive archive = OpenNewestPackage();
    string props = ReadEntry(archive, PropsEntry);

    props.ShouldContain("<GitMetadataTask WorkingDirectory=\"$(MSBuildProjectDirectory)\">");
    props.ShouldContain("'$(DesignTimeBuild)' != 'true'");
    props.ShouldContain("'$(TimeWarpEnableGitMetadata)' != 'false'");
    return Task.CompletedTask;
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
