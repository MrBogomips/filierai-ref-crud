---
node: code.application-layer
outcome: decided
answer: application-services
reason: null
author: maintainer
area: backend
method: eng-skills:clean-architecture
delegated_to: null
decision: null
adr: docs/adr/0001-layers-and-direct-data-access.md
date: 2026-12-08
---

Recommendation: `application-services`, one per resource, calling a store; the store owns the transaction, one
statement per change (`src/LabEquipment.Infrastructure/Stores/RecordStore.cs:21`). Pros: no mediator or unit of
work, validation stays in the pipeline. Cons: a use case writing two tables atomically does not fit and needs a new
decision.

Comment: confirmed, with the transaction in the store. Recorded in one ADR fixing layers and direct data access:
application services, the store owning the transaction, no repository, unit of work, mediator or domain model.
