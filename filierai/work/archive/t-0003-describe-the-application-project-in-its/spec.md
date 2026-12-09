---
task: t-0003
criteria:
  - id: ac-1
    text: "Evaluating the `Description` property of `src/LabEquipment.Application/LabEquipment.Application.csproj` (for example `dotnet msbuild src/LabEquipment.Application/LabEquipment.Application.csproj -getProperty:Description`) returns exactly `Use cases and contracts of the lab equipment service.`, full stop included."
    proof: story
    ref: src/LabEquipment.Application/LabEquipment.Application.csproj
  - id: ac-2
    text: "`git diff --name-only origin/main...HEAD` on the task's branch lists only `src/LabEquipment.Application/LabEquipment.Application.csproj`."
    proof: story
  - id: ac-3
    text: "`git diff origin/main...HEAD -- src/LabEquipment.Application/LabEquipment.Application.csproj` adds the single `<Description>` line and removes or changes no other line."
    proof: story
    ref: src/LabEquipment.Application/LabEquipment.Application.csproj
---

# t-0003 · Describe the application project in its project file

Source: github#11. It asks for one thing, a `Description` property in
`src/LabEquipment.Application/LabEquipment.Application.csproj` with the text "Use cases and contracts of the lab
equipment service.", and states "Nothing else changes".

- **ac-1** covers the property and its text. The proof is a story: the property is metadata with no behaviour and
  nothing in `tests/` reads it, so the plan adds no test. The reviewer evaluates the property with MSBuild (or reads
  the project file) and compares the value with the issue's text character for character.
- **ac-2** and **ac-3** cover "Nothing else changes": no other file in the branch differs from the integration
  branch (no package or project reference, no build setting, no source file, no regenerated
  `contract/openapi.json`), and within the project file the only change is the added line. Both compare against
  `origin/main`, the remote's integration branch, since the local `main` may be behind.

Placement inside the `PropertyGroup` (the plan puts it first, before the doc-comment comment, indented like its
siblings) is the plan's choice, not a requirement of the source; it is not a criterion. The gates of the declared
decisions (dh-0001 `./check.sh`, dh-0002 architecture review, dh-0004 supply-chain checks) apply through the line's
checks and are not restated here.

Material: `plan.md` in the task's state folder, github#11, the current project file (one `PropertyGroup` holding
`GenerateDocumentationFile` and `NoWarn`).
