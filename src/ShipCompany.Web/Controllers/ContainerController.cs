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
        var entity = id == 0 ? null : await _cargo.GetContainerAsync(id);
        if (id != 0 && entity is null)
        {
            return NotFound();
        }

        var model = new ContainerFormViewModel
        {
            ContainerId = id,
            ContainerNumber = entity?.ContainerNumber ?? string.Empty,
            Size = entity?.Size ?? "20ft",
            ContainerType = entity?.ContainerType ?? "Dry",
            Status = entity?.Status ?? "At Yard",
            YardLocation = entity?.YardLocation,
            ShipmentId = entity?.ShipmentId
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
                    ContainerNumber = model.ContainerNumber,
                    Size = model.Size,
                    ContainerType = model.ContainerType,
                    Status = model.Status,
                    YardLocation = model.YardLocation,
                    ShipmentId = model.ShipmentId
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
            ContainerNumber = model.ContainerNumber,
            Size = model.Size,
            ContainerType = model.ContainerType,
            Status = model.Status,
            YardLocation = model.YardLocation,
            ShipmentId = model.ShipmentId,
            Sizes = new List<string> { "20ft", "40ft", "40ft HC" }
                .Select(s => new SelectListItem(s, s, s == model.Size)).ToList(),
            Types = new List<string> { "Dry", "Reefer", "Open Top", "Flat Rack", "Tank" }
                .Select(s => new SelectListItem(s, s, s == model.ContainerType)).ToList(),
            Statuses = new List<string> { "At Yard", "Loaded", "In Transit", "Discharged", "Empty" }
                .Select(s => new SelectListItem(s, s, s == model.Status)).ToList(),
            Shipments = shipments.OrderByDescending(s => s.ShipmentId)
                .Select(s => new SelectListItem("Shipment #" + s.ShipmentId + " · " + s.CargoType, s.ShipmentId.ToString(), s.ShipmentId == model.ShipmentId)).ToList()
        };
    }
}
