using System.ComponentModel.DataAnnotations;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.ViewModels;

public sealed class UserAdminIndexViewModel
{
    public IReadOnlyList<UserAdminRow> Rows { get; set; } = Array.Empty<UserAdminRow>();
}

public sealed class UserAdminFormViewModel
{
    public int UserId { get; set; }

    [Required, StringLength(60)]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [Required]
    public string Role { get; set; } = "Customer";

    public int? PortId { get; set; }

    [StringLength(100, MinimumLength = 10)]
    public string? Password { get; set; }

    public bool IsEdit => UserId != 0;
}

public sealed class UserResetPasswordViewModel
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 10)]
    public string NewPassword { get; set; } = string.Empty;
}

public sealed class ReportStatisticsViewModel
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int WithinDays { get; set; } = 30;
    public IReadOnlyList<VoyageUtilizationRow> Utilization { get; set; } = Array.Empty<VoyageUtilizationRow>();
    public IReadOnlyList<IncidentSummaryRow> Incidents { get; set; } = Array.Empty<IncidentSummaryRow>();
    public IReadOnlyList<MaintenanceCostRow> MaintenanceCosts { get; set; } = Array.Empty<MaintenanceCostRow>();
    public IReadOnlyList<CrewAvailabilityRow> CrewAvailability { get; set; } = Array.Empty<CrewAvailabilityRow>();
    public IReadOnlyList<ExpiringCertificateRow> ExpiringCertificates { get; set; } = Array.Empty<ExpiringCertificateRow>();
}

public sealed class ReportManagerialViewModel
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public DateTime? AsOfDate { get; set; }
    public IReadOnlyList<RevenueByRouteRow> RevenueByRoute { get; set; } = Array.Empty<RevenueByRouteRow>();
    public IReadOnlyList<OverdueInvoiceRow> OverdueInvoices { get; set; } = Array.Empty<OverdueInvoiceRow>();
    public IReadOnlyList<VoyageProfitabilityRow> Profitability { get; set; } = Array.Empty<VoyageProfitabilityRow>();
    public IReadOnlyList<ClaimSummaryRow> ClaimSummary { get; set; } = Array.Empty<ClaimSummaryRow>();
}
