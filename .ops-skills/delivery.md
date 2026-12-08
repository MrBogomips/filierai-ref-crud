---
security_policy: report
required_checks: []
cost_context: "public repository, GitHub-hosted runners: minutes are free, feedback time is what counts"
platforms: [github-actions]
integration_branch: main
visibility: public
pin_platform_actions: tag
gates:
  - {id: build-and-test, stage: check, blocking: true, rules: []}
---

# delivery

How this project's delivery pipeline is tailored. Written by the `delivery` skill; the keys above are read by
scripts. Meaning of each key: the skill's `references/configuration.md`.

## Notes

- One workflow, one job: `check` runs `./check.sh` (restore, format, Release build, tests) on every pull request and
  on every push to `main`. Every change runs everything: a single service, no change scoping.
- `visibility` comes from `AGENTS.md` ("The repository is public"); `gh` could not be queried when this file was
  written.
- `main` has no branch protection and no rulesets (checked by the maintainer on 2026-12-08), so no check is
  required yet. Open recommendations from the setup survey, for a separate change: add the `delivery_gates.py` guard
  job and make it and `check` required on `main` (OPS-D1, OPS-D2).
