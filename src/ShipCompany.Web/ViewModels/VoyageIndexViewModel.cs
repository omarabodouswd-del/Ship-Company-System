using ShipCompany.Application.Models;

namespace ShipCompany.Web.ViewModels;

public class VoyageIndexViewModel
{
    public IReadOnlyList<VoyageListRow> Rows { get; init; } = Array.Empty<VoyageListRow>();
}

public sealed class DashboardKpiViewModel
{
    public int FleetCount { get; set; }
    public int VoyageCount { get; set; }
    public int BookingCount { get; set; }
    public int ContainerCount { get; set; }
    public bool Live { get; set; } = true;
}
