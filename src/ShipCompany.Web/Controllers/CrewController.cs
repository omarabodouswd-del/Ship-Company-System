using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public sealed class CrewController : Controller
{
    private readonly ICrewService _crew;

    public CrewController(ICrewService crew)
    {
        _crew = crew;
    }

    public async Task<IActionResult> Index()
    {
        return View(new CrewIndexViewModel { Rows = await _crew.ListCrewAsync() });
    }

    public async Task<IActionResult> Form(int? id)
    {
        if (id is null)
        {
            return View(new CrewFormViewModel());
        }

        var detail = await _crew.GetCrewDetailAsync(id.Value);
        if (detail is null)
        {
            TempData["StatusMessage"] = "Crew member not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        return View(new CrewFormViewModel
        {
            CrewMemberId = detail.CrewMemberId,
            FullName = detail.FullName,
            Nationality = detail.Nationality,
            Position = detail.Position,
            HireDate = detail.HireDate,
            PhoneNumber = detail.PhoneNumber,
            Status = detail.Status,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(CrewFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var saved = await _crew.SaveCrewAsync(new CrewMember
            {
                CrewMemberId = model.CrewMemberId,
                FullName = model.FullName,
                Nationality = model.Nationality,
                Position = model.Position,
                HireDate = model.HireDate.Date,
                PhoneNumber = model.PhoneNumber,
                Status = model.Status,
            });
            TempData["StatusMessage"] = saved.CrewMemberId == model.CrewMemberId && model.CrewMemberId != 0
                ? "Crew member updated."
                : "Crew member added.";
            TempData["StatusTone"] = "success";
            return RedirectToAction(nameof(Details), new { id = saved.CrewMemberId });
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
        var detail = await _crew.GetCrewDetailAsync(id);
        if (detail is null)
        {
            TempData["StatusMessage"] = "Crew member not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        return View(detail);
    }
}
