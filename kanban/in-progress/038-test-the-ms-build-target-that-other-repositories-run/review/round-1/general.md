# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 25a6a39e921b22c72b26df8c794cd304f93b2a1a..e5f93f8240019fd0351bb8cb1e544853ea6ca117
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings

No findings on this axis.

## Reviewer notes

Scope: the four test-project files and the kitchen, read against the packed props, git-metadata-task.cs, the CI workflow, and recommendation T6 / RR-tests-01 from task 030.

Goal: the restatement matches the task, so there is no misread to record. Every checklist item is covered.

Correctness: the probe project imports build/TimeWarp.Build.Tasks.props from the extracted package, so the packed UsingTask path, the BeforeTargets hook and the item output all run for real. The off-switch checks are not vacuous. Each MSBuild task call passes a different global property, which creates a new project instance, and the same GetAssemblyAttributes target fills the list in the normal case. The exact count and values would catch a missing, extra or wrong attribute. A git failure would leave the list empty and fail the test.

Removed assertions: the deleted string checks are the replacement the task asked for, not a weakened test. The off-switch strings now have behavior checks. The WorkingDirectory string is replaced by an outcome check, with MSBuild started outside the repository. MSBuild also switches to the project directory while it runs targets, so this test probably would not fail if only the WorkingDirectory attribute were removed. The metadata would still be correct in that case, so I raised no finding.

Isolation: the shared fixture moved without changing its timestamps. It now clears the inherited GIT_* variables itself, so the package test does not depend on the other class's setup. The temporary folder is removed in a finally block.

Dependencies: the test project moves from TimeWarp.Amuru to TimeWarp.Amuru.Tools for DotNet.MsBuild. That package is already pinned centrally and used by the dev CLI. The shipped task project gains no reference.

Record: Results covers the build, both test classes by filter, the audit and the measured time. The two filters cover every test class in the project. Conclusion: approve with no findings.
