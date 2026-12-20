using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Models;

public sealed class OperationResult
{
    public string Outcome { get; init; } = "Success";
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public IReadOnlyList<string> Issues { get; init; } = Array.Empty<string>();
    public IReadOnlyDictionary<string, string> Summary { get; init; } = new Dictionary<string, string>();

    public static OperationResult Succeeded(string title, string message, IReadOnlyDictionary<string, string>? summary = null) => new()
    {
        Outcome = "Success",
        Title = title,
        Message = message,
        Summary = summary ?? new Dictionary<string, string>()
    };

    public static OperationResult Failed(string outcome, string title, string message, IEnumerable<string>? issues = null) => new()
    {
        Outcome = outcome,
        Title = title,
        Message = message,
        Issues = issues?.ToArray() ?? Array.Empty<string>()
    };
}

public sealed class AuthenticatedUser
{
    public int UserID { get; init; }
    public string Username { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public int? PortID { get; init; }
    public bool RequiresPasswordChange { get; init; }
}

public sealed class AdminOverview
{
    public int VesselCount { get; init; }
    public int ScheduledVoyageCount { get; init; }
    public int OpenClaimCount { get; init; }
    public int OverdueInvoiceCount { get; init; }
    public decimal Revenue { get; init; }
    public decimal MaintenanceCost { get; init; }
}

public sealed class FleetWorkspace
{
    public IReadOnlyList<VesselType> VesselTypes { get; init; } = Array.Empty<VesselType>();
    public IReadOnlyList<Vessel> Vessels { get; init; } = Array.Empty<Vessel>();
    public IReadOnlyList<string> OperatorCompanies { get; init; } = Array.Empty<string>();
    public IReadOnlyList<VesselCertificate> Certificates { get; init; } = Array.Empty<VesselCertificate>();
    public IReadOnlyList<MaintenanceRecord> MaintenanceRecords { get; init; } = Array.Empty<MaintenanceRecord>();
}

public sealed class NetworkWorkspace
{
    public IReadOnlyList<Port> Ports { get; init; } = Array.Empty<Port>();
    public IReadOnlyList<Route> Routes { get; init; } = Array.Empty<Route>();
    public IReadOnlyList<RouteStop> RouteStops { get; init; } = Array.Empty<RouteStop>();
    public IReadOnlyList<Voyage> Voyages { get; init; } = Array.Empty<Voyage>();
    public IReadOnlyList<Vessel> Vessels { get; init; } = Array.Empty<Vessel>();
}

public sealed class ClaimsWorkspace
{
    public IReadOnlyList<CargoClaim> Claims { get; init; } = Array.Empty<CargoClaim>();
}

public sealed class AccountRow
{
    public int UserID { get; init; }
    public string Username { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string Role { get; init; } = string.Empty;
    public int? PortID { get; init; }
    public string? PortName { get; init; }
    public string? JobTitle { get; init; }
    public string? ShiftType { get; init; }
    public DateTime? StartDate { get; init; }
    public string? Department { get; init; }
    public string? OfficeLocation { get; init; }
    public string? CustomerType { get; init; }
    public string? CompanyName { get; init; }
    public string? TaxNumber { get; init; }
    public string? Street { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public bool IsFirstAdmin { get; init; }
}

public sealed class AccountsWorkspace
{
    public IReadOnlyList<AccountRow> Accounts { get; init; } = Array.Empty<AccountRow>();
    public IReadOnlyList<Port> Ports { get; init; } = Array.Empty<Port>();
}

public sealed class AdminRequestsWorkspace
{
    public IReadOnlyList<AdminBookingRow> Requests { get; init; } = Array.Empty<AdminBookingRow>();
    public int Page { get; init; } = 1;
    public int TotalPages { get; init; } = 1;
    public int TotalRequests { get; init; }
}

public sealed class AdminBookingRow
{
    public int BookingID { get; init; }
    public int CustomerID { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public string Username { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string CustomerType { get; init; } = string.Empty;
    public string? CompanyName { get; init; }
    public string? TaxNumber { get; init; }
    public string? Street { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public int RouteID { get; init; }
    public string RouteName { get; init; } = string.Empty;
    public int OriginPortID { get; init; }
    public string OriginPortName { get; init; } = string.Empty;
    public int DestinationPortID { get; init; }
    public string DestinationPortName { get; init; } = string.Empty;
    public string VesselName { get; init; } = string.Empty;
    public string VesselNumber { get; init; } = string.Empty;
    public string OperatorCompany { get; init; } = string.Empty;
    public DateTime DepartureDate { get; init; }
    public DateTime ArrivalDate { get; init; }
    public DateTime BookingDate { get; init; }
    public DateTime BookedOn { get; init; }
    public DateTime CutoffDate { get; init; }
    public string BookingStatus { get; init; } = string.Empty;
    public decimal CancellationFee { get; init; }
    public IReadOnlyList<string> CargoTypes { get; init; } = Array.Empty<string>();
    public int ShipmentCount { get; init; }
    public string? InvoiceStatus { get; init; }
    public decimal? InvoiceAmount { get; init; }
    public int ClaimCount { get; init; }
}

public sealed class AdminRequestDetailsViewModel
{
    public AdminBookingRow Booking { get; init; } = new();
    public IReadOnlyList<AdminShipmentRow> Shipments { get; init; } = Array.Empty<AdminShipmentRow>();
    public AdminInvoiceRow? Invoice { get; init; }
    public IReadOnlyList<AdminClaimRow> Claims { get; init; } = Array.Empty<AdminClaimRow>();
    public IReadOnlyList<AdminIncidentRow> Incidents { get; init; } = Array.Empty<AdminIncidentRow>();
    public IReadOnlyList<CustomerStatusHistoryEntry> StatusHistory { get; init; } = Array.Empty<CustomerStatusHistoryEntry>();
}

public sealed class AdminCustomerProfileViewModel
{
    public int CustomerID { get; init; }
    public string Username { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string CustomerType { get; init; } = string.Empty;
    public string? CompanyName { get; init; }
    public string? TaxNumber { get; init; }
    public string? Street { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
    public IReadOnlyList<AdminBookingRow> Bookings { get; init; } = Array.Empty<AdminBookingRow>();
    public IReadOnlyList<AdminShipmentRow> Shipments { get; init; } = Array.Empty<AdminShipmentRow>();
    public IReadOnlyList<AdminInvoiceRow> Invoices { get; init; } = Array.Empty<AdminInvoiceRow>();
    public IReadOnlyList<AdminClaimRow> Claims { get; init; } = Array.Empty<AdminClaimRow>();
    public IReadOnlyList<AdminIncidentRow> Incidents { get; init; } = Array.Empty<AdminIncidentRow>();
    public IReadOnlyList<CustomerStatusHistoryEntry> StatusHistory { get; init; } = Array.Empty<CustomerStatusHistoryEntry>();
}

public sealed class AdminShipmentRow
{
    public int ShipmentID { get; init; }
    public int BookingID { get; init; }
    public string CargoType { get; init; } = string.Empty;
    public decimal Weight { get; init; }
    public decimal Volume { get; init; }
    public int ContainerCount { get; init; }
    public string Status { get; init; } = string.Empty;
    public string CustomsStatus { get; init; } = string.Empty;
    public string? CustomsDocument { get; init; }
    public DateTime? HandledOn { get; init; }
    public string? HandledBy { get; init; }
    public int RouteID { get; init; }
    public string RouteName { get; init; } = string.Empty;
    public int OriginPortID { get; init; }
    public string OriginPortName { get; init; } = string.Empty;
    public int DestinationPortID { get; init; }
    public string DestinationPortName { get; init; } = string.Empty;
    public string VesselName { get; init; } = string.Empty;
    public DateTime DepartureDate { get; init; }
}

public sealed class AdminInvoiceRow
{
    public int InvoiceID { get; init; }
    public int BookingID { get; init; }
    public decimal Amount { get; init; }
    public DateTime IssueDate { get; init; }
    public DateTime DueDate { get; init; }
    public string PaymentStatus { get; init; } = string.Empty;
    public string? PaymentMethod { get; init; }
    public DateTime? PaymentDate { get; init; }
}

public sealed class AdminClaimRow
{
    public int ClaimID { get; init; }
    public int BookingID { get; init; }
    public int ShipmentID { get; init; }
    public string CargoType { get; init; } = string.Empty;
    public string ClaimType { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime ClaimDate { get; init; }
    public string Status { get; init; } = string.Empty;
    public string? Resolution { get; init; }
    public DateTime? ResolvedOn { get; init; }
    public string? ResolvedBy { get; init; }
}

public sealed class AdminIncidentRow
{
    public int IncidentID { get; init; }
    public int? ShipmentID { get; init; }
    public int? BookingID { get; init; }
    public string IncidentType { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTime IncidentDate { get; init; }
    public string Severity { get; init; } = string.Empty;
    public int PortID { get; init; }
    public string PortName { get; init; } = string.Empty;
    public string? CargoType { get; init; }
    public string? ReportedBy { get; init; }
}

public sealed class CustomerStatusHistoryEntry
{
    public DateTime OccurredOn { get; init; }
    public string EventKey { get; init; } = string.Empty;
    public string? StatusKey { get; init; }
    public string Reference { get; init; } = string.Empty;
    public int? ReferenceRouteID { get; init; }
    public int? ReferenceOriginPortID { get; init; }
    public int? ReferenceDestinationPortID { get; init; }
}

public sealed class CustomerProfileViewModel
{
    public string Username { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string? Phone { get; init; }
    public string CustomerType { get; init; } = string.Empty;
    public string? CompanyName { get; init; }
    public string? TaxNumber { get; init; }
    public string? Street { get; init; }
    public string? City { get; init; }
    public string? Country { get; init; }
}

public sealed class CustomerWorkspace
{
    public CustomerProfileViewModel? Profile { get; init; }
    public VoyageSearchForm Search { get; init; } = new();
    public IReadOnlyList<Port> Ports { get; init; } = Array.Empty<Port>();
    public IReadOnlyList<Voyage> SearchResults { get; init; } = Array.Empty<Voyage>();
    public IReadOnlyList<Booking> Bookings { get; init; } = Array.Empty<Booking>();
    public IReadOnlyList<Shipment> Shipments { get; init; } = Array.Empty<Shipment>();
    public IReadOnlyList<Invoice> Invoices { get; init; } = Array.Empty<Invoice>();
    public IReadOnlyList<CargoClaim> Claims { get; init; } = Array.Empty<CargoClaim>();
}

public sealed class PortAgentWorkspace
{
    public Port Port { get; init; } = null!;
    public IReadOnlyList<Voyage> Schedule { get; init; } = Array.Empty<Voyage>();
    public IReadOnlyList<Shipment> Shipments { get; init; } = Array.Empty<Shipment>();
    public IReadOnlyList<Container> Containers { get; init; } = Array.Empty<Container>();
    public IReadOnlyList<PortIncident> Incidents { get; init; } = Array.Empty<PortIncident>();
}

public sealed class CrewManagerWorkspace
{
    public IReadOnlyList<CrewMember> CrewMembers { get; init; } = Array.Empty<CrewMember>();
    public IReadOnlyList<Certification> Certifications { get; init; } = Array.Empty<Certification>();
    public IReadOnlyList<CrewAssignment> Assignments { get; init; } = Array.Empty<CrewAssignment>();
    public IReadOnlyList<Voyage> Voyages { get; init; } = Array.Empty<Voyage>();
    public decimal MonthlyPayroll { get; init; }
    public decimal HoursThisMonth { get; init; }
}

public sealed class ChartSeries
{
    public string Name { get; init; } = string.Empty;
    public IReadOnlyList<string> Labels { get; init; } = Array.Empty<string>();
    public IReadOnlyList<decimal> Values { get; init; } = Array.Empty<decimal>();
}

public sealed class ReportRow
{
    public string Label { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime? Date { get; init; }
}

public sealed class ReportsWorkspace
{
    public int ActiveVessels { get; init; }
    public int ScheduledVoyages { get; init; }
    public int OpenClaims { get; init; }
    public int OverdueInvoices { get; init; }
    public decimal Revenue { get; init; }
    public decimal MaintenanceCost { get; init; }
    public ChartSeries RevenueByRoute { get; init; } = new();
    public ChartSeries VesselUtilization { get; init; } = new();
    public ChartSeries MaintenanceByVessel { get; init; } = new();
    public ChartSeries ClaimsByStatus { get; init; } = new();
    public IReadOnlyList<ReportRow> VoyageProfitability { get; init; } = Array.Empty<ReportRow>();
    public IReadOnlyList<ReportRow> ExpiringCertificates { get; init; } = Array.Empty<ReportRow>();
    public IReadOnlyList<ReportRow> OverdueInvoiceRows { get; init; } = Array.Empty<ReportRow>();
    public IReadOnlyList<ReportRow> CrewRoster { get; init; } = Array.Empty<ReportRow>();
    public IReadOnlyList<ReportRow> ClaimSummary { get; init; } = Array.Empty<ReportRow>();
}

public sealed class ResultViewModel
{
    public string Outcome { get; init; } = "Success";
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public IReadOnlyList<string> Issues { get; init; } = Array.Empty<string>();
    public IReadOnlyDictionary<string, string> Summary { get; init; } = new Dictionary<string, string>();
    public string ReturnUrl { get; init; } = "/";
    public string ReturnLabel { get; init; } = "Return to workspace";
    public string DisplayCulture { get; init; } = "en";
}

public sealed class PageHeaderViewModel
{
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public string Eyebrow { get; init; } = string.Empty;
}

public sealed class KpiCardViewModel
{
    public string Label { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;
    public string Tone { get; init; } = "teal";
}

public sealed class EmptyStateViewModel
{
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string? ActionText { get; init; }
    public string? ActionUrl { get; init; }
}
