---
task: t-0002
reviewer: independent
findings: 0
criteria:
  - {id: ac-1, verdict: satisfied, evidence: out/ac-1.txt}
  - {id: ac-2, verdict: satisfied, evidence: out/ac-2.txt}
  - {id: ac-3, verdict: satisfied, evidence: out/ac-3.txt}
  - {id: ac-4, verdict: satisfied, evidence: out/ac-4.txt}
  - {id: ac-5, verdict: satisfied, evidence: out/ac-5.txt}
  - {id: ac-6, verdict: satisfied, evidence: out/ac-6.txt}
---

No findings.

The diff of `task/t-0002-test-that-an-instrument-manufacturer` from `origin/main` is one commit that adds 17 lines
to `tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs`: the test
`Post_with_a_manufacturer_too_long_returns_a_validation_problem`.

- ac-1 to ac-4: the test posts `name`, a unique `serialNumber`, `siteId` of a site it has just created,
  `status = "InService"` and `manufacturer = new string('x', 101)`. It then calls
  `AssertValidationError("manufacturer")` (`tests/LabEquipment.Api.Tests/Support/Http.cs`). That helper checks
  status 400, media type `application/problem+json`, that the `code` member is in `ErrorCodes.All`, and that
  `errors` has an entry named `manufacturer` (case-insensitive). So it checks each criterion directly. I ran the
  test on its own once per criterion and it passed every time (out/ac-1.txt to out/ac-4.txt).
- I also checked that the test depends on the limit. I changed `[StringLength(100)]` on `Manufacturer` to 200
  for a moment, and the test failed (out/mutation-limit-lifted.txt). Then I put the source back, and also the
  `contract/openapi.json` that the build had rewritten.
- ac-5: the added method comes after `Delete_of_an_unknown_instrument_returns_404`, and only the closing brace
  of the class follows it (out/ac-5.txt).
- ac-6: `git diff --name-only origin/main...HEAD` lists only the test file (out/ac-6.txt).
- Gate dh-0001: `./check.sh` passes, with 76 tests passing and 0 failing (out/check-sh.txt).

Remarks (no fix needed): the other POST validation tests use the `Body(...)` helper. This test builds its own
anonymous body because `Body` cannot override `manufacturer`. The spec puts the test helpers out of scope, so
this is fine. The body leaves out the optional `model` and `commissionedOn`. The spec only asks for the other
required fields to be valid, and they are.
