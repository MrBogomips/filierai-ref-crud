---
id: t-0003
title: Describe the application project in its project file
source: github#11
category: backend
status: active
threshold:
  floor: medium
  rules:
    - fr-dependencies
  proposed: medium
  reason: The change edits a .csproj file, which the fr-dependencies floor rule sets at medium; nothing else carries more risk.
  confirmed: medium
  confirmed_by: person:maintainer
  confirmed_at: 2026-12-09T23:06:27Z
  reassessments: 0
chain:
  - analysis
  - specification
  - implementation
  - review
  - merge
phase: implementation
round: 1
steps:
  - phase: analysis
    state: passed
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
    - dh-0002
    - dh-0004
  canonical: []
  paths:
    - src/LabEquipment.Application/LabEquipment.Application.csproj
  size: 1
branch: task/t-0003-describe-the-application-project-in-its
suspended_for: []
---

# t-0003 · Describe the application project in its project file

Status: active, in implementation, round 1.
