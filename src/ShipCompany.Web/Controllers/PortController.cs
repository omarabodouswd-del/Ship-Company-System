using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class PortController : Controller
{
    private readonly IFleetService _fleet;

    public PortController(IFleetService fleet)
    {
        _fleet = fleet;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Ports", null) };
        return View(await _fleet.ListPortsAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Form(int id = 0)
    {
        var port = id == 0 ? null : await _fleet.GetPortAsync(id);
        if (id != 0 && port is null)
        {
            return NotFound();
        }

        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Ports", "/Port"), new(id == 0 ? "Add port" : "Edit port", null) };
        return View(new PortFormViewModel { PortId = port?.PortId ?? 0, Name = port?.Name ?? string.Empty, City = port?.City ?? string.Empty, Country = port?.Country ?? string.Empty, Latitude = port?.Latitude ?? 0, Longitude = port?.Longitude ?? 0 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(PortFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _fleet.SavePortAsync(model.ToEntity());
                TempData["StatusMessage"] = "Port saved.";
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

        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Ports", "/Port"), new(model.PortId == 0 ? "Add port" : "Edit port", null) };
        return View(model);
    }
}
