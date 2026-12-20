[README.md](https://github.com/user-attachments/files/36621860/README.md)
# Ship-Company-System# Project documentation

See the root [README](../README.md) for setup, configuration, SQL deployment order, and the documented schema assumptions. The [database integration verification](DB_INTEGRATION_VERIFICATION.md) records persistence actions, authorization scope, transaction handling, source scans, and environment limitations.

## Repository map

- `src/ShipCompany.Domain` — persisted domain entities.
- `src/ShipCompany.Application` — service contracts and request/workspace models.
- `src/ShipCompany.Infrastructure` — EF Core SQL Server context and application services.
- `src/ShipCompany.Web` — ASP.NET Core MVC entry point, controllers, role workspaces, and static assets.
- `database/` — SQL Server schema, seed data, queries, views, procedures, triggers, and indexes.

## Database deployment

Apply `database/01_schema.sql`, then `03_queries.sql` through `07_indexes.sql`. All seven scripts are UTF-8 with a BOM; on Windows, pass `-f 65001` to `sqlcmd` for every script, especially `02_seed.sql`, so Arabic seed text is read as UTF-8. Start the web application once with the documented Omar first-administrator environment values; after startup provisions that account, run `02_seed.sql` once to add the sample records, including the separate Kholoud Osman sample Admin. The root README contains exact commands and the remaining environment-variable and run instructions.

The supplied schema report used during implementation is not included in this checkout. The SQL scripts and root README document the current implementation; do not infer additional relations beyond those documented there.
