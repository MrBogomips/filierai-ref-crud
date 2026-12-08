# filierai-ref-crud

Reference project V1 of the FilierAI suite: the equipment register of a laboratory, built as a layered CRUD
backend with a REST API. This file holds the rules for anyone working in the repository, people and agents
alike. `CLAUDE.md` is a symbolic link to it: edit this file, never the link.

## Language

Everything in this repository is written in English: code, comments, documentation, commit messages and pull
requests. The repository is public.

## Toolchain

- .NET SDK pinned in `global.json`. CI installs the SDK from that same file.
- Solution: `FilieraiRefCrud.slnx`. Production code lives under `src/`, tests under `tests/`.
- Package versions live only in `Directory.Packages.props`; shared build settings, warnings as errors included,
  in `Directory.Build.props`. The EF Core tool is a local tool pinned in `dotnet-tools.json`.

## Check command

```sh
./check.sh
```

It restores, verifies formatting, builds in Release and runs every test. CI runs exactly this script, so a change
is ready for review only when `./check.sh` passes locally on a clean checkout.

## Layers

Three projects, references pointing inwards only; `ArchitectureTests` fails on a reference the wrong way.

- `LabEquipment.Application`: no EF Core, no ASP.NET Core. Validation lives as attributes on the request
  contracts and runs in the request pipeline, not in the services.
- `LabEquipment.Infrastructure`: a store commits each change in one statement (`SaveChanges` for inserts and
  updates, `ExecuteDelete` for deletes) and translates constraint violations into a `Failure`. Other database
  errors propagate and surface as 500.
- `LabEquipment.Api`: reaches the data only through the services, and maps a `Failure` to a problem details
  response.

Data access is direct: no repository or unit-of-work abstraction, no mediator, no domain model. A change to the
model needs a migration, which `MigrationsTests` checks:

```sh
dotnet ef migrations add <Name> --project src/LabEquipment.Infrastructure --output-dir Persistence/Migrations
```

## Architecture decisions

Decisions about the product are ADRs in `docs/adr/`, kept with the eng-skills `adr` skill. Read the index,
`docs/adr/README.md`, before changing the layers, the data access or the API contract.

## API contract

The OpenAPI document is `contract/openapi.json`, written by the build of `LabEquipment.Api` and committed with the
code that changes it. Use the `api-design` skill when endpoints, request or response types or error responses
change, and for API reviews; its tailoring is `.eng-skills/api-design.md`. Every error body is
`application/problem+json` with a `code` from `ErrorCodes`; a published code is never renamed or reused. A change
that breaks clients needs a new major in `info.version`. CI runs the `contract` job (`drift`, `compat`, `errors`
of `.eng-skills/api-design/api_contract.py`) and fails when a check fails or cannot run.

## FilierAI

`filierai/` holds the project's FilierAI setup: roles, decisions, patterns, interview answers and the checks map.
Before writing code, read the decisions and the patterns that concern the change, and run the checks
`filierai/checks.md` selects for the paths it touches. Validate the folder with `filierai project check`.
Implementation needs `opus` or a more capable model (`filierai/decisions/dh-0007.md`).

## Tests

- Write the test first, see it fail, then write the code that makes it pass.
- Tests use xUnit v3. HTTP endpoints are tested in-process with `Microsoft.AspNetCore.Mvc.Testing`, through
  `ApiFactory`, on a migrated in-memory SQLite database. Do not use the EF Core in-memory provider: it does not
  enforce the foreign keys and unique constraints the API relies on.
- Tests run on Microsoft.Testing.Platform, opted in through `global.json`; run them with
  `dotnet test --solution FilieraiRefCrud.slnx`. Do not add the VSTest packages (`Microsoft.NET.Test.Sdk`,
  `xunit.runner.visualstudio`).

## Plugins

The project is configured with plugins pinned in its own marketplace and enabled in `.claude/settings.json`. Move a
pin by changing its `sha` (and `ref`, for a release tag) in `.claude/marketplace/.claude-plugin/marketplace.json`.
`PluginPinsTests` fails unless every listed plugin is a GitHub source pinned to a full commit SHA and the enabled
plugins are exactly the listed ones.

## Git and pull requests

- Never commit to `main` directly: every change goes through a pull request.
- Branches: `feature/<short-slug>` or `fix/<short-slug>`.
- Commit messages follow Conventional Commits: `<type>(<scope>): <description>`, with types `feat`, `fix`,
  `refactor`, `docs`, `test`, `chore`, `perf`, `ci`.
- No attribution to AI tools or models in commits, pull requests, comments or documents: no co-author trailers,
  no "generated with" lines, no session links.

## Git / PR Working Policy

- Worktree usage: enabled
- Worktree location: integrated (`.claude/worktrees/`, excluded locally through `.git/info/exclude`)
- Base branch: main
- Recorded on: 2026-12-07
