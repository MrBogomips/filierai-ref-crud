# filierai-ref-crud

Reference project V1 of the FilierAI suite: the equipment register of a laboratory, built as a layered CRUD
backend with a REST API and direct data access.

A laboratory keeps the list of its instruments, of the sites where they are located and of their scheduled
maintenance. Other systems call the API to create, correct and search these records. There are no rules beyond
field validation and the constraints between tables, so the project has no domain model: requests are validated,
and the database enforces the rest.

## Requirements

- .NET SDK 10.0 (the exact band is pinned in `global.json`)

## Build and test

```sh
./check.sh
```

The script restores, verifies formatting, builds in Release and runs all tests. CI runs the same script.

## Run the API

```sh
dotnet run --project src/LabEquipment.Api
```

In the Development environment the API creates and migrates a local SQLite database, `lab-equipment.db`. In other
environments set the connection string `ConnectionStrings:LabEquipment` and apply the migrations before starting,
or set `Database:MigrateOnStartup` to `true`.

The OpenAPI document is served at `/openapi/v1.json`, and `GET /health` returns `200 Healthy` when the service is up.

## Resources

| Resource | Operations | Constraints |
|----------|------------|-------------|
| `/sites` | list, create, read, update, delete | unique name; a site that holds instruments cannot be deleted |
| `/instruments` | search, create, read, update, delete | unique serial number; the site must exist; an instrument with maintenance cannot be deleted |
| `/maintenance` | search, schedule, read, update, delete | the instrument must exist |

Searches are paged with `page` (from 1) and `pageSize` (1 to 100, default 20) and return the items with the
total count:

- `GET /instruments?text=&siteId=&status=`: text contained in the name or serial number, ignoring the case of ASCII letters; status is
  `InService`, `OutOfService` or `Retired`. Ordered by name.
- `GET /maintenance?instrumentId=&dueFrom=&dueTo=&completed=`: due window inclusive, dates as `YYYY-MM-DD`.
  Ordered by due date.

Errors are problem details (RFC 9457): `400` with the invalid fields, including a reference to a site or an
instrument that does not exist; `404` for an unknown record; `409` for a duplicate or for a delete that other
records still depend on.

## Layout

| Project | Holds |
|---------|-------|
| `src/LabEquipment.Application` | records, request and response contracts, store interfaces, services |
| `src/LabEquipment.Infrastructure` | EF Core on SQLite, stores, migrations |
| `src/LabEquipment.Api` | composition root and HTTP endpoints |
| `tests/LabEquipment.Api.Tests` | in-process HTTP tests, architecture, migration and plugin pin checks |
