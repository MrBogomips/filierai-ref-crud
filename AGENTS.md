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

## Check command

```sh
./check.sh
```

It restores, builds in Release and runs every test. CI runs exactly this script, so a change is ready for review
only when `./check.sh` passes locally on a clean checkout.

## Tests

- Write the test first, see it fail, then write the code that makes it pass.
- Tests use xUnit v3. HTTP endpoints are tested in-process with `Microsoft.AspNetCore.Mvc.Testing`.
- Tests run on Microsoft.Testing.Platform, opted in through `global.json`; run them with
  `dotnet test --solution FilieraiRefCrud.slnx`. Do not add the VSTest packages (`Microsoft.NET.Test.Sdk`,
  `xunit.runner.visualstudio`).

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
