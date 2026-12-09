---
id: t-0002
title: Test that an instrument manufacturer over 100 characters is rejected
source: github#10
category: backend
status: waiting
threshold:
  floor: high
  rules:
    - fr-canonical
  proposed: high
  reason: The only file touched is a canonical file of the declared patterns (endpoint-test reference), so rule fr-canonical sets the floor at high.
  confirmed: high
  confirmed_by: person:maintainer
  confirmed_at: 2026-12-09T23:06:23Z
  reassessments: 0
chain:
  - analysis
  - specification
  - implementation
  - review
  - human-review
  - merge
phase: specification
round: 1
steps:
  - phase: analysis
    state: passed
  - phase: specification
    state: active
  - phase: implementation
    state: pending
    round: 1
  - phase: review
    state: pending
    round: 1
  - phase: human-review
    state: pending
  - phase: merge
    state: pending
depends_on: []
blocked_by: []
declares:
  changes_line: false
  decisions:
    - dh-0001
  canonical:
    - patterns/endpoint-test
    - patterns/validation
    - patterns/error-format
    - patterns/endpoint
    - patterns/persistence-errors
  paths:
    - tests/LabEquipment.Api.Tests/InstrumentEndpointsTests.cs
  size: 18
branch: task/t-0002-test-that-an-instrument-manufacturer
suspended_for: []
---

# t-0002 · Test that an instrument manufacturer over 100 characters is rejected

Status: waiting, in specification, round 1.
