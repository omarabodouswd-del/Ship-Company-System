# Documentation Index

Governance and process documentation for the Ship Company System.

| File | Purpose |
| --- | --- |
| [RULES.md](RULES.md) | Binding project rules: constraints, super–sub mapping, data access, SQL safety, passwords, accounts, authorization, UI, reporting, code style |
| [ARCHITECTURE.md](ARCHITECTURE.md) | Solution structure, layering, and the authentication, validation, exception handling, and reporting flows |
| [SCHEMA_PENDING.md](SCHEMA_PENDING.md) | Items required before schema, entity, and seed work may start |
| [lecture_rules.md](lecture_rules.md) | Course rules on databases versus file systems, constraints, and data integrity |
| [SUBMISSION.md](SUBMISSION.md) | Submission cover sheet template |

Repository-wide contribution, branching, and pull request rules live in [../CONTRIBUTING.md](../CONTRIBUTING.md). Setup and operational instructions live in [../README.md](../README.md).

## Seed Data

`database/02_seed.sql` ships realistic demo data for every table: 54 users across all four roles, 16 vessels, 16 ports, 10 routes with stops, 60 voyages, 50 crew members with 70 certifications, 80 voyage assignments, 50 bookings, 60 shipments, 80 containers, 50 invoices, 60 payments, 40 maintenance records, 60 vessel certificates, 25 cargo claims, 20 incidents, and 120 work hours. All dates are fixed values in 2025 and 2026; the reference date for the expiring-certificate scenarios is 2026-12-18.

Every seeded user account (admins, customers, port agents, crew managers) shares one dummy password: `ShipCompany!2026`. It exists only as a BCrypt hash inside the seed script. This file is the single place where the dummy password is documented; replace it before any shared use of the database.

| Account | Role | Must change password |
| --- | --- | --- |
| admin01, admin02 | Admin | no |
| admin03 | Admin | yes |
| customer01 to customer40 | Customer | no |
| agent01 to agent06 | PortAgent | no |
| crewmanager01 to crewmanager05 | CrewManager | no |

The seed is re-runnable: it deletes previously seeded rows in reverse dependency order and reinserts with explicit identifiers inside one transaction with TRY/CATCH.
