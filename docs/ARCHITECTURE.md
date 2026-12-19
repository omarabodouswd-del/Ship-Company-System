# Ship Company System — Architecture

This document describes the architecture baseline of the solution. It defines how the system is structured and how the required flows are carried across layers. Business modules are not implemented yet; entity classes and database tables are not listed here because the final ER/schema report is not yet complete (see docs/SCHEMA_PENDING.md). The super–sub entity mapping and integrity rules that are confirmed in docs/RULES.md are referenced as the binding modeling rules for all future work.

## Solution Structure and Project References

ShipCompany.sln organizes the code into four source projects and one test project:

- src/ShipCompany.Domain — the domain layer. No project references.
- src/ShipCompany.Application — the application layer. References ShipCompany.Domain.
- src/ShipCompany.Infrastructure — the infrastructure and data access layer. References ShipCompany.Application and ShipCompany.Domain.
- src/ShipCompany.Web — the presentation layer. References ShipCompany.Application, ShipCompany.Infrastructure, and ShipCompany.Domain.
- tests/ShipCompany.Tests — the test project. References the source projects it will exercise.

Dependencies point inward only: the presentation layer depends on the application layer and on infrastructure registration; the application layer depends on the domain layer; the domain layer depends on nothing. Business rules never depend on UI, framework, or database technology.

## Presentation Layer — ASP.NET Core MVC

ShipCompany.Web is an ASP.NET Core MVC application with Razor Views, Bootstrap 5 for responsive layout, and Chart.js for report and dashboard charts.

- Controllers receive HTTP requests, validate input shape, call application service interfaces, and return views. Controllers never contain SQL and never touch tables directly.
- Razor Views render the operation-oriented interface defined by the UI rules in docs/RULES.md.
- A shared layout provides the sidebar, top bar, login and logout area, role display, breadcrumb, and dashboard shell for every page.
- Cookie Authentication protects the application; authorization policies and role checks protect every operation.
- Antiforgery tokens protect every state-changing form post.

## Application Services Layer

ShipCompany.Application defines the service contracts and base abstractions of the system:

- Service interfaces describe the confirmed user-facing flows: sign up, sign in, sign out, change password, initial admin provisioning from environment variables, and account creation by an Admin. These account flows are implemented in the Infrastructure layer (BCrypt hashing, EF Core persistence, cookie sign-in) and wired through the presentation layer; the remaining business modules follow the same contracts.
- Base abstractions include a generic repository interface, a unit of work interface, a password hashing interface, and a marker interface for application services.
- The application layer orchestrates domain rules and data access through these interfaces. It contains no SQL, no HTTP concerns, and no UI concerns.

## Domain Layer

ShipCompany.Domain holds enterprise rules and shared building blocks:

- Constants confirmed by the project rules, such as the role names Admin, Customer, PortAgent, and CrewManager.
- Reserved folders for entities, enums, value objects, and domain exceptions that will be populated only after the final ER/schema report is confirmed.
- The super–sub entity mapping from docs/RULES.md governs future modeling: User is the super entity; Admin, Customer, PortAgent, and CrewManager are sub-entities sharing the same primary key as User, which is also a foreign key referencing User.

## Infrastructure and Repository / Data Access Layer

ShipCompany.Infrastructure owns all technology concerns:

- ShipCompanyDbContext is registered here together with the SQL Server provider from EF Core.
- A generic repository and a unit of work wrap the DbContext and are registered through dependency injection in one place. Concrete repositories will be added per aggregate once entities are confirmed, never before.
- Microsoft.Data.SqlClient is available for parameterized access to views, stored procedures, and reporting queries where EF Core is not the right tool. All SQL is parameterized; string concatenation for SQL is forbidden.
- BCrypt.Net-Next backs the password hashing abstraction; passwords are stored as BCrypt hashes and no secrets are hardcoded.

## SQL Server Database Scripts and Reporting Flow

The database/ folder holds the numbered SQL Server script set, executed in order against the target database:

