---
task: t-0002
declares:
  decisions: [dh-0001]
  canonical: [patterns/endpoint-test, patterns/validation, patterns/error-format, patterns/endpoint, patterns/persistence-errors]
  paths: ["tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs"]
  size: 10
  changes_line: false
---

Add one test at the end of the class in `tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs`:
`Post_with_a_manufacturer_too_long_returns_a_validation_problem`. It creates a site, posts an instrument whose
`manufacturer` is 101 characters, and asserts the validation problem on the field with
`AssertValidationError("manufacturer")`, as `Post_with_a_name_too_long_returns_a_validation_problem` does for
`name`. The test builds its own request body inline: `Body` and every line above the new test stay untouched.

The test is written first and run. It is expected to pass at once: `InstrumentRequest.Manufacturer` already
carries `[StringLength(100)]` and the request pipeline validates it. If it fails, stop and report: a change to
production code is outside this task.

Patterns that govern the file:
- `endpoint-test`: the file is its reference; the new test follows its shape (one behaviour, named as a sentence,
  through `ApiFactory`).
- `validation`: the behaviour under test; the file holds its verifications at lines 61, 79 and 91.
- `error-format`: the 400 answer is a problem details body.
- `endpoint` (verifications at lines 23 and 115) and `persistence-errors` (lines 107, 115 and 191): not exercised
  by the test, declared because the file holds their verifications.
Appending at the end of the class keeps every one of those line anchors in place, so no pattern file changes.

Check: `./check.sh` (dh-0001, `c-build-test`). No other check selects the path.

Out of scope: production code, `contract/openapi.json`, the test helpers in `tests/LabEquipment.Api.Tests/Support/`,
the `PUT` endpoint, and the `model` field, which has the same untested 100-character limit.
