# Ship Company System — Project Rules

These rules are binding for every contributor and every layer of the system. Implementation work on business modules may not begin until the rules confirmed here are respected by the architecture baseline.

## 1. Database Constraints

- Database constraints must be enforced at the SQL Server level: PRIMARY KEY, FOREIGN KEY, NOT NULL, UNIQUE, CHECK.
- Integrity must not rely on application code alone. The database itself must reject invalid data even if the application is bypassed.

## 2. Super–Sub Entity Mapping

- User is the super entity.
- Admin, Customer, PortAgent, and CrewManager are sub-entities.
- Every sub-entity shares the same primary key as User, and that primary key is also a foreign key referencing User.
- A row in a sub-entity represents a User that exists in the super entity and specializes its role in the business.

## 3. Data Access

- All database access must go through the application layer.
- Direct table access from the UI or from controllers is forbidden.
- Controllers never contain SQL. Queries and persistence logic live behind application services and the data access layer.

## 4. SQL Safety

- All SQL must be parameterized.
- No string concatenation for SQL is allowed anywhere in the codebase.

## 5. Database Programming Objects

- Use views, stored procedures, triggers, and indexes for complex operations, integrity checks, and reporting.
- Views support reporting and read models.
- Stored procedures encapsulate complex operations.
- Triggers support integrity checks that cannot be expressed as plain constraints.
- Indexes support the access paths required by the queries and reports.

## 6. Passwords and Secrets

- Passwords must be stored as BCrypt hashes.
- No hardcoded passwords or secrets are allowed in code, configuration files committed to the repository, database scripts, or views.
- Secrets and credentials are supplied through environment variables or secure configuration stores.

## 7. Account Provisioning

- The first Admin is created only from environment variables.
- After the first Admin exists, the Admin can create other Admin, PortAgent, and CrewManager accounts from the application.

## 8. Authentication Flows

- Users can sign up, log in, log out, and change their password.
- Customer self sign-up is allowed.
- The first Admin must change their password after the first login.

## 9. Authorization

- Role-based authorization must be enforced across application layers, not only in the user interface.
- Every request is authenticated and authorized before it reaches business logic or data access.

## 10. User Interface

- The GUI must be operation-oriented, not table-oriented.
- The GUI must show names instead of raw IDs wherever possible.
- Screens present business operations such as registering, assigning, scheduling, and reporting rather than raw table maintenance.

## 11. Reporting

- Required reporting includes detailed statistical reports for specific database parts.
- Required reporting includes managerial reports for overall statistics.
- Reports are produced through views, stored procedures, and indexes defined in the database scripts and surfaced through the reporting flow of the application.

## 12. Code Style

- No comments in .cs, .cshtml, .sql, .js, or .css files.
- No TODO markers, no FIXME markers, no placeholder comments, and no AI-generated banners.
