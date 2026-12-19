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

    public ShipmentController(ICargoService cargo, IRepository<Booking> bookings)
    {
        _cargo = cargo;
        _bookings = bookings;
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

        var model = new ShipmentFormViewModel
        {
            ShipmentId = id,
            ShipmentCode = row?.ShipmentCode ?? string.Empty,
            BookingId = row?.BookingId ?? 0,
            Description = row?.Description,
            WeightTons = row?.WeightTons ?? 0,
            VolumeM3 = row?.VolumeM3 ?? 0,
            Status = row?.Status ?? "Pending"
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
                var booking = await _bookings.GetAsync(model.BookingId)
                    ?? throw new InvalidOperationException("Booking not found.");
                await _cargo.SaveShipmentAsync(new Shipment
                {
                    ShipmentId = model.ShipmentId,
                    ShipmentCode = model.ShipmentCode,
                    BookingId = model.BookingId,
                    VoyageId = booking.VoyageId,
                    Description = model.Description,
                    WeightTons = model.WeightTons,
                    VolumeM3 = model.VolumeM3,
                    Status = model.Status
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

        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Shipments", "/Shipment"), new(row.ShipmentCode, null) };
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
        return new ShipmentFormViewModel
        {
            ShipmentId = model.ShipmentId,
            ShipmentCode = model.ShipmentCode,
            BookingId = model.BookingId,
            Description = model.Description,
            WeightTons = model.WeightTons,
            VolumeM3 = model.VolumeM3,
            Status = model.Status,
            Bookings = bookings.Where(b => b.Status != "Cancelled").OrderByDescending(b => b.BookingId)
                .Select(b => new SelectListItem(b.BookingCode, b.BookingId.ToString(), b.BookingId == model.BookingId)).ToList(),
            Statuses = new List<string> { "Pending", "InTransit", "Delivered", "Delayed", "Lost", "Cancelled" }
                .Select(status => new SelectListItem(status, status, status == model.Status)).ToList()
        };
    }

    private static IReadOnlyList<string> LegalTransitions(string status)
    {
        return status switch
        {
            "Pending" => new[] { "InTransit", "Cancelled" },
            "InTransit" => new[] { "Delivered", "Delayed", "Lost", "Cancelled" },
            "Delayed" => new[] { "InTransit", "Delivered", "Lost", "Cancelled" },
            _ => Array.Empty<string>()
        };
    }
}
