using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class VesselController : Controller
{
    private readonly IFleetService _fleet;

    public VesselController(IFleetService fleet)
    {
        _fleet = fleet;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Vessels", null) };
        return View(await _fleet.ListVesselsAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Form(int id = 0)
    {
        var vessel = id == 0 ? null : await _fleet.GetVesselAsync(id);
        if (id != 0 && vessel is null)
        {
            return NotFound();
        }

        var model = new VesselFormViewModel
        {
            VesselId = vessel?.VesselId ?? 0,
            Name = vessel?.Name ?? string.Empty,
            IMOCode = vessel?.IMOCode ?? string.Empty,
            VesselTypeId = vessel?.VesselTypeId ?? 0,
            CapacityTons = vessel?.CapacityTons ?? 0,
            CapacityVolumeM3 = vessel?.CapacityVolumeM3 ?? 0,
            BuildYear = vessel?.BuildYear ?? 2020,
            Status = vessel?.Status ?? "Active",
            HomePortId = vessel?.HomePortId ?? 0
        };

        return View(await PopulateAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(VesselFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _fleet.SaveVesselAsync(model.ToEntity());
                TempData["StatusMessage"] = "Vessel saved.";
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

        return View(await PopulateAsync(model));
    }

    private async Task<VesselFormViewModel> PopulateAsync(VesselFormViewModel model)
    {
        var types = await _fleet.ListVesselTypesAsync();
        var ports = await _fleet.ListPortsAsync();
        return new VesselFormViewModel
        {
            VesselId = model.VesselId,
            Name = model.Name,
            IMOCode = model.IMOCode,
            VesselTypeId = model.VesselTypeId,
            CapacityTons = model.CapacityTons,
            CapacityVolumeM3 = model.CapacityVolumeM3,
            BuildYear = model.BuildYear,
            Status = model.Status,
            HomePortId = model.HomePortId,
            VesselTypes = types.Select(t => new SelectListItem($"{t.Name}", t.VesselTypeId.ToString(), t.VesselTypeId == model.VesselTypeId)).ToList(),
            Ports = ports.Select(p => new SelectListItem($"{p.Name} ({p.Code})", p.PortId.ToString(), p.PortId == model.HomePortId)).ToList(),
            Statuses = new List<string> { "Active", "UnderMaintenance", "Retired" }
                .Select(status => new SelectListItem(status, status, status == model.Status)).ToList()
        };
    }
}
