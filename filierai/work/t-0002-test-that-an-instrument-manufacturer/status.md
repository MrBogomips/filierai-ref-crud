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
  confirmed: null
  confirmed_by: null
  confirmed_at: null
  reassessments: 0
chain: []
phase: null
round: 1
steps: []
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
  size: 10
branch: task/t-0002-test-that-an-instrument-manufacturer
suspended_for: []
---

# t-0002 · Test that an instrument manufacturer over 100 characters is rejected

Status: waiting.
