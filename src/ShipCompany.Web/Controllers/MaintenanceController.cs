using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;
using ShipCompany.Application.Abstractions;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class MaintenanceController : Controller
{
    private readonly IMaintenanceService _maintenance;
    private readonly IFleetService _fleet;
    private readonly IRepository<User> _users;

    public MaintenanceController(IMaintenanceService maintenance, IFleetService fleet, IRepository<User> users)
    {
        _maintenance = maintenance;
        _fleet = fleet;
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? vesselId)
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Maintenance", null) };
        return View(new MaintenanceIndexViewModel { VesselId = vesselId, Rows = await _maintenance.ListMaintenanceAsync(vesselId) });
    }

    [HttpGet]
    public async Task<IActionResult> Form(int id = 0)
    {
        var row = id == 0 ? null : await _maintenance.GetMaintenanceRowAsync(id);
        if (id != 0 && row is null)
        {
            return NotFound();
        }

        var model = new MaintenanceFormViewModel
        {
            MaintenanceId = id,
            VesselId = row?.VesselId ?? 0,
            Description = row?.Description,
            RequestDate = row?.RequestDate ?? DateTime.UtcNow.Date,
            ScheduledDate = row?.ScheduledDate,
            CompletionDate = row?.CompletionDate,
            Cost = row?.Cost ?? 0,
            Status = row?.Status ?? "Requested",
            VesselName = row?.VesselName ?? string.Empty
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(MaintenanceFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _maintenance.SaveMaintenanceAsync(new MaintenanceRecord
                {
                    MaintenanceId = model.MaintenanceId,
                    VesselId = model.VesselId,
                    ReviewedByAdminID = await CurrentUserIdAsync(),
                    Description = model.Description,
                    RequestDate = model.RequestDate.Date,
                    ScheduledDate = model.ScheduledDate?.Date,
                    CompletionDate = model.CompletionDate?.Date,
                    Cost = model.Cost,
                    Status = model.Status
                });
                TempData["StatusMessage"] = "Maintenance record saved.";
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

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(MaintenanceReviewViewModel model)
    {
        try
        {
            await _maintenance.ReviewMaintenanceAsync(model.MaintenanceId, model.Decision, model.NewScheduledDate, model.NewCompletionDate, await CurrentUserIdAsync());
            TempData["StatusMessage"] = "Maintenance record reviewed.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Form), new { id = model.MaintenanceId });
    }

    private async Task<int> CurrentUserIdAsync()
    {
        var userName = User.Identity?.Name ?? string.Empty;
        var matches = await _users.ListAsync(u => u.UserName == userName);
        return matches.SingleOrDefault()?.UserId ?? 0;
    }
}