1. database/ShipCompany_Complete_SSMS.sql — the canonical setup script for the
   ShipCompanyDB database (23 tables, 6 views, 4 triggers, full seed data). The
   application runs this script automatically the first time it finds no
   ShipCompanyDB; an existing database is never overwritten.
   (database/01_schema.sql … 06_*.sql are the legacy scripts and are unused.)
2. The same script carries the seed data, so there is no separate seed step.
3. database/03_queries.sql — queries for reports and complex operations.
4. database/04_views.sql — views for read models and reporting.
5. database/05_procedures.sql — stored procedures for complex operations.
6. database/06_triggers.sql — triggers for integrity checks beyond plain constraints.
7. database/07_indexes.sql — indexes supporting query and report access paths.

The database scripts form a dependency-ordered SQL Server layer: schema with named constraints and defaults, representative seed data, parameterized reporting queries, reporting views, stored procedures with validation and status-transition enforcement, integrity triggers, and indexed access paths. The reporting flow is: SQL Server views, stored procedures, and indexed access paths produce the data; the application layer exposes it through services; the presentation layer renders detailed statistical reports for specific database parts and managerial reports for overall statistics through the reporting screens.

## Authentication, Authorization, and Password Lifecycle Flow

- Cookie Authentication issues an authentication cookie after a successful sign-in and clears it on sign-out. Login, logout, and access denied paths are configured centrally.
- Role-based authorization policies are registered centrally and enforced across application layers: requests are authenticated and authorized before reaching business logic or data access, and the same roles are shown in the interface.
- Sign-up is open to customers. The first Admin account is created only from environment variables and must change their password after the first login. The Admin creates other Admin, PortAgent, and CrewManager accounts from the application.
- Passwords are hashed with BCrypt before storage. Password change verifies the current password and stores only the new hash. No plaintext password is ever logged, displayed, or stored, and no password or secret is hardcoded.
- The initial admin bootstrap reads the INITIAL_ADMIN_* environment variables. It fails loudly when any variable is missing, it is idempotent so restarts never create duplicate Admin rows, and it sets a must-change-password flag that the authentication flow enforces at the first login.

## Validation and Exception Handling Flow

- Input is validated in the presentation layer for shape and required fields and in the application layer for business rules; the database constraints of docs/RULES.md are the final line of defense.
- A global exception handler registered in the middleware pipeline catches unhandled exceptions, logs them, and returns a controlled error response or error page. Controllers never leak stack traces or database errors to the user.
- Expected failures surface as user-facing messages through the views; unexpected failures surface as a generic error page.

## Operation-Oriented UI and Reporting Flow

- Screens are organized around business operations — signing in, registering, assigning, scheduling, administering accounts, and generating reports — not around database tables.
- Wherever a record is referenced, the interface displays names and descriptions instead of raw identifiers.
- The dashboard shell aggregates the overall statistics of the managerial reports; dedicated report screens provide the detailed statistical reports. Report data is computed in SQL Server through views, procedures, and indexes and passed through the application layer to Chart.js-backed views.

## UI Design Tokens

All styling resolves through the token set defined once in `src/ShipCompany.Web/wwwroot/css/app.css`. The maritime theme tokens are the single source of truth: `--ocean-950` (#040914, page background), `--ocean-900` (#07111f, panel background), `--cyan` (#00f0ff, primary accent), and `--amber` (#f59e0b, secondary accent). Supporting variables extend that set: surface, border, text, and status colors (`--color-success`, `--color-warning`, `--color-danger`, `--color-info`, `--color-neutral`, `--color-error`), spacing-free radii (`--radius-sm` through `--radius-full`), shadows and glow (`--shadow-sm/md/lg`, `--glow-cyan`), layout dimensions (`--sidebar-width`, `--topbar-height`), stacking (`--z-topbar` 1030, `--z-sidebar` 1040, `--z-overlay` 2), and accent derivatives (`--cyan-soft`, `--cyan-line`, `--amber-soft`). Component classes consume only these variables; views carry no inline styles, and the only `!important` usage in the codebase is the `prefers-reduced-motion` accessibility block.
