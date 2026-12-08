# filierai-ref-crud

Reference project V1 of the FilierAI suite: the equipment register of a laboratory, as a REST API.

A laboratory keeps the list of its instruments, of the sites where they are located and of their scheduled
maintenance. Other systems call the API to create, correct and search these records. Every request is validated;
references between records and unique values are checked when a record is saved.

## Run the API

Requires the .NET SDK 10.0 (the exact band is pinned in `global.json`).

```sh
dotnet run --project src/LabEquipment.Api
```

The API listens on `http://localhost:5293`. In the Development environment it creates and migrates a local SQLite
database, `lab-equipment.db`.

Outside Development the API uses the connection string `ConnectionStrings:LabEquipment` (by default the same
`lab-equipment.db`) and does not migrate the database: set `Database:MigrateOnStartup` to `true`, or apply the
migrations first:

```sh
dotnet tool restore
dotnet ef database update --project src/LabEquipment.Infrastructure --connection "Data Source=lab-equipment.db"
```

`GET /health` returns `200 Healthy` when the service is up.

## Calling the API

The OpenAPI document at `/openapi/v1.json` lists every operation with its fields and limits. Identifiers are
GUIDs, dates are `YYYY-MM-DD`, and enumerations travel as names.

| Resource | Operations | Constraints |
|----------|------------|-------------|
| `/sites` | list, create, read, update, delete | unique name; a site that holds instruments cannot be deleted |
| `/instruments` | search, create, read, update, delete | unique serial number; the site must exist; an instrument with maintenance cannot be deleted |
| `/maintenance` | search, schedule, read, update, delete | the instrument must exist |

- `POST` returns `201` with the created record and its `Location`; `GET` returns `200`; `PUT` and `DELETE` return
  `204`.
- `PUT` replaces the whole record: an optional field left out becomes empty.
- `GET /sites` returns a page of sites, ordered by name.

### Searching

The site list and the two searches are paged with `page` (from 1, default 1) and `pageSize` (1 to 100, default 20).
They return `items`, `pageNumber`, `pageSize` and `totalCount`, the number of records matching the search.

- `GET /instruments?text=&siteId=&status=`: `text` is contained in the name, the serial number, the manufacturer or
  the model, ignoring the case of ASCII letters, with `%` and `_` matched literally; `status` is `InService`,
  `OutOfService` or `Retired`. Ordered by name.
- `GET /maintenance?instrumentId=&dueFrom=&dueTo=&completed=`: the due window is inclusive; `completed=true` keeps
  the maintenance with a completion date, `completed=false` the open one. Ordered by due date.

### Errors

Errors are problem details (RFC 9457):

- `400`: a validation problem whose `errors` list the invalid fields, including a site or an instrument that does
  not exist; or a plain problem when a query value or the body cannot be read.
- `404`: the record does not exist.
- `409`: another record already has the unique value, or other records still depend on the one to delete.

## Contributing

Build, formatting and tests run with `./check.sh`, as in CI. The rules for working in the repository are in
`AGENTS.md`.
