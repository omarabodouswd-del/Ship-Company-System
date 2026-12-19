using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public sealed class CrewCertController : Controller
{
    private readonly ICrewService _crew;

    public CrewCertController(ICrewService crew)
    {
        _crew = crew;
    }

    public async Task<IActionResult> Form(int crewId, int? id)
    {
        if (id is null)
        {
            var crew = await _crew.GetCrewDetailAsync(crewId);
            if (crew is null)
            {
                TempData["StatusMessage"] = "Crew member not found.";
                TempData["StatusTone"] = "warning";
                return RedirectToAction("Index", "Crew");
            }

            return View(new CrewCertificationFormViewModel { CrewMemberId = crewId, CrewName = crew.FullName });
        }

        var row = await _crew.GetCertificationRowAsync(id.Value);
        if (row is null)
        {
            TempData["StatusMessage"] = "Certification not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction("Details", "Crew", new { id = crewId });
        }

        return View(new CrewCertificationFormViewModel
        {
            CrewCertificationId = row.CrewCertificationId,
            CrewMemberId = row.CrewMemberId,
            CrewName = row.CrewName,
            CertificationName = row.CertificationName,
            CertificationCode = row.CertificationCode,
            IssuingAuthority = row.IssuingAuthority,
            IssueDate = row.IssueDate,
            ExpiryDate = row.ExpiryDate,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(CrewCertificationFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var saved = await _crew.SaveCertificationAsync(new CrewCertification
            {
                CrewCertificationId = model.CrewCertificationId,
                CrewMemberId = model.CrewMemberId,
                CertificationName = model.CertificationName,
                CertificationCode = model.CertificationCode,
                IssuingAuthority = model.IssuingAuthority,
                IssueDate = model.IssueDate.Date,
                ExpiryDate = model.ExpiryDate.Date,
            });
            TempData["StatusMessage"] = saved.CrewCertificationId == model.CrewCertificationId && model.CrewCertificationId != 0
                ? "Certification updated."
                : "Certification added.";
            TempData["StatusTone"] = "success";
            return RedirectToAction("Details", "Crew", new { id = saved.CrewMemberId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var crew = await _crew.GetCrewDetailAsync(model.CrewMemberId);
            model.CrewName = crew?.FullName ?? string.Empty;
            return View(model);
        }
    }
}
