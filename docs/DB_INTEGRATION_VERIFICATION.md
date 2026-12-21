# Database integration verification

- **Audit date:** 2026-12-19
- **Branch:** `omarabodouswd-del/da8a08f0-ship-company-system`
- **Base commit:** `ee379dc7b5b9f346b4a215476c63616105e4e5cc`

## Phase 3 schema and seed changes

SQL Server remains the system of record. The schema contains **20 entity tables and the three mapping tables `PORT_FACILITIES`, `ROUTE_STOP`, and `VOYAGE_ASSIGNMENT`** (23 relations total). No `PAYMENT` or `WORK_HOUR` table was added. Payment state, method, and date remain on `INVOICE`; `INVOICE.BookingID` is required and unique; `Partial` is allowed by the SQL and EF checks. `DaysToExpiry` is not stored. `VESSEL.OperatorCompany` carries readable operator attribution without introducing another entity.

`database/02_seed.sql` supplies Egyptian maritime sample data: 17 ports, 68 port-facility links, the eight requested Egyptian-origin routes, 40 vessels, 40 voyages, 40 bookings, 40 shipments, 40 invoices, 33 ISO 6346-format containers, 40 crew members, 40 certifications, 34 voyage assignments, 32 cargo claims, 30 incidents, 40 vessel certificates, 40 maintenance records, and 30 customer profiles. The seed creates four ordinary sample Admin accounts, including Kholoud Osman (`kholoud.osman`, UserID `1004`, `IsFirstAdmin = 0`), 30 Customer accounts, five PortAgents, and five CrewManagers. Omar Mohammed Abdou remains environment-provisioned as the first Admin; the seed checks his username, full name, and email and refuses a second load. Kholoud's seeded Admin account does not replace the required first-admin identity.

The seed keeps the 12 requested operator/customer company names and includes the supplied named fleet, all ten vessel types, requested ports/facilities, and the eight specified routes. Supplied IMO values are preserved; synthetic vessel identifiers are marked with the `GEN` prefix and are not presented as registered IMO numbers. Container numbers use an ISO 6346 owner-code pattern and calculated check digits. Per-account passwords are generated randomly, BCrypt-hashed, then discarded; only hashes are present in the SQL seed. Vessel, certificate, maintenance, route, voyage, booking, shipment, invoice, claim, port-agent, and crew records use the documented foreign keys and constrained statuses.

The sample schedule spans 2025–2026 and uses distinct vessels for the 40 voyages. Future December 2026 voyages are marked `Scheduled` with `Confirmed` bookings and unpaid invoices; completed voyages use past dates. Seed data checks and the application/database rules cover vessel overlap, shipment capacity, agent route scope, active crew, certification validity on the voyage date, crew assignment overlap, and one invoice per booking. Some vessel and crew certificates are expired or near expiry; crew assigned to voyages have a certification valid on departure.

## Company attribution and workspace reads

`OperatorCompany` is stored on `VESSEL`, mapped by `Vessel`, `VesselForm`, and `ShipCompanyDbContext`, loaded through EF Core service queries, and included in vessel-related save/delete-result summaries. The fleet workspace also loads company suggestions from distinct SQL-backed vessel operator values. Fleet, certificate, maintenance, route, voyage, customer booking/search, shipment, invoice, claim, port-agent, crew assignment, and report views show readable company names; vessel displays show the supplied IMO or the clearly marked `GEN`-prefixed synthetic identifier, and route displays use readable port names. Route operator names are derived from the vessels assigned to that route's voyages. SQL procedures and views also return operator attribution and, where a result identifies a vessel, its vessel identifier across availability, tracking, utilization, profitability, maintenance, roster, certificates, and overdue invoices; route-revenue and claim aggregates are grouped by operator. No company, vessel, route, port, or user numeric key is displayed as a user-facing label; form keys remain values for server-side writes.

## Unicode encoding and text-quality review

All seven files under `database/` are saved as UTF-8 with a BOM. Every non-ASCII SQL string literal is `N`-prefixed; all text columns in the schema use `NVARCHAR`, the SQL scripts contain no non-Unicode `VARCHAR`/`CHAR`/`TEXT` text types, and text parameters accepted or returned by stored procedures use `NVARCHAR`. No explicit `COLLATE` clauses override the database default. On Windows, execute every script with `sqlcmd -f 65001`, especially `02_seed.sql`, as shown in the root README.

`ShipCompanyDbContext` explicitly marks its string properties as Unicode, so EF Core SQL Server parameters use Unicode mappings for form values and readbacks. ASP.NET Core HTML responses are explicitly sent as `text/html; charset=utf-8`; `Views/Shared/_Layout.cshtml` also declares `<meta charset="utf-8">`. Text-entry inputs and textareas use `dir="auto"` so Arabic input is displayed in the appropriate direction. The form models use Unicode-capable .NET strings and length/required validation without ASCII-only name or description filters; writes remain parameterized EF Core operations and the existing services read persisted rows back from SQL Server.

The text review replaced the repeated `Operational case NNN` and `Port log NNN` seed descriptions with distinct cargo- and incident-specific notes, matched resolutions to claim outcomes, aligned temperature claims with refrigerated cargo, and made the 40 maintenance scopes vessel-specific. Claim categories now cover all six seeded claim types. `STCW Basic Safety` is corrected to `STCW Basic Safety Training`, and ECDIS, GMDSS, tanker-familiarization, and medical-fitness crew certificates are named more precisely. Incomplete vessel-certificate labels and the `Lloyd's Register` spelling are corrected. Repeated New Damietta sample locations are distinguished by district. The Arabic customer/crew names, requested company/team names, Kholoud Osman sample Admin, Omar first-admin guard, 20-entity Phase 3 schema, and vessel names/IMO identifiers are preserved.

After applying the seed, check Arabic values and replacement characters in SQL Server Management Studio or another UTF-8-aware client:

```sql
SELECT N'[USER].FullName' AS FieldName, UserID AS RecordID, FullName AS StoredValue
FROM dbo.[USER]
WHERE FullName LIKE N'%' + NCHAR(65533) + N'%'
UNION ALL
SELECT N'CREW_MEMBER.FullName', CrewID, FullName
FROM dbo.CREW_MEMBER
WHERE FullName LIKE N'%' + NCHAR(65533) + N'%';

SELECT UserID, Username, FullName
FROM dbo.[USER]
WHERE UserID IN (1005, 1006, 1007, 1008, 1031, 1036)
ORDER BY UserID;
```

The first query should return no rows; it detects U+FFFD in these name columns, not every possible mojibake sequence. Visually verify the Arabic names in the second result and inspect other multilingual text fields when present. SQL Server runtime checks were not available in this environment, so these deployment queries are documented for execution after seed loading rather than reported as executed.

## Persistence action map

There is no repository layer in this application. Controllers call application services; services use parameterized EF Core LINQ through `ShipCompanyDbContext`. A normal `SaveChangesAsync` change set is transactional through the SQL Server provider; multi-table workflows and state-dependent operations use explicit transactions and commits. Serializable isolation is used when ownership, capacity, overlap, or status checks must remain valid through the write. Successful writes are followed by a fresh `AsNoTracking` database read; deletes are checked with a fresh absence query. SQL/constraint/trigger errors are translated to safe operation results and shown by the existing POST/Redirect/GET Result page.

