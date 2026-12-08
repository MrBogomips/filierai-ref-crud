---
pattern: contract-checks-ci
rules: [API-C1, API-C2, API-S2, API-S3]
reference: .github/workflows/ci.yml:29
commit: 82db524
area: backend
status: confirmed
adr: []
verification: [.github/workflows/ci.yml:49, .github/workflows/ci.yml:52, .github/workflows/ci.yml:55]
owner: maintainer
applies_to: every pull request and every push to main
not_applies_to: local runs of ./check.sh, which do not run the contract checks
last_reviewed: 2026-12-08
---

## When

The `contract` job runs `drift`, `compat` against the base branch and `errors` of
`.eng-skills/api-design/api_contract.py`, and fails when a check fails or cannot run.

## When not

`compat` has nothing to compare while the base branch has no contract: its pass is then vacuous.

## Notes

`compat` needs `oasdiff`, installed in the job at a fixed version.
