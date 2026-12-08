#!/usr/bin/env bash
# Build, check formatting and test the whole solution. CI runs this same script.
set -euo pipefail

cd "$(dirname "$0")"

solution="FilieraiRefCrud.slnx"

dotnet tool restore
dotnet restore "$solution"
dotnet format "$solution" --verify-no-changes --no-restore
dotnet build "$solution" --configuration Release --no-restore
dotnet test --solution "$solution" --configuration Release --no-build
