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
  private const string CommitDateFormat = "yyyy-MM-dd'T'HH:mm:ss";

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
  /// The commit date in ISO 8601 format (yyyy-MM-ddTHH:mm:ss), UTC.
  /// </summary>
  [Output]
  public string CommitDate { get; set; } = string.Empty;

  /// <summary>
  /// Executes the task to retrieve git metadata.
  /// </summary>
  /// <returns>Always true: a missing git or repository falls back to placeholder values.</returns>
  public override bool Execute()
  {
    try
    {
      CommitHash = RunGitCommand("rev-parse HEAD");

      string unixTimeString = RunGitCommand("log -1 --format=%ct");

      if (long.TryParse(unixTimeString, NumberStyles.Integer, CultureInfo.InvariantCulture, out long unixSeconds))
      {
        CommitDate = DateTimeOffset.FromUnixTimeSeconds(unixSeconds)
          .ToString(CommitDateFormat, CultureInfo.InvariantCulture);
      }
      else
      {
        Log.LogWarning($"Failed to parse git timestamp: {unixTimeString}");
        CommitDate = DateTime.UtcNow.ToString(CommitDateFormat, CultureInfo.InvariantCulture);
      }

      Log.LogMessage(MessageImportance.Low, $"Git metadata: Hash={CommitHash}, Date={CommitDate}");
      return true;
    }
    catch (Exception ex)
    {
      Log.LogWarning($"Failed to retrieve git metadata: {ex.Message}. Using fallback values.");
      CommitHash = "unknown";
      CommitDate = DateTime.UtcNow.ToString(CommitDateFormat, CultureInfo.InvariantCulture);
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
