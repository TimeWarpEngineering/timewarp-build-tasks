#region Purpose
// Creates isolated git repositories with distinct author and committer timestamps for task and package tests.
#endregion

namespace TimeWarp.Build.Tasks.Tests;

using System.Collections.Generic;

internal static class GitRepositoryFixture
{
  private const string FixedCommitTime = "2020-01-02T08:04:05+05:00";
  internal const string ExpectedCommitDate = "2020-01-02T03:04:05Z";

  internal static async Task<string> CreateRepositoryAsync(string directory, string message)
  {
    await GitAsync(directory, "init", "--quiet");
    await GitAsync(directory,
      "-c", "user.name=Test", "-c", "user.email=test@example.invalid", "-c", "commit.gpgsign=false",
      "commit", "--allow-empty", "--quiet", "-m", message);
    return (await GitAsync(directory, "rev-parse", "HEAD")).Trim();
  }

  private static async Task<string> GitAsync(string directory, params string[] arguments)
  {
    List<string> allArguments = ["-c", "core.hooksPath=/dev/null", .. arguments];
    CommandOutput output = await Shell.Builder("git")
      .WithArguments([.. allArguments])
      .WithWorkingDirectory(directory)
      .WithEnvironmentVariable("GIT_DIR", null)
      .WithEnvironmentVariable("GIT_WORK_TREE", null)
      .WithEnvironmentVariable("GIT_INDEX_FILE", null)
      .WithEnvironmentVariable("GIT_COMMON_DIR", null)
      .WithEnvironmentVariable("GIT_PREFIX", null)
      .WithEnvironmentVariable("GIT_CONFIG_GLOBAL", "/dev/null")
      .WithEnvironmentVariable("GIT_CONFIG_NOSYSTEM", "1")
      .WithEnvironmentVariable("GIT_AUTHOR_DATE", "2020-01-01T12:00:00Z")
      .WithEnvironmentVariable("GIT_COMMITTER_DATE", FixedCommitTime)
      .WithNoValidation()
      .CaptureAsync();

    output.Success.ShouldBeTrue($"git {string.Join(' ', arguments)}: {output.Combined}");
    return output.Stdout;
  }
}
