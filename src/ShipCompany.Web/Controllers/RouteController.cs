using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class RouteController : Controller
{
    private readonly IRouteService _routes;
    private readonly IFleetService _fleet;

    public RouteController(IRouteService routes, IFleetService fleet)
    {
        _routes = routes;
        _fleet = fleet;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Routes", null) };
        return View(await _routes.ListRoutesAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Form(int id = 0)
    {
        var route = id == 0 ? null : await _routes.GetRouteAsync(id);
        if (id != 0 && route is null)
        {
            return NotFound();
        }

        var model = new RouteFormViewModel
        {
            RouteId = route?.RouteId ?? 0,
            Name = route?.Name ?? string.Empty,
            OriginPortId = route?.OriginPortId ?? 0,
            DestinationPortId = route?.DestinationPortId ?? 0,
            DistanceNauticalMiles = route?.DistanceNauticalMiles ?? 0,
            EstimatedDurationHours = route?.EstimatedDurationHours ?? 0,
            IsActive = route?.IsActive ?? true
        };

        return View(await PopulateAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(RouteFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _routes.SaveRouteAsync(model.ToEntity());
                TempData["StatusMessage"] = "Route saved.";
                TempData["StatusTone"] = "success";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (System.Data.Common.DbException)
            {
                ModelState.AddModelError(string.Empty, "Saving is unavailable because the SQL database cannot be reached. " + ShipCompany.Web.Infrastructure.DatabaseBootstrapper.UnreachableMessage());
            }
        }

        return View(await PopulateAsync(model));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var routes = await _routes.ListRoutesAsync();
        var route = routes.FirstOrDefault(r => r.RouteId == id);
        if (route is null)
        {
            return NotFound();
        }

        var ports = await _fleet.ListPortsAsync();
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Routes", "/Route"), new(route.Name, null) };
        return View(new RouteDetailsViewModel
        {
            Route = route,
            Stops = await _routes.ListStopsAsync(id),
            Ports = ports.Select(p => new SelectListItem($"{p.Name} ({p.Code})", p.PortId.ToString())).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddStop(RouteStopFormViewModel model)
    {
        try
        {
            await _routes.AddStopAsync(model.RouteId, model.PortId, model.StopOrder);
            TempData["StatusMessage"] = "Stop added.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }
        catch (System.Data.Common.DbException)
        {
            TempData["StatusMessage"] = "Saving is unavailable because the SQL database cannot be reached. " + ShipCompany.Web.Infrastructure.DatabaseBootstrapper.UnreachableMessage();
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id = model.RouteId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveStop(int routeStopId, int routeId)
    {
        try
        {
            await _routes.RemoveStopAsync(routeStopId);
            TempData["StatusMessage"] = "Stop removed.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id = routeId });
    }

    private async Task<RouteFormViewModel> PopulateAsync(RouteFormViewModel model)
    {
        var ports = await _fleet.ListPortsAsync();
        return new RouteFormViewModel
        {
            RouteId = model.RouteId,
            Name = model.Name,
            OriginPortId = model.OriginPortId,
            DestinationPortId = model.DestinationPortId,
            DistanceNauticalMiles = model.DistanceNauticalMiles,
            EstimatedDurationHours = model.EstimatedDurationHours,
            IsActive = model.IsActive,
            Ports = ports.Select(p => new SelectListItem($"{p.Name} ({p.Code})", p.PortId.ToString())).ToList()
        };
    }
}
