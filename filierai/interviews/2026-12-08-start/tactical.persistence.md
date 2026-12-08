---
node: tactical.persistence
outcome: decided
answer: "direct-data-access"
reason: null
author: maintainer
area: backend
method: eng-skills:ddd-architect
delegated_to: null
decision: null
adr: docs/adr/0001-layers-and-direct-data-access.md
date: 2026-12-08
---

Recommendation: Direct data access through one store per resource, each change one statement (`src/LabEquipment.Infrastructure/Stores/RecordStore.cs:21`); no repository or unit of work (ADR 0001).

Comment: confirmed.
