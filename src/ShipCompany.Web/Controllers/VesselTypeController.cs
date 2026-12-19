using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class VesselTypeController : Controller
{
    private readonly IFleetService _fleet;

    public VesselTypeController(IFleetService fleet)
    {
        _fleet = fleet;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Vessel types", null) };
        return View(await _fleet.ListVesselTypesAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Form(int id = 0)
    {
        var type = id == 0 ? null : await _fleet.GetVesselTypeAsync(id);
        if (id != 0 && type is null)
        {
            return NotFound();
        }

        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Vessel types", "/VesselType"), new(id == 0 ? "Add type" : "Edit type", null) };
        return View(new VesselTypeFormViewModel { VesselTypeId = type?.VesselTypeId ?? 0, Name = type?.Name ?? string.Empty });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(VesselTypeFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _fleet.SaveVesselTypeAsync(model.ToEntity());
                TempData["StatusMessage"] = "Vessel type saved.";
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

        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Vessel types", "/VesselType"), new(model.VesselTypeId == 0 ? "Add type" : "Edit type", null) };
        return View(model);
    }
}