| Role / action | Controller → service | DbContext tables | Transaction and persistence/readback |
|---|---|---|---|
| Startup: provision first Admin | `Program.cs` → `InitialAdminProvisioner.EnsureExistsAsync` | `[USER]`, `ADMIN` | Explicit transaction and commit for linked rows; query confirms first-admin provisioning; startup aborts on failure |
| Anonymous signup | `AccountController.SignUp` → `AccountService.RegisterCustomerAsync` | `[USER]`, `CUSTOMER` | Explicit transaction; reloads linked user/customer after commit |
| Change password | `AccountController.ChangePassword` → `AccountService.ChangePasswordAsync` | `[USER]` | One `SaveChangesAsync`; reloads the user record |
| Admin save/delete vessel type | `AdminController` → `AdminService.SaveVesselTypeAsync` / `DeleteVesselTypeAsync` | `VESSEL_TYPE` | One `SaveChangesAsync`; fresh row/absence check; FK prevents deleting a referenced type |
| Admin save/delete vessel | `AdminController` → `AdminService.SaveVesselAsync` / `DeleteVesselAsync` | `VESSEL` | One `SaveChangesAsync`; fresh vessel/type read or absence check; saves IMO and operator company |
| Admin save/delete vessel certificate | `AdminController` → `AdminService.SaveCertificateAsync` / `DeleteCertificateAsync` | `VESSEL_CERTIFICATE` | One `SaveChangesAsync`; fresh row/absence check |
| Admin save/review/delete maintenance | `AdminController` → `AdminService.SaveMaintenanceAsync` / `ReviewMaintenanceAsync` / `DeleteMaintenanceAsync` | `MAINTENANCE_RECORD` | One `SaveChangesAsync`; fresh row/absence check |
| Admin save/delete port | `AdminController` → `AdminService.SavePortAsync` / `DeletePortAsync` | `PORT`, `PORT_FACILITIES` | Explicit transaction and commit for port/facility writes; fresh port/facility read or absence check |
| Admin save/delete route | `AdminController` → `AdminService.SaveRouteAsync` / `DeleteRouteAsync` | `ROUTE`, cascading `ROUTE_STOP` rows | Single-table save; explicit transaction and commit for route deletion/cascade; fresh route/endpoints read or absence check |
| Admin save/delete route stop | `AdminController` → `AdminService.SaveRouteStopAsync` / `DeleteRouteStopAsync` | `ROUTE_STOP` | Save uses a serializable transaction for route/port validation and delete/insert replacement, then reads back the composite key; delete is one `SaveChangesAsync` with a fresh absence check |
| Admin save/delete voyage | `AdminController` → `AdminService.SaveVoyageAsync` / `DeleteVoyageAsync` | `VOYAGE` | Create/update uses a serializable transaction for vessel-overlap and booked-cargo capacity checks; delete is one `SaveChangesAsync`; fresh route/vessel read or absence check; SQL triggers remain the database guard |
| Admin resolve/delete claim | `AdminController` → `AdminService.ResolveClaimAsync` / `DeleteClaimAsync` | `CARGO_CLAIM` | Review uses a serializable transaction and commit, followed by a fresh `AsNoTracking` claim/context/reviewer read; delete uses a fresh absence check |
| Admin save/delete account | `AdminController` → `AdminService.SaveAccountAsync` / `DeleteAccountAsync` | `[USER]`, one of `ADMIN`, `CUSTOMER`, `PORT_AGENT`, `CREW_MANAGER` | Explicit transaction and commit for user/profile writes; fresh profile read or absence check; role-disjointness triggers remain active |
| Customer GET: normalize overdue invoices and load workspace/search | `CustomerController.Index` → `CustomerService.GetWorkspaceAsync` | `INVOICE`; reads `PORT`, `VOYAGE`, `ROUTE`, `VESSEL`, `BOOKING`, `SHIPMENT`, `CONTAINER`, `CARGO_CLAIM` | Customer-scoped EF `ExecuteUpdateAsync` for overdue normalization, followed by fresh SQL reads; no raw SQL |
| Customer save profile | `CustomerController.SaveProfile` → `CustomerService.SaveProfileAsync` | `[USER]`, `CUSTOMER` | Serializable transaction updates both linked records, commits, and reloads the matching shared User/Customer ID |
| Customer create/edit booking | `CustomerController.SaveBooking` → `CustomerService.SaveBookingAsync` | `BOOKING`, `SHIPMENT`, `INVOICE` | Serializable transaction covers voyage eligibility, customer-scoped edit, remaining-capacity checks, and all three writes; fresh booking/shipment/invoice/route/vessel read after commit |
| Customer cancel booking | `CustomerController.CancelBooking` → `CustomerService.CancelBookingAsync` | `BOOKING`, `INVOICE` | Serializable transaction covers ownership, cutoff, paid-invoice guard, and status update; commit then customer-scoped fresh booking/route/vessel read |
| Customer record invoice payment | `CustomerController.PayInvoice` → `CustomerService.PayInvoiceAsync` | `INVOICE`, `BOOKING` | Serializable transaction covers invoice ownership and non-cancelled/unpaid checks with the update; commit then customer-scoped fresh invoice/route/vessel read; no `PAYMENT` table or external processor |
| Customer create/edit/delete claim | `CustomerController` → `CustomerService.SaveClaimAsync` / `DeleteClaimAsync` | `CARGO_CLAIM`, `SHIPMENT` | Serializable transaction covers customer-scoped shipment/claim ownership and submitted-state checks with insert/update/delete; commit then fresh read or absence check; SQL trigger rechecks ownership |
| PortAgent update shipment | `PortAgentController.UpdateShipment` → `PortAgentService.UpdateShipmentAsync` | `SHIPMENT`, optionally `VOYAGE` | Serializable transaction covers agent/route ownership, capacity and departure-readiness checks, shipment write, and optional voyage verification; commit and fresh shipment/route/vessel read; route and capacity triggers apply |
| PortAgent create/edit/delete container | `PortAgentController` → `PortAgentService.SaveContainerAsync` / `DeleteContainerAsync` | `CONTAINER`, `SHIPMENT`, `PORT_AGENT` | Serializable transaction covers agent assignment and port-route shipment/container ownership with the write; commit then fresh row/absence check; container scope follows its shipment because there is no independent container-port field |
| PortAgent create/edit/delete incident | `PortAgentController` → `PortAgentService.SaveIncidentAsync` / `DeleteIncidentAsync` | `PORT_INCIDENT`, `PORT_AGENT`, `SHIPMENT` | Serializable transaction covers agent, reporter/port, and linked-shipment route scope with the write; commit then fresh read or absence check; SQL trigger rechecks port/route scope |
| CrewManager create/edit/delete crew member | `CrewManagerController` → `CrewManagerService.SaveCrewMemberAsync` / `DeleteCrewMemberAsync` | `CREW_MEMBER` | One `SaveChangesAsync`; manager-scoped fresh row/absence check |
| CrewManager create/edit/delete certification | `CrewManagerController` → `CrewManagerService.SaveCertificationAsync` / `DeleteCertificationAsync` | `CERTIFICATION` | One `SaveChangesAsync`; manager-scoped fresh row/absence check; trigger prevents invalidating an assigned crew member |
| CrewManager create/edit assignment | `CrewManagerController.SaveAssignment` → `CrewManagerService.SaveAssignmentAsync` | `VOYAGE_ASSIGNMENT`, `CREW_MEMBER`, `CERTIFICATION`, `VOYAGE` | Serializable transaction covers manager-owned crew, certification, voyage, and overlap checks with insert/update; commit then manager-scoped fresh assignment/vessel read; SQL trigger independently enforces the same constraints |
| CrewManager update hours/delete assignment | `CrewManagerController` → `CrewManagerService.RecordWorkHoursAsync` / `DeleteAssignmentAsync` | `VOYAGE_ASSIGNMENT` | One `SaveChangesAsync`; manager-scoped fresh read or composite-key absence check |
| Admin update request/shipment status | `AdminController` → `AdminService.UpdateBookingStatusAsync` / `UpdateShipmentStatusAsync` | `BOOKING`, `SHIPMENT`, `INVOICE` | Explicit serializable transactions; validate supported status and booking/shipment pair, commit, and perform fresh readback |
| Admin read Requests, details, and Customer profile/history | `AdminController` → `AdminService.GetRequestsAsync` / `GetRequestDetailsAsync` / `GetCustomerProfileAsync` | `BOOKING`, `CUSTOMER`, `USER`, `VOYAGE`, `ROUTE`, `VESSEL`, `SHIPMENT`, `INVOICE`, `CARGO_CLAIM`, `PORT_INCIDENT` | Admin-only SQL-backed reads; 25 newest requests per page; profile/history queries are keyed to the requested Customer and use only stored dates |
| Admin reports | `AdminController.Reports` → `ReportService.GetReportsAsync` | Read-only `VESSEL`, `VOYAGE`, `ROUTE`, `BOOKING`, `SHIPMENT`, `INVOICE`, `MAINTENANCE_RECORD`, `VESSEL_CERTIFICATE`, `CERTIFICATION`, `CREW_MEMBER`, `VOYAGE_ASSIGNMENT`, `CARGO_CLAIM` | EF Core SQL queries/aggregates; no write transaction |

