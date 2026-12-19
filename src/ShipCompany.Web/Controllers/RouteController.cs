using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class RouteController : Controller
{
    private readonly IRouteService _routes;
    private readonly IFleetService _fleet;
    private readonly IRepository<User> _users;

    public RouteController(IRouteService routes, IFleetService fleet, IRepository<User> users)
    {
        _routes = routes;
        _fleet = fleet;
        _users = users;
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
            DistanceNauticalMiles = route?.DistanceNauticalMiles ?? 0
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
                await _routes.SaveRouteAsync(new ShipCompany.Domain.Entities.Route
                {
                    RouteId = model.RouteId,
                    Name = model.Name,
                    OriginPortId = model.OriginPortId,
                    DestinationPortId = model.DestinationPortId,
                    DistanceNauticalMiles = model.DistanceNauticalMiles,
                    DefinedByAdminID = await CurrentUserIdAsync()
                });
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
        var route = await _routes.GetRouteAsync(id);
        if (route is null)
        {
            return NotFound();
        }

        var rows = await _routes.ListRoutesAsync();
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Routes", "/Route"), new(route.Name, null) };
        return View(new RouteDetailsViewModel
        {
            Route = rows.First(r => r.RouteId == id),
            Stops = await _routes.ListStopsAsync(id),
            Ports = (await _fleet.ListPortsAsync()).Select(p => new SelectListItem(p.Name, p.PortId.ToString())).ToList()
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

        return RedirectToAction(nameof(Details), new { id = model.RouteId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveStop(int routeId, int portId, int stopOrder)
    {
        try
        {
            await _routes.RemoveStopAsync(routeId, portId, stopOrder);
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
            Ports = ports.Select(p => new SelectListItem(p.Name, p.PortId.ToString())).ToList()
        };
    }

    private async Task<int> CurrentUserIdAsync()
    {
        var userName = User.Identity?.Name ?? string.Empty;
        var matches = await _users.ListAsync(u => u.UserName == userName);
        return matches.SingleOrDefault()?.UserId ?? 0;
    }
}
