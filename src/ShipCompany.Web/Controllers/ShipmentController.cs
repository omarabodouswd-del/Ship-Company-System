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
public class ShipmentController : Controller
{
    private readonly ICargoService _cargo;
    private readonly IRepository<Booking> _bookings;
    private readonly IRepository<PortAgent> _agents;
    private readonly IRepository<User> _users;

    public ShipmentController(ICargoService cargo, IRepository<Booking> bookings, IRepository<PortAgent> agents, IRepository<User> users)
    {
        _cargo = cargo;
        _bookings = bookings;
        _agents = agents;
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Shipments", null) };
        return View(new ShipmentIndexViewModel { Rows = await _cargo.ListShipmentsAsync(null) });
    }

    [HttpGet]
    public async Task<IActionResult> Form(int id = 0)
    {
        var row = id == 0 ? null : await _cargo.GetShipmentRowAsync(id);
        if (id != 0 && row is null)
        {
            return NotFound();
        }

        Shipment? entity = null;
        if (id != 0)
        {
            entity = await _cargo.GetShipmentRowAsync(id) is null ? null : null;
        }

        var model = new ShipmentFormViewModel
        {
            ShipmentId = id,
            BookingId = 0,
            HandledByAgentID = 0,
            CargoType = string.Empty,
            Weight = 0,
            Volume = 0,
            ContainerCount = 1,
            Status = "Received",
            CustomsStatus = "Pending"
        };
        return View(await PopulateAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(ShipmentFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _cargo.SaveShipmentAsync(new Shipment
                {
                    ShipmentId = model.ShipmentId,
                    BookingId = model.BookingId,
                    HandledByAgentID = model.HandledByAgentID,
                    CargoType = model.CargoType,
                    Weight = model.Weight,
                    Volume = model.Volume,
                    ContainerCount = model.ContainerCount,
                    Status = model.Status,
                    CustomsStatus = model.CustomsStatus,
                    CustomsDocument = model.CustomsDocument,
                    HandledOn = DateTime.UtcNow
                });
                TempData["StatusMessage"] = "Shipment saved.";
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
        var row = await _cargo.GetShipmentRowAsync(id);
        if (row is null)
        {
            return NotFound();
        }

        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Shipments", "/Shipment"), new("Shipment #" + row.ShipmentId, null) };
        return View(new ShipmentDetailsViewModel { Row = row, LegalTransitions = LegalTransitions(row.Status) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Transition(int shipmentId, string toStatus)
    {
        try
        {
            await _cargo.TransitionShipmentAsync(shipmentId, toStatus);
            TempData["StatusMessage"] = $"Shipment moved to {toStatus}.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id = shipmentId });
    }

    private async Task<ShipmentFormViewModel> PopulateAsync(ShipmentFormViewModel model)
    {
        var bookings = await _bookings.ListAsync();
        var agents = await _agents.ListAsync();
        var users = await _users.ListAsync();
        return new ShipmentFormViewModel
        {
            ShipmentId = model.ShipmentId,
            BookingId = model.BookingId,
            HandledByAgentID = model.HandledByAgentID,
            CargoType = model.CargoType,
            Weight = model.Weight,
            Volume = model.Volume,
            ContainerCount = model.ContainerCount,
            Status = model.Status,
            CustomsStatus = model.CustomsStatus,
            CustomsDocument = model.CustomsDocument,
            Bookings = bookings.OrderByDescending(b => b.BookingId)
                .Select(b => new SelectListItem("Booking #" + b.BookingId, b.BookingId.ToString(), b.BookingId == model.BookingId)).ToList(),
            Agents = agents
                .Select(a => new SelectListItem(users.FirstOrDefault(u => u.UserId == a.UserId)?.FullName ?? a.UserId.ToString(), a.UserId.ToString(), a.UserId == model.HandledByAgentID)).ToList(),
            Statuses = new List<string> { "Received", "Loaded", "In Transit", "Discharged", "Delivered", "Held" }
                .Select(status => new SelectListItem(status, status, status == model.Status)).ToList(),
            CustomsStatuses = new List<string> { "Pending", "Cleared", "Held", "Rejected" }
                .Select(status => new SelectListItem(status, status, status == model.CustomsStatus)).ToList()
        };
    }

    private static IReadOnlyList<string> LegalTransitions(string status)
    {
        return status switch
        {
            "Received" => new[] { "Loaded", "Held" },
            "Loaded" => new[] { "In Transit", "Held" },
            "In Transit" => new[] { "Discharged", "Held" },
            "Discharged" => new[] { "Delivered", "Held" },
            "Held" => new[] { "Received" },
            _ => Array.Empty<string>()
        };
    }
}