Ownership audit: Customer actions receive the authenticated user ID and filter booking, invoice, shipment, and claim relationships by `CustomerID`; profile writes are by the shared `UserID`. PortAgent actions re-resolve `PortID` and scope shipment/container writes to a route that includes that port; incident edits/deletes also require the current reporter and port. CrewManager operations filter by `RegisteredByManagerID` before editing crew, certifications, assignments, or hours. Admin reads are Admin-authorized and intentionally span customers. Controllers retain role authorization and global antiforgery validation.

## SQL safeguards confirmed in source

Source inspection of `database/01_schema.sql`, `database/05_procedures.sql`, `database/06_triggers.sql`, `database/07_indexes.sql`, and the EF mapping confirms:

- Exactly 20 entity tables plus `PORT_FACILITIES`, `ROUTE_STOP`, and `VOYAGE_ASSIGNMENT`; no `PAYMENT` or `WORK_HOUR` table.
- `INVOICE.BookingID` is `NOT NULL` and unique. Payment fields remain in `INVOICE`; status checks allow `Unpaid`, `Partial`, `Paid`, and `Overdue`; payment-field checks require method/date for paid/partial and null method/date for unpaid/overdue.
- SQL primary/foreign keys, unique constraints/indexes, and column check constraints remain defined. EF maps the same relation and status/capacity checks, including `VOYAGE_ASSIGNMENT` and invoice partial-payment rules.
- `database/06_triggers.sql` covers vessel voyage overlap; vessel and shipment/booking capacity; voyage verification and incident/shipment port scope; crew active status, certification validity, and assignment overlap; claim ownership; and disjoint user roles. SQL trigger errors `51200`–`51218` are mapped by `DatabaseErrorTranslator` to safe validation/conflict messages.
- `database/05_procedures.sql` persists and returns `OperatorCompany` through `usp_SaveVessel`; the MVC services use EF Core rather than calling stored procedures.

## Claim review validation and readback

The `CARGO_CLAIM` SQL and EF check constraints allow exactly `Submitted`, `UnderReview`, `Approved`, `Rejected`, and `Resolved`. The Admin decision selector posts those same values, with readable labels; `Closed` is not offered because it is not a schema value. `Approved`, `Rejected`, and `Resolved` require a nonblank resolution note and are treated as final decisions; both Admin and report open-claim KPIs therefore count only `Submitted` and `UnderReview`. The review form marks the note required when one of those decisions is selected, presents inline guidance, and applies native client-side validation; `AdminService.ResolveClaimAsync` independently enforces the same rule. On a server-side validation failure the controller keeps the existing Result-page redirect and the service message tells the admin that nothing changed and how to resubmit.

`AdminController` remains restricted by `[Authorize(Roles = "Admin")]`. The Admin review path is an EF Core service write, not a repository or a call to `usp_SaveCargoClaim`: the service begins an explicit SQL Server transaction, updates `Status` and `Resolution`, sets `ResolvedByAdminID` and UTC `ResolvedOn` for final decisions (and clears `Resolution` and its metadata when returning to `Submitted` or `UnderReview`), saves through parameterized EF Core commands, and commits. It then performs a fresh `AsNoTracking` read including the customer, shipment, route, vessel, and reviewer before returning the success Result page. The result shows readable status, whether a resolution note was recorded, reviewer name, and time without echoing the full note into the TempData cookie; it does not display claim, user, or other raw numeric IDs. `usp_SaveCargoClaim` remains a separate procedure and is not the Admin review write path.

## Persistence, startup, and mock/source checks

- `Program.cs` rejects a missing connection string before host startup, and its database bootstrap provisions the first Admin and surfaces connection/schema failures instead of starting an unusable app. `INITIAL_ADMIN_FULL_NAME` optionally sets the provisioned display name (otherwise it falls back to the username); the sample seed's identity guard requires its documented username, display name, and email. The first-admin password remains environment-provisioned and BCrypt-hashed.
- MVC controllers contain no SQL. The role controllers call services; services use EF Core SQL Server LINQ/`ExecuteUpdateAsync`, scoped queries, `SaveChangesAsync`, explicit transactions where stated, and fresh readback/absence checks.
- `appsettings.json` logs `Microsoft.EntityFrameworkCore.Database.Command` at `Information` for local `dotnet run` SQL-command visibility; sensitive-data logging remains disabled.
- No InMemory EF provider, mock data source, or role-dashboard in-memory sample collection remains. UI select/list values come from SQL-backed workspace models; free-text operator input is saved through the service/DbContext. Static status choices mirror database checks and are validated by services.
- Customer reads and mutations are scoped to the signed-in `CustomerID`; PortAgent operations re-resolve the signed-in agent's assigned port and filter its route/shipment/container/incident data; CrewManager reads and mutations are scoped to `RegisteredByManagerID`. The role controllers enforce Admin, Customer, PortAgent, and CrewManager authorization on the server.
- Reports execute EF Core SQL queries on each request; no memory, response, or output cache is configured. Authentication, global antiforgery validation, and PRG Result-page error handling remain in the existing MVC architecture. The SQL error translator does not expose raw provider messages.
- Source comments in `.sql` and `.cs` are limited to the permitted company attribution form: `-- company("Company Name")` and `// company("Company Name")`.

## Local manual end-to-end SQL Server verification

These steps require a local SQL Server with the schema objects (`01_schema.sql`, then `03_queries.sql` through `07_indexes.sql`) applied, the first Admin provisioned, and the sample seed loaded as described in the root README. Sign in as that Admin and complete its required initial password change before starting the test. Use a disposable test database, a unique tag such as `E2E-20261219-01`, and a test-only Customer password. Substitute your tag, test names, usernames, and actual future voyage dates in the SQL checks below. Use separate browser profiles or sign out and back in when switching among Admin, Customer, and CrewManager accounts. A seeded port such as Alexandria can be used as the second route endpoint; create another support port first if the database is empty.

From the repository root, run the web app with a valid SQL Server connection and local first-Admin configuration:

```text
dotnet run --project src/ShipCompany.Web/ShipCompany.Web.csproj
```

`appsettings.json` sets `Microsoft.EntityFrameworkCore.Database.Command` to `Information`, so the console should show `Executed DbCommand` SQL for EF Core reads, writes, and report queries. Keep sensitive-data logging disabled; SQL parameter values are not emitted by default. Correlate the command text and table names with each form submit, and use the SQL verification queries below to confirm the unique test rows. A service-side rejection should show its validation `SELECT` but no write command; a SQL trigger rejection should show the failed command and the translated Result-page message.

1. **Create a Port and facilities.** Sign in as Admin, open **Network operations**, and add a uniquely named port with valid coordinates and two facilities. Confirm the Result page reports the port and both facilities. In SQL Server, check the parent and child rows:

   ```sql
   DECLARE @PortName nvarchar(120) = N'E2E Port <tag>';
   SELECT p.PortID, p.Name, p.Country, p.City, p.Latitude, p.Longitude, f.Facility
   FROM dbo.PORT AS p
   LEFT JOIN dbo.PORT_FACILITIES AS f ON f.PortID = p.PortID
   WHERE p.Name = @PortName AND p.Country = N'Egypt'
   ORDER BY f.Facility;
   ```

   Expect one `PORT` row and one row per submitted `PORT_FACILITIES` value.

