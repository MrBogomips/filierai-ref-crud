---
pattern: contract-from-code
rules: [API-C1, API-S1]
reference: src/LabEquipment.Api/LabEquipment.Api.csproj:8
commit: 82db524
variant: info-version
area: backend
status: confirmed
adr: []
verification: [tests/LabEquipment.Api.Tests/OpenApiTests.cs:11, tests/LabEquipment.Api.Tests/OpenApiTests.cs:97, .github/workflows/ci.yml:49]
owner: maintainer
applies_to: the OpenAPI contract of the API, contract/openapi.json
not_applies_to: /health and /openapi/v1.json, which are internal
last_reviewed: 2026-12-08
---

## When

The build of `LabEquipment.Api` writes `contract/openapi.json`; it is committed with the code that changes it.
Transformers in `Program.cs` make the contract say what the code enforces (error codes, required request fields).

## When not

No contract written by hand: the code is the source, and `contract-drift` fails when the two differ.

## Notes

A change that breaks clients needs a new major in `info.version` (`version_policy: info-version`).
