# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 33a68f82405b15c53060679e8d54789eff4a4ad1..b1a1be08c020372a9fe81c62e04e7cb53edce215
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: readme.md:60

Violation, constructed. The readme says that by default DevelopmentDependency keeps the task private to the referencing project, and the comment at source/timewarp-build-tasks/timewarp-build-tasks.csproj:32 says the same. That is true only when tooling adds the reference: `dotnet add package` writes PrivateAssets="all". Trigger (constructed): a package author hand-writes <PackageReference Include="TimeWarp.Build.Tasks" Version="2.0.0" /> with no PrivateAssets, then packs. Impact: the nuspec keeps the dependency with exclude="Build,Analyzers", buildTransitive still flows, and the consumer gets the metadata without an opt-in. Targeted command and reason: `dotnet pack` of three small libraries and `dotnet build` of one consumer for each, in a temp directory with the published 2.0.0 package, because the recorded results did not test the default or the opt-in. PrivateAssets="none" flowed, no PrivateAssets also flowed, and `dotnet add package` did not flow. Fix: say that `dotnet add package` writes PrivateAssets="all" because the package is a development dependency, and that a hand-written reference needs PrivateAssets="all" to stay private. Recurrence: a pack-and-consume test. Constructed trigger, recorded once: all 29 references found in org master checkouts set PrivateAssets="all". Does not block.

## Reviewer summary

The change does what task 031 asks, and nothing is left open. The project URL now points at the GitHub repository. The readme's dead documentation links are gone, the contributing link goes to issues, and the license badge opens the Unlicense. The transitive claim now says opt-in and shows the PrivateAssets="none" line. The implementer's goal restatement matches the task, so there is no misread to record.

Checks I ran: the GitHub repository, issues, Unlicense and both Discord links returned 200. I did not recheck the other readme URLs; the implementer recorded all 23 passing. The recorded results covered the package contents but not whether the opt-in works, so I ran one targeted experiment in a temp directory with the published 2.0.0 package. A consumer of a library packed with PrivateAssets="none" received CommitHash and CommitDate. A consumer of a library that used `dotnet add package` received neither.

The experiment also turned up one nit (M1, wontfix). A hand-written reference with no PrivateAssets still reaches consumers, so "by default, DevelopmentDependency keeps the task private" is only true for references added by the tooling. All 29 references a search found in org master checkouts set PrivateAssets="all", so under the review standards this is a constructed trigger and does not block.

I did not run the full build, tests or audit; those rest on the implementer's record, the host audit and CI. I added the disposition to work.md and wrote review/disposition.md, both unstaged. Users see the change only after the next release.