2. **Create a VesselType and Vessel.** In **Fleet operations**, add a unique vessel type, then register an Active vessel using that type, a unique synthetic identifier no longer than 12 characters (for example, a `GEN`-prefixed test ID), an operator name, and capacities of `1000` tonnes and `1000` m³. The Result page should show the persisted vessel, type, and operator. Verify the database relationship:

   ```sql
   DECLARE @TypeName nvarchar(80) = N'E2E Type <tag>';
   DECLARE @VesselName nvarchar(120) = N'E2E Vessel <tag>';
   SELECT v.VesselID, v.IMONumber, v.Name, v.OperatorCompany, v.CapacityWeight, v.CapacityVolume, t.TypeName
   FROM dbo.VESSEL AS v
   INNER JOIN dbo.VESSEL_TYPE AS t ON t.TypeID = v.TypeID
   WHERE v.Name = @VesselName AND t.TypeName = @TypeName;
   ```

3. **Create supporting route and future Voyage.** In **Network operations**, define a unique route from the new port to a different port, then schedule the test vessel on it for a future date at least 60 days away, with arrival after departure and status `Scheduled`. Keep the route, vessel, departure, and arrival values for the remaining steps. The future date keeps the voyage bookable and leaves time to exercise certification checks. Confirm the `ROUTE`/`VOYAGE` join in SQL and the live Customer search:

   ```sql
   DECLARE @RouteName nvarchar(120) = N'E2E Route <tag>';
   DECLARE @VesselName nvarchar(120) = N'E2E Vessel <tag>';
   SELECT voyage.VoyageID, route.RouteName, vessel.Name, vessel.OperatorCompany,
          voyage.DepartureDate, voyage.ArrivalDate, voyage.Status
   FROM dbo.VOYAGE AS voyage
   INNER JOIN dbo.ROUTE AS route ON route.RouteID = voyage.RouteID
   INNER JOIN dbo.VESSEL AS vessel ON vessel.VesselID = voyage.VesselID
   WHERE route.RouteName = @RouteName AND vessel.Name = @VesselName;
   ```

4. **Sign up a Customer.** Open `/Account/SignUp`, register a unique individual Customer username and email, and use a test-only password of at least 12 characters. Successful signup signs the Customer in. Verify the two linked rows:

   ```sql
   DECLARE @CustomerUsername nvarchar(80) = N'e2e_customer_<tag>';
   SELECT u.UserID, u.Username, u.FullName, u.Email, c.CustomerType
   FROM dbo.[USER] AS u
   INNER JOIN dbo.CUSTOMER AS c ON c.UserID = u.UserID
   WHERE u.Username = @CustomerUsername;
   ```

5. **Create a Booking and its 1:1 Invoice.** In the Customer workspace, search for the test route and book `E2E Test Cargo <tag>` using the current booking date, weight `200`, volume `100`, one container, and invoice amount `1250.00`. Confirm the Result page says booking, shipment, and invoice were saved. Verify the linked records and invoice cardinality:

   ```sql
   DECLARE @CustomerUsername nvarchar(80) = N'e2e_customer_<tag>';
   DECLARE @RouteName nvarchar(120) = N'E2E Route <tag>';
   SELECT b.BookingID, b.Status, r.RouteName, s.ShipmentID, s.CargoType, s.Weight, s.Volume,
          i.InvoiceID, i.Amount, i.PaymentStatus,
          (SELECT COUNT(*) FROM dbo.INVOICE AS i2 WHERE i2.BookingID = b.BookingID) AS InvoiceRows
   FROM dbo.[USER] AS u
   INNER JOIN dbo.CUSTOMER AS c ON c.UserID = u.UserID
   INNER JOIN dbo.BOOKING AS b ON b.CustomerID = c.UserID
   INNER JOIN dbo.VOYAGE AS v ON v.VoyageID = b.VoyageID
   INNER JOIN dbo.ROUTE AS r ON r.RouteID = v.RouteID
   INNER JOIN dbo.SHIPMENT AS s ON s.BookingID = b.BookingID
   INNER JOIN dbo.INVOICE AS i ON i.BookingID = b.BookingID
   WHERE u.Username = @CustomerUsername AND r.RouteName = @RouteName;
   ```

   Expect the test booking, its shipment, exactly one invoice row, and the agreed amount. The unique `INVOICE.BookingID` constraint is the database-side 1:1 guard.

6. **Record payment and compare revenue.** In **Invoices & payment history**, record a payment for that invoice with `Card`, `BankTransfer`, or `Cash`. Refresh the Customer page and confirm the paid state. Verify `PaymentStatus`, `PaymentMethod`, and `PaymentDate`, then compare the exact SQL total with the Admin **Collected revenue** KPI and the Reports revenue KPI (the UI formats the amount to whole currency units):

   ```sql
   DECLARE @CustomerUsername nvarchar(80) = N'e2e_customer_<tag>';
   SELECT i.InvoiceID, i.Amount, i.PaymentStatus, i.PaymentMethod, i.PaymentDate
   FROM dbo.INVOICE AS i
   INNER JOIN dbo.BOOKING AS b ON b.BookingID = i.BookingID
   INNER JOIN dbo.CUSTOMER AS c ON c.UserID = b.CustomerID
   INNER JOIN dbo.[USER] AS u ON u.UserID = c.UserID
   WHERE u.Username = @CustomerUsername;

   SELECT COALESCE(SUM(i.Amount), 0) AS ExpectedCollectedRevenue
   FROM dbo.INVOICE AS i
   INNER JOIN dbo.BOOKING AS b ON b.BookingID = i.BookingID
   WHERE i.PaymentStatus = N'Paid' AND b.Status <> N'Cancelled';
   ```

   Refresh **Admin overview** and **Reports** after the payment. Their values should match the SQL total after the UI's `N0` rounding; reopening Reports should execute fresh SQL queries.

7. **Submit and resolve a Claim; check the open-claims KPI.** In the Customer workspace, submit a claim against the test shipment with description `E2E Claim <tag>`. Verify it first appears as `Submitted`. In Admin **Cargo claims**, change its status to `Approved` and provide a nonblank resolution note. Confirm the Result page reports a successful commit/readback, then verify the stored decision and reviewer:

   ```sql
   DECLARE @CustomerUsername nvarchar(80) = N'e2e_customer_<tag>';
   DECLARE @ClaimDescription nvarchar(1500) = N'E2E Claim <tag>';
   SELECT claim.ClaimID, claim.Status, claim.Resolution, claim.ResolvedOn, adminUser.FullName AS ReviewedBy
   FROM dbo.CARGO_CLAIM AS claim
   INNER JOIN dbo.CUSTOMER AS c ON c.UserID = claim.CustomerID
   INNER JOIN dbo.[USER] AS customerUser ON customerUser.UserID = c.UserID
   LEFT JOIN dbo.ADMIN AS admin ON admin.UserID = claim.ResolvedByAdminID
   LEFT JOIN dbo.[USER] AS adminUser ON adminUser.UserID = admin.UserID
   WHERE customerUser.Username = @CustomerUsername AND claim.Description = @ClaimDescription;

   SELECT COUNT(*) AS ExpectedOpenClaims
   FROM dbo.CARGO_CLAIM
   WHERE Status IN (N'Submitted', N'UnderReview');
   ```

   Run the open-count query after submission and again after changing the claim to `Approved`: it should increase by one on submission and drop by one after approval because `Approved` is a final decision. Refresh both **Admin overview** and **Reports** at each checkpoint; their open-claims values should equal the SQL count. Also confirm that the all-status claims summary still includes the approved claim.

