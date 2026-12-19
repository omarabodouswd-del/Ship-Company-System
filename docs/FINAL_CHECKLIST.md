# Final functional checklist — Ship Company System

Verification date: 2026-12-19 · Branch `arena/a0ead566-ship-company-system` · Release tag `v1.0.0`

## Test suite

- [x] 132/132 automated tests green (auth, booking, fleet/voyage, cargo/billing, crew/operations, admin/reports, authorization matrix, GUI, startup, smoke).
- [x] Authorization matrix: anonymous challenged to login (401-equivalent) on every protected module; wrong-role users redirected to AccessDenied (403-equivalent) on admin-only modules; owner/admin reach their modules; POST endpoints enforce the same rules; admin create-user persists to the database.

## Functional coverage (all with real SQL persistence)

- [x] Auth: login, signup, logout, change password (old password verified, reuse rejected), first admin from environment variables, admin access code from configuration.
- [x] Rent a ship: booking flow (create, list, details, cancel) with capacity rules and `BK-` codes.
- [x] Fleet: ports, vessel types, vessels, routes with stops.
- [x] Voyages: scheduling, overlap guard, status transitions, departure approval, crew assignment (window + certification + overlap rules), assignment release.
- [x] Cargo: shipments (capacity rules, transitions), containers (assignment, statuses).
- [x] Billing: invoices per booking, payments with invoice auto-status sync, cargo claims decision flow. Codes `INV-`, `PMT-`, `CLM-`.
- [x] Crew: members, certifications (expiry rules), assignments view.
- [x] Maintenance: scheduling, Approve/Reject/Reschedule decisions, status transitions.
- [x] Vessel certificates: add/edit with expiry rules, `VC-` codes.
- [x] Incidents: record, edit, close. `INC-` codes.
- [x] User administration: create by role, edit, activate/deactivate, reset password.
- [x] Reports (live data): voyage utilization, incident summary, maintenance costs, revenue by route, overdue invoices.
- [x] Dashboard KPIs: live database counts; labeled "Preview snapshot" when the database is unreachable.

## UI contract

- [x] All views on the provided `app.css` token vocabulary; nine documented helper classes appended (listed in docs/TODO.md).
- [x] Shared components: `_PageHeader`, `_EmptyState`, `_AlertBanner`, data tables with client filter, status pills.
- [x] No "Soon" navigation items; every enabled link opens a working page.
- [x] Responsive at 360 / 768 / 1440 (form grids collapse under 768px; tables scroll in wrappers).
- [x] No inline styles except dynamic values; no `!important`; no WebGL/three.js.

## Engineering rules (docs/RULES.md)

- [x] No comments, TODO/FIXME, or placeholders in .cs/.cshtml/.sql/.js/.css.
- [x] No hardcoded passwords or secrets (seed password documented only in docs/README.md).
- [x] No SQL in views/controllers; data access through application services and EF repositories only.
- [x] Business rules mirrored from SQL procedures/triggers in services with identical validation messages.
- [x] `02_seed.sql` untouched; schema uses named column-level defaults.
- [x] Names and codes in the UI, never raw IDs (operation-oriented screens).

## Release package

- [x] `ShipCompany-Release-win-x64.zip` on tag `v1.0.0` with patched apphost, `run.bat` (v5), `database/`, `docs/`.
- [x] Download link on the release page resolves to the package.
- [x] Runbook: extract to a new folder, run `run.bat`, SQL Server `localhost` (default instance), credentials in docs/README.md.
