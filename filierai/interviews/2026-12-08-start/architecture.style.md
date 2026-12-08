---
node: architecture.style
outcome: decided
answer: monolith
reason: null
author: maintainer
area: backend
method: eng-skills:ddd-architect
delegated_to: null
decision: null
adr: null
date: 2026-12-08
---

Recommendation: `monolith`, as the project already is: one process (`LabEquipment.Api`), one SQLite database, one
deployable. Pros: one transaction per change, no distributed consistency, trivial deployment. Cons: growing into
separate modules needs a new decision.

Comment: confirmed.
