# Pelagic Ops — Maritime Ship Company Management System

Operation-oriented maritime operations console built with Next.js, React, TypeScript, Tailwind CSS, Three.js, Framer Motion, Recharts, bcryptjs, and Microsoft SQL Server (`mssql`).

## Requirements and local start

- Node.js 20+ and npm
- SQL Server 2019+ and SSMS for SQL-backed mode

```bash
cd ship-company
npm install
npm run dev
```

Open `http://localhost:3000`. The development and production servers bind to `0.0.0.0:3000`.

### Local demo accounts
For local demonstration only; change credentials before shared use.

| Role | Username | Password |
|---|---|---|
| Admin | `admin` | `Admin@123` |
| Customer | `customer01` | `Customer@123` |
| Port Agent | `agent01` | `Agent@123` |
| Crew Manager | `manager01` | `Manager@123` |

The first administrative account in SQL mode is created manually using the hash procedure described below; the application does not expose an open Admin-signup flow. DB-off mode uses the local persistent mock store (JSON files under the OS temp directory by default; set `MOCK_STORE_PATH` to choose a location). This demo store is not a substitute for SQL Server or appropriate for production.

## SQL Server setup (single script)

1. **Warning: this script drops and recreates `ShipCompanyDB` if it already exists.** Back up anything important and use a disposable/test instance. In SSMS, open `/home/user/ShipCompany_Complete_SSMS.sql` (or the adjacent `../ShipCompany_Complete_SSMS.sql` from this folder) and execute the entire script with permission to create a database. It creates the schema, constraints, triggers, views, seed data, and report queries in one file.
2. The script seeds a demo Admin with `IsFirstAdmin=1`; demo users/passwords are for local testing only. For a production-first setup, remove/replace the demo user/account seed rows in the script before initial execution and create exactly one initial Admin manually. This schema stores the bcrypt hash in `[USER].Password` (not `PasswordHash`) and stores the role in the corresponding role table. Generate a hash from this app folder with `node -e "require('bcryptjs').hash('CHOOSE_A_STRONG_PASSWORD',12).then(console.log)"`, then use the returned hash in `[USER].Password` and insert that user's ID into `ADMIN` with `IsFirstAdmin=1` and `CreatedByAdminID=NULL`. Ensure no other row has `IsFirstAdmin=1`. Never insert plaintext passwords.
3. Copy `.env.example` to `.env.local`; set `DB_SERVER`, `DB_NAME=ShipCompanyDB`, `DB_USER`, `DB_PASSWORD`, `DB_PORT`, and a unique random `SESSION_SECRET` of at least 32 characters. The SQL login needs only the required application permissions, not `sysadmin` after setup.
4. Restart the app. SQL mode is selected when DB settings are configured; otherwise it runs the mock/demo mode. Never commit `.env.local` or share demo credentials.

## Work areas

- **Fleet Command:** vessel/fleet records, vessel types and certificates, maintenance, readiness.
- **Voyage Scheduler:** route management, ordered route stops, schedule/search and bookings.
- **Cargo & Container Yard:** shipments, containers and cargo movement.
- **Port Operations:** port-scoped departure approval, customs/cargo status and incidents.
- **Crew & Certifications:** crew records, certification, assignments, hours and payroll reporting.
- **Billing & Claims:** invoices, payment actions and claims.
- **Executive Reports:** operational and financial summaries (Crew Manager sees HR-scoped report content).
- Authenticated account controls include signup/login/logout and current-password-verified password change; UI provides success/error feedback.

## HTTP API surface

All routes are under `/api`; authenticated endpoints require the app session. `POST /api/auth` handles login/signup/logout/password change, and `GET /api/auth` checks the current session. `GET /api/data` returns role-scoped operational data; `GET /api/reports` returns role-scoped report data. `GET /api/operations?op=options` supplies human-readable selectors, and `GET /api/operations?op=voyageSearch&origin=...&destination=...&date=...` searches sailings. `POST /api/operations` dispatches validated role-authorized operations, including:

- Admin: `createStaff`, `updateStaff`, `saveVesselType`, `deleteVesselType`, `saveVessel`, `retireVessel`, `addVesselCertificate`, `saveRoute`, `deleteRoute`, `scheduleVoyage`, `saveMaintenance`, `resolveClaim`.
- Customer: `profile`, `createBooking`, `modifyBooking`, `cancelBooking`, `payInvoice`, `fileClaim`.
- Port Agent: `approveDeparture`, `updateShipment`, `clearCustoms`, `assignContainer`, `reportIncident`.
- Crew Manager: `registerCrew`, `updateCrew`, `addCrewCertification`, `assignCrew`, `setCrewHours`, `payroll`.

`app/api/operations/route.ts` and the SQL schema are the authoritative current operation/field definitions. Each request is subject to role checks and operation-specific validation; port scope and customer ownership are enforced server-side. Confirm the complete behavior against your schema/data before deployment.

## Build and production

```bash
npm run build
npm start
```

## Verification caveat

The application passed `npm run build` in this workspace and a local mock-mode smoke test (Admin login, options, persistent mock write/read, and a role-denial check). SQL Server is not available in this environment: the unified SQL script has **not** been executed or validated by SSMS, and live SQL persistence, all CRUD paths, transaction behavior, and business-rule outcomes have not been verified against a running database. Do not treat the mock-mode test as SQL verification. Test with a disposable SQL Server database before production. The demo mock JSON store is local development support only.
