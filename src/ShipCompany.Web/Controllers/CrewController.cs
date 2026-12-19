using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;
using ShipCompany.Application.Abstractions;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class CrewController : Controller
{
    private readonly ICrewService _crew;
    private readonly IRepository<User> _users;

    public CrewController(ICrewService crew, IRepository<User> users)
    {
        _crew = crew;
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Crew", null) };
        return View(new CrewIndexViewModel { Rows = await _crew.ListCrewAsync() });
    }

    [HttpGet]
    public async Task<IActionResult> Form(int id = 0)
    {
        var row = id == 0 ? null : await _crew.GetCrewDetailAsync(id);
        if (id != 0 && row is null)
        {
            return NotFound();
        }

        return View(new CrewFormViewModel
        {
            CrewMemberId = id,
            FullName = row?.FullName ?? string.Empty,
            Position = row?.Position ?? string.Empty,
            Salary = row?.Salary ?? 0,
            HireDate = row?.HireDate ?? DateTime.UtcNow.Date,
            PhoneNumber = row?.PhoneNumber,
            Status = row?.Status ?? "Active"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(CrewFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _crew.SaveCrewAsync(new CrewMember
                {
                    CrewMemberId = model.CrewMemberId,
                    FullName = model.FullName,
                    Position = model.Position,
                    Salary = model.Salary,
                    HireDate = model.HireDate.Date,
                    PhoneNumber = model.PhoneNumber,
                    Status = model.Status,
                    RegisteredByManagerID = await CurrentUserIdAsync()
                });
                TempData["StatusMessage"] = "Crew member saved.";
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

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var row = await _crew.GetCrewDetailAsync(id);
        if (row is null)
        {
            return NotFound();
        }

        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Crew", "/Crew"), new(row.FullName, null) };
        return View(row);
    }

    private async Task<int> CurrentUserIdAsync()
    {
        var userName = User.Identity?.Name ?? string.Empty;
        var matches = await _users.ListAsync(u => u.UserName == userName);
        return matches.SingleOrDefault()?.UserId ?? 0;
    }
}
