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

Reviewed branch `task/t-0002-test-that-an-instrument-manufacturer` at `085b233`, against `origin/main`.

## Findings

None.

## Proofs

- ac-1 to ac-4: the new test `Post_with_a_manufacturer_too_long_returns_a_validation_problem` runs on its own
  with `--filter-method` and passes (total 1, succeeded 1). It sends a 101-character `manufacturer` with a unique
  `name` and `serialNumber`, the `siteId` of a site it creates first, and `status` `InService`. It then calls
  `AssertValidationError("manufacturer")`, which checks status 400 (ac-1), the media type
  `application/problem+json` (ac-2), a `code` in `ErrorCodes.All` (ac-3) and an `errors` entry for the field,
  compared case-insensitively (ac-4) (`tests/LabEquipment.Api.Tests/Support/Http.cs:45-63`). The output names only
  the test assembly, so the filter on the command line identifies the test. `out/mutation-limit-raised.txt`
  names it in its failure output. I ran the same command once per criterion.
- To show the test fails when the behaviour is missing, I changed the manufacturer limit in
  `src/LabEquipment.Application/Instruments/InstrumentContracts.cs:15` from `StringLength(100)` to
  `StringLength(200)` in the worktree. The test then failed with `Expected: BadRequest`
  (`out/mutation-limit-raised.txt`). I reverted that edit and the `contract/openapi.json` the build regenerated,
  then rebuilt. `git status --short` is empty at `085b233`.
- ac-5: the diff of the file adds only the new test, right after `Delete_of_an_unknown_instrument_returns_404`, and
  the file ends with its closing brace (`out/ac-5.txt`).
- ac-6: `git diff --name-only origin/main...HEAD` lists only
  `tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs` (`out/ac-6.txt`).
- `./check.sh` passes: format, Release build and 76 tests (`out/check.txt`).

## Remarks

- What this round fixes: the round 1 rejection is in the task's state (`events.yml`, seq 24, `person:maintainer`;
  `out/human-rejection-r1.txt`). As that rejection requires, the new test builds its own host with
  `new WebApplicationFactory<Program>().WithWebHostBuilder(...)`. It does not use the `ApiFactory` injected into
  the class. The host uses a private shared-cache in-memory SQLite database named with `Unique.Name`, kept alive by
  an open connection and migrated at startup through `Database:MigrateOnStartup`. That connection string does
  reach `Program.cs:11`: after the runs, no on-disk `lab-equipment.db*` file exists anywhere in the worktree,
  `bin/` and `obj/` included (`out/no-on-disk-db.txt`). The database is real SQLite, not the EF Core in-memory
  provider.
- Pattern conflict, not counted as a finding: the `endpoint-test` pattern (`filierai/patterns/endpoint-test.md`,
  reference `InstrumentEndpointsTests.cs:7`) and the Tests section of the project instructions say endpoint tests
  go through `ApiFactory`. This test does not. The person in human review required the deviation, and the spec puts
  pattern files and test helpers out of scope, so no change within t-0002 could satisfy both. The class now holds
  one test that departs from its own reference pattern. The maintainer should either amend the pattern to allow it
  or record why this test is an exception. That is outside this task.
- The new test uses fully qualified type names (`Microsoft.Data.Sqlite.SqliteConnection`,
  `Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program>`) instead of `using` directives. This is
  cosmetic and needs no fix.
