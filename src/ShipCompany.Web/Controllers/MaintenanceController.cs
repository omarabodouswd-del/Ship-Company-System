using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public sealed class MaintenanceController : Controller
{
    private readonly IMaintenanceService _maintenance;
    private readonly IFleetService _fleet;

    public MaintenanceController(IMaintenanceService maintenance, IFleetService fleet)
    {
        _maintenance = maintenance;
        _fleet = fleet;
    }

    public async Task<IActionResult> Index(int? vesselId)
    {
        return View(new MaintenanceIndexViewModel
        {
            VesselId = vesselId,
            Rows = await _maintenance.ListMaintenanceAsync(vesselId),
        });
    }

    public async Task<IActionResult> Form(int? id, int? vesselId)
    {
        if (id is null)
        {
            var vessel = vesselId is null ? null : await _fleet.GetVesselAsync(vesselId.Value);
            return View(new MaintenanceFormViewModel
            {
                VesselId = vesselId ?? 0,
                VesselName = vessel?.Name ?? string.Empty,
            });
        }

        var row = await _maintenance.GetMaintenanceRowAsync(id.Value);
        if (row is null)
        {
            TempData["StatusMessage"] = "Maintenance record not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        return View(new MaintenanceFormViewModel
        {
            MaintenanceId = row.MaintenanceId,
            VesselId = row.VesselId,
            VesselName = row.VesselName,
            MaintenanceType = row.MaintenanceType,
            Description = row.Description,
            StartDate = row.StartDate,
            EndDate = row.EndDate,
            Cost = row.Cost,
            Status = row.Status,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(MaintenanceFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var saved = await _maintenance.SaveMaintenanceAsync(new Maintenance
            {
                MaintenanceId = model.MaintenanceId,
                VesselId = model.VesselId,
                MaintenanceType = model.MaintenanceType,
                Description = model.Description,
                StartDate = model.StartDate.Date,
                EndDate = model.EndDate?.Date,
                Cost = model.Cost,
                Status = model.Status,
            });
            TempData["StatusMessage"] = saved.MaintenanceId == model.MaintenanceId && model.MaintenanceId != 0
                ? "Maintenance record updated."
                : "Maintenance scheduled.";
            TempData["StatusTone"] = "success";
            return RedirectToAction(nameof(Index), new { vesselId = saved.VesselId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
        catch (System.Data.Common.DbException)
        {
            ModelState.AddModelError(string.Empty, "Saving is unavailable because the SQL database cannot be reached. " + ShipCompany.Web.Infrastructure.DatabaseBootstrapper.UnreachableMessage());
            return View(model);
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var row = await _maintenance.GetMaintenanceRowAsync(id);
        if (row is null)
        {
            TempData["StatusMessage"] = "Maintenance record not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        return View(row);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(MaintenanceReviewViewModel model)
    {
        try
        {
            await _maintenance.ReviewMaintenanceAsync(model.MaintenanceId, model.Decision, model.NewStartDate?.Date, model.NewEndDate?.Date);
            TempData["StatusMessage"] = model.Decision == "Approve"
                ? "Maintenance approved and marked in progress."
                : model.Decision == "Reject"
                    ? "Maintenance rejected and cancelled."
                    : "Maintenance rescheduled.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id = model.MaintenanceId });
    }
}
