---
checks:
  - id: c-build-test
    when_touching: ["src/**", "tests/**", "*.slnx", "Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "dotnet-tools.json", "check.sh", ".editorconfig"]
    runs: "./check.sh"
    type: computational
    decisions: [dh-0001]
  - id: c-review-architecture
    when_touching: ["src/**"]
    runs: "reviewer: eng-skills:clean-architecture-reviewer"
    type: inferential
    decisions: [dh-0002]
  - id: c-review-delivery
    when_touching: [".github/**", "check.sh", ".ops-skills/**"]
    runs: "reviewer: ops-skills:delivery-reviewer"
    type: inferential
    decisions: [dh-0003]
  - id: c-supply-pinned-versions
    when_touching: ["**/*.csproj", "Directory.Build.props", "Directory.Packages.props", "dotnet-tools.json", ".sec-skills/**"]
    runs: "python3 .sec-skills/scripts/supply_chain.py check pinned-versions"
    type: computational
    decisions: [dh-0004]
  - id: c-supply-declared-sources
    when_touching: ["**/*.csproj", "Directory.Build.props", "nuget.config", "check.sh", ".github/**", ".sec-skills/**"]
    runs: "python3 .sec-skills/scripts/supply_chain.py check declared-sources"
    type: computational
    decisions: [dh-0004]
  - id: c-supply-toolchain
    when_touching: ["global.json", ".sec-skills/**"]
    runs: "python3 .sec-skills/scripts/supply_chain.py check toolchain"
    type: computational
    decisions: [dh-0004]
  - id: c-review-adr
    when_touching: ["docs/adr/**", ".eng-skills/adr.md"]
    runs: "reviewer: eng-skills:adr-reviewer"
    type: inferential
    decisions: [dh-0005]
  - id: c-review-documentation
    when_touching: ["README.md", "AGENTS.md", "docs/**"]
    runs: "reviewer: eng-skills:documentation-reviewer"
    type: inferential
    decisions: [dh-0006]
  - id: c-contract-drift
    when_touching: ["src/LabEquipment.Api/**", "src/LabEquipment.Application/**/*Contracts.cs", "contract/**", ".eng-skills/api-design.md", ".eng-skills/api-design/**"]
    runs: "python3 .eng-skills/api-design/api_contract.py drift"
    type: computational
    decisions: [dh-0011]
  - id: c-contract-compat
    when_touching: ["src/LabEquipment.Api/**", "src/LabEquipment.Application/**/*Contracts.cs", "contract/**"]
    runs: "python3 .eng-skills/api-design/api_contract.py compat"
    type: computational
    decisions: [dh-0011]
  - id: c-contract-errors
    when_touching: ["src/LabEquipment.Api/**", "contract/**"]
    runs: "python3 .eng-skills/api-design/api_contract.py errors"
    type: computational
    decisions: [dh-0011]
  - id: c-review-api
    when_touching: ["src/LabEquipment.Api/Endpoints/**", "src/LabEquipment.Application/**/*Contracts.cs", "contract/**"]
    runs: "reviewer: eng-skills:api-reviewer"
    type: inferential
    decisions: [dh-0011]
structural:
  - category: data-schema
    when_touching: ["src/LabEquipment.Infrastructure/Persistence/Migrations/**", "src/LabEquipment.Infrastructure/Persistence/Configurations.cs"]
  - category: public-contracts
    when_touching: ["src/LabEquipment.Api/Endpoints/**", "src/LabEquipment.Application/**/*Contracts.cs", "contract/**"]
  - category: transaction-boundaries
    when_touching: ["src/LabEquipment.Infrastructure/Stores/**", "src/LabEquipment.Application/**/*Service.cs"]
  - category: security-authorization
    when_touching: ["src/LabEquipment.Api/Program.cs", "src/LabEquipment.Api/appsettings*.json"]
---

# Checks

Which checks a change needs, by the paths it touches. `filierai project checks` selects them and runs the
computational ones with `--run`; an agent may add checks to a change, never remove them.

The ADR index check of the eng-skills `adr` skill runs with the skill when `docs/adr/` changes; the project holds no
copy of its script. `consistency-ordering` has no paths: V1 has no messaging.
