using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public sealed class IncidentController : Controller
{
    private readonly IIncidentService _incidents;

    public IncidentController(IIncidentService incidents)
    {
        _incidents = incidents;
    }

    public async Task<IActionResult> Index(int? vesselId)
    {
        return View(new IncidentIndexViewModel
        {
            VesselId = vesselId,
            Rows = await _incidents.ListIncidentsAsync(vesselId),
        });
    }

    public async Task<IActionResult> Form(int? id)
    {
        if (id is null)
        {
            return View(new IncidentFormViewModel());
        }

        var row = await _incidents.GetIncidentRowAsync(id.Value);
        if (row is null)
        {
            TempData["StatusMessage"] = "Incident not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        return View(new IncidentFormViewModel
        {
            IncidentId = row.IncidentId,
            VesselId = row.VesselId,
            VoyageId = row.VoyageId,
            IncidentDate = row.IncidentDate,
            IncidentType = row.IncidentType,
            Severity = row.Severity,
            Description = row.Description,
            IncidentCode = row.IncidentCode,
            IsResolved = row.IsResolved,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(IncidentFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var saved = await _incidents.SaveIncidentAsync(new Incident
            {
                IncidentId = model.IncidentId,
                VesselId = model.VesselId,
                VoyageId = model.VoyageId,
                IncidentDate = model.IncidentDate,
                IncidentType = model.IncidentType,
                Severity = model.Severity,
                Description = model.Description,
            });
            TempData["StatusMessage"] = saved.IncidentId == model.IncidentId && model.IncidentId != 0
                ? "Incident updated."
                : "Incident recorded.";
            TempData["StatusTone"] = "success";
            return RedirectToAction(nameof(Index));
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(int id)
    {
        try
        {
            await _incidents.CloseIncidentAsync(id);
            TempData["StatusMessage"] = "Incident marked resolved.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Index));
    }
}
