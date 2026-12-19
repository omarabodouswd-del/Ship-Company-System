using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class ContainerController : Controller
{
    private readonly ICargoService _cargo;
    private readonly IRepository<Shipment> _shipments;

    public ContainerController(ICargoService cargo, IRepository<Shipment> shipments)
    {
        _cargo = cargo;
        _shipments = shipments;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Containers", null) };
        return View(new ContainerIndexViewModel { Rows = await _cargo.ListContainersAsync() });
    }

    [HttpGet]
    public async Task<IActionResult> Form(int id = 0)
    {
        var container = id == 0 ? null : await _cargo.GetContainerAsync(id);
        if (id != 0 && container is null)
        {
            return NotFound();
        }

        var model = new ContainerFormViewModel
        {
            ContainerId = container?.ContainerId ?? 0,
            ContainerCode = container?.ContainerCode ?? string.Empty,
            ContainerType = container?.ContainerType ?? "20ft Standard",
            MaxWeightTons = container?.MaxWeightTons ?? 0,
            Status = container?.Status ?? "Empty",
            CurrentShipmentId = container?.CurrentShipmentId
        };

        return View(await PopulateAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(ContainerFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _cargo.SaveContainerAsync(new Container
                {
                    ContainerId = model.ContainerId,
                    ContainerCode = model.ContainerCode,
                    ContainerType = model.ContainerType,
                    MaxWeightTons = model.MaxWeightTons,
                    Status = model.Status,
                    CurrentShipmentId = model.CurrentShipmentId
                });
                TempData["StatusMessage"] = "Container saved.";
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

    private async Task<ContainerFormViewModel> PopulateAsync(ContainerFormViewModel model)
    {
        var shipments = await _shipments.ListAsync();
        return new ContainerFormViewModel
        {
            ContainerId = model.ContainerId,
            ContainerCode = model.ContainerCode,
            ContainerType = model.ContainerType,
            MaxWeightTons = model.MaxWeightTons,
            Status = model.Status,
            CurrentShipmentId = model.CurrentShipmentId,
            Types = new List<string> { "20ft Standard", "40ft Standard", "40ft High Cube", "Reefer", "Open Top" }
                .Select(t => new SelectListItem(t, t, t == model.ContainerType)).ToList(),
            Statuses = new List<string> { "Empty", "Loading", "InTransit", "AtPort", "UnderMaintenance" }
                .Select(status => new SelectListItem(status, status, status == model.Status)).ToList(),
            Shipments = shipments.OrderByDescending(s => s.ShipmentId)
                .Select(s => new SelectListItem(s.ShipmentCode, s.ShipmentId.ToString(), s.ShipmentId == model.CurrentShipmentId)).ToList()
        };
    }
}
