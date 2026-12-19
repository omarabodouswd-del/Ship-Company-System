using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin + "," + Roles.CrewManager)]
public sealed class WorkHourController : Controller
{
    private readonly IWorkHourService _workHours;

    public WorkHourController(IWorkHourService workHours)
    {
        _workHours = workHours;
    }

    public async Task<IActionResult> Index(int? crewId)
    {
        return View(new WorkHourIndexViewModel
        {
            CrewId = crewId,
            Rows = await _workHours.ListAsync(crewId),
        });
    }

    public async Task<IActionResult> Form(int crewId, int voyageId)
    {
        var row = await _workHours.GetRowAsync(crewId, voyageId);
        if (row is null)
        {
            TempData["StatusMessage"] = "Crew assignment not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        return View(new WorkHourFormViewModel
        {
            CrewMemberId = row.CrewMemberId,
            VoyageId = row.VoyageId,
            CrewName = row.CrewName,
            VoyageLabel = row.VoyageLabel,
            HoursWorked = row.HoursWorked,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(WorkHourFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _workHours.SaveHoursAsync(model.CrewMemberId, model.VoyageId, model.HoursWorked);
            TempData["StatusMessage"] = "Work hours updated.";
            TempData["StatusTone"] = "success";
            return RedirectToAction(nameof(Index), new { crewId = model.CrewMemberId });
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
}
