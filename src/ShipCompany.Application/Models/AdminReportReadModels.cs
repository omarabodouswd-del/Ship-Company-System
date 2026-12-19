namespace ShipCompany.Application.Models;

public sealed class UserAdminRow
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed record VoyageUtilizationRow(
    int VoyageId,
    string VesselName,
    string RouteName,
    decimal CapacityWeight,
    decimal CapacityVolume,
    decimal BookedWeight,
    decimal BookedVolume,
    decimal WeightUtilPct,
    decimal VolumeUtilPct);

public sealed record RevenueByRouteRow(
    string RouteName,
    int VoyageCount,
    int BookingCount,
    decimal Revenue,
    decimal Collected);

public sealed record OverdueInvoiceRow(
    int InvoiceId,
    int BookingId,
    string CustomerName,
    decimal Amount,
    DateTime IssueDate,
    DateTime DueDate,
    string PaymentStatus,
    int DaysOverdue);

public sealed record MaintenanceCostRow(
    int MaintenanceId,
    string VesselName,
    DateTime RequestDate,
    DateTime? CompletionDate,
    decimal Cost,
    string Status);

public sealed record IncidentSummaryRow(
    int IncidentId,
    string PortName,
    DateTime IncidentDate,
    string IncidentType,
    string Severity);

public sealed record VoyageProfitabilityRow(
    int VoyageId,
    string RouteName,
    int BookingCount,
    decimal Revenue,
    decimal MaintenanceCost,
    decimal? Margin);

public sealed record ClaimSummaryRow(
    string Status,
    int ClaimCount);

public sealed record CrewAvailabilityRow(
    int CrewMemberId,
    string FullName,
    string Position,
    string Status,
    int AssignedVoyages,
    decimal TotalHours);

public sealed record ExpiringCertificateRow(
    string OwnerName,
    string CertificateName,
    DateTime ExpiryDate,
    int DaysToExpiry);
