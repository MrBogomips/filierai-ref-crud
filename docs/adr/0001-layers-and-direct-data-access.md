---
id: "0001"
title: "Layers with application services and direct data access"
status: "accepted"
date: "2026-12-08"
deciders: "maintainer"
rule: "Api calls Application services; each store commits its change in one statement; no repository, unit of work, mediator or domain model."
scope: [backend]
tags: [layering, data-access, transactions]
last_reviewed: "2026-12-08"
realizes: ["CA-D2", "CA-D4", "CA-A1", "CA-A2"]
---

# 0001. Layers with application services and direct data access

## Status

**Accepted** — 2026-12-08 — maintainer

## Context

- The service is a CRUD register of sites, instruments and maintenance tasks, with no domain invariants beyond
  unique values and references between records (`README.md`).
- Every change touches one table and one record; no use case writes two records together
  (`src/LabEquipment.Application/*/*Service.cs`).
- The database enforces uniqueness and foreign keys (`src/LabEquipment.Infrastructure/Persistence/Configurations.cs`).
- The project is a thin reference for the suite: its structure is read as the canonical example of a CRUD backend.

## Decision drivers

- Fewest moving parts per use case: a reader follows a request through at most endpoint, service and store.
- Each change commits or fails as a whole.
- Layer dependencies checked by a test, not by convention.
- Constraint violations reach the client as 400 or 409, never as 500.

## Options considered

- **Application services over stores that own the transaction (chosen)**: one class per resource, one statement
  per change; enough while no use case writes more than one record.
- **Handlers behind a mediator, with a pipeline and a unit of work**: uniform cross-cutting concerns and multi-record
  transactions, at the cost of a dispatcher and a unit of work no use case needs; rejected.
- **Repositories over a domain model**: protects invariants the model does not have; rejected.
- **Endpoints using the `DbContext` directly**: fewest files, but data access and error translation leak into the
  web layer and cannot be tested by architecture tests; rejected.

## Decision

1. Three projects: `LabEquipment.Api`, `LabEquipment.Application`, `LabEquipment.Infrastructure`; references point
   inwards only. Application references neither EF Core nor ASP.NET Core; Api does not reference EF Core.
2. Each resource has one application service, which calls a store interface owned by Application.
3. A store commits each change in one statement (`SaveChanges` for inserts and updates, `ExecuteDelete` for
   deletes) and translates constraint violations into a `Failure`; other database errors propagate.
4. No repository, unit-of-work, mediator or domain model.
5. Invariants are database constraints; the shape of a request is validated by attributes on the request
   contracts, in the request pipeline, not in the services.

## Consequences

**Positive**

- A use case is three small files, easy to read and to copy as a reference.
- Transactions need no explicit handling: one statement is one transaction.

**Negative, accepted**

- A use case that writes two records atomically does not fit: it needs a new ADR (CA-A1 is waived while no such
  use case exists).
- Cross-cutting concerns beyond validation (authorization, logging of outcomes) have no pipeline of their own yet.
- Business rules that are not database constraints have no designated home.

**Risks and mitigations**

- Logic drifting into services as the register grows: review with `eng-skills:clean-architecture-reviewer`.

## Verification

`tests/LabEquipment.Api.Tests/ArchitectureTests.cs` checks rule 1. Constraint translation (rule 3) is covered by the
endpoint tests that expect 400 and 409. Rules 2, 4 and 5 are left to review.

## When to revisit

A use case that must write more than one record atomically, or a business rule the database cannot express.

## References

- `AGENTS.md`, section Layers.
- eng-skills clean-architecture rules CA-D2, CA-D4, CA-A1, CA-A2.
