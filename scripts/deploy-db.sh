#!/usr/bin/env bash
# Builds the database project and publishes the dacpac with SqlPackage.
#
#   scripts/deploy-db.sh                 # the docker compose SQL Server, with the password from .env
#   scripts/deploy-db.sh <profile.xml>   # any other publish profile (it must hold its own target)
#
# Requires: .NET SDK, and for the local target `docker compose up -d` and scripts/init-local.sh.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PROJECT="$ROOT/database/SliceCustomers/SliceCustomers.sqlproj"
DACPAC="$ROOT/database/SliceCustomers/bin/Release/SliceCustomers.dacpac"

cd "$ROOT"
dotnet tool restore
dotnet build "$PROJECT" -c Release

if [[ $# -gt 0 ]]; then
  dotnet sqlpackage /Action:Publish /SourceFile:"$DACPAC" /Profile:"$1"
  exit 0
fi

[[ -f .env ]] || { echo ".env is missing. Run scripts/init-local.sh first." >&2; exit 1; }
set -a
# shellcheck disable=SC1091
source .env
set +a

dotnet sqlpackage /Action:Publish /SourceFile:"$DACPAC" \
  /Profile:"$ROOT/database/SliceCustomers/Publish/local.publish.xml" \
  /TargetConnectionString:"Data Source=localhost,${SQL_PORT:-1433};Initial Catalog=SliceCustomers;User ID=sa;Password=${MSSQL_SA_PASSWORD};Encrypt=True;Trust Server Certificate=True;Connect Timeout=60"
