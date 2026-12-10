---
format: "0.1"
taxonomy: "0.5"
plugins:
  - {name: eng-skills, version: 0.11.0, contract: "0.3", status: ok}
  - {name: ui-skills, version: null, contract: null, status: not-installed}
  - {name: sec-skills, version: 0.1.0, contract: "0.3", status: ok}
  - {name: ops-skills, version: 0.1.0, contract: "0.3", status: ok}
phases:
  - {id: start, status: approved, approved_by: maintainer, date: 2026-12-08}
  - {id: backend-reference, status: approved, approved_by: maintainer, date: 2026-12-08}
---

# FilierAI

FilierAI setup of V1, the equipment register: a layered CRUD backend with a REST API, owned by the maintainer.

## What it covers

- The decisions of the start interview (taxonomy 0.5) in `interviews/2026-12-08-start/`; product decisions as ADRs
  in `docs/adr/`.
- The checks each change needs, by path, with the build, the supply-chain checks and the reviewers of eng-skills and
  ops-skills.
- The patterns of the backend reference feature, written in the `backend-reference` phase.
- The API contract, generated from the code and guarded by the contract checks of the eng-skills `api-design`
  skill (dh-0011), with its patterns.

## What it does not cover

- The frontend: V1 has no user interface, and ui-skills is not installed.
- Authentication, authorization, audit and identity: skipped in V1.
- Open: hosting (V1 is not deployed), SBOM and known vulnerabilities, the pipeline guard job and the required
  checks on `main`.

## Artifacts

| Artifact | Realizes |
|---|---|
| filierai/roles.md, .github/CODEOWNERS | dh-0008 |
| filierai/line.md | dh-0012 |
| filierai/checks.md | dh-0001, dh-0002, dh-0003, dh-0004, dh-0005, dh-0006, dh-0011 |
| docs/adr/0001-layers-and-direct-data-access.md | interviews/2026-12-08-start/code.application-layer, interviews/2026-12-08-start/domain.invariants |
| .eng-skills/adr.md | interviews/2026-12-08-start/code.application-layer |
| .eng-skills/clean-architecture.md | docs/adr/0001-layers-and-direct-data-access.md |
| .ops-skills/delivery.md | interviews/2026-12-08-start/platform.pipeline |
| .sec-skills/supply-chain.md, .sec-skills/scripts/supply_chain.py | dh-0004 |
| AGENTS.md, sections Architecture decisions and FilierAI | dh-0007, docs/adr/0001-layers-and-direct-data-access.md |
| filierai/patterns/endpoint.md | interviews/2026-12-08-start/integration.api-style, docs/adr/0001-layers-and-direct-data-access.md |
| filierai/patterns/persistence-errors.md | interviews/2026-12-08-start/tactical.persistence, docs/adr/0001-layers-and-direct-data-access.md |
| filierai/patterns/validation.md | interviews/2026-12-08-start/domain.invariants, interviews/2026-12-08-start/code.cross-cutting |
| filierai/patterns/endpoint-test.md | interviews/2026-12-08-start/testing.integration, interviews/2026-12-08-start/testing.unit |
| .eng-skills/api-design.md, .eng-skills/api-design/api_contract.py | dh-0011 |
| contract/openapi.json, the contract job in .github/workflows/ci.yml | dh-0011 |
| AGENTS.md, section API contract | dh-0011 |
| filierai/patterns/contract-from-code.md | interviews/2026-12-08-start/integration.contracts |
| filierai/patterns/error-format.md | interviews/2026-12-08-start/integration.api-style |
| filierai/patterns/contract-checks-ci.md | dh-0011 |
