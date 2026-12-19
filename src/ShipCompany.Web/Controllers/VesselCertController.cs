using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class VesselCertController : Controller
{
    private readonly IFleetService _fleet;

    public VesselCertController(IFleetService fleet)
    {
        _fleet = fleet;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? vesselId)
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Vessel certificates", null) };
        return View(await _fleet.ListVesselCertificatesAsync(vesselId));
    }

    [HttpGet]
    public async Task<IActionResult> Form(int? id, int? vesselId)
    {
        var row = id is null ? null : await _fleet.GetVesselCertificateRowAsync(id.Value);
        if (id is not null && row is null)
        {
            return NotFound();
        }

        return View(new VesselCertificateFormViewModel
        {
            CertificateId = row?.CertificateId ?? 0,
            VesselId = row?.VesselId ?? vesselId ?? 0,
            VesselName = row?.VesselName ?? string.Empty,
            CertificateType = row?.CertificateType ?? string.Empty,
            Insurer = row?.Insurer,
            IssueDate = row?.IssueDate ?? DateTime.UtcNow.Date,
            ExpiryDate = row?.ExpiryDate ?? DateTime.UtcNow.Date.AddYears(1)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(VesselCertificateFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _fleet.SaveVesselCertificateAsync(new VesselCertificate
                {
                    CertificateId = model.CertificateId,
                    VesselId = model.VesselId,
                    CertificateType = model.CertificateType,
                    Insurer = model.Insurer,
                    IssueDate = model.IssueDate.Date,
                    ExpiryDate = model.ExpiryDate.Date
                });
                TempData["StatusMessage"] = "Vessel certificate saved.";
                TempData["StatusTone"] = "success";
                return RedirectToAction(nameof(Index), new { vesselId = model.VesselId });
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
