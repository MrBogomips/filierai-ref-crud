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

It restores, verifies formatting, builds in Release and runs every test. CI runs exactly this script, so a change is ready for review
only when `./check.sh` passes locally on a clean checkout.

## Layers

Three projects, references pointing inwards only; `ArchitectureTests` fails on a reference the wrong way.

- `LabEquipment.Application`: the records, request and response contracts with their validation attributes,
  the store interfaces and the services. No EF Core, no ASP.NET Core.
- `LabEquipment.Infrastructure`: EF Core on SQLite, the stores, the migrations. A store writes with one
  `SaveChanges` per change and translates constraint violations into a `Failure`; no database exception reaches
  the services.
- `LabEquipment.Api`: composition root and endpoints, which map a `Failure` to a problem details response.

Data access is direct: no repository or unit-of-work abstraction, no mediator, no domain model. A change to the
model needs a migration, which `MigrationsTests` checks:

```sh
dotnet ef migrations add <Name> --project src/LabEquipment.Infrastructure --output-dir Persistence/Migrations
```

## Tests

- Write the test first, see it fail, then write the code that makes it pass.
- Tests use xUnit v3. HTTP endpoints are tested in-process with `Microsoft.AspNetCore.Mvc.Testing`, through
  `ApiFactory`, on a migrated in-memory SQLite database. Do not use the EF Core in-memory provider: it does not
  enforce the foreign keys and unique constraints the API relies on.
- Tests run on Microsoft.Testing.Platform, opted in through `global.json`; run them with
  `dotnet test --solution FilieraiRefCrud.slnx`. Do not add the VSTest packages (`Microsoft.NET.Test.Sdk`,
  `xunit.runner.visualstudio`).

## Plugins

The project is configured with plugins pinned in its own marketplace, `.claude/marketplace`, and enabled in
`.claude/settings.json`. Move a pin by changing its `sha` (and `ref`, for a release tag) in the marketplace file;
`PluginPinsTests` fails on a pin that is not a full commit SHA or on a plugin enabled from elsewhere.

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