8. **Record Maintenance and compare its KPI.** In **Fleet operations**, add a maintenance record against the test vessel, with a unique description, RequestDate today, ScheduledDate no earlier than the request, CompletionDate no earlier than the scheduled date, Status `Completed`, and a nonzero cost such as `640.50`. Confirm the Result page and SQL row, then compare the live Admin **Recorded maintenance** and Reports **Maintenance cost** KPIs with the SQL total (the UI rounds to whole currency units):

   ```sql
   DECLARE @VesselName nvarchar(120) = N'E2E Vessel <tag>';
   DECLARE @Description nvarchar(1000) = N'E2E Maintenance <tag>';
   SELECT m.MaintenanceID, v.Name, m.Description, m.Status, m.RequestDate, m.ScheduledDate, m.CompletionDate, m.Cost
   FROM dbo.MAINTENANCE_RECORD AS m
   INNER JOIN dbo.VESSEL AS v ON v.VesselID = m.VesselID
   WHERE v.Name = @VesselName AND m.Description = @Description;

   SELECT COALESCE(SUM(Cost), 0) AS ExpectedMaintenanceCost
   FROM dbo.MAINTENANCE_RECORD;
   ```

   Reload the overview and Reports after saving. Both totals should reflect the new SQL row immediately.

9. **Reject an overlapping Voyage.** In **Network operations**, attempt to schedule a second voyage for the same test vessel whose date range overlaps the first. The Result page should show a conflict and no second voyage should be added. `AdminService` checks for an overlap inside a serializable transaction before writing; the SQL trigger is an additional database guard. In SQL, use the exact attempted time range and confirm only the original test voyage overlaps:

   ```sql
   DECLARE @VesselName nvarchar(120) = N'E2E Vessel <tag>';
   DECLARE @AttemptDeparture datetime2 = '<attempt departure ISO timestamp>';
   DECLARE @AttemptArrival datetime2 = '<attempt arrival ISO timestamp>';
   SELECT COUNT(*) AS ExistingOverlaps
   FROM dbo.VOYAGE AS v
   INNER JOIN dbo.VESSEL AS vessel ON vessel.VesselID = v.VesselID
   WHERE vessel.Name = @VesselName AND v.Status <> N'Cancelled'
     AND @AttemptDeparture < v.ArrivalDate AND @AttemptArrival > v.DepartureDate;
   ```

   Expect one existing voyage, not a newly inserted overlapping row.

10. **Reject an expired crew certificate and verify SQL-trigger error translation.** As Admin, create a test CrewManager account in **Accounts & access** with a unique username and a temporary password; then sign in as that manager. Register an Active crew member and add a certification issued before the test voyage that expires after its departure. Assign that crew member to the test voyage. Now edit the certification expiry to the day before the voyage departure (keep it on or after its issue date). The SQL certification trigger should reject the update with error `51216`; the service should show a clear Result-page conflict, not raw SQL text. Verify that SQL still contains the original valid expiry date and the assignment remains. Then add a second Active crew member with a certification that expired before today and attempt to assign that person to the test voyage; the service should reject the assignment before any insert. Verify no assignment exists for the expired-only crew member.

   ```sql
   DECLARE @CrewManagerUsername nvarchar(80) = N'e2e_crew_manager_<tag>';
   DECLARE @FutureVoyageID int = <test voyage id>;
   SELECT crew.CrewID, crew.FullName, cert.CertificationID, cert.CertificationName,
          cert.IssueDate, cert.ExpiryDate, assignment.VoyageID AS AssignedVoyageID
   FROM dbo.CREW_MEMBER AS crew
   INNER JOIN dbo.CREW_MANAGER AS manager ON manager.UserID = crew.RegisteredByManagerID
   INNER JOIN dbo.[USER] AS managerUser ON managerUser.UserID = manager.UserID
   LEFT JOIN dbo.CERTIFICATION AS cert ON cert.CrewID = crew.CrewID
   LEFT JOIN dbo.VOYAGE_ASSIGNMENT AS assignment
     ON assignment.CrewID = crew.CrewID AND assignment.VoyageID = @FutureVoyageID
   WHERE managerUser.Username = @CrewManagerUsername
   ORDER BY crew.FullName, cert.ExpiryDate;

   SELECT COUNT(*) AS ExpiredCrewAssignmentCount
   FROM dbo.VOYAGE_ASSIGNMENT AS assignment
   INNER JOIN dbo.CREW_MEMBER AS crew ON crew.CrewID = assignment.CrewID
   INNER JOIN dbo.CREW_MANAGER AS manager ON manager.UserID = crew.RegisteredByManagerID
   INNER JOIN dbo.[USER] AS managerUser ON managerUser.UserID = manager.UserID
   WHERE managerUser.Username = @CrewManagerUsername
     AND crew.FullName = N'E2E Expired Crew <tag>' AND assignment.VoyageID = @FutureVoyageID;
   ```

   After the trigger rejection, the original valid certification and assignment should remain unchanged. After the expired-only assignment attempt, the corresponding crew/voyage pair should not appear in `VOYAGE_ASSIGNMENT`.

11. **Reject an over-capacity shipment.** Back in the test Customer account, attempt a second booking on the test voyage with weight `900` tonnes and volume `100` m³. The existing shipment is `200` tonnes and `100` m³ against a `1000`/`1000` vessel, so the combined weight exceeds capacity. The Result page should report the capacity conflict. The Customer service checks aggregate weight and volume inside a serializable transaction before writing; SQL should still show only the first booking/shipment/invoice, and the command log should show the capacity reads but no second insert:

   ```sql
   DECLARE @CustomerUsername nvarchar(80) = N'e2e_customer_<tag>';
   DECLARE @RouteName nvarchar(120) = N'E2E Route <tag>';
   SELECT COUNT(DISTINCT b.BookingID) AS BookingCount,
          COUNT(DISTINCT s.ShipmentID) AS ShipmentCount,
          COUNT(DISTINCT i.InvoiceID) AS InvoiceCount,
          COALESCE(SUM(s.Weight), 0) AS BookedWeight,
          COALESCE(SUM(s.Volume), 0) AS BookedVolume
   FROM dbo.[USER] AS u
   INNER JOIN dbo.CUSTOMER AS c ON c.UserID = u.UserID
   INNER JOIN dbo.BOOKING AS b ON b.CustomerID = c.UserID
   INNER JOIN dbo.VOYAGE AS v ON v.VoyageID = b.VoyageID
   INNER JOIN dbo.ROUTE AS r ON r.RouteID = v.RouteID
   LEFT JOIN dbo.SHIPMENT AS s ON s.BookingID = b.BookingID
   LEFT JOIN dbo.INVOICE AS i ON i.BookingID = b.BookingID
   WHERE u.Username = @CustomerUsername AND r.RouteName = @RouteName;
   ```

   Expect the original booking only, with `200` tonnes, `100` m³, and one invoice. The two capacity enforcement triggers remain the database backstop for shipment/booking writes that bypass application prevalidation.

For each positive write above, correlate the browser submit time with the console's `Executed DbCommand` statements for the corresponding `INSERT` or `UPDATE`, then verify the committed rows independently in SQL Server. For failed validations, confirm no partial rows remain. The certification-edit case deliberately exercises a database trigger and its Result-page translation; the other constraint cases are normally rejected by service checks before a write. Do not turn on sensitive-data logging in a shared or production environment.

## Customer workspace end-to-end verification

Run these steps against a disposable SQL Server database after completing the voyage, signup, booking, payment, and claim setup in steps 3–7 above. Use two independent test Customer accounts, a unique ASCII username/email tag, and a test-only password that is not used outside the disposable database. Use Arabic or other Unicode text for Customer profile fields; do not put passwords or secrets into SQL scripts, logs, or screenshots.

