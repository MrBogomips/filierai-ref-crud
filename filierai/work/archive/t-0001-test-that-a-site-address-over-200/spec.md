---
task: t-0001
criteria:
  - id: ac-1
    text: A test in tests/LabEquipment.Api.Tests/SiteEndpointsTests.cs shows that POST /sites with an address of 201 characters answers with the validation problem the other fields give, a 400 application/problem+json body with an errors entry for address.
    proof: test
    ref: tests/LabEquipment.Api.Tests/SiteEndpointsTests.cs
  - id: ac-2
    text: The task's branch changes no file under src/ compared with origin/main.
    proof: story
---

Source: github#9. `SiteRequest.Address` carries `[StringLength(200)]`
(`src/LabEquipment.Application/Sites/SiteContracts.cs:11`), and no test shows what `POST /sites` answers when the
address is longer.

The issue asks for one thing and states one expectation:

- The test goes in `tests/LabEquipment.Api.Tests/SiteEndpointsTests.cs`, and the answer it asserts is "the
  validation problem the other fields give" (ac-1). The existing reference is
  `Post_without_a_name_returns_a_validation_problem`, which asserts
  `AssertValidationError("name")` (`tests/LabEquipment.Api.Tests/Support/Http.cs:56`): a 400 problem details body
  with an `errors` entry for the field. The new test asserts the same for `address`, with an address one character
  over the limit (201) and an otherwise valid request, so the address is the only reason for the rejection.
- "No change to production code is expected" (ac-2): the branch leaves `src/` untouched. If the test fails against
  the current code, that is a finding to report, not a fix this task makes (plan, out of scope).

The test runs in `./check.sh` with the rest of the suite.
