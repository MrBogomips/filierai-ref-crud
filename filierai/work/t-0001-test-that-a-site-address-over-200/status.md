---
id: t-0001
title: Test that a site address over 200 characters is rejected
source: github#9
category: backend
status: active
threshold:
  floor: low
  rules: []
  proposed: low
  reason: One test of about 12 lines in a single test file that is no pattern's reference or verification; no structural decision, no src, contract, migration or dependency change, so no floor rule applies.
  confirmed: low
  confirmed_by: tool
  confirmed_at: 2026-12-09T23:01:16Z
  reassessments: 0
chain:
  - specification
  - implementation
  - review
  - merge
phase: implementation
round: 1
steps:
  - phase: specification
    state: passed
  - phase: implementation
    state: active
    round: 1
  - phase: review
    state: pending
    round: 1
  - phase: merge
    state: pending
depends_on: []
blocked_by: []
declares:
  changes_line: false
  decisions:
    - dh-0001
  canonical: []
  paths:
    - tests/LabEquipment.Api.Tests/SiteEndpointsTests.cs
  size: 12
branch: task/t-0001-test-that-a-site-address-over-200
suspended_for: []
---

# t-0001 · Test that a site address over 200 characters is rejected

Status: active, in implementation, round 1.
