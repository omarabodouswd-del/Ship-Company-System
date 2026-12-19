> **RESOLVED (2026-12-19).** The system now runs on the canonical
> `database/ShipCompany_Complete_SSMS.sql` schema: database **ShipCompanyDB** with
> **23 tables**, 6 views, 4 triggers and full seed data. This file documents the
> earlier 24-table draft and is kept for history only.

# Schema Status

Resolved. The SQL Server schema and seed data were derived from the descriptions in RULES.md, ARCHITECTURE.md, and lecture_rules.md on explicit direction to fill the database scripts. This file is the entity and relationship report for that schema.

## Entities

24 tables in `database/01_schema.sql`:

| Entity | Table | Primary key | Notes |
| --- | --- | --- | --- |
| User (super) | User | UserId | UserName and Email unique, PasswordHash stores BCrypt, MustChangePassword flag |
| Admin (sub) | Admin | UserId | PK is also FK to User |
| Customer (sub) | Customer | UserId | PK is also FK to User, CompanyName |
| Port Agent (sub) | PortAgent | UserId | PK is also FK to User, linked to Port |
| Crew Manager (sub) | CrewManager | UserId | PK is also FK to User |
| Vessel Type | VesselType | VesselTypeId | Lookup |
| Port | Port | PortId | Name, City, Country, Code unique |
| Vessel | Vessel | VesselId | IMOCode unique, capacity in tons and m3, FK to VesselType and home Port |
| Route | Route | RouteId | Origin and destination FK to Port |
| Route Stop | RouteStop | RouteStopId | Ordered stops per route |
| Voyage | Voyage | VoyageId | VoyageCode unique, FK to Route and Vessel, status vocabulary |
| Crew Member | CrewMember | CrewMemberId | Position, nationality, status vocabulary |
| Crew Certification | CrewCertification | CrewCertificationId | Unique code, validity window |
| Voyage Assignment | VoyageAssignment | VoyageAssignmentId | FK to Voyage and CrewMember, unique pair |
| Booking | Booking | BookingId | BookingCode unique, FK to Customer and Voyage |
| Shipment | Shipment | ShipmentId | ShipmentCode unique, FK to Booking and Voyage |
| Container | Container | ContainerId | ContainerCode unique, optional current Shipment |
| Invoice | Invoice | InvoiceId | InvoiceCode unique, FK to Booking, positive total, paid not exceeding total |
| Payment | Payment | PaymentId | PaymentCode unique, FK to Invoice |
| Maintenance | Maintenance | MaintenanceId | FK to Vessel, cost and date window |
| Vessel Certificate | VesselCertificate | VesselCertificateId | Unique code, validity window |
| Cargo Claim | CargoClaim | CargoClaimId | ClaimCode unique, FK to Shipment |
| Incident | Incident | IncidentId | IncidentCode unique, FK to Vessel, optional Voyage |
| Work Hour | WorkHour | WorkHourId | FK to CrewMember, one row per crew per day |

## Integrity Rules

- Super-sub mapping: Admin, Customer, PortAgent, and CrewManager share the User primary key as foreign key.
- Status vocabularies are enforced with CHECK constraints on Voyage, Booking, Shipment, Container, Invoice, Maintenance, CargoClaim, Incident, CrewMember, and Vessel.
- Invoice CHECK constraints keep TotalAmount positive and PaidAmount between zero and TotalAmount.
- Triggers in `database/06_triggers.sql` enforce: no overlapping voyages per vessel, no overlapping crew assignments, certification coverage for assignment windows, payments never exceeding invoice totals, invoice payment totals kept in sync with payments, and voyage load kept below vessel capacity.
- Seed data satisfies every rule and includes the documented edge cases: certificates expiring within 30 days of 2026-12-18 and already expired, unpaid, partially paid, fully paid, overdue and cancelled invoices, all voyage and claim statuses, and high and low voyage utilization.
