# Tailoring: api-design

How this project designs and guards its API contract. Read by the `api-design` skill, the `api-reviewer` agent
and the project's copy of `api_contract.py` (the `api-config` block). Edit the values, keep the keys.

```api-config
# API style. This version of the skill supports rest (OpenAPI).
style: rest
# Where the contract comes from: code (generated from the code at build time, committed) or file (written
# by hand, the code checked against it; not supported by this version of the skill).
contract_source: code
# The versioned contract file, relative to the project root. Consumers generate types and mocks from it.
contract_path: contract/openapi.json
# One command, from the project root, that rewrites contract_path from the code.
generate: dotnet build src/LabEquipment.Api --configuration Release --no-incremental
# Integration branch the contract is compared with (in CI, fetch it first).
base_ref: origin/main
# info-version: a breaking change needs a new major in info.version. url-path: a breaking change needs a new
# /v{n} prefix; only removing operations of an older prefix is allowed.
version_policy: info-version
# The one error format: media type of every 4xx/5xx body, its schema in the contract, and the field that
# carries the stable error code (its enum is the list of codes).
error_media_type: application/problem+json
error_schema: ProblemDetails
error_code_field: code
# Pagination of collections: page (page, pageSize), offset (offset, limit), cursor (cursor, limit), none.
pagination: page
max_page_size: 100
# Idempotency of retried creations: key (an Idempotency-Key header) or none.
idempotency: none
# Folder of the code references of the patterns the project adopted, one file per pattern.
pattern_refs: filierai/patterns
# Where the project's ADRs live; decisions go to the adr skill.
adr_dir: docs/adr
# Language of the documents this skill writes.
language: en
```

## Notes

Reference project of the FilieraiRefCrud suite: the contract is read by whoever builds clients or tests on top
of the register, none of which lives in this repository. `/health` and `/openapi/v1.json` are internal and not
part of the contract. Chosen where the code did not say: `version_policy: info-version` (one unversioned URL
space, `info.version` is the contract version), `idempotency: none` (creations are not retried by a payment
flow), `max_page_size: 100` (`PageRequest.MaxPageSize`). Waivers belong in ADRs, not here.
