#region Purpose
// Minimal IBuildEngine that records warnings so tests can run an MSBuild task without MSBuild.
#endregion

namespace TimeWarp.Build.Tasks.Tests;

using System.Collections;
using System.Collections.Generic;
using Microsoft.Build.Framework;

internal sealed class RecordingBuildEngine : IBuildEngine
{
  public List<string> Warnings { get; } = [];

  public List<string> Errors { get; } = [];

  public bool ContinueOnError => false;

  public int LineNumberOfTaskNode => 0;

  public int ColumnNumberOfTaskNode => 0;

  public string ProjectFileOfTaskNode => string.Empty;

  public bool BuildProjectFile(string projectFileName, string[] targetNames, IDictionary globalProperties, IDictionary targetOutputs) => false;

  public void LogCustomEvent(CustomBuildEventArgs e) { }

  public void LogErrorEvent(BuildErrorEventArgs e) => Errors.Add(e.Message ?? string.Empty);

  public void LogMessageEvent(BuildMessageEventArgs e) { }

  public void LogWarningEvent(BuildWarningEventArgs e) => Warnings.Add(e.Message ?? string.Empty);
}
