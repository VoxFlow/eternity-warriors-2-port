# Working with AI agents

Most of the analysis, tooling and code of this port was produced by an AI coding agent working under the maintainer's direction.
The maintainer set the target, made the fidelity decisions recorded on [the divergences page](../fidelity/divergences.md), and
played the builds. This page records what made that work and what did not.

## What helped

- **Records as the memory.** Decisions, shims, blockers, false hypotheses and open gaps each had their own record, so a resumed
  session could find them.
- **A shared knowledge base.** Lessons from ports of other games of the same era were read before work started and searched
  before each gap, and this port's findings were offered back.
- **Mechanical obligations.** Summaries of a long context keep what was done, not standing obligations. After the maintainer had
  to ask again for planted-fault suites on new tools, a pre-commit check refused any tool without its card.
- **Fresh-context reviews.** Reviews by agents with no stake in the work, before each release candidate and milestone, found
  faults after the authors' own checks had passed.
- **Decisions put to the maintainer together.** The maintainer asked that everything the agent could resolve be resolved first
  and the decisions left for last.

## What went wrong

- **Agent-labelled lists.** Lines labelled by agents were duplicated and partly stale; each had to be re-checked against its
  record.
- **Summaries in place of records.** After a context was summarised, the agent twice ran a probe before re-reading the knowledge
  base.
- **Delegated facts.** A delegation brief carried a wrong premise about the Android build's defines, and the delegated work
  repeated it.
- **Shell edits.** Scripted edits through the shell broke code (escape sequences in heredocs) and line endings, and a chained
  command tagged the wrong commit after its commit was refused.
- **Overstated results.** A soak was reported clean without its log check, and a counter's zero was trusted without a control.
- **The agent's own judgement.** Where the maintainer set a condition, such as "If it's not too visible & serious accept as
  deviation", the agent judged the condition met; the divergences page says so.

Each of these led to a written rule; see [lessons learned](lessons-learned.md).

## Where to go next

- [Failure ledger](failure-ledger.md)
