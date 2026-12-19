using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;
using ShipCompany.Application.Abstractions;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class VesselController : Controller
{
    private readonly IFleetService _fleet;
    private readonly IRepository<User> _users;

    public VesselController(IFleetService fleet, IRepository<User> users)
    {
        _fleet = fleet;
        _users = users;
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
            BuildYear = vessel?.BuildYear ?? DateTime.UtcNow.Year,
            Status = vessel?.Status ?? "Active"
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
                var entity = model.ToEntity();
                entity.RegisteredByAdminID = await CurrentUserIdAsync();
                await _fleet.SaveVesselAsync(entity);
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
            RegisteredByAdminID = model.RegisteredByAdminID,
            VesselTypes = types.Select(t => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(t.Name, t.VesselTypeId.ToString(), t.VesselTypeId == model.VesselTypeId)).ToList(),
            Statuses = new List<string> { "Active", "In Port", "Maintenance", "Laid Up", "Retired" }
                .Select(s => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(s, s, s == model.Status)).ToList()
        };
    }

    private async Task<int> CurrentUserIdAsync()
    {
        var userName = User.Identity?.Name ?? string.Empty;
        var matches = await _users.ListAsync(u => u.UserName == userName);
        return matches.SingleOrDefault()?.UserId ?? 0;
    }
}
