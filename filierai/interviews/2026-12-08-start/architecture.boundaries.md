---
node: architecture.boundaries
outcome: decided
answer: single-module
reason: null
author: maintainer
area: backend
method: eng-skills:ddd-architect
delegated_to: null
decision: null
adr: null
date: 2026-12-08
---

Recommendation: `single-module`. Sites, instruments and maintenance are folders of one module sharing one
`LabDbContext`; the maintainer owns it all. Pros: foreign keys between the three stay database constraints, with no
coordination between modules. Cons: no internal boundary is enforced by a test, acceptable while the domain is this
small.

Comment: confirmed.
