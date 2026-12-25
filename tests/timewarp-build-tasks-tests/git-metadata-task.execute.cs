#region Purpose
// Proves GitMetadataTask reads the repository named by WorkingDirectory, formats the commit date
// culture-invariantly, and outside a git repository leaves both outputs empty.
#endregion

#region Design
// SetupOnce builds two throwaway git repositories outside this checkout with a single commit at a fixed
// UTC time, so the expected hash and date are exact. git runs with global and system config and hooks
// disabled so the developer's or CI's git setup cannot change the commit. The directories live under
// the system temp path because a directory inside this checkout would be inside a git repository.
#endregion

namespace TimeWarp.Build.Tasks.Tests;

using System.Collections.Generic;

internal abstract class GitMetadataTask_Execute_Given_
{
  private static readonly Dictionary<string, string?> OriginalEnvironment = [];
  private static string OtherRepositoryDirectory = string.Empty;
  private static string RepositoryDirectory = string.Empty;
  private static string NonRepositoryDirectory = string.Empty;
  private static string ExpectedCommitHash = string.Empty;

  [ModuleInitializer]
  internal static void Register() => RegisterTests<GitMetadataTask_Execute_Given_>();

  public static async Task SetupOnce()
  {
    foreach (string name in new[] { "GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE", "GIT_COMMON_DIR", "GIT_PREFIX" })
    {
      OriginalEnvironment[name] = Environment.GetEnvironmentVariable(name);
      Environment.SetEnvironmentVariable(name, null);
    }

    string root = Path.Combine(Path.GetTempPath(), $"timewarp-build-tasks-tests-{Guid.NewGuid():N}");
    RepositoryDirectory = Path.Combine(root, "repository");
    NonRepositoryDirectory = Path.Combine(root, "not-a-repository");
    Directory.CreateDirectory(RepositoryDirectory);
    Directory.CreateDirectory(NonRepositoryDirectory);

    OtherRepositoryDirectory = Path.Combine(root, "other");
    Directory.CreateDirectory(OtherRepositoryDirectory);
    ExpectedCommitHash = await GitRepositoryFixture.CreateRepositoryAsync(RepositoryDirectory, "fixture");
    await GitRepositoryFixture.CreateRepositoryAsync(OtherRepositoryDirectory, "other");
  }

  public static Task CleanUpOnce()
  {
    foreach ((string name, string? value) in OriginalEnvironment)
    {
      Environment.SetEnvironmentVariable(name, value);
    }

    string root = Path.GetDirectoryName(RepositoryDirectory)!;
    if (Directory.Exists(root))
    {
      Directory.Delete(root, recursive: true);
    }

    return Task.CompletedTask;
  }

  [Proves(typeof(GitMetadataTask), nameof(GitMetadataTask.Execute))]
  public static Task GitRepositoryWorkingDirectory_Should_Read_That_Repository() => AssertRepositoryMetadata();

  private static Task AssertRepositoryMetadata()
  {
    (GitMetadataTask task, RecordingBuildEngine engine, bool result) = Run(RepositoryDirectory);

    result.ShouldBeTrue();
    task.CommitHash.ShouldBe(ExpectedCommitHash);
    task.CommitDate.ShouldBe(GitRepositoryFixture.ExpectedCommitDate);
    engine.Warnings.ShouldBeEmpty();
    return Task.CompletedTask;
  }

  [Proves(typeof(GitMetadataTask), nameof(GitMetadataTask.Execute))]
  public static Task InheritedGitDir_Should_Read_The_Working_Directory_Repository()
  {
    Environment.SetEnvironmentVariable("GIT_DIR", Path.Combine(OtherRepositoryDirectory, ".git"));
    try
    {
      return AssertRepositoryMetadata();
    }
    finally
    {
      Environment.SetEnvironmentVariable("GIT_DIR", null);
    }
  }

  [Input("fi-FI")]
  [Input("ar-SA")]
  [Proves(typeof(GitMetadataTask), nameof(GitMetadataTask.Execute))]
  public static Task NonInvariantCulture_Should_Format_Iso8601(string cultureName)
  {
    CultureInfo original = CultureInfo.CurrentCulture;
    try
    {
      // fi-FI uses '.' as the time separator; ar-SA uses the Um Al-Qura calendar.
      CultureInfo.CurrentCulture = new CultureInfo(cultureName);
      (GitMetadataTask task, _, bool result) = Run(RepositoryDirectory);

      result.ShouldBeTrue();
      task.CommitDate.ShouldBe(GitRepositoryFixture.ExpectedCommitDate);
    }
    finally
    {
      CultureInfo.CurrentCulture = original;
    }

    return Task.CompletedTask;
  }

  [Proves(typeof(GitMetadataTask), nameof(GitMetadataTask.Execute))]
  public static Task NonRepositoryWorkingDirectory_Should_Clear_Both_Outputs()
  {
    // A reused task instance may carry metadata from an earlier run; the failure path must clear it.
    RecordingBuildEngine engine = new();
    GitMetadataTask task = new()
    {
      BuildEngine = engine,
      WorkingDirectory = NonRepositoryDirectory,
      CommitHash = ExpectedCommitHash,
      CommitDate = GitRepositoryFixture.ExpectedCommitDate
    };

    bool result = task.Execute();

    result.ShouldBeTrue();
    task.CommitHash.ShouldBe(string.Empty);
    task.CommitDate.ShouldBe(string.Empty);
    engine.Errors.ShouldBeEmpty();
    Microsoft.Build.Framework.BuildWarningEventArgs warning = engine.Warnings.ShouldHaveSingleItem();
    warning.Code.ShouldBe("TWBT0002");
    warning.Message.ShouldNotBeNull().ShouldContain("Failed to retrieve git metadata");
    warning.Message.ShouldNotContain("\n");
    warning.Message.ShouldNotContain("\r");
    return Task.CompletedTask;
  }

  private static (GitMetadataTask Task, RecordingBuildEngine Engine, bool Result) Run(string workingDirectory)
  {
    RecordingBuildEngine engine = new();
    GitMetadataTask task = new() { BuildEngine = engine, WorkingDirectory = workingDirectory };
    bool result = task.Execute();
    engine.Errors.ShouldBeEmpty();
    return (task, engine, result);
  }
}