1. **Verify signup persistence and Unicode.** Open `/Account/SignUp` and create a Company account. Use a unique username and email, an Arabic full name such as `عميل تجريبي <tag>`, Arabic company/address values, a tax value, and Arabic-Indic digits in the optional phone field. Complete all password fields with a test-only password. Signup should commit the linked rows, sign the Customer in, and redirect directly to the valid Customer workspace with a welcome confirmation. Confirm that the Customer navigation and profile section are available. Sign out and sign in again with this signup account to verify the saved credentials.

   ```sql
   DECLARE @CustomerUsername nvarchar(80) = N'e2e_customer_ar_<tag>';
   SELECT u.UserID, u.Username, u.FullName, u.Email, u.Phone,
          c.CustomerType, c.CompanyName, c.TaxNumber, c.Street, c.City, c.Country
   FROM dbo.[USER] AS u
   INNER JOIN dbo.CUSTOMER AS c ON c.UserID = u.UserID
   WHERE u.Username = @CustomerUsername;
   ```

   Expect exactly one linked `USER`/`CUSTOMER` row pair. Compare every displayed value with the submitted Unicode text; the Arabic characters and optional phone text must survive the write/readback. The username, email, password confirmation, customer type, and Company-name requirement should produce readable validation when invalid.

2. **Verify the profile read/write.** In **My profile**, edit the full name, email, phone, customer type, company name, tax number, street, city, and country using Arabic/Unicode values. Save and confirm the Result page reports a committed SQL update; reload the workspace and confirm every value remains. The username is read-only, and password changes remain in the separate account-security flow. Re-run the SQL query in step 1 and compare the changed values.

3. **Verify an Admin-created Customer can sign in and receive a reset password.** As Admin, use **Accounts & access** to create another Customer with a unique username, email, company/individual details, optional Arabic phone/address values, and a test-only password. Sign out and sign in as that Customer. The Customer role should resolve to the Customer workspace and show the saved account/profile values. Confirm the linked rows in SQL with the query in step 1. As Admin, use the account's **Reset password** action to set a different test-only password of at least 12 characters. The Result page should identify the account and confirm the write without displaying the password or hash. Sign out, sign in as the Customer with the replacement password, and confirm the Customer workspace loads. Check stored hash metadata without selecting or printing the hash:

   ```sql
   DECLARE @CustomerUsername nvarchar(80) = N'e2e_customer_admin_<tag>';
   SELECT u.Username,
          CASE WHEN LEN(u.[Password]) = 60
                    AND LEFT(u.[Password], 4) IN (N'$2a$', N'$2b$', N'$2y$')
               THEN 1 ELSE 0 END AS BCryptHashShapeValid
   FROM dbo.[USER] AS u
   WHERE u.Username = @CustomerUsername;
   ```

   Expect one row with `BCryptHashShapeValid = 1`; the successful login verifies the hash matches the replacement password. This also checks that account reset is Admin-only and the refreshed Accounts & access page is loaded from SQL Server. The initial provisioned Admin password-change prompt is covered separately in the startup/account-security checks below.

4. **Verify live Customer reads and readable results.** As each Customer, search the voyage created in step 3 above by origin, destination, and departure date. Confirm the result list comes from the live schedule, presents route, vessel, operator, departure/arrival, and voyage status, and shows no numeric database keys, IMO numbers, or vessel-capacity internals. Create or update a booking using valid cargo values and the agreed invoice amount. Confirm the Result page is readable and the refreshed **My bookings**, **My shipments**, and **My invoices and payments** sections show the committed records with route/status values, cargo weight/volume, container count, invoice dates, payment method, and payment state. Record payment using one supported method and verify `PaymentStatus`, `PaymentMethod`, and `PaymentDate` with step 6 above. Submit, edit while still `Submitted`, and withdraw a claim before review; then submit another claim and resolve it as Admin using step 7 above. Confirm refreshed Customer views show the resolution note and resolved date. Check that empty-state actions guide the second account to its next operation before it creates any records.

5. **Attempt cross-Customer reads and writes.** In SQL, identify a booking, shipment, invoice, and submitted claim owned by Customer A. Sign in as Customer B and confirm those records are absent from B's workspace and profile. Using the browser's normal antiforgery token and a test-only request replay, submit Customer B's own forms with Customer A's values substituted into the hidden booking/invoice/claim fields. Exercise booking edit/cancel, invoice payment, claim edit/delete, and claim submission with Customer A's shipment value. Each operation must return a readable not-found/ownership result; it must not reveal Customer A's details or alter/delete A's records. Afterward, query A's booking/status, invoice/payment fields, shipment, and claim/status again and confirm they are unchanged. Also save B's profile and verify the SQL `USER`/`CUSTOMER` rows for A remain unchanged. These SQL identifiers are test inputs only and must never be rendered as Customer-facing labels.

6. **Verify Customer login, password change, logout, and role isolation.** Sign in as the Customer, use the top-bar **Password** action to change to another test-only password of at least 12 characters, and confirm the Result page without exposing either password. Sign out, sign back in with the replacement password, and confirm the Customer workspace loads. While signed in as Customer, request Admin, PortAgent, and CrewManager URLs directly; each role-only workspace must be denied, and no role-specific links or data should appear in Customer navigation. Sign in as a non-Customer role and request `/Customer`; it must be denied. In a disposable database with the environment-provisioned first Admin, sign in using its configured initial password and confirm the middleware redirects to **Change password** before any workspace is available. Change it, sign out, sign in with the new password, and confirm the force-change redirect no longer occurs. Do not reuse the initial Admin or Customer test passwords.

All Customer-owned reads/writes must be scoped by the signed-in `UserID`/`CustomerID`; the independent browser accounts and SQL before/after checks are intended to catch accidental unfiltered loads and ID-tampering regressions. The database foreign keys prevent normal orphaned profile, booking, shipment, invoice, and claim relationships; the Customer views also render safe fallback labels if related display data is absent.

## Admin Requests and Customer profile E2E

Run this sequence in the same disposable SQL Server database after completing the supporting port, vessel, route, and future-voyage setup above. Use unique test usernames and values, and keep the browser session signed in as the indicated role. The new Admin pages use the existing 20-table schema; no customer, request, or audit-history table is added.

1. **Sign up and confirm the shared identity key.** Register a test Customer at `/Account/SignUp` with a unique username, email, and password of at least 12 characters. Confirm that signup signs the Customer in, then sign in as Admin in a separate browser profile and open **Accounts & access**. The customer account must be present in the Admin directory. Verify the shared primary/foreign key in SQL:

   ```sql
   DECLARE @CustomerUsername nvarchar(80) = N'e2e_customer_<tag>';
   SELECT u.UserID, c.UserID AS CustomerUserID, u.Username, u.FullName, u.Email,
          u.Phone, c.CustomerType, c.CompanyName, c.TaxNumber, c.Street, c.City, c.Country
   FROM dbo.[USER] AS u
   INNER JOIN dbo.CUSTOMER AS c ON c.UserID = u.UserID
   WHERE u.Username = @CustomerUsername;
   ```

   Expect exactly one row with `UserID = CustomerUserID`. The signup operation creates the linked records in one transaction, commits, reloads the joined Customer and User, and the Admin accounts query reads the complete User directory with Customer details.

