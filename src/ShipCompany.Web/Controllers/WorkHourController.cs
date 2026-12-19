using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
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

    public async Task<IActionResult> Form(int? id, int? crewId)
    {
        if (id is null)
        {
            return View(new WorkHourFormViewModel { CrewMemberId = crewId ?? 0 });
        }

        var row = await _workHours.GetRowAsync(id.Value);
        if (row is null)
        {
            TempData["StatusMessage"] = "Work hour entry not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        return View(new WorkHourFormViewModel
        {
            WorkHourId = row.WorkHourId,
            CrewMemberId = row.CrewMemberId,
            CrewName = row.CrewName,
            WorkDate = row.WorkDate,
            HoursWorked = row.HoursWorked,
            TaskDescription = row.TaskDescription,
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
            var saved = await _workHours.SaveAsync(new WorkHour
            {
                WorkHourId = model.WorkHourId,
                CrewMemberId = model.CrewMemberId,
                WorkDate = model.WorkDate.Date,
                HoursWorked = model.HoursWorked,
                TaskDescription = model.TaskDescription,
            });
            TempData["StatusMessage"] = saved.WorkHourId == model.WorkHourId && model.WorkHourId != 0
                ? "Work hour entry updated."
                : "Work hours recorded.";
            TempData["StatusTone"] = "success";
            return RedirectToAction(nameof(Index), new { crewId = saved.CrewMemberId });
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
