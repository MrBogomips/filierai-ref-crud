---
node: architecture.consistency
outcome: decided
answer: strong-everywhere
reason: null
author: maintainer
area: backend
method: none
delegated_to: null
decision: null
adr: null
date: 2026-12-08
---

Recommendation: `strong-everywhere`: one database and one statement per change, so every read sees the last
committed write (ADR 0001). Pros: simple, guaranteed by the layering decision. Cons: none at this scale. The suite
has no method for this node yet.

Comment: confirmed.