2. **Create a booking and confirm all linked records in SQL Server.** As that Customer, search the prepared future voyage and submit a booking with cargo type `E2E Requests Cargo <tag>`, weight `200`, volume `100`, one container, and invoice amount `1250.00`. Confirm the success Result page. Run the following fresh SQL query before using Admin status actions:

   ```sql
   DECLARE @CustomerUsername nvarchar(80) = N'e2e_customer_<tag>';
   DECLARE @RouteName nvarchar(120) = N'E2E Route <tag>';
   SELECT u.UserID, c.UserID AS CustomerID, b.BookingID, b.Status AS BookingStatus,
          b.VoyageID, s.ShipmentID, s.BookingID AS ShipmentBookingID,
          s.CargoType, s.Weight, s.Volume, s.ContainerCount, s.Status AS ShipmentStatus,
          s.CustomsStatus, i.InvoiceID, i.BookingID AS InvoiceBookingID,
          i.Amount, i.PaymentStatus,
          (SELECT COUNT(*) FROM dbo.INVOICE AS i2 WHERE i2.BookingID = b.BookingID) AS InvoiceRows
   FROM dbo.[USER] AS u
   INNER JOIN dbo.CUSTOMER AS c ON c.UserID = u.UserID
   INNER JOIN dbo.BOOKING AS b ON b.CustomerID = c.UserID
   INNER JOIN dbo.VOYAGE AS v ON v.VoyageID = b.VoyageID
   INNER JOIN dbo.ROUTE AS r ON r.RouteID = v.RouteID
   INNER JOIN dbo.SHIPMENT AS s ON s.BookingID = b.BookingID
   INNER JOIN dbo.INVOICE AS i ON i.BookingID = b.BookingID
   WHERE u.Username = @CustomerUsername AND r.RouteName = @RouteName;
   ```

   Expect matching `CustomerID`, `BookingID`, `ShipmentBookingID`, and `InvoiceBookingID`; the `InvoiceRows` value must be exactly one. The booking, shipment, and invoice are saved and committed together, and the Customer workspace and Admin Requests pages read their rows back from SQL Server. In Admin, **Requests** must include this booking, cargo, invoice state, route, vessel, customer/company details, and any linked claims. **Accounts & access** must include every User and their Customer role data; **Cargo claims** must include every claim. Request-list paging must not hide the test booking when navigating to its page.

3. **Open the Admin request and save status changes transactionally.** From the Admin **Requests** list, open the matching request. Confirm the detail page shows customer contact/address, company and tax details when present, voyage route/ports/vessel/operator and dates, each shipment and cargo values, invoice/payment dates, claims/resolution, and shipment-linked incidents. Change the booking status from `Pending` to `Confirmed`; for its shipment, change status from `Booked` to `ReadyForLoading` and customs status from `Pending` to `Cleared`. The Result page must confirm the update. Reopen the request and verify fresh SQL Server state:

   ```sql
   DECLARE @CustomerUsername nvarchar(80) = N'e2e_customer_<tag>';
   SELECT b.BookingID, b.Status AS BookingStatus, s.ShipmentID,
          s.Status AS ShipmentStatus, s.CustomsStatus, i.PaymentStatus
   FROM dbo.[USER] AS u
   INNER JOIN dbo.CUSTOMER AS c ON c.UserID = u.UserID
   INNER JOIN dbo.BOOKING AS b ON b.CustomerID = c.UserID
   INNER JOIN dbo.SHIPMENT AS s ON s.BookingID = b.BookingID
   LEFT JOIN dbo.INVOICE AS i ON i.BookingID = b.BookingID
   WHERE u.Username = @CustomerUsername AND s.CargoType = N'E2E Requests Cargo <tag>';
   ```

   Expect `Confirmed`, `ReadyForLoading`, and `Cleared`. The Admin status services validate against the existing schema values, scope a shipment update to both `ShipmentID` and its parent `BookingID`, wrap each write in a SQL Server transaction, commit, and perform a fresh `AsNoTracking` readback. Invalid status strings and a cross-booking shipment identifier must not change any row. Return the booking to its desired test state before continuing the earlier payment, claim, or cancellation scenarios.

4. **Open the Customer profile from both Admin entry points.** In **Accounts & access**, use **View profile** on the Customer row; also open the same profile from the request list/detail. The Admin-only profile is read-only and must include saved USER/CUSTOMER contact/address fields, bookings, shipments, invoices and payment details, claims and resolution fields, and incidents whose `ShipmentID` belongs to that customer's shipment set. Follow the links back to each request and claim. The timeline displays only dates and milestones represented by existing schema columns (such as booking receipt, shipment handling, invoice/payment dates, claim submission/decision, and incident dates). It is explicitly not a complete audit log: the fixed 20-table schema has no per-transition status-history table, so do not treat a current status as if it were an earlier recorded status.

5. **Verify ownership and role authorization.** Create two test Customers, A and B, with separate bookings, shipments, invoices, and claims. As A, verify that the Customer workspace lists only A's bookings, shipments, invoices, and claims; repeat as B and verify B's records only. As each Customer, request `/Admin/Requests`, `/Admin/RequestDetails?bookingId=<other-customer-booking>`, `/Admin/CustomerProfile?customerId=<other-customer-id>`, `/Admin/Accounts`, and `/Admin/Claims` directly; each Admin-only endpoint must be denied and must not render customer information. A Customer should also be denied when directly requesting any other role-only workspace. From a normal antiforgery-protected test request, attempt to edit/cancel the other Customer's booking, pay the other Customer's invoice, edit/delete the other Customer's claim, and submit a claim against the other Customer's shipment. Each operation must fail its service ownership check; verify the other Customer's rows remain unchanged with SQL before/after queries. As Admin, confirm the Accounts directory and Request/Claims queries are unfiltered and include the new test records.

6. **Review English and Arabic layouts.** Use the language switcher, reload **Requests**, **Request details**, **Customer profile**, **Accounts**, and **Cargo claims** in both languages, and verify the selected language persists. Confirm Arabic document direction, tables, forms, buttons, badges, breadcrumbs, pagination, alerts, and Result pages remain readable at desktop and mobile widths. Check date/number punctuation and status labels, including the booking and shipment values above. Seeded port/route labels should localize only when the stored IDs, names, and route endpoints match the seed map; renamed or custom values should fall back to the exact stored text. User-entered names, cargo text, incident descriptions, claim descriptions, resolutions, and addresses must remain exactly as saved and are rendered with automatic text direction; only fixed UI, status, payment-method, and verified seeded-reference labels are translated.

## Verification performed and limits

