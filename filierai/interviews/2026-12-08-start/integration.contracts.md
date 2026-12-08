---
node: integration.contracts
outcome: open
answer: null
reason: "decided by the api-design tailoring for V1, which comes in a separate change"
author: maintainer
area: backend
method: none
delegated_to: null
decision: null
adr: null
date: 2026-12-08
---

Recommendation: `code-first`. `/openapi/v1.json` is generated from the code and `OpenApiTests` checks that it lists
every resource; one implicit version, `v1`. Pros: no duplication. Cons: a breaking change passes unless a test sees
it; the test checks the paths, not the schemas. The suite has no method for this node yet.

Comment: left open until the api-design tailoring for V1 lands.
