---
node: tactical.orm
outcome: decided
answer: "full-orm"
reason: null
author: maintainer
area: backend
method: none
delegated_to: null
decision: null
adr: docs/adr/0001-layers-and-direct-data-access.md
date: 2026-12-08
---

Recommendation: EF Core 10 with the SQLite provider; fluent mapping in `src/LabEquipment.Infrastructure/Persistence/Configurations.cs`, no attributes on the records. The suite has no method for this node yet.

Comment: confirmed.
