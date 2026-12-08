---
pattern: endpoint
rules: [CA-A3]
reference: src/LabEquipment.Api/Endpoints/InstrumentEndpoints.cs:11
commit: 7f6112f
area: backend
status: confirmed
adr: [docs/adr/0001-layers-and-direct-data-access.md]
verification: [tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs:23, tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs:115, tests/LabEquipment.Api.Tests/OpenApiTests.cs:9]
owner: maintainer
applies_to: HTTP endpoints of a resource of the API
not_applies_to: health checks and the OpenAPI document
last_reviewed: 2026-12-08
---

## When

A resource gets one static class in `src/LabEquipment.Api/Endpoints/` with a `Map<Resource>Endpoints` extension:
a route group, minimal API handlers that call the resource's application service only, and every status declared
with `Produces`/`ProducesProblem` so the OpenAPI document is complete.

## When not

No data access, no validation code and no business rule in an endpoint: those are the store, the contract
attributes and the database (ADR 0001).

## Notes

A command returns its outcome; `POST` then reads the record back for its `201` body and `Location`. A `Failure` maps
to problem details through one `Problem` helper per resource (`Results.ToProblem`), `PUT` and `DELETE` through
`NoContentOr`.
