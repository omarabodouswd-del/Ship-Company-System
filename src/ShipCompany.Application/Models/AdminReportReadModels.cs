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
    public bool MustChangePassword { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class VoyageUtilizationRow
{
    public string VoyageCode { get; set; } = string.Empty;
    public string VesselName { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public DateTime DepartureDate { get; set; }
    public DateTime ArrivalDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal CapacityTons { get; set; }
    public decimal LoadTons { get; set; }
    public decimal UtilizationPercent { get; set; }
}

public sealed class RevenueByRouteRow
{
    public string RouteName { get; set; } = string.Empty;
    public int ReportYear { get; set; }
    public int ReportMonth { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal RevenueAmount { get; set; }
    public decimal CollectedAmount { get; set; }
    public int InvoiceCount { get; set; }
}

public sealed class OverdueInvoiceRow
{
    public string InvoiceCode { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string BookingCode { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal OutstandingAmount { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class MaintenanceCostRow
{
    public string VesselName { get; set; } = string.Empty;
    public string VesselType { get; set; } = string.Empty;
    public int MaintenanceCount { get; set; }
    public decimal TotalCost { get; set; }
    public decimal InProgressCost { get; set; }
    public int InProgressCount { get; set; }
    public int ScheduledCount { get; set; }
}

public sealed class IncidentSummaryRow
{
    public string HomePort { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string IncidentType { get; set; } = string.Empty;
    public int IncidentCount { get; set; }
    public int ResolvedCount { get; set; }
}

public sealed class VoyageProfitabilityRow
{
    public string VoyageCode { get; set; } = string.Empty;
    public string VesselName { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public DateTime DepartureDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public decimal AllocatedMaintenanceCost { get; set; }
    public decimal Profit { get; set; }
    public decimal? MarginPercent { get; set; }
}

public sealed class ClaimSummaryRow
{
    public string Status { get; set; } = string.Empty;
    public int ClaimCount { get; set; }
    public decimal TotalClaimAmount { get; set; }
    public int ResolvedCount { get; set; }
}

public sealed class CrewAvailabilityRow
{
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int AssignmentCountInPeriod { get; set; }
    public bool IsAvailableInPeriod { get; set; }
}

public sealed class ExpiringCertificateRow
{
    public string OwnerKind { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string CertificateName { get; set; } = string.Empty;
    public string CertificateCode { get; set; } = string.Empty;
    public string IssuingAuthority { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int DaysToExpiry { get; set; }
}
