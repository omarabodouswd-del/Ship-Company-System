using System.ComponentModel.DataAnnotations;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.ViewModels;

public sealed class CrewIndexViewModel
{
    public IReadOnlyList<CrewListRow> Rows { get; set; } = Array.Empty<CrewListRow>();
}

public sealed class CrewFormViewModel
{
    public int CrewMemberId { get; set; }

    [Required]
    [StringLength(120)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(60)]
    [Display(Name = "Rank")]
    public string Position { get; set; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0", "999999999.99")]
    [Display(Name = "Salary")]
    public decimal Salary { get; set; }

    [Required]
    [Display(Name = "Hire date")]
    public DateTime HireDate { get; set; } = DateTime.UtcNow.Date;

    [StringLength(30)]
    [Display(Name = "Phone")]
    public string? PhoneNumber { get; set; }

    [Required]
    [Display(Name = "Status")]
    public string Status { get; set; } = "Active";

    public int RegisteredByManagerID { get; set; }

    public IReadOnlyList<string> StatusOptions { get; set; } = new[] { "Active", "On Leave", "Suspended", "Retired" };
}

public sealed class CrewCertificationFormViewModel
{
    public int CertificationId { get; set; }
    public int CrewMemberId { get; set; }
    public string CrewName { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    [Display(Name = "Certification name")]
    public string CertificationName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Issue date")]
    public DateTime IssueDate { get; set; } = DateTime.UtcNow.Date;

    [Required]
    [Display(Name = "Expiry date")]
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

    [Required]
    [Display(Name = "Vessel")]
    public int VesselId { get; set; }

    [StringLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required]
    [Display(Name = "Request date")]
    public DateTime RequestDate { get; set; } = DateTime.UtcNow.Date;

    [Display(Name = "Scheduled date")]
    public DateTime? ScheduledDate { get; set; }

    [Display(Name = "Completion date")]
    public DateTime? CompletionDate { get; set; }

    [Required]
    [Range(typeof(decimal), "0", "999999999.99")]
    [Display(Name = "Cost")]
    public decimal Cost { get; set; }

    [Required]
    [Display(Name = "Status")]
    public string Status { get; set; } = "Requested";

    public string VesselName { get; set; } = string.Empty;
    public IReadOnlyList<string> StatusOptions { get; set; } = new[] { "Requested", "Scheduled", "In Progress", "Completed", "Rejected" };
}

public sealed class MaintenanceReviewViewModel
{
    public int MaintenanceId { get; set; }
    public string Decision { get; set; } = string.Empty;

    [Display(Name = "New scheduled date")]
    public DateTime? NewScheduledDate { get; set; }

    [Display(Name = "New completion date")]
    public DateTime? NewCompletionDate { get; set; }
}

public sealed class IncidentIndexViewModel
{
    public int? PortId { get; set; }
    public IReadOnlyList<IncidentListRow> Rows { get; set; } = Array.Empty<IncidentListRow>();
}

public sealed class IncidentFormViewModel
{
    public int IncidentId { get; set; }

    [Required]
    [Display(Name = "Port")]
    public int PortId { get; set; }

    [Display(Name = "Shipment")]
    public int? ShipmentId { get; set; }

    [Required]
    [Display(Name = "Reported by agent")]
    public int ReportedByAgentID { get; set; }

    [Required]
    [Display(Name = "Incident date")]
    public DateTime IncidentDate { get; set; } = DateTime.UtcNow.Date;

    [Required]
    [StringLength(80)]
    [Display(Name = "Incident type")]
    public string IncidentType { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Severity")]
    public string Severity { get; set; } = "Low";

    [StringLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }
}
