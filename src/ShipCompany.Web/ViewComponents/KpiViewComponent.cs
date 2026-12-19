using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Abstractions;
using ShipCompany.Domain.Entities;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.ViewComponents;

public sealed class KpiViewComponent : ViewComponent
{
    private readonly IRepository<Vessel> _vessels;
    private readonly IRepository<Voyage> _voyages;
    private readonly IRepository<Booking> _bookings;
    private readonly IRepository<Container> _containers;

    public KpiViewComponent(IRepository<Vessel> vessels, IRepository<Voyage> voyages, IRepository<Booking> bookings, IRepository<Container> containers)
    {
        _vessels = vessels;
        _voyages = voyages;
        _bookings = bookings;
        _containers = containers;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = new DashboardKpiViewModel();
        try
        {
            model.FleetCount = await _vessels.CountAsync();
            model.VoyageCount = await _voyages.CountAsync();
            model.BookingCount = await _bookings.CountAsync();
            model.ContainerCount = await _containers.CountAsync();
        }
        catch (System.Data.Common.DbException)
        {
            model.Live = false;
        }

        return View(model);
    }
}