- A static Python parser matched all 23 `CREATE TABLE` declarations and parsed 685 seed rows. Every seed insert table/column exists in the documented schema; NOT NULL, primary-key, declared unique-key, and foreign-key references passed. Expected row counts passed: 44 users, four seeded Admins, 30 Customers (12 company, 18 individual), five PortAgents, five CrewManagers, 17 ports, 68 port-facility links, ten vessel types, 40 vessels, eight routes, five route stops, 40 voyages/bookings/shipments/invoices, 33 containers, 40 crew members/certifications/vessel certificates/maintenance records, 34 voyage assignments, 32 claims, and 30 incidents.
- Static domain checks passed for the 12 vessel operators, all eight route names and ten vessel types, invoice-to-booking one-to-one and payment-field rules, voyage timing/status and vessel overlap, booking/voyage links, vessel/shipment capacity, container counts and ISO 6346 check digits, crew assignment overlap/active status/certification validity, claim ownership, and port-agent route scope. The `2026-12-19T12:00:00` generator anchor matches the audit date; the December 20 voyage is future-dated and marked `Scheduled`, `Confirmed`, and `Unpaid`. The fleet has 26 `GEN`-prefixed synthetic identifiers. The other 14 seven-digit values pass a static IMO check-digit calculation; this does not verify their registration in an external vessel registry.
- Re-running the temporary seed generator produced the same SQL as `database/02_seed.sql` after normalizing the 44 randomly regenerated BCrypt hashes. The temporary generator and audit scratch files were removed afterward.
- BCrypt-format checks found 44 cost-12 hashes and no plaintext demo-password markers. Tree-sitter parsed all 23 C# files without syntax-error or missing nodes. Static source scans found no legacy assignment-table references, raw SQL access APIs, InMemory/mock-provider markers, placeholder task markers, or demo-password strings. The follow-up claim review audit confirmed the five SQL/EF/UI/service status values align, final decisions require a nonblank note in both client and service validation, both open-claim KPIs count only `Submitted` and `UnderReview`, and the Admin write commits before its fresh readback. `node --check` passed for `app.js`; the comment scan found only permitted company attribution comments. `git diff --check` passed.
- The encoding audit decoded all 67 tracked files as UTF-8 and found no targeted mojibake indicators in `src/`, `database/`, `docs/`, or `README.md`. All seven SQL files have a UTF-8 BOM; the static SQL scan found 120 non-ASCII string literals and zero without the `N` prefix. All 56 schema text declarations are `NVARCHAR`, and all 56 EF string properties explicitly specify Unicode mappings; no legacy non-Unicode text types or explicit collations were found, and all 38 stored-procedure text parameters are `NVARCHAR`.
- The seed parser revalidated 685 rows and all 23 schema tables without changing schema scripts other than their BOMs. Maintenance, claim, and incident descriptions are respectively 40/40, 32/32, and 30/30 unique; all 30 sample customer street values are distinct. Static checks confirmed claim resolution/status consistency, a refrigerated shipment for the remaining temperature-excursion claim, unchanged customer/company names and vessel-name/IMO tuples, and the seeded Kholoud account plus Omar first-admin guard.
- The Customer workspace follow-up source audit confirmed that signup/profile fields cover the `USER` and `CUSTOMER` values, profile and operational queries/writes are filtered by the signed-in Customer key, and booking, invoice, shipment, and claim mutations perform ownership checks. Customer-visible labels omit numeric database keys, vessel IMO values, and internal capacity values; related-data fallbacks are present in the view and result summaries. Customer free-text inputs and result values use `dir="auto"`, while password inputs do not. These are source checks, not SQL Server runtime results. `node --check src/ShipCompany.Web/wwwroot/js/app.js` and `git diff --check` passed for the follow-up.
- The Customer workspace source review confirms server-side Customer `UserID` scoping and ownership checks for profile, booking, invoice, and claim writes; the UI presents shipment status/customs/cargo dimensions/container count, invoice dates/payment method/status/action, and claim resolution/date with actionable empty states. The shared responsive shell provides the sidebar, top bar, and reduced-motion-aware animations; role-only controllers enforce non-Customer route denial.
- The Admin Requests and customer-profile source review confirms an all-bookings, 25-row SQL-backed request queue; detail queries include customer, voyage, vessel, shipments, one-to-one invoice, claims, and shipment-linked incidents. Admin profile reads are keyed to the requested Customer and include only that Customer's related records. Booking and shipment status updates validate documented check-constraint values, verify the shipment/booking pair, use explicit transactions, commit, and perform fresh SQL readback. Signup and customer-profile writes verify linked User/Customer shared IDs after commit; profile writes are transactional. The Admin controller's class-level role authorization protects the new pages and posts. No schema, entity, or SQL script was changed.
- Both new Admin profiles build their dated timeline only from existing event-date columns; the fixed 20-entity schema does not retain every status transition. The UI and the manual test sequence disclose this limitation rather than presenting current values as a fabricated audit trail.
- Static checks for this task parsed all 27 C# files with no syntax errors, checked balanced markup in the three new Admin views, validated English/Arabic resource parity (1,159 keys) and all new page and timeline literals, confirmed localized fixed booking/shipment/customs/invoice/claim/severity/payment/customer-type values, and confirmed all 13 decimal Range annotations use invariant limits. Eleven distinct decimal form properties have locale-aware decimal inputs; 12 normalization checks including Arabic `12.66` and `1.11`, both decimal separators, grouping, Arabic/Persian digits, and Unicode minus passed. `node --check` and `git diff --check` passed.
- Admin password reset is a dedicated Admin-authorized operation with 12-character server validation, BCrypt cost 12, SQL readback and verification, and a result summary that does not contain the submitted password or hash. The reset/login scenario is documented but not executed against SQL Server.
- Local development uses the Development launch profile and local SQL Server settings; no bootstrap password is checked into configuration. Before first-Admin provisioning on an empty database, set `INITIAL_ADMIN_PASSWORD` through .NET User Secrets or the local process environment as described in the root README. The PowerShell and batch helpers target local SQL Server instances, use `sqlcmd -f 65001`, and reset the requested schema objects without changing the 20-entity schema.
- `dotnet`, `sqlcmd`, and PowerShell are not installed in this environment, so `dotnet build ShipCompanySystem.sln`, script execution, login/password-reset E2E, and SQL execution were not run. The local manual verification procedure above is documented but has not been executed here. No SQL Server runtime validation has confirmed schema/seed/trigger execution, persistence, rollback, startup connectivity, or Result-page database failures. Those remain deployment verification items and are not claimed as passed.

## Changed files

- `ShipCompanySystem.sln`
- `README.md`
- `database/01_schema.sql` through `database/07_indexes.sql`
- `docs/DB_INTEGRATION_VERIFICATION.md`
- `docs/README.md`
- `scripts/run-local.ps1` and `scripts/run-local.bat`
- `scripts/reset-local-db.ps1` and `scripts/reset-local-db.bat`
- `scripts/seed-local-db.ps1` and `scripts/seed-local-db.bat`
- `src/ShipCompany.Infrastructure/Data/ShipCompanyDbContext.cs`
- `src/ShipCompany.Infrastructure/Services/AccountService.cs`
- `src/ShipCompany.Infrastructure/Services/AdminService.cs`
- `src/ShipCompany.Infrastructure/Services/CustomerService.cs`
- `src/ShipCompany.Infrastructure/Services/InitialAdminProvisioner.cs`
- `src/ShipCompany.Infrastructure/Services/PortAgentService.cs`
- `src/ShipCompany.Infrastructure/Services/ReportService.cs`
- `src/ShipCompany.Web/Program.cs`
- `src/ShipCompany.Web/LocalizationDisplayExtensions.cs`
- `src/ShipCompany.Web/Resources/SharedResource.en.resx` and `src/ShipCompany.Web/Resources/SharedResource.ar.resx`
- `src/ShipCompany.Web/Properties/launchSettings.json`
- `src/ShipCompany.Web/appsettings.Development.json`
- `src/ShipCompany.Web/Controllers/AdminController.cs`
- `src/ShipCompany.Web/Controllers/AccountController.cs`
- `src/ShipCompany.Web/Views/Account/Login.cshtml`
- `src/ShipCompany.Application/Contracts/Services.cs`
- `src/ShipCompany.Application/Models/Forms.cs`
- `src/ShipCompany.Application/Models/PageModels.cs`
- `src/ShipCompany.Web/Controllers/CustomerController.cs`
- `src/ShipCompany.Web/Views/Account/SignUp.cshtml`
- `src/ShipCompany.Web/Views/Admin/Accounts.cshtml`
- `src/ShipCompany.Web/Views/Admin/Requests.cshtml`
- `src/ShipCompany.Web/Views/Admin/RequestDetails.cshtml`
- `src/ShipCompany.Web/Views/Admin/CustomerProfile.cshtml`
- `src/ShipCompany.Web/Views/Admin/Claims.cshtml`
- `src/ShipCompany.Web/Views/Admin/Fleet.cshtml`
- `src/ShipCompany.Web/Views/Admin/Network.cshtml`
- `src/ShipCompany.Web/Views/CrewManager/Index.cshtml`
- `src/ShipCompany.Web/Views/Customer/Index.cshtml`
- `src/ShipCompany.Web/Views/Shared/_Sidebar.cshtml`
- `src/ShipCompany.Web/Views/Shared/_Topbar.cshtml`
- `src/ShipCompany.Web/Views/Shared/_ResultPanel.cshtml`
- `src/ShipCompany.Web/wwwroot/css/app.css`
- `src/ShipCompany.Web/wwwroot/js/app.js`
- `src/ShipCompany.Web/Views/PortAgent/Index.cshtml`
- `src/ShipCompany.Web/appsettings.json`
