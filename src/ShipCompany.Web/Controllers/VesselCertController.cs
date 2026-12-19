using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public sealed class VesselCertController : Controller
{
    private readonly IFleetService _fleet;

    public VesselCertController(IFleetService fleet)
    {
        _fleet = fleet;
    }

    public async Task<IActionResult> Index(int? vesselId)
    {
        return View(new VesselCertificateIndexViewModel
        {
            VesselId = vesselId,
            Rows = await _fleet.ListVesselCertificatesAsync(vesselId),
        });
    }

    public async Task<IActionResult> Form(int? id, int? vesselId)
    {
        if (id is null)
        {
            var vessel = vesselId is null ? null : await _fleet.GetVesselAsync(vesselId.Value);
            return View(new VesselCertificateFormViewModel
            {
                VesselId = vesselId ?? 0,
                VesselName = vessel?.Name ?? string.Empty,
            });
        }

        var row = await _fleet.GetVesselCertificateRowAsync(id.Value);
        if (row is null)
        {
            TempData["StatusMessage"] = "Vessel certificate not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        return View(new VesselCertificateFormViewModel
        {
            VesselCertificateId = row.VesselCertificateId,
            VesselId = row.VesselId,
            VesselName = row.VesselName,
            CertificateName = row.CertificateName,
            CertificateCode = row.CertificateCode,
            IssuingAuthority = row.IssuingAuthority,
            IssueDate = row.IssueDate,
            ExpiryDate = row.ExpiryDate,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(VesselCertificateFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var saved = await _fleet.SaveVesselCertificateAsync(new VesselCertificate
            {
                VesselCertificateId = model.VesselCertificateId,
                VesselId = model.VesselId,
                CertificateName = model.CertificateName,
                IssuingAuthority = model.IssuingAuthority,
                IssueDate = model.IssueDate.Date,
                ExpiryDate = model.ExpiryDate.Date,
            });
            TempData["StatusMessage"] = saved.VesselCertificateId == model.VesselCertificateId && model.VesselCertificateId != 0
                ? "Vessel certificate updated."
                : "Vessel certificate added.";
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
}
