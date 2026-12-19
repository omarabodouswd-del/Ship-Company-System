using System.ComponentModel.DataAnnotations;
using ShipCompany.Application.Services;

namespace ShipCompany.Web.ViewModels;

public sealed class WorkHourIndexViewModel
{
    public int? CrewId { get; set; }
    public IReadOnlyList<WorkHourRow> Rows { get; set; } = Array.Empty<WorkHourRow>();
}

public sealed class WorkHourFormViewModel
{
    public int WorkHourId { get; set; }
    public int CrewMemberId { get; set; }
    public string CrewName { get; set; } = string.Empty;

    [Required]
    public DateTime WorkDate { get; set; } = DateTime.UtcNow.Date;

    [Range(0.01, 24)]
    public decimal HoursWorked { get; set; } = 8;

    [StringLength(300)]
    public string? TaskDescription { get; set; }
}
