using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = "CrewManager")]
public sealed class CrewManagerController(ICrewManagerService operations) : ResultControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await operations.GetWorkspaceAsync(CurrentUserId));

    [HttpPost]
    public async Task<IActionResult> SaveCrewMember(CrewMemberForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Crew member was not saved", "/CrewManager", "Return to crew workspace");
        return ShowResult(await operations.SaveCrewMemberAsync(CurrentUserId, form), "/CrewManager", "Return to crew workspace");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCrewMember(int crewId) => ShowResult(await operations.DeleteCrewMemberAsync(CurrentUserId, crewId), "/CrewManager", "Return to crew workspace");

    [HttpPost]
    public async Task<IActionResult> SaveCertification(CertificationForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Certification was not saved", "/CrewManager", "Return to crew workspace");
        return ShowResult(await operations.SaveCertificationAsync(CurrentUserId, form), "/CrewManager", "Return to crew workspace");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteCertification(int certificationId) => ShowResult(await operations.DeleteCertificationAsync(CurrentUserId, certificationId), "/CrewManager", "Return to crew workspace");

    [HttpPost]
    public async Task<IActionResult> SaveAssignment(CrewAssignmentForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Crew assignment was not saved", "/CrewManager", "Return to crew workspace");
        return ShowResult(await operations.SaveAssignmentAsync(CurrentUserId, form), "/CrewManager", "Return to crew workspace");
    }

    [HttpPost]
    public async Task<IActionResult> RecordWorkHours(WorkHourForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Work hours were not saved", "/CrewManager", "Return to crew workspace");
        return ShowResult(await operations.RecordWorkHoursAsync(CurrentUserId, form), "/CrewManager", "Return to crew workspace");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAssignment(int crewId, int voyageId) => ShowResult(await operations.DeleteAssignmentAsync(CurrentUserId, crewId, voyageId), "/CrewManager", "Return to crew workspace");
}
