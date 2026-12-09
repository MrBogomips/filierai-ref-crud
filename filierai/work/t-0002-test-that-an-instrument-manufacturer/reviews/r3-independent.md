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

The net diff of `task/t-0002-test-that-an-instrument-manufacturer` from `origin/main` adds one test,
`Post_with_a_manufacturer_too_long_returns_a_validation_problem`, at the end of
`tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs`. Nothing else changes.

- ac-1 to ac-4: the test sends `POST /instruments` with a 101-character `manufacturer` and a valid `name`, a unique
  `serialNumber` (`Unique.Name`), the `siteId` of a site created through the API, and `status`. It then calls
  `AssertValidationError("manufacturer")`. That helper (`Support/Http.cs:46-61`) asserts status 400
  (ac-1), media type `application/problem+json` (ac-2), a `code` contained in `ErrorCodes.All` (ac-3), and an
  `errors` entry whose name matches `manufacturer` case-insensitively (ac-4). The test passes when run alone
  (`out/ac-1.txt` to `out/ac-4.txt`, the same command run once per criterion). The full `./check.sh` also passes
  (76/76, `out/check.txt`).
- To check that the test proves the manufacturer limit and not something weaker, I raised it to
  `[StringLength(200)]` in `InstrumentContracts.cs:15` for one run. The test then failed on `Expected: BadRequest`
  (`out/mutation-limit-200.txt`). Afterwards I reverted the source and the `contract/openapi.json` that the build
  had regenerated, and the worktree is clean.
- ac-5: the hunk is appended after `Delete_of_an_unknown_instrument_returns_404`, before the class's closing brace
  (`out/ac-5.txt`).
- ac-6: `git diff --name-only origin/main...HEAD` lists only the test file (`out/ac-6.txt`).

Pattern `endpoint-test`: the test runs on the class's `IClassFixture<ApiFactory>` through the shared `_client`.
It creates its records through the API with unique values, tests one behaviour, has a sentence name, and asserts
errors with `AssertValidationError`. This answers the reason the earlier human review was rejected: the
separate factory from commit 085b233 is gone from the net diff.

Remarks, none of which needs a fix:
- The request body is written inline instead of reusing the class's `Body(...)` helper, so `model` and
  `commissionedOn` are left out. Both are optional, and the test still makes the manufacturer the only invalid
  field.
- The branch has three commits: the original, the move to its own factory, and the move back to the class fixture.
  A squash merge would hide the back-and-forth. The net diff is clean either way.
