---
task: t-0001
declares:
  decisions: [dh-0001]
  canonical: []
  paths: ["tests/LabEquipment.Api.Tests/SiteEndpointsTests.cs"]
  size: 12
  changes_line: false
---

Source: github#9. `SiteRequest.Address` carries `[StringLength(200)]`
(`src/LabEquipment.Application/Sites/SiteContracts.cs:11`), and no test shows what `POST /sites` answers when the
address is longer.

The change adds one test to `tests/LabEquipment.Api.Tests/SiteEndpointsTests.cs`, named as a sentence (for example
`Post_with_an_address_over_200_characters_returns_a_validation_problem`). It posts a site with a unique name and an
address of 201 characters and asserts `AssertValidationError("address")`, which checks a 400
`application/problem+json` body with a published `code` and an `errors` entry for the field. This follows the
existing `Post_without_a_name_returns_a_validation_problem`. Running `./check.sh` covers it (`c-build-test`, dh-0001).

Patterns that govern the file, followed but not touched: `patterns/endpoint-test` (in-process test through
`ApiFactory`, one behaviour per test, errors asserted with the `Http` helpers), `patterns/validation` (the length
rule lives as an attribute on the request contract and runs in the request pipeline) and `patterns/error-format`
(the 400 body is problem details with a code from `ErrorCodes`). The changed file is not the reference or a
verification of any pattern, so `canonical` is empty.

Out of scope: any change under `src/` or `contract/`, the `Support/` helpers, and `PUT /sites/{id}`. If the new
test fails, fixing the production code is not part of this task. Touching `SiteContracts.cs` falls in the
`public-contracts` structural category, so that would need a reassessment, not a silent widening of this plan.
