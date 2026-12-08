---
pattern: validation
rules: [CA-A2]
reference: src/LabEquipment.Application/Instruments/InstrumentContracts.cs:5
commit: 15e628e
area: backend
status: confirmed
adr: [docs/adr/0001-layers-and-direct-data-access.md]
verification: [tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs:61, tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs:79, tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs:91, tests/LabEquipment.Api.Tests/SearchTests.cs:107]
owner: maintainer
applies_to: the shape of request bodies and query parameters
not_applies_to: references and unique values, checked by the database through the store
last_reviewed: 2026-12-08
---

## When

The shape of a request (required fields, lengths, ranges) is written as data annotation attributes on the request
contract in Application, and runs in the request pipeline (`AddValidation`, `Program.cs:20`) before the endpoint.
Required value types are nullable so that a missing field is reported, not defaulted.

## When not

No validation code in endpoints or services, and no check that reads the store: a missing site or a duplicate
serial number comes back from the database as a `Failure`.

## Notes

Query-parameter contracts are the exception: they are public records in `src/LabEquipment.Api/Endpoints/Paging.cs`,
because the validation generator covers public types only, and take their bounds from `PageRequest` in Application.
Enumerations travel as names only (`JsonStringEnumConverter(allowIntegerValues: false)`).
