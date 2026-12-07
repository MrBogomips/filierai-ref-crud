#!/usr/bin/env bash
# Build and test the whole solution. CI runs this same script.
set -euo pipefail

cd "$(dirname "$0")"

solution="FilieraiRefCrud.slnx"

dotnet restore "$solution"
dotnet build "$solution" --configuration Release --no-restore
dotnet test --solution "$solution" --configuration Release --no-build
