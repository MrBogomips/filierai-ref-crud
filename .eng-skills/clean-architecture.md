# Tailoring: clean-architecture

How this project applies clean architecture. Read by the `clean-architecture` skill and the
`clean-architecture-reviewer` agent. Edit the values, keep the keys.

```ca-config
# Stack of the code (the pattern files give .NET shapes; other stacks follow the contracts).
stack: dotnet
# Layout: vertical-slices (one folder per use case inside each module) or layered (domain, application,
# infrastructure folders or projects).
layout: layered
# Source folder per module, as module: path.
modules:
  - LabEquipment: src
# Domain model: yes when entities or aggregates guard their own invariants (ddd-architect applies too); no for
# CRUD code, including business rules scattered in controllers and services over plain records (no DDD advice).
domain_model: no
# Where the project's ADRs live; decisions go to the adr skill.
adr_dir: docs/adr
# Folder of the pattern reference files, one per adopted pattern (assets/pattern-reference.md in the skill).
pattern_refs: filierai/patterns
# Language of the documents this skill writes.
language: en
```

## Pattern choices

The local choices of each pattern, as this project makes them (ADR 0001). Waivers belong in ADRs, not here.

- Dispatcher and pipeline: none; endpoints call one application service per resource
- Unit of work: none; each store commits its change in one statement (`SaveChanges` or `ExecuteDelete`)
- Validation: data annotations on the request contracts, run by the request pipeline
- Command results: `Outcome<Guid>` on create, `Outcome` on update and delete
- Ports: `src/LabEquipment.Application/*/I*Store.cs`; adapters: `src/LabEquipment.Infrastructure/Stores/`
- Persistence errors: translated in the store (`ConstraintErrors`)
- Architecture tests: own reflection tests on assembly references (`ArchitectureTests`)
