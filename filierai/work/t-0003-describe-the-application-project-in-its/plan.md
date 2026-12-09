---
task: t-0003
declares:
  decisions: [dh-0001, dh-0002, dh-0004]
  canonical: []
  paths: ["src/LabEquipment.Application/LabEquipment.Application.csproj"]
  size: 1
  changes_line: false
---

Add one MSBuild property to the existing `PropertyGroup` of
`src/LabEquipment.Application/LabEquipment.Application.csproj`:

    <Description>Use cases and contracts of the lab equipment service.</Description>

That is the whole change (github#11): one line in one file. No package reference, project reference, build setting
or source file changes, and no test is added or changed, since the property is assembly and package metadata with
no behaviour to test. `contract/openapi.json` must not change: the Application project's description does not feed
the OpenAPI document.

Governing decisions, from the checks the path selects:
- dh-0001: `./check.sh` must pass (c-build-test, `src/**`).
- dh-0002: clean architecture review on production code (c-review-architecture, `src/**`).
- dh-0004: supply chain checks `pinned-versions` and `declared-sources` (`**/*.csproj`); both must stay green,
  as no version or source is added.

No pattern governs the file: the patterns cover endpoints, endpoint tests, validation, persistence errors, the
error format and the contract, and none of their references or scopes is the Application project file.

Out of scope: descriptions for the other projects (`LabEquipment.Api`, `LabEquipment.Infrastructure`, the test
projects), any other package metadata (`Authors`, `PackageId`, versioning), and moving properties into
`Directory.Build.props`.
