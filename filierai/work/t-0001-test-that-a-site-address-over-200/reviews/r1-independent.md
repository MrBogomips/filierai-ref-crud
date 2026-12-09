---
task: t-0001
reviewer: independent
findings: 0
criteria:
  - {id: ac-1, verdict: satisfied, evidence: out/ac-1.txt}
  - {id: ac-2, verdict: satisfied, evidence: out/ac-2.txt}
---

No findings.

ac-1: `Post_with_an_address_over_200_characters_returns_a_validation_problem` in
`tests/LabEquipment.Api.Tests/SiteEndpointsTests.cs` posts an otherwise valid request (a unique valid name) with a
201-character address and calls `AssertValidationError("address")`. That is the same assertion as the reference
test `Post_without_a_name_returns_a_validation_problem`: status 400, media type `application/problem+json`, a `code`
from `ErrorCodes`, and an `errors` entry for the field. I ran the test alone and it passes (out/ac-1.txt).

To check that the test actually tests the limit, I made a mutation in a throwaway copy outside the worktree
(`git archive HEAD`): I changed `[StringLength(200)]` on `SiteRequest.Address` to `[StringLength(500)]` and ran the
test again. It failed, because the API returned 201 Created and inserted the row. So the test catches a missing or
loosened limit. I deleted the copy afterwards.

ac-2: `git diff --name-only origin/main...HEAD` lists only
`tests/LabEquipment.Api.Tests/SiteEndpointsTests.cs`, and the diff restricted to `src/` is empty (out/ac-2.txt).

Remarks:
- `./check.sh` passes in the worktree: formatting, Release build and all 75 tests (log in check.log, next to this
  file).
- The diff is a single commit, `test(sites): ...`, which follows Conventional Commits. It touches nothing outside the
  task.
- The worktree is clean after the review. Only gitignored build output was produced.
