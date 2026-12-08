---
pattern: persistence-errors
rules: [CA-D2]
reference: src/LabEquipment.Infrastructure/Stores/RecordStore.cs:21
commit: ea30ecb
area: backend
status: confirmed
adr: [docs/adr/0001-layers-and-direct-data-access.md]
verification: [tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs:115, tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs:107, tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs:191, tests/LabEquipment.Api.Tests/ArchitectureTests.cs:18]
owner: maintainer
applies_to: data access of a resource, through its store
not_applies_to: database errors other than constraint violations, which propagate as 500
last_reviewed: 2026-12-08
---

## When

A resource's data access is a store in `src/LabEquipment.Infrastructure/Stores/` deriving from `RecordStore<T>`,
behind an `I<Resource>Store` owned by Application (`InstrumentStore`, `Stores.cs:16`). Each change is one
statement; `ConstraintErrors` turns unique, foreign key and dependent-row violations into `Failure.Duplicate`,
`MissingReference` and `InUse`.

## When not

No repository, unit of work or transaction around several statements (ADR 0001); a use case that needs one needs
a new ADR first.

## Notes

Searches build the query in the store and page it with `PageAsync`, ordered by a stable key (`Stores.cs:42`).
