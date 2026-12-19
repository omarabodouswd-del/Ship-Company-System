# Ship Company System

A layered ASP.NET Core MVC system for ship company operations, built on .NET 8, SQL Server, EF Core, and Cookie Authentication. The repository contains the complete system: SQL Server script set (schema, seed, queries, views, procedures, triggers, indexes), the full web application (BCrypt cookie authentication, role-based navigation, fleet register, voyage scheduler, cargo & container yard, billing & claims, executive reports), tests, CI, and governance documentation. The database design is documented in `docs/SCHEMA_PENDING.md`.

## Download

**[ShipCompany-Release-win-x64.zip](https://github.com/omarabodouswd-del/Ship-Company-System/raw/v1.0.0/release-artifacts/v1.0.0/ShipCompany-Release-win-x64.zip)** — ready-to-run Windows package (93 files: `run.bat` one-click launcher + `ShipCompany.Web.exe` + database scripts + docs). Requires the [.NET 8 ASP.NET Core Runtime (Windows x64)](https://dotnet.microsoft.com/download/dotnet/8.0) (one-time install).

**[run.bat](https://github.com/omarabodouswd-del/Ship-Company-System/raw/v1.0.0/release-artifacts/v1.0.0/run.bat)** — launcher only, for an already-extracted package.

Extract the zip and double-click `run.bat` — it configures the connection, offers database creation and first-run admin setup, starts the server on http://localhost:5080 and opens your browser. Full details in the [v1.0.0 release notes](https://github.com/omarabodouswd-del/Ship-Company-System/releases/tag/v1.0.0).

## Solution Structure

| Project | Purpose |
| --- | --- |
| `src/ShipCompany.Domain` | Domain layer: shared constants and reserved folders for future domain building blocks |
| `src/ShipCompany.Application` | Application layer: service interfaces and base abstractions |
| `src/ShipCompany.Infrastructure` | Infrastructure layer: EF Core DbContext registration, generic repository, unit of work, BCrypt password hashing |
| `src/ShipCompany.Web` | Presentation layer: ASP.NET Core MVC with Razor Views, Bootstrap 5, Chart.js |
| `tests/ShipCompany.Tests` | Smoke tests: startup, password hashing, repository, controllers, exception handling |
| `database` | Numbered SQL Server scripts: schema, seed, queries, views, procedures, triggers, indexes |
| `docs` | Governance: project rules, architecture, schema status, lecture notes, submission cover |

## Create an account

The sign-in page offers **Create an account** with two options:

- **Customer account** — user name, email, and a password of at least 10 characters.
- **Admin account** — the same fields plus the **admin access code**. Admin sign-up is only accepted with the code configured in `appsettings.json` under `Signup:AdminAccessCode` (override with the `Signup__AdminAccessCode` environment variable).

New accounts are stored immediately in SQL Server (`[dbo].[User]` plus the matching `[dbo].[Admin]` or `[dbo].[Customer]` row) and signed in automatically.

## Prerequisites

- .NET 8 SDK (pinned by `global.json`; any 8.0 feature band works)
- SQL Server (LocalDB, SQL Server Express, full SQL Server, or Azure SQL)
- Optional: SQL Server Management Studio or Azure Data Studio for running the database scripts

## Setup

1. Restore and build:

   ```bash
   dotnet restore
   dotnet build
   ```

2. Configure the connection string and bootstrap variables. All secrets are supplied through environment variables or user secrets; nothing sensitive is committed to the repository:

   | Variable | Purpose |
   | --- | --- |
   | `ConnectionStrings__DefaultConnection` | SQL Server connection string |
   | `INITIAL_ADMIN_USERNAME` | User name of the first Admin account |
   | `INITIAL_ADMIN_PASSWORD` | Password of the first Admin account |
   | `INITIAL_ADMIN_EMAIL` | Email of the first Admin account |

   Connection string examples:

   - Windows authentication (SQL Server 2025 Express on Windows):

     ```text
     Server=localhost\SQLEXPRESS;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True
     ```

   - SQL authentication (application accounts):

     ```text
     Server=localhost;Database=ShipCompanyDb;User Id=app_user;Password=STRONG_PASSWORD;TrustServerCertificate=True
     ```

   `TrustServerCertificate=True` is acceptable for local development only. Omit it and configure proper certificates for any shared or production environment.

   Three supported ways to supply configuration, in order of precedence:

   - Environment variables (Bash):

     ```bash
     export ConnectionStrings__DefaultConnection="Server=localhost\SQLEXPRESS;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True"
     export INITIAL_ADMIN_USERNAME="admin"
     export INITIAL_ADMIN_PASSWORD="STRONG_PASSWORD"
     export INITIAL_ADMIN_EMAIL="admin@example.com"
     ```

   - Environment variables (PowerShell):

     ```powershell
     $env:ConnectionStrings__DefaultConnection = "Server=localhost\SQLEXPRESS;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True"
     $env:INITIAL_ADMIN_USERNAME = "admin"
     $env:INITIAL_ADMIN_PASSWORD = "STRONG_PASSWORD"
     $env:INITIAL_ADMIN_EMAIL = "admin@example.com"
     ```

   - User secrets (development machines):

     ```bash
     cd src/ShipCompany.Web
     dotnet user-secrets init
     dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=ShipCompanyDb;Trusted_Connection=True;TrustServerCertificate=True"
     dotnet user-secrets set "INITIAL_ADMIN_USERNAME" "admin"
     dotnet user-secrets set "INITIAL_ADMIN_PASSWORD" "STRONG_PASSWORD"
     dotnet user-secrets set "INITIAL_ADMIN_EMAIL" "admin@example.com"
     ```

   `src/ShipCompany.Web/appsettings.json` contains placeholder values only. `appsettings.Development.json` may hold non-secret development logging levels; machine-specific overrides belong in user secrets or in `appsettings.*.local.json` files, which are git-ignored.

3. Run the application:

   ```bash
   dotnet run --project src/ShipCompany.Web
   ```

   The default development URL is `http://localhost:5080` (see `src/ShipCompany.Web/Properties/launchSettings.json`). If the port is taken, override it without editing files:

   ```bash
   dotnet run --project src/ShipCompany.Web -- --urls http://localhost:6080
   ```

## Tests

```bash
dotnet test
```

The test project contains smoke tests for application startup (WebApplicationFactory), the BCrypt password hasher round-trip, the generic repository and unit of work against the EF Core in-memory provider, controllers, the global exception handler, and role name stability.

## Continuous Integration

`.github/workflows/ci.yml` runs `dotnet restore`, `dotnet build`, and `dotnet test` on every push and pull request targeting `main`. CI must be green before a pull request is merged.

## Database Scripts

The scripts under `database/` are executed in order against the target SQL Server database:

1. `01_schema.sql`
2. `02_seed.sql`
3. `03_queries.sql`
4. `04_views.sql`
5. `05_procedures.sql`
6. `06_triggers.sql`
7. `07_indexes.sql`

`database/run_all.sql` runs the full set in order with SQLCMD. Create the database first, then run it from inside the `database` folder so the script includes resolve:

```bash
sqlcmd -S localhost\SQLEXPRESS -Q "CREATE DATABASE ShipCompanyDb;"
cd database
sqlcmd -S localhost\SQLEXPRESS -d ShipCompanyDb -i run_all.sql
```

Every script is re-runnable: `database/01_schema.sql` drops and recreates the 24 tables, `database/02_seed.sql` deletes previously seeded rows before reinserting inside a transaction, and `database/07_indexes.sql` guards each index with IF NOT EXISTS, so the database can be rebuilt from scratch in one step. The schema covers the full documented design (super-sub user hierarchy, fleet, routes, voyages, crew, bookings, shipments, billing, maintenance, certifications, claims, incidents, work hours) with constraints and triggers enforcing the integrity rules; the design report lives in `docs/SCHEMA_PENDING.md`.

## Database Backup and Restore

The coursework requires a database backup (`.bak`). `.bak`, `.mdf`, and `.ldf` files are git-ignored: a backup can be large and may contain seed data, so store it outside the repository (shared drive or release attachment) and reference its location in `docs/SUBMISSION.md`.

Create a backup:

```sql
BACKUP DATABASE ShipCompanyDb
TO DISK = N'C:\Backups\ShipCompanyDb.bak'
WITH FORMAT, INIT, NAME = N'ShipCompanyDb full backup';
```

Restore a backup:

```sql
RESTORE DATABASE ShipCompanyDb
FROM DISK = N'C:\Backups\ShipCompanyDb.bak'
WITH REPLACE, RECOVERY;
```

## Governance

- `docs/RULES.md` — binding project rules (constraints, super–sub mapping, data access, SQL safety, passwords, accounts, authorization, UI, reporting, code style)
- `docs/ARCHITECTURE.md` — architecture description and flow documentation
- `docs/SCHEMA_PENDING.md` — database design report: entities, relationships, and integrity rules
- `docs/lecture_rules.md` — course rules on databases versus file systems, constraints, and data integrity
- `docs/SUBMISSION.md` — submission cover sheet template
- `CONTRIBUTING.md` — branching, pull request, and team rules

## Security Notes

- Passwords are stored as BCrypt hashes; no plaintext passwords are stored or logged.
- The first Admin is created only from the `INITIAL_ADMIN_*` environment variables. The bootstrap is subject to these acceptance criteria: it fails loudly when any variable is missing, it is idempotent and never creates duplicate Admin rows on restart, and the must-change-password flag is set on creation and enforced at the first login.
- No hardcoded passwords or secrets exist in code, configuration, or scripts. Keep it that way.

## Development Conventions

- `global.json` pins the .NET SDK to the 8.0 feature bands.
- `.editorconfig` defines formatting and style defaults for the team.
- `Directory.Build.props` enables nullable reference types, implicit usings, and treats compiler warnings as errors.
