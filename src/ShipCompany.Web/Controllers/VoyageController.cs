using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize]
public class VoyageController : Controller
{
    private readonly IBookingService _bookings;

    public VoyageController(IBookingService bookings)
    {
        _bookings = bookings;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var rows = await _bookings.ListVoyagesAsync();
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Voyages", null) };
        return View(new VoyageIndexViewModel { Rows = rows });
    }
}
