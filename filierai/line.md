---
max_parallel: 1
state_branch: filierai-line
integration:
  branch: main
  method: squash
conflict_strategy:
  mode: decision-locks
  decision: dh-0012
reassessment: false

thresholds: [low, medium, high, structural]

floor_rules:
  - id: fr-structural
    when: structural-category
    floor: structural
  - id: fr-canonical
    when: canonical-file
    floor: high
  - id: fr-line-folder
    when: line-folder
    floor: high
  - id: fr-migration
    when: migration
    paths: ["src/LabEquipment.Infrastructure/Persistence/Migrations/**"]
    floor: high
  - id: fr-dependencies
    when: dependency-manifest
    paths: ["**/*.csproj", "Directory.Packages.props", "Directory.Build.props", "dotnet-tools.json", "global.json", "nuget.config"]
    floor: medium
  - id: fr-size
    when: size
    over_lines: 400
    floor: medium

gates:
  implementation-exit:
    max_holds: 3

treatments:
  low:
    confirm: auto
    chain: [specification, implementation, review, merge]
    max_reworks: 2
    reviewers: [checks, independent]
    approvals: []
    merge: pull-request
  medium:
    confirm: person
    chain: [analysis, specification, implementation, review, merge]
    max_reworks: 2
    reviewers: [checks, independent, domain]
    approvals: []
    merge: pull-request
  high:
    confirm: person
    chain: [analysis, specification, implementation, review, human-review, merge]
    max_reworks: 3
    reviewers: [checks, independent, domain]
    approvals: [specification]
    merge: pull-request
  structural:
    confirm: person
    chain: [analysis, specification, implementation, review, human-review, merge]
    max_reworks: 3
    reviewers: [checks, independent, domain, area-owner]
    approvals: [specification]
    requires_decision: true
    merge: pull-request-codeowners
---

# The line

One task at a time. A task of the lowest threshold is confirmed by the tool; every other threshold is confirmed by
the maintainer. Every task reaches `main` through a pull request the maintainer approves.
