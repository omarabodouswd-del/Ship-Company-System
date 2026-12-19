using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Abstractions;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class IncidentController : Controller
{
    private readonly IIncidentService _incidents;
    private readonly IFleetService _fleet;
    private readonly IRepository<PortAgent> _agents;
    private readonly IRepository<Shipment> _shipments;
    private readonly IRepository<User> _users;

    public IncidentController(IIncidentService incidents, IFleetService fleet, IRepository<PortAgent> agents, IRepository<Shipment> shipments, IRepository<User> users)
    {
        _incidents = incidents;
        _fleet = fleet;
        _agents = agents;
        _shipments = shipments;
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? portId)
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Port incidents", null) };
        return View(new IncidentIndexViewModel { PortId = portId, Rows = await _incidents.ListIncidentsAsync(portId) });
    }

    [HttpGet]
    public async Task<IActionResult> Form(int? id)
    {
        var row = id is null ? null : await _incidents.GetIncidentRowAsync(id.Value);
        if (id is not null && row is null)
        {
            return NotFound();
        }

        var model = new IncidentFormViewModel
        {
            IncidentId = row?.IncidentId ?? 0,
            PortId = row?.PortId ?? 0,
            ShipmentId = row?.ShipmentId,
            ReportedByAgentID = 0,
            IncidentDate = row?.IncidentDate ?? DateTime.UtcNow.Date,
            IncidentType = row?.IncidentType ?? string.Empty,
            Severity = row?.Severity ?? "Low",
            Description = row?.Description
        };
        return View(await PopulateAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(IncidentFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _incidents.SaveIncidentAsync(new PortIncident
                {
                    IncidentId = model.IncidentId,
                    PortId = model.PortId,
                    ShipmentId = model.ShipmentId,
                    ReportedByAgentID = model.ReportedByAgentID,
                    IncidentDate = model.IncidentDate.Date,
                    IncidentType = model.IncidentType,
                    Severity = model.Severity,
                    Description = model.Description
                });
                TempData["StatusMessage"] = "Incident saved.";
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

    private async Task<IncidentFormViewModel> PopulateAsync(IncidentFormViewModel model)
    {
        var ports = await _fleet.ListPortsAsync();
        var agents = await _agents.ListAsync();
        var users = await _users.ListAsync();
        var shipments = await _shipments.ListAsync();
        return new IncidentFormViewModel
        {
            IncidentId = model.IncidentId,
            PortId = model.PortId,
            ShipmentId = model.ShipmentId,
            ReportedByAgentID = model.ReportedByAgentID,
            IncidentDate = model.IncidentDate,
            IncidentType = model.IncidentType,
            Severity = model.Severity,
            Description = model.Description
        };
    }
}
