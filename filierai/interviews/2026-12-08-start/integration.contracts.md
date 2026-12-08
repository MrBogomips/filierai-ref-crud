---
node: integration.contracts
outcome: decided
answer: code-first
reason: null
author: maintainer
area: backend
method: eng-skills:api-design
delegated_to: null
decision: dh-0011
adr: null
date: 2026-12-08
---

Recommendation: `code-first`, as the api-design tailoring sets it (`contract_source: code`). The build writes
`contract/openapi.json`, committed with the code; `info.version` is the contract version and a breaking change needs
a new major. CI guards it with the contract checks (dh-0011).

Comment: left open at the start interview until the api-design tailoring for V1 landed; decided with it.
