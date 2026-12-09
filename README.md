# SliceCustomers

A .NET 10 modular monolith built on [Sharpwork.Common](https://github.com/chrisfildes/sharpwork.common). Each module is a set of vertical slices with its own database schema, and modules talk to each other through integration events (outbox and inbox) or through their `Contracts` projects.

## Layout

| Path | Contents |
|---|---|
| `src/Host/` | The API host. It registers the library and each module. |
| `src/Modules/<Module>/` | A module: `Domain/`, `Features/<Feature>/<Slice>/`, `Infrastructure/` |
| `src/Modules/<Module>.Contracts/` | What other modules may use: integration events and public read interfaces |
| `database/SliceCustomers/` | SQL project (dacpac): one folder per module schema |
| `tests/<Module>.Tests/` | Unit tests for a module |
| `tests/Host.IntegrationTests/` | Tests of the whole host against SQL Server and RabbitMQ in Testcontainers |
| `scripts/` | `init-local` (local settings) and `deploy-db` (publish the database) |

## Local settings

Every environment value and secret is in local files that git ignores:

| File | Holds | Created from |
|---|---|---|
| `.env` | Passwords and ports for `docker-compose.yml` | `.env.example` |
| `src/**/appsettings.Development.local.json` | Connection strings, broker, telemetry endpoint, base URLs of other APIs | `appsettings.Development.local.example.json` next to it |

The tracked `appsettings.json` holds only the shape of the settings and values that are the same everywhere. The tracked `*.example` files hold placeholders such as `${MSSQL_SA_PASSWORD}`, never a real value. Other environments give their values as environment variables (for example `ConnectionStrings__Orders`).

`scripts/init-local.sh` (or `scripts/init-local.ps1`) creates the local files. It generates new passwords, keeps files that exist, and lists any setting that an example has and your local file does not. Run it again after a pull that adds settings.

## Run it

1. Set a GitHub token for the private package feed: `export GITHUB_PACKAGES_TOKEN=$(gh auth token)` (the token needs `read:packages`).
2. Create the local settings: `scripts/init-local.sh`
3. Start SQL Server, RabbitMQ and the telemetry dashboard: `docker compose up -d`
4. Publish the database: `scripts/deploy-db.sh`
5. Run the host: `dotnet run --project src/Host` and open http://localhost:5100/scalar

Telemetry: http://localhost:18888. RabbitMQ management: http://localhost:15672 (user and password are in `.env`).

## Build and test

```bash
dotnet build SliceCustomers.slnx
dotnet test --solution SliceCustomers.slnx    # the integration tests need Docker
dotnet format SliceCustomers.slnx --verify-no-changes
```
