# Decisions

Steven's answers and decisions on this review, from 2026-12-25. A recommendation without a row is not decided yet. An accepted answer files no task and approves no paid review run.

## Answer to the owner question

1. **Commit stamping in local builds (`RR-package-01`): measure first.** Build one other repo twice with an empty commit in between, to see whether the recompile cost matters. If it does, put the rule in this package, so that it has one owner. If it does not, local builds stay as they are. The finding is accepted on that condition.
