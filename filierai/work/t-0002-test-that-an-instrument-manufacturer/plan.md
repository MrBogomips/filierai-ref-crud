---
task: t-0002
declares:
  decisions: [dh-0001]
  canonical: [patterns/endpoint-test, patterns/validation, patterns/error-format, patterns/endpoint, patterns/persistence-errors]
  paths: ["tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs"]
  size: 18
  changes_line: false
---

Source: github#10. `InstrumentRequest.Manufacturer` allows at most 100 characters and no test shows what
`POST /instruments` answers when it is longer. The answer must be the validation problem the other fields give; no
change to production code is expected.

## How the change is made

One test, appended as the last member of `InstrumentEndpointsTests`, after
`Delete_of_an_unknown_instrument_returns_404` (closing brace of the class now at line 207):

- Name: `Post_with_a_manufacturer_too_long_returns_a_validation_problem`, a `[Fact]`.
- Arrange: `var site = await _client.CreateSite();`.
- Act: `using var response = await _client.Post("/instruments", new { ... });` with an inline anonymous body that
  carries every required field valid, so the only error is the one under test: `name = Unique.Name("instrument")`,
  `serialNumber = Unique.Name("SN")`, `manufacturer = new string('x', 101)`, `siteId = site.Id`,
  `status = "InService"`. The inline body follows `Post_with_an_undefined_status_returns_400` (lines 95-101);
  unique values follow `Body` (lines 13-14), so the test never collides on the unique serial number.
- Assert: `await response.AssertValidationError("manufacturer");`, as
  `Post_with_a_name_too_long_returns_a_validation_problem` (lines 78-86) does for `name`.
  `AssertValidationError` (`tests/LabEquipment.Api.Tests/Support/Http.cs:56`) checks status 400,
  `application/problem+json`, a `code` from `ErrorCodes`, and an `errors` entry whose key equals the field
  case-insensitively, so the error-format pattern is covered by the same call.

101 is the first length over the limit: `[StringLength(100)]` on `Manufacturer`
(`src/LabEquipment.Application/Instruments/InstrumentContracts.cs:15-16`), validated in the request pipeline by
`AddValidation` (`src/LabEquipment.Api/Program.cs:21`) before the endpoint runs, so the store and the database are
not reached.

The test is written first and run (endpoint-test: "write it first and see it fail"). It is expected to pass at once,
because the behaviour already exists; that is the purpose of the task, which closes a gap in the verifications. If it
fails, stop and report: a change to production code is outside this task and needs a new task.

## Existing code it follows

- `endpoint-test` (`filierai/patterns/endpoint-test.md`): the file is its reference (line 7). One behaviour per
  test, named as a sentence, in-process through `ApiFactory`, records created through the API with `Unique.Name`,
  errors asserted with `AssertValidationError`.
- `validation` (`filierai/patterns/validation.md`): the behaviour under test, shape rules as attributes on the
  request contract. Its verifications in this file are at lines 61, 79 and 91.
- `error-format` (`filierai/patterns/error-format.md`): the 400 body is problem details with a published `code`.
- `endpoint` (verifications at lines 23 and 115) and `persistence-errors` (lines 107, 115 and 191): not exercised by
  the new test; declared because the file holds their verifications.

## What it must not break

- Line anchors: every pattern anchor into this file (lines 7, 23, 61, 79, 91, 107, 115, 191) sits above the insertion
  point. Appending at the end of the class keeps them all in place, so no pattern file changes. The `commit:` pins
  in the pattern headers stay too: they name the commit on `main` where each pattern was written (#7 re-pointed
  three of them from a branch commit to `a62611b`), not the content of the reference file, which has not changed
  since `7f6112f` and may change without a bump. `changes_line` stays false: nothing under `filierai/` or the
  line's configuration is touched. Nothing above the new test moves: `Body`, its callers and the `using` directives stay as they are
  (the test needs only `Unique` and the `Http` extensions, already imported through
  `LabEquipment.Api.Tests.Support`).
- Formatting: `./check.sh` runs `dotnet format --verify-no-changes`; the test keeps the file's style (four-space
  indent, blank line between arrange, act and assert, trailing comma in the multi-line anonymous object as at
  line 100-101).
- Shared database: the class fixture shares one SQLite database across tests; the unique serial number keeps the
  test independent of order, and the request is rejected before any insert.
- Build: warnings are errors (`Directory.Build.props`); no unused variable or import is introduced.

## Check

`./check.sh` (dh-0001, `c-build-test`, selected by `tests/**`). No other check in `filierai/checks.md` selects the
path, and no structural category applies: the contract checks, the API review and `contract/openapi.json` are not
touched by a test-only change.

## Out of scope

- Production code, including `InstrumentContracts.cs`, the endpoints and `Program.cs`.
- `contract/openapi.json` and `OpenApiTests`.
- The test helpers in `tests/LabEquipment.Api.Tests/Support/` (`Http.cs`, `Builders.cs`, `Unique.cs`, `ApiFactory.cs`).
- `Body` and every existing test in the file.
- The `PUT` endpoint, which validates the same contract, and the `model` field, which has the same untested
  100-character limit: separate tasks if wanted.
- The pattern files under `filierai/patterns/`: no anchor moves. `filierai/patterns/validation.md` cites
  `Program.cs:20` for `AddValidation`, which is now at line 21; that stale anchor is not fixed here.

## Declaration changes

- `size`: 10 -> 18. The test as described is about 17 added lines (blank separator, attribute, signature, braces,
  arrange, act with a seven-line anonymous body, assert). Still far below `fr-size` (400), so the floor does not move.
- Decisions, canonical patterns and paths: unchanged; the one path covers every file the change needs.
