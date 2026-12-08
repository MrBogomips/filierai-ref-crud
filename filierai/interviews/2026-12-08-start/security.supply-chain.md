---
node: security.supply-chain
outcome: decided
answer: scans-only
reason: null
author: maintainer
area: backend
method: sec-skills:supply-chain
delegated_to: null
decision: dh-0004
adr: null
date: 2026-12-08
---

Recommendation from the supply-chain skill: `scans-only`, its three checks (`pinned-versions`, `declared-sources`,
`toolchain`), pinning `exact-version` since there are no lock files. Survey: 7 direct dependencies, all with exact
versions, one source (nuget.org after `<clear />`). The three checks report no findings on the rules verified. SBOM
and known vulnerabilities are outside the skill and stay open.

Comment: confirmed: scans-only, with SBOM and known vulnerabilities open.
