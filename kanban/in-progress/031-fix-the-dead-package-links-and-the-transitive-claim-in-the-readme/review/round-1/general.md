# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 33a68f82405b15c53060679e8d54789eff4a4ad1..b1a1be08c020372a9fe81c62e04e7cb53edce215
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: readme.md:60

Violation, constructed. The readme says that by default DevelopmentDependency keeps the task private to the referencing project, and the comment at source/timewarp-build-tasks/timewarp-build-tasks.csproj:32 says the same. That is true only when tooling adds the reference: `dotnet add package` writes PrivateAssets="all". Trigger (constructed): a package author hand-writes <PackageReference Include="TimeWarp.Build.Tasks" Version="2.0.0" /> with no PrivateAssets, then packs. Impact: the nuspec keeps the dependency with exclude="Build,Analyzers", buildTransitive still flows, and the consumer gets the metadata without an opt-in. Targeted command and reason: `dotnet pack` of three small libraries and `dotnet build` of one consumer for each, in a temp directory with the published 2.0.0 package, because the recorded results did not test the default or the opt-in. PrivateAssets="none" flowed, no PrivateAssets also flowed, and `dotnet add package` did not flow. Fix: say that `dotnet add package` writes PrivateAssets="all" because the package is a development dependency, and that a hand-written reference needs PrivateAssets="all" to stay private. Recurrence: a pack-and-consume test. Constructed trigger, recorded once: all 29 references found in org master checkouts set PrivateAssets="all". Does not block.

## Reviewer notes

Reviewed the full branch diff (readme.md, source/Directory.Build.props, timewarp-build-tasks.csproj and the kitchen files) against task 031, the goal restatement, recommendation T1, and findings RR-ci-config-01 and RR-package-05 from task 030. Every checklist item is done as specified and the restatement matches the task. No github.io documentation link or discussions link remains outside the kanban folder; the one remaining github.io match is the logo image's repository path. The project file change is comment-only, so package behavior is unchanged, and the existing layout test still covers both build folders. The changed links returned 200, and version 2.0.0 in the example is published. The recorded results cover the build, package contents, links and audit. They did not cover whether the opt-in works, so one targeted pack-and-consume experiment checked it, and it does. That experiment also showed the 'private by default' wording does not hold for a hand-written reference with no PrivateAssets. This is recorded as M1, a constructed nit marked wontfix. Conclusion: approve with accepted exceptions.
