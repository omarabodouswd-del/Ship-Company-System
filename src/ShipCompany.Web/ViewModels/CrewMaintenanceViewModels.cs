using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.ViewModels;

public sealed class CrewIndexViewModel
{
    public IReadOnlyList<CrewListRow> Rows { get; set; } = Array.Empty<CrewListRow>();
}

public sealed class CrewFormViewModel
{
    public int CrewMemberId { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Nationality { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string Position { get; set; } = string.Empty;

    [Required]
    public DateTime HireDate { get; set; } = DateTime.UtcNow.Date;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [Required]
    public string Status { get; set; } = "Active";

    [ValidateNever]
    public IReadOnlyList<string> StatusOptions { get; set; } = new[] { "Active", "OnLeave", "Inactive" };
}

public sealed class CrewCertificationFormViewModel
{
    public int CrewCertificationId { get; set; }
    public int CrewMemberId { get; set; }
    public string CrewName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string CertificationName { get; set; } = string.Empty;

    [Required, StringLength(40)]
    public string CertificationCode { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string IssuingAuthority { get; set; } = string.Empty;

    [Required]
    public DateTime IssueDate { get; set; } = DateTime.UtcNow.Date;

    [Required]
    public DateTime ExpiryDate { get; set; } = DateTime.UtcNow.Date.AddYears(1);
}

public sealed class MaintenanceIndexViewModel
{
    public int? VesselId { get; set; }
    public IReadOnlyList<MaintenanceListRow> Rows { get; set; } = Array.Empty<MaintenanceListRow>();
}

public sealed class MaintenanceFormViewModel
{
    public int MaintenanceId { get; set; }
    public int VesselId { get; set; }

    [Required]
    public string MaintenanceType { get; set; } = "Engine";

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime StartDate { get; set; } = DateTime.UtcNow.Date;

    public DateTime? EndDate { get; set; }

    [Range(0, 999999999999.99)]
    public decimal Cost { get; set; }

    [Required]
    public string Status { get; set; } = "Scheduled";

    [ValidateNever]
    public IReadOnlyList<string> TypeOptions { get; set; } = new[] { "Engine", "Hull", "Electrical", "Safety", "Docking", "Other" };

    [ValidateNever]
    public IReadOnlyList<string> StatusOptions { get; set; } = new[] { "Scheduled", "InProgress", "Completed", "Cancelled" };

    [ValidateNever]
    public string VesselName { get; set; } = string.Empty;
}

public sealed class MaintenanceReviewViewModel
{
    public int MaintenanceId { get; set; }
    public string Decision { get; set; } = string.Empty;
    public DateTime? NewStartDate { get; set; }
    public DateTime? NewEndDate { get; set; }
}

public sealed class IncidentIndexViewModel
{
    public int? VesselId { get; set; }
    public IReadOnlyList<IncidentListRow> Rows { get; set; } = Array.Empty<IncidentListRow>();
}

public sealed class IncidentFormViewModel
{
    public int IncidentId { get; set; }
    public int VesselId { get; set; }
    public int? VoyageId { get; set; }

    [Required]
    public DateTime IncidentDate { get; set; } = DateTime.UtcNow;

    [Required]
    public string IncidentType { get; set; } = "Mechanical";

    [Required]
    public string Severity { get; set; } = "Medium";

    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [ValidateNever]
    public IReadOnlyList<string> TypeOptions { get; set; } = new[] { "Collision", "Fire", "Mechanical", "Weather", "Security", "Other" };

    [ValidateNever]
    public IReadOnlyList<string> SeverityOptions { get; set; } = new[] { "Low", "Medium", "High", "Critical" };

    [ValidateNever]
    public string IncidentCode { get; set; } = string.Empty;

    [ValidateNever]
    public bool IsResolved { get; set; }
}

public sealed class VesselCertificateIndexViewModel
{
    public int? VesselId { get; set; }
    public IReadOnlyList<VesselCertificateRow> Rows { get; set; } = Array.Empty<VesselCertificateRow>();
}

public sealed class VesselCertificateFormViewModel
{
    public int VesselCertificateId { get; set; }
    public int VesselId { get; set; }

    [Required, StringLength(100)]
    public string CertificateName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string IssuingAuthority { get; set; } = string.Empty;

    [Required]
    public DateTime IssueDate { get; set; } = DateTime.UtcNow.Date;

    [Required]
    public DateTime ExpiryDate { get; set; } = DateTime.UtcNow.Date.AddYears(1);

    [ValidateNever]
    public string CertificateCode { get; set; } = string.Empty;

    [ValidateNever]
    public string VesselName { get; set; } = string.Empty;
}
