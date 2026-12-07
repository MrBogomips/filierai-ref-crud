# filierai-ref-crud
Reference project V1 of the FilierAI suite: a layered CRUD backend

## Requirements

- .NET SDK 10.0 (the exact band is pinned in `global.json`)

## Build and test

```sh
./check.sh
```

The script restores, builds in Release and runs all tests. CI runs the same script.

## Run the API

```sh
dotnet run --project src/LabEquipment.Api
```

`GET /health` returns `200 Healthy` when the service is up.
