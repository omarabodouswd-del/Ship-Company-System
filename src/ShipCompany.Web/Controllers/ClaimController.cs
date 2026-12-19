using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin + "," + Roles.Customer)]
public class ClaimController : Controller
{
    private readonly ICargoService _cargo;
    private readonly IRepository<Shipment> _shipments;
    private readonly IRepository<User> _users;
    private readonly IRepository<Customer> _customers;

    public ClaimController(ICargoService cargo, IRepository<Shipment> shipments, IRepository<User> users, IRepository<Customer> customers)
    {
        _cargo = cargo;
        _shipments = shipments;
        _users = users;
        _customers = customers;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var customerId = User.IsInRole(Roles.Admin) ? null : await ResolveCustomerIdAsync();
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Cargo claims", null) };
        return View(new ClaimIndexViewModel { Rows = await _cargo.ListClaimsAsync(customerId) });
    }

    [HttpGet]
    public async Task<IActionResult> Form()
    {
        return View(await PopulateAsync(new ClaimFormViewModel { CustomerId = await ResolveCustomerIdAsync() ?? 0 }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(ClaimFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _cargo.SubmitClaimAsync(new CargoClaim
                {
                    ShipmentId = model.ShipmentId,
                    CustomerId = model.CustomerId,
                    ClaimType = model.ClaimType,
                    ClaimDate = model.ClaimDate.Date,
                    Description = model.Description,
                    Status = "Open"
                });
                TempData["StatusMessage"] = "Claim submitted.";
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

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var row = await _cargo.GetClaimRowAsync(id);
        if (row is null)
        {
            return NotFound();
        }

        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Cargo claims", "/Claim"), new("Claim #" + row.ClaimId, null) };
        return View(new ClaimDetailsViewModel
        {
            Row = row,
            LegalDecisions = LegalDecisions(row.Status)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Decide(int cargoClaimId, string decision, string? resolution)
    {
        try
        {
            await _cargo.DecideClaimAsync(cargoClaimId, decision, resolution);
            TempData["StatusMessage"] = "Claim updated.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id = cargoClaimId });
    }

    private async Task<ClaimFormViewModel> PopulateAsync(ClaimFormViewModel model)
    {
        var shipments = await _shipments.ListAsync();
        var customers = await _customers.ListAsync();
        var users = await _users.ListAsync();
        return new ClaimFormViewModel
        {
            ShipmentId = model.ShipmentId,
            CustomerId = model.CustomerId,
            ClaimType = model.ClaimType,
            ClaimDate = model.ClaimDate,
            Description = model.Description,
            Shipments = shipments.OrderByDescending(s => s.ShipmentId)
                .Select(s => new SelectListItem("Shipment #" + s.ShipmentId + " · " + s.CargoType, s.ShipmentId.ToString(), s.ShipmentId == model.ShipmentId)).ToList(),
            Customers = users.Where(u => customers.Any(c => c.UserId == u.UserId))
                .Select(u => new SelectListItem(u.FullName, u.UserId.ToString(), u.UserId == model.CustomerId)).ToList()
        };
    }

    private static IReadOnlyList<string> LegalDecisions(string status)
    {
        return status switch
        {
            "Open" => new[] { "review", "resolve", "reject" },
            "Under Review" => new[] { "resolve", "reject" },
            _ => Array.Empty<string>()
        };
    }

    private async Task<int?> ResolveCustomerIdAsync()
    {
        if (User.Identity?.Name is not string userName)
        {
            return null;
        }

        var matches = await _users.ListAsync(u => u.UserName == userName);
        var user = matches.SingleOrDefault();
        if (user is null)
        {
            return null;
        }

        var customer = await _customers.GetAsync(user.UserId);
        return customer?.UserId;
    }
}
