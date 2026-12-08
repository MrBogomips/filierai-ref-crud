---
node: integration.idempotency
outcome: decided
answer: "natural-idempotency"
reason: null
author: maintainer
area: backend
method: eng-skills:clean-architecture
delegated_to: null
decision: null
adr: null
date: 2026-12-08
---

Recommendation: `PUT` and `DELETE` are idempotent by nature; a repeated `POST` with the same serial number or site name gets 409. No keys to manage; a repeated `POST /maintenance` creates a duplicate.

Comment: confirmed.
