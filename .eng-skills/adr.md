---
# Where the register lives, relative to the project root.
adr_dir: docs/adr
archive_dir: docs/adr/archive
# Index file inside adr_dir (and inside archive_dir for the archive index).
index_file: README.md
# ADR file name; group 1 is the ID.
file_pattern: '^(\d{4})-.+\.md$'
# Template: path of the project's own template (an ADR or a file), or none for the skill's structure.
template: none
# Language the ADRs are written in.
language: en
# Field names, alternatives separated by |. rule_field: none when the template has no rule field.
status_field: status
rule_field: rule
scope_field: scope
# Status wording used in this register.
statuses: 'proposed|accepted|rejected|deprecated|superseded by {id}'
# Statuses that take an ADR out of force (superseded, deprecated, rejected).
superseded_pattern: '(?i)superseded|deprecated|rejected'
# Section headings of the skill's structure, in the register's language (template: none only).
headings: 'Status|Context|Decision drivers|Options considered|Decision|Consequences|Verification|When to revisit|References'
consequence_labels: 'Positive|Negative, accepted|Risks and mitigations'
# Index column labels.
labels: 'ADR|Title|Status|Rule|Scope'
# Controlled vocabulary for scope. In a monorepo, one value per area (product or deployable), plus repo.
scope_values: 'repo|backend'
# by-scope: build also writes index-<area>.md per scope value, next to the master index; none otherwise.
area_indexes: none
---

# Tailoring: adr

How this project keeps its architecture decision records. Read by the `adr` skill and the `adr-reviewer`
agent; the `adr-config` block is also read by `adr_index.py`. Edit the values, keep the keys.

## Register scope

Decisions about the product: architecture, design and contracts of the API. Out of scope: tools and working
practices (formatters, editor and CI conventions, AI tooling, plugins, team procedures), which go in
`AGENTS.md`, project settings or project skills.

## Wiring

The `## Architecture decisions` section of `AGENTS.md` points to the index, `docs/adr/README.md`.

## Notes

The maintainer accepts ADRs. One product, one register: no areas.
