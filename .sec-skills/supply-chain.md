---
pinning: exact-version
sdk_roll_forward: latestFeature
sources:
  - {key: nuget.org, url: "https://api.nuget.org/v3/index.json", origin: setup, decision: null}
script: .sec-skills/scripts/supply_chain.py
script_version: "0.2.0"
---

# Supply chain tailoring

Written by the `supply-chain` skill of sec-skills. The block above is read by the checks in
`.sec-skills/scripts/supply_chain.py`. Change it through the skill: a source added later has `origin: added` and
the identifier of the decision that accepted it in `decision`.

## Notes

- `pinning: exact-version`, chosen by the maintainer on 2026-12-08: the project has no lock files.
- SBOM and known vulnerabilities are outside this skill and left open (`filierai/interviews/2026-12-08-start/security.supply-chain.md`).
