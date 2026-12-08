---
pattern: error-format
rules: [API-S2, API-S3]
reference: src/LabEquipment.Api/Endpoints/ErrorCode.cs:12
commit: 82db524
variant: application/problem+json
area: backend
status: confirmed
adr: []
verification: [tests/LabEquipment.Api.Tests/OpenApiTests.cs:28, tests/LabEquipment.Api.Tests/OpenApiTests.cs:55, tests/LabEquipment.Api.Tests/OpenApiTests.cs:66]
owner: maintainer
applies_to: every 4xx and 5xx response of the API
not_applies_to: successful responses
last_reviewed: 2026-12-08
---

## When

Every error body is `application/problem+json` with a `code` from `ErrorCodes`; the framework's own bodies get
theirs in `CustomizeProblemDetails`, and the contract lists the codes as an enum.

## When not

No anonymous object, plain string or bare status in an error path.

## Notes

A published code is never renamed or reused.
