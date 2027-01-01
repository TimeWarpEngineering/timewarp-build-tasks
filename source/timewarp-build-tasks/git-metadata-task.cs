namespace TimeWarp.Build.Tasks;

using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.Build.Framework;

/// <summary>
/// MSBuild task that retrieves git commit metadata (hash and date) for embedding in assembly metadata.
/// </summary>
public sealed class GitMetadataTask : Microsoft.Build.Utilities.Task
{
  private const string CommitDateFormat = "yyyy-MM-dd'T'HH:mm:ss'Z'";

  /// <summary>
  /// The directory git runs in. The props pass the consuming project's directory, so the metadata
  /// comes from the repository that contains the project, not from MSBuild's working directory.
  /// When empty, git runs in the current working directory.
  /// </summary>
  public string WorkingDirectory { get; set; } = string.Empty;

  /// <summary>
  /// The full git commit hash (SHA-1).
  /// </summary>
  [Output]
  public string CommitHash { get; set; } = string.Empty;

  /// <summary>
  /// The Git committer timestamp in UTC, formatted as ISO 8601 (yyyy-MM-ddTHH:mm:ssZ).
  /// </summary>
  [Output]
  public string CommitDate { get; set; } = string.Empty;

  /// <summary>
  /// Executes the task to retrieve git metadata.
  /// </summary>
  /// <returns>
  /// Always true. If git metadata is unavailable, both outputs are empty.
  /// </returns>
  public override bool Execute()
  {
    try
    {
      string metadata = RunGitCommand("log -1 --no-show-signature --format=\"%H %ct\"");
      int separator = metadata.IndexOf(' ');
      CommitHash = metadata[..separator];
      long unixSeconds = long.Parse(metadata.AsSpan(separator + 1), CultureInfo.InvariantCulture);
      CommitDate = DateTimeOffset.FromUnixTimeSeconds(unixSeconds)
        .ToString(CommitDateFormat, CultureInfo.InvariantCulture);

      Log.LogMessage(MessageImportance.Low, $"Git metadata: Hash={CommitHash}, Date={CommitDate}");
      return true;
    }
    catch (Exception ex)
    {
      Log.LogWarning(null, "TWBT0002", null, null, 0, 0, 0, 0,
        "Failed to retrieve git metadata: {0}", ex.Message.ReplaceLineEndings(" "));
      CommitHash = string.Empty;
      CommitDate = string.Empty;
      return true; // Don't fail the build if git is unavailable
    }
  }

  /// <summary>
  /// Runs a git command in <see cref="WorkingDirectory"/> and returns its trimmed standard output.
  /// </summary>
  private string RunGitCommand(string arguments)
  {
    ProcessStartInfo processStartInfo = new("git", arguments)
    {
      RedirectStandardOutput = true,
      RedirectStandardError = true,
      UseShellExecute = false,
      CreateNoWindow = true
    };

    if (!string.IsNullOrEmpty(WorkingDirectory))
    {
      processStartInfo.WorkingDirectory = WorkingDirectory;
    }

    // A build launched from a git hook may inherit a different repository.
    foreach (string name in new[] { "GIT_DIR", "GIT_WORK_TREE", "GIT_INDEX_FILE", "GIT_COMMON_DIR", "GIT_PREFIX" })
    {
      processStartInfo.Environment.Remove(name);
    }

    using Process process = Process.Start(processStartInfo) ?? throw new InvalidOperationException("Failed to start git process");

    // Drain stderr concurrently so a chatty git (GIT_TRACE) cannot fill the pipe and deadlock the stdout read.
    Task<string> errorTask = process.StandardError.ReadToEndAsync();
    string output = process.StandardOutput.ReadToEnd().Trim();
    process.WaitForExit();
    string error = errorTask.GetAwaiter().GetResult().Trim();

    if (process.ExitCode != 0)
    {
      throw new InvalidOperationException($"Git command failed: {error}");
    }

    return output;
  }
}
