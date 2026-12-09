---
task: t-0003
declares:
  decisions: [dh-0001, dh-0002, dh-0004]
  canonical: []
  paths: ["src/LabEquipment.Application/LabEquipment.Application.csproj"]
  size: 1
  changes_line: false
---

## The change

Add one MSBuild property to the existing, only `PropertyGroup` of
`src/LabEquipment.Application/LabEquipment.Application.csproj`, as github#11 asks ("Nothing else changes"):

    <Description>Use cases and contracts of the lab equipment service.</Description>

Placement: put it as the first element of the `PropertyGroup`, before the comment
`<!-- Doc comments feed the OpenAPI document; ... -->`, so that the comment stays directly above the two properties
it explains (`GenerateDocumentationFile`, `NoWarn`). Indent it like its siblings in this file (4 spaces), keep LF
line endings and the final newline (`.editorconfig`). The text is copied verbatim from the issue, full stop
included.

No package reference, project reference, build setting or source file changes. No test is added or changed: the
property is assembly and package metadata with no behaviour, and nothing in `tests/` reads it (the only
`Description` matches in the code are the domain field of maintenance records, unrelated).

## What it follows

- The project files keep per-project settings in the project file and shared settings in `Directory.Build.props`
  (`AGENTS.md`, Toolchain). A description is per project, so it belongs in the project file, as the issue says.
- No pattern in `filierai/patterns/` governs the file. The only pattern that references a project file is
  `contract-from-code` (`src/LabEquipment.Api/LabEquipment.Api.csproj:8`), and its scope is the Api project's
  OpenAPI generation, not the Application project.

## What it must not break

- dh-0001 (c-build-test, `src/**`): `./check.sh` passes. The build runs with warnings as errors; a `Description`
  property raises no warning.
- dh-0002 (c-review-architecture, `src/**`): no reference is added, so the layer direction the architecture tests
  guard is unchanged; the review should find nothing to report.
- dh-0004 (c-supply-pinned-versions and c-supply-declared-sources, `**/*.csproj`): both stay green.
  `.sec-skills/scripts/supply_chain.py` inspects only `PackageReference`/`GlobalPackageReference` items and
  sources, and none is added.
- `contract/openapi.json` must show no diff after the build. The Api build regenerates it, but its `info` block is
  `title: "LabEquipment.Api | v1"` and `version`, taken from the Api project; the Application project's
  `Description` does not feed it. The contract checks (dh-0011) are not selected: their paths cover only
  `src/LabEquipment.Application/**/*Contracts.cs`, not the project file. No structural category is touched.

## Out of scope

Descriptions for the other projects (`LabEquipment.Api`, `LabEquipment.Infrastructure`, the test project), any
other package metadata (`Authors`, `PackageId`, versioning), moving properties into `Directory.Build.props`, and
reindenting the file to the 2-space width `.editorconfig` sets for `*.csproj`.
