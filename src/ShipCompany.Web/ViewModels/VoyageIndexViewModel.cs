using ShipCompany.Application.Models;

namespace ShipCompany.Web.ViewModels;

public class VoyageIndexViewModel
{
    public IReadOnlyList<VoyageListRow> Rows { get; init; } = Array.Empty<VoyageListRow>();
}
