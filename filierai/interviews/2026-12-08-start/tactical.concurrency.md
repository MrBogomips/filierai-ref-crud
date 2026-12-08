---
node: tactical.concurrency
outcome: decided
answer: "none"
reason: null
author: maintainer
area: backend
method: eng-skills:ddd-architect
delegated_to: null
decision: null
adr: null
date: 2026-12-08
---

Recommendation: None: a `PUT` replaces the whole record and the last write wins; one statement per change keeps each write atomic. Lost updates between two clients are accepted in V1.

Comment: confirmed.
