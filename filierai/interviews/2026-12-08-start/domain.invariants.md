---
node: domain.invariants
outcome: decided
answer: in-the-database
reason: null
author: maintainer
area: backend
method: eng-skills:ddd-architect
delegated_to: null
decision: null
adr: docs/adr/0001-layers-and-direct-data-access.md
date: 2026-12-08
---

Recommendation: `in-the-database`, with shape validation in the pipeline. The database guarantees unique serial
numbers and site names, existing references and no deletion of a record with dependants; the store translates the
violations into a `Failure` (409 or 400). Attributes on the request contracts guarantee fields, lengths and ranges.
Pros: consistent with the skipped `tactical` branch, holds under concurrent requests. Cons: a rule the database
cannot express needs a separate decision.

Comment: confirmed, with shape validation in the pipeline.
