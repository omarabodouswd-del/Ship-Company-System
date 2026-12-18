# Ship Company System

A layered ASP.NET Core MVC system for ship company operations, built on .NET 8, SQL Server, EF Core, and Cookie Authentication. This repository currently contains the architecture baseline: solution structure, governance documentation, database script set, and the presentation shell. Business modules are not implemented yet; schema and entity work is pending the final ER/schema report (see `docs/SCHEMA_PENDING.md`).

## Solution Structure

| Project | Purpose |
| --- | --- |
| `src/ShipCompany.Domain` | Domain layer: shared constants and reserved folders for future domain building blocks |
| `src/ShipCompany.Application` | Application layer: service interfaces and base abstractions |
| `src/ShipCompany.Infrastructure` | Infrastructure layer: EF Core DbContext registration, generic repository, unit of work |
| `src/ShipCompany.Web` | Presentation layer: ASP.NET Core MVC with Razor Views, Bootstrap 5, Chart.js |
| `tests/ShipCompany.Tests` | Test project (no tests yet) |
| `database` | Numbered SQL Server scripts: schema, seed, queries, views, procedures, triggers, indexes |
| `docs` | Governance: project rules, architecture, schema status, lecture notes |

## Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB, full SQL Server, or Azure SQL)
- Optional: SQL Server Management Studio or Azure Data Studio for running the database scripts

## Setup

1. Restore and build:

   ```bash
   dotnet restore
   dotnet build
   ```

2. Configure the environment. All secrets are supplied through environment variables; nothing sensitive is committed to the repository:

   | Variable | Purpose |
   | --- | --- |
   | `ConnectionStrings__DefaultConnection` | SQL Server connection string |
   | `INITIAL_ADMIN_USERNAME` | User name of the first Admin account |
   | `INITIAL_ADMIN_PASSWORD` | Password of the first Admin account |
   | `INITIAL_ADMIN_EMAIL` | Email of the first Admin account |

   Bash example:

   ```bash
   export ConnectionStrings__DefaultConnection="Server=localhost;Database=ShipCompanyDb;User Id=app_user;Password=STRONG_PASSWORD;TrustServerCertificate=True;"
   export INITIAL_ADMIN_USERNAME="admin"
   export INITIAL_ADMIN_PASSWORD="STRONG_PASSWORD"
   export INITIAL_ADMIN_EMAIL="admin@example.com"
   ```

   PowerShell example:

   ```powershell
   $env:ConnectionStrings__DefaultConnection = "Server=localhost;Database=ShipCompanyDb;User Id=app_user;Password=STRONG_PASSWORD;TrustServerCertificate=True;"
   $env:INITIAL_ADMIN_USERNAME = "admin"
   $env:INITIAL_ADMIN_PASSWORD = "STRONG_PASSWORD"
   $env:INITIAL_ADMIN_EMAIL = "admin@example.com"
   ```

   `src/ShipCompany.Web/appsettings.json` contains placeholder values only. Environment variables always override them.

3. Run the application:

   ```bash
   dotnet run --project src/ShipCompany.Web
   ```

   The default development URL is `http://localhost:5080` (see `src/ShipCompany.Web/Properties/launchSettings.json`).

4. Run the tests:

   ```bash
   dotnet test
   ```

## Database Scripts

The scripts under `database/` are executed in order against the target SQL Server database:

1. `01_schema.sql`
2. `02_seed.sql`
3. `03_queries.sql`
4. `04_views.sql`
5. `05_procedures.sql`
6. `06_triggers.sql`
7. `07_indexes.sql`

Each script is currently an empty starter because the final ER/schema report is pending. Schema work must not begin before `docs/SCHEMA_PENDING.md` is resolved.

## Governance

- `docs/RULES.md` — binding project rules (constraints, super–sub mapping, data access, SQL safety, passwords, accounts, authorization, UI, reporting, code style)
- `docs/ARCHITECTURE.md` — architecture description and flow documentation
- `docs/SCHEMA_PENDING.md` — items required before schema and entity work starts
- `docs/lecture_rules.md` — course rules on databases versus file systems, constraints, and data integrity

## Security Notes

- Passwords are stored as BCrypt hashes; no plaintext passwords are stored or logged.
- The first Admin is created only from the `INITIAL_ADMIN_*` environment variables and must change their password after the first login.
- No hardcoded passwords or secrets exist in code, configuration, or scripts. Keep it that way.
