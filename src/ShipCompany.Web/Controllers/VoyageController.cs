using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize]
public class VoyageController : Controller
{
    private readonly IBookingService _bookings;
    private readonly IVoyageService _voyages;
    private readonly IRouteService _routes;
    private readonly IFleetService _fleet;
    private readonly IRepository<CrewMember> _crew;
    private readonly ShipCompany.Application.Services.ICrewService _crewService;
    private readonly IRepository<User> _users;

    public VoyageController(IBookingService bookings, IVoyageService voyages, IRouteService routes, IFleetService fleet, IRepository<CrewMember> crew, ShipCompany.Application.Services.ICrewService crewService, IRepository<User> users)
    {
        _bookings = bookings;
        _voyages = voyages;
        _routes = routes;
        _fleet = fleet;
        _crew = crew;
        _crewService = crewService;
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? origin, string? destination, DateTime? departure)
    {
        var rows = await _bookings.SearchVoyagesAsync(origin, destination, departure);
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Voyages", null) };
        return View(new VoyageIndexViewModel { Rows = rows });
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Form(int id = 0)
    {
        var voyage = id == 0 ? null : await _voyages.GetAsync(id);
        if (id != 0 && voyage is null)
        {
            return NotFound();
        }

        var model = new VoyageFormViewModel
        {
            VoyageId = voyage?.VoyageId ?? 0,
            RouteId = voyage?.RouteId ?? 0,
            VesselId = voyage?.VesselId ?? 0,
            DepartureDate = voyage?.DepartureDate ?? DateTime.UtcNow.AddDays(1),
            ArrivalDate = voyage?.ArrivalDate ?? DateTime.UtcNow.AddDays(8)
        };

        return View(await PopulateAsync(model));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(VoyageFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                if (model.VoyageId == 0)
                {
                    await _voyages.ScheduleAsync(model.RouteId, model.VesselId, await CurrentUserIdAsync(), model.DepartureDate, model.ArrivalDate);
                }
                else
                {
                    await _voyages.UpdateScheduleAsync(model.VoyageId, model.RouteId, model.VesselId, model.DepartureDate, model.ArrivalDate);
                }

                TempData["StatusMessage"] = "Voyage saved.";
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
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Details(int id)
    {
        var voyage = await _voyages.GetAsync(id);
        if (voyage is null)
        {
            return NotFound();
        }

        var scheduleRows = await _voyages.ListAsync();
        var row = scheduleRows.First(r => r.VoyageId == id);
        var legal = LegalTransitions(voyage.Status);
        var crew = await _crew.ListAsync();
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Voyages", "/Voyage"), new("Voyage #" + voyage.VoyageId, null) };
        return View(new VoyageDetailsViewModel
        {
            Voyage = row,
            LegalTransitions = legal,
            Assignments = await _voyages.ListAssignmentsAsync(id),
            CrewMembers = crew.Select(c => new SelectListItem($"{c.FullName} ({c.Position})", c.CrewMemberId.ToString())).ToList()
        });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Transition(int voyageId, string toStatus)
    {
        try
        {
            await _voyages.TransitionAsync(voyageId, toStatus);
            TempData["StatusMessage"] = $"Voyage moved to {toStatus}.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id = voyageId });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin + "," + Roles.PortAgent)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveDeparture(int voyageId)
    {
        try
        {
            await _voyages.ApproveDepartureAsync(voyageId, await CurrentUserIdAsync());
            TempData["StatusMessage"] = "Departure approved.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id = voyageId });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Release(int id, int crewMemberId)
    {
        try
        {
            await _voyages.RemoveAssignmentAsync(id, crewMemberId);
            TempData["StatusMessage"] = "Crew assignment released.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(AssignCrewFormViewModel model)
    {
        try
        {
            await _voyages.AssignCrewAsync(model.VoyageId, model.CrewMemberId, model.AssignedRole, model.AssignedOn);
            TempData["StatusMessage"] = "Crew member assigned.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id = model.VoyageId });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAssignment(int voyageId, int crewMemberId)
    {
        return await Release(voyageId, crewMemberId);
    }

    private async Task<VoyageFormViewModel> PopulateAsync(VoyageFormViewModel model)
    {
        var routes = await _routes.ListRoutesAsync();
        var vessels = await _fleet.ListVesselsAsync();
        return new VoyageFormViewModel
        {
            VoyageId = model.VoyageId,
            RouteId = model.RouteId,
            VesselId = model.VesselId,
            DepartureDate = model.DepartureDate,
            ArrivalDate = model.ArrivalDate,
            Routes = routes.Select(r => new SelectListItem($"{r.Name} ({r.OriginPort} to {r.DestinationPort})", r.RouteId.ToString(), r.RouteId == model.RouteId)).ToList(),
            Vessels = vessels.Select(v => new SelectListItem($"{v.Name} ({v.IMOCode})", v.VesselId.ToString(), v.VesselId == model.VesselId)).ToList()
        };
    }

    private static IReadOnlyList<string> LegalTransitions(string status)
    {
        return status switch
        {
            "Scheduled" => new[] { "In Transit", "Cancelled", "Delayed" },
            "Delayed" => new[] { "In Transit", "Cancelled", "Completed" },
            "In Transit" => new[] { "Completed", "Cancelled", "Delayed" },
            _ => Array.Empty<string>()
        };
    }

    private async Task<int> CurrentUserIdAsync()
    {
        var userName = User.Identity?.Name ?? string.Empty;
        var matches = await _users.ListAsync(u => u.UserName == userName);
        return matches.SingleOrDefault()?.UserId ?? 0;
    }
}
