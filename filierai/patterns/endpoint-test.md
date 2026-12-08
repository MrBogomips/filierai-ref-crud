---
pattern: endpoint-test
rules: []
reference: tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs:7
commit: 7f6112f
area: backend
status: confirmed
adr: [docs/adr/0001-layers-and-direct-data-access.md]
verification: [tests/LabEquipment.Api.Tests/Support/ApiFactory.cs:14]
owner: maintainer
applies_to: behaviour of the API, one test class per resource
not_applies_to: architecture and migration tests
last_reviewed: 2026-12-08
---

## When

A behaviour of the API is tested in-process over HTTP: an xUnit v3 class with `IClassFixture<ApiFactory>`, one
client, records created through the API with unique values (`Unique.Name`), one behaviour per test, named as a
sentence. Write it first and see it fail.

## When not

No test doubles for stores or services, and never the EF Core in-memory provider: `ApiFactory` runs the real API
on a migrated in-memory SQLite database, so constraints are real.

## Notes

Errors are asserted as problem details with `AssertProblem` and `AssertValidationError`
(`tests/LabEquipment.Api.Tests/Support/Http.cs`), on the status code and the invalid field.
