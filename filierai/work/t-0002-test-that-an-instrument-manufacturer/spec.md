---
task: t-0002
criteria:
  - id: ac-1
    text: A POST /instruments whose manufacturer is 101 characters long, with every other field valid, answers 400.
    proof: test
    ref: tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs
  - id: ac-2
    text: The body of that 400 answer has the content type application/problem+json.
    proof: test
    ref: tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs
  - id: ac-3
    text: The body of that 400 answer carries a code listed in ErrorCodes.
    proof: test
    ref: tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs
  - id: ac-4
    text: The errors member of that answer has an entry for the manufacturer field.
    proof: test
    ref: tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs
  - id: ac-5
    text: The new test is the last member of InstrumentEndpointsTests, at the end of tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs.
    proof: story
    ref: tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs
  - id: ac-6
    text: "`git diff --name-only origin/main...HEAD` on the task's branch lists no file under src/."
    proof: story
---

# t-0002 · Test that an instrument manufacturer over 100 characters is rejected

Source: github#10. `InstrumentRequest.Manufacturer` allows at most 100 characters
(`[StringLength(100)]`, `src/LabEquipment.Application/Instruments/InstrumentContracts.cs:15-16`), and no test
shows what `POST /instruments` answers when it is longer. The issue asks for that test, in
`tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs` at the end of the file, and fixes the expected answer:
"the validation problem the other fields give". It adds that no change to production code is expected.

- **ac-1 to ac-4**: "the validation problem the other fields give" is what
  `Post_with_a_name_too_long_returns_a_validation_problem` asserts for `name` through `AssertValidationError`
  (`tests/LabEquipment.Api.Tests/Support/Http.cs:56`): status 400, a problem details body (`application/problem+json`)
  with a published `code` (the error-format pattern), and an `errors` entry keyed by the field, compared
  case-insensitively. One test calling `AssertValidationError("manufacturer")` proves all four. 101 is the first
  length over the limit. The request carries every other required field valid (`name`, a unique `serialNumber`, the
  `siteId` of an existing site, `status`), so the manufacturer is the only cause of the 400.
- **ac-5**: the issue's "at the end of the file". The plan
  (`.filierai/line/filierai/work/t-0002-test-that-an-instrument-manufacturer/plan.md`) appends it after
  `Delete_of_an_unknown_instrument_returns_404`, which also keeps every pattern anchor into this file in place. The
  reviewer reads the diff of the file.
- **ac-6**: the issue's "no change to production code is expected". If the test fails against the current code,
  the task stops and reports instead of changing `src/` (plan). The comparison is against `origin/main`, since the
  local `main` may be behind.

The gate of the declared decision (dh-0001, `./check.sh`) applies through the line's checks and is not restated
here. Out of scope, as the plan states: the `PUT` endpoint, the `model` field's same limit, the test helpers, the
pattern files and `contract/openapi.json`.
