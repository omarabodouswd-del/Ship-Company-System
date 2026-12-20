using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = "PortAgent")]
public sealed class PortAgentController(IPortAgentService operations) : ResultControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await operations.GetWorkspaceAsync(CurrentUserId));

    [HttpPost]
    public async Task<IActionResult> UpdateShipment(ShipmentOperationForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Shipment operation was not saved", "/PortAgent", "Return to port schedule");
        return ShowResult(await operations.UpdateShipmentAsync(CurrentUserId, form), "/PortAgent", "Return to port schedule");
    }

    [HttpPost]
    public async Task<IActionResult> SaveContainer(ContainerForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Container was not saved", "/PortAgent", "Return to port schedule");
        return ShowResult(await operations.SaveContainerAsync(CurrentUserId, form), "/PortAgent", "Return to port schedule");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteContainer(int containerId) => ShowResult(await operations.DeleteContainerAsync(CurrentUserId, containerId), "/PortAgent", "Return to port schedule");

    [HttpPost]
    public async Task<IActionResult> SaveIncident(IncidentForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Port incident was not saved", "/PortAgent", "Return to port schedule");
        return ShowResult(await operations.SaveIncidentAsync(CurrentUserId, form), "/PortAgent", "Return to port schedule");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteIncident(int incidentId) => ShowResult(await operations.DeleteIncidentAsync(CurrentUserId, incidentId), "/PortAgent", "Return to port schedule");
}
