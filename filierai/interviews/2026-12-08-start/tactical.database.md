---
node: tactical.database
outcome: decided
answer: relational
reason: null
author: maintainer
area: backend
method: none
delegated_to: null
decision: null
adr: docs/adr/0001-layers-and-direct-data-access.md
date: 2026-12-08
---

Recommendation: Relational, SQLite, migrations in `src/LabEquipment.Infrastructure/Persistence/Migrations/`; uniqueness and foreign keys are the invariants (ADR 0001). The suite has no method for this node yet.

Comment: confirmed: SQLite; schema changes as EF Core migrations, checked by `MigrationsTests`, approved by the
maintainer in the pull request.
