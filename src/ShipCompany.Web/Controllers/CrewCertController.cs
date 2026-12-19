using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class CrewCertController : Controller
{
    private readonly ICrewService _crew;

    public CrewCertController(ICrewService crew)
    {
        _crew = crew;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? crewId)
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Crew certifications", null) };
        return View(await _crew.ListCertificationsAsync(crewId));
    }

    [HttpGet]
    public async Task<IActionResult> Form(int? id, int? crewId)
    {
        var row = id is null ? null : await _crew.GetCertificationRowAsync(id.Value);
        if (id is not null && row is null)
        {
            return NotFound();
        }

        return View(new CrewCertificationFormViewModel
        {
            CertificationId = row?.CertificationId ?? 0,
            CrewMemberId = row?.CrewMemberId ?? crewId ?? 0,
            CrewName = row?.CrewName ?? string.Empty,
            CertificationName = row?.CertificationName ?? string.Empty,
            IssueDate = row?.IssueDate ?? DateTime.UtcNow.Date,
            ExpiryDate = row?.ExpiryDate ?? DateTime.UtcNow.Date.AddYears(1)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(CrewCertificationFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _crew.SaveCertificationAsync(new Certification
                {
                    CertificationId = model.CertificationId,
                    CrewMemberId = model.CrewMemberId,
                    CertificationName = model.CertificationName,
                    IssueDate = model.IssueDate.Date,
                    ExpiryDate = model.ExpiryDate.Date
                });
                TempData["StatusMessage"] = "Crew certification saved.";
                TempData["StatusTone"] = "success";
                return RedirectToAction(nameof(Index), new { crewId = model.CrewMemberId });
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
}
