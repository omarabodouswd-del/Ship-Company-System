using System.ComponentModel.DataAnnotations;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.ViewModels;

public sealed class WorkHourIndexViewModel
{
    public int? CrewId { get; set; }
    public IReadOnlyList<CrewAssignmentRow> Rows { get; set; } = Array.Empty<CrewAssignmentRow>();
}

public sealed class WorkHourFormViewModel
{
    [Required]
    public int CrewMemberId { get; set; }

    [Required]
    public int VoyageId { get; set; }

    public string CrewName { get; set; } = string.Empty;
    public string VoyageLabel { get; set; } = string.Empty;

    [Range(0, 24)]
    public decimal HoursWorked { get; set; }
}
