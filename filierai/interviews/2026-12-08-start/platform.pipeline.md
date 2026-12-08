---
node: platform.pipeline
outcome: decided
answer: "one stage, ./check.sh on every pull request and every push to main; no path filters; one blocking gate, build-and-test"
reason: null
author: maintainer
area: backend
method: ops-skills:delivery
delegated_to: null
decision: dh-0001
adr: null
date: 2026-12-08
---

Recommendation from the delivery skill, measured on 11 runs: wall clock p50 47 s, p95 66 s; job `check` p50 44 s;
12 billable minutes; no duplicate runs, no scope misses. One service and a job under a minute: change scoping does
not pay. Open, for a separate change: the `delivery_gates.py` guard job and required checks on `main` (OPS-D1,
OPS-D2). Security policy `report`; platform actions pinned by tag.

Comment: confirmed.
