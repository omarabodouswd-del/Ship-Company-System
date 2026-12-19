# Ship Company System — TODO / Delivery Plan

Master plan from the full functional audit (2026-12-19). Status: in progress.
Stack truth: ASP.NET Core 8 MVC + Razor + EF Core + SQL Server (no separate frontend).

## Decisions (locked)

- Every screen is operation-oriented with names instead of raw IDs (RULES.md #10).
- All data access goes through application services + EF (parameterized); complex logic mirrors the shipped stored procedures (`sp_CreateBooking`, `sp_CreateInvoice`, `sp_RecordPayment`); triggers remain the DB integrity backstop (RULES.md #1/#5).
- Booking creation validates voyage status, positive cargo, and vessel capacity in the service (same rules as `sp_CreateBooking`), generates `BK-{year}-{seq}` codes in the same format, and relies on CHECK constraints plus status-transition triggers at the database level.
- `database/02_seed.sql` is never modified. `01_schema.sql` and `run_all.sql` were already fixed (named default constraints) and may still be edited if needed.
- Provided CSS (`wwwroot/css/app.css`) is the single source of truth; new screens reuse existing tokens and shared partials only.
- Tests stay green at every step (StartupTests frozen; other GUI contract tests may be reworked only when the contract changes).

## Phase 1 — Booking / Rent-a-ship (this pass)

- [x] Domain entities + EF mapping for the 19 business tables
- [x] `IBookingService` / `BookingService`: register booking (capacity + status rules), list (own for customers, all for admins), details, cancel with legal status transitions
- [x] `VoyageController`: real SQL voyage list with vessel, route, dates, capacity used/free
- [x] `BookingController`: Index (role-filtered), Create (customer + voyage + cargo), Details, Cancel
- [x] Navigation: Voyages + Bookings entries return as working links
- [x] Tests for the booking rules

## Phase 2 — Fleet and schedules

- [x] Vessels management (Admin): create/edit/retire, vessel type and home port pickers
- [x] Routes + stops management (Admin)
- [x] Voyage scheduling (Admin): create/update/cancel voyage, approve departure (`sp_ApproveDeparture` rules), overlap guarded by `trg_Voyage_NonOverlapping`
- [x] Voyage assignment (crew to voyage) with `trg_VoyageAssignment_*` rules

## Phase 3 — Cargo and billing

- [x] Shipments management (create/edit/status transitions, vessel capacity via `trg_Shipment_VesselCapacity`)
- [x] Containers management (assign to shipment, status transitions)
- [x] Invoices: create per booking (`sp_CreateInvoice` rules), list, cancel
- [x] Payments: record payment (invoice payment fields: amount and method; amount >= invoice total marks the invoice Paid, otherwise Partial)
- [x] Cargo claims: submit/review/approve/reject/settle with resolution-date rules

## Phase 4 — Crew and technical

- [ ] Crew members + certifications (expiry aware)
- [ ] Work hours logging (unique crew/day, 0-24h rule)
- [ ] Maintenance orders per vessel (type/status rules)
- [ ] Incidents log (severity/type rules, resolve flag)
- [x] Vessel certificates (expiry aware)

## Phase 5 — Administration and reporting

- [ ] User management (Admin): list users, create Admin/PortAgent/CrewManager accounts (RULES.md #7), deactivate/activate
- [ ] Statistical reports page wired to `v_*` views / `sp_Report*` procedures
- [ ] Managerial reports page (overall statistics)
- [ ] Home dashboard KPIs replaced with live SQL values (drop "Preview snapshot" where derivable)

## Phase 6 — GUI consistency and release

- [x] Cross-page consistency pass (360/768/1440, focus states, empty/loading/error states on every data view)
- [x] Full verification: build, 91 tests, hygiene greps, runtime smoke as admin and customer
- [x] Release package refresh (same tag `v1.0.0`) + runbook check

### GUI contract extension (documented)

All module views use the provided `app.css` vocabulary (`btn`, `form-control`, `form-label`, `form-error`, `card`, `card-header`, `card-body`, `stat-card`, `kpi-grid`, `table-toolbar`, `table-filter-input`, `data-table`, `status-pill`, `mono`, `text-muted-app`, `empty-state`, `alert`). Nine helper classes were genuinely missing and were appended to `app.css` using the existing design tokens only (no `!important`, no new framework): `module-page`, `form-grid` (collapses to one column under 768px), `form-field`, `form-field-wide`, `form-actions`, `row-actions`, `inline-form`, `inline-form-dates`, `visually-hidden` (accessibility utility).

Dashboard KPIs now show live database counts via the `Kpi` view component; when SQL Server is unreachable the values render as "—" with "Preview snapshot · database unreachable" labels (strict-accuracy rule).

## Feature status summary (audit baseline)

| Area | Status after audit | Target |
|---|---|---|
| Auth (login/signup/logout/change password/roles) | works | keep |
| DB auto-provision + SQL connection | works | keep |
| Rent a ship (booking) | missing | Phase 1 |
| Voyages/routes/vessels screens | missing | Phase 2 |
| Shipments/containers/invoices/payments/claims | missing | Phase 3 |
| Crew/maintenance/incidents/certificates | missing | Phase 4 |
| User management + real reports | missing | Phase 5 |
| Dashboard KPIs | preview snapshot labels | Phase 5 |
| Search/filter/pagination | done — client filter + paginator on every data view | every data view |
| All 9 SQL report procedures surfaced | done — utilization, revenue by route, overdue invoices, maintenance costs, incidents, profitability, claim summary, crew availability, expiring certificates | reports pages |
| Work hours module (last table without UI) | done — one entry per crew member per day, 0-24h rule, admin and crew manager access | crew screens |
