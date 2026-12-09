#region Purpose
// Proves GitMetadataTask reads the repository named by WorkingDirectory, formats the commit date
// culture-invariantly, and outside a git repository reports an "unknown" hash and an empty commit date.
#endregion

#region Design
// SetupOnce builds one throwaway git repository outside this checkout with a single commit at a fixed
// UTC time, so the expected hash and date are exact. git runs with global and system config and hooks
// disabled so the developer's or CI's git setup cannot change the commit. The directories live under
// the system temp path because a directory inside this checkout would be inside a git repository.
#endregion

namespace TimeWarp.Build.Tasks.Tests;

using System.Collections.Generic;

internal abstract class GitMetadataTask_Execute_Given_
{
  private const string FixedCommitTime = "2020-01-02T03:04:05Z";
  private const string ExpectedCommitDate = "2020-01-02T03:04:05";

  private static string RepositoryDirectory = string.Empty;
  private static string NonRepositoryDirectory = string.Empty;
  private static string ExpectedCommitHash = string.Empty;

  [ModuleInitializer]
  internal static void Register() => RegisterTests<GitMetadataTask_Execute_Given_>();

  public static async Task SetupOnce()
  {
    string root = Path.Combine(Path.GetTempPath(), $"timewarp-build-tasks-tests-{Guid.NewGuid():N}");
    RepositoryDirectory = Path.Combine(root, "repository");
    NonRepositoryDirectory = Path.Combine(root, "not-a-repository");
    Directory.CreateDirectory(RepositoryDirectory);
    Directory.CreateDirectory(NonRepositoryDirectory);

    await GitAsync("init", "--quiet");
    await GitAsync(
      "-c", "user.name=Test", "-c", "user.email=test@example.invalid", "-c", "commit.gpgsign=false",
      "commit", "--allow-empty", "--quiet", "-m", "fixture");
    ExpectedCommitHash = (await GitAsync("rev-parse", "HEAD")).Trim();
  }

  public static Task CleanUpOnce()
  {
    string root = Path.GetDirectoryName(RepositoryDirectory)!;
    if (Directory.Exists(root))
    {
      Directory.Delete(root, recursive: true);
    }

    return Task.CompletedTask;
  }

  [Proves(typeof(GitMetadataTask), nameof(GitMetadataTask.Execute))]
  public static Task GitRepositoryWorkingDirectory_Should_Read_That_Repository()
  {
    (GitMetadataTask task, RecordingBuildEngine engine, bool result) = Run(RepositoryDirectory);

    result.ShouldBeTrue();
    task.CommitHash.ShouldBe(ExpectedCommitHash);
    task.CommitDate.ShouldBe(ExpectedCommitDate);
    engine.Warnings.ShouldBeEmpty();
    return Task.CompletedTask;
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
      task.CommitDate.ShouldBe(ExpectedCommitDate);
    }
    finally
    {
      CultureInfo.CurrentCulture = original;
    }

    return Task.CompletedTask;
  }

  [Proves(typeof(GitMetadataTask), nameof(GitMetadataTask.Execute))]
  public static Task NonRepositoryWorkingDirectory_Should_Fall_Back_To_Unknown()
  {
    // A reused task instance may carry a date from an earlier run; the failure path must clear it.
    RecordingBuildEngine engine = new();
    GitMetadataTask task = new()
    {
      BuildEngine = engine,
      WorkingDirectory = NonRepositoryDirectory,
      CommitDate = ExpectedCommitDate
    };

    bool result = task.Execute();

    result.ShouldBeTrue();
    task.CommitHash.ShouldBe("unknown");
    task.CommitDate.ShouldBe(string.Empty);
    engine.Warnings.ShouldHaveSingleItem().ShouldContain("Failed to retrieve git metadata");
    return Task.CompletedTask;
  }

  private static (GitMetadataTask Task, RecordingBuildEngine Engine, bool Result) Run(string workingDirectory)
  {
    RecordingBuildEngine engine = new();
    GitMetadataTask task = new() { BuildEngine = engine, WorkingDirectory = workingDirectory };
    bool result = task.Execute();
    return (task, engine, result);
  }

  private static async Task<string> GitAsync(params string[] arguments)
  {
    List<string> allArguments = ["-c", "core.hooksPath=/dev/null", .. arguments];
    CommandOutput output = await Shell.Builder("git")
      .WithArguments([.. allArguments])
      .WithWorkingDirectory(RepositoryDirectory)
      .WithEnvironmentVariable("GIT_CONFIG_GLOBAL", "/dev/null")
      .WithEnvironmentVariable("GIT_CONFIG_NOSYSTEM", "1")
      .WithEnvironmentVariable("GIT_AUTHOR_DATE", FixedCommitTime)
      .WithEnvironmentVariable("GIT_COMMITTER_DATE", FixedCommitTime)
      .WithNoValidation()
      .CaptureAsync();

    output.Success.ShouldBeTrue($"git {string.Join(' ', arguments)}: {output.Combined}");
    return output.Stdout;
  }
}
