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
public class BookingController : Controller
{
    private readonly IBookingService _bookings;
    private readonly IRepository<User> _users;
    private readonly IRepository<Customer> _customers;

    public BookingController(IBookingService bookings, IRepository<User> users, IRepository<Customer> customers)
    {
        _bookings = bookings;
        _users = users;
        _customers = customers;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var customerId = await ResolveCustomerIdAsync();
        var rows = await _bookings.ListBookingsAsync(User.IsInRole(Roles.Admin) ? null : customerId);
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Bookings", null) };
        return View(new BookingIndexViewModel { Rows = rows });
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await BuildCreateViewModelAsync(new BookingCreateViewModel());
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Bookings", "/Booking"), new("Book a voyage", null) };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel model)
    {
        int? customerId;
        if (User.IsInRole(Roles.Admin))
        {
            customerId = model.CustomerId;
            if (customerId is null)
            {
                ModelState.AddModelError(nameof(model.CustomerId), "Select the customer for this booking.");
            }
        }
        else
        {
            customerId = await ResolveCustomerIdAsync();
            if (customerId is null)
            {
                ModelState.AddModelError(string.Empty, "Only customer accounts can book cargo space.");
            }
        }

        if (ModelState.IsValid && customerId is int resolvedCustomerId)
        {
            try
            {
                var booking = await _bookings.RegisterBookingAsync(resolvedCustomerId, model.VoyageId, model.TotalWeightTons, model.TotalVolumeM3, model.Notes);
                TempData["StatusMessage"] = $"Booking {booking.BookingCode} has been registered.";
                TempData["StatusTone"] = "success";
                return RedirectToAction(nameof(Details), new { id = booking.BookingId });
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (System.Data.Common.DbException)
            {
                ModelState.AddModelError(string.Empty, "Booking is unavailable because the SQL database cannot be reached. " + ShipCompany.Web.Infrastructure.DatabaseBootstrapper.UnreachableMessage());
            }
        }

        var rebuilt = await BuildCreateViewModelAsync(model);
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Bookings", "/Booking"), new("Book a voyage", null) };
        return View(rebuilt);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var row = await _bookings.GetBookingRowAsync(id);
        if (row is null)
        {
            return NotFound();
        }

        if (!await CanManageAsync(row))
        {
            return Forbid();
        }

        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Bookings", "/Booking"), new(row.BookingCode, null) };
        return View(new BookingDetailsViewModel { Row = row, CanCancel = row.CanCancel });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var row = await _bookings.GetBookingRowAsync(id);
        if (row is null)
        {
            return NotFound();
        }

        if (!await CanManageAsync(row))
        {
            return Forbid();
        }

        try
        {
            await _bookings.CancelBookingAsync(id);
            TempData["StatusMessage"] = $"Booking {row.BookingCode} has been cancelled.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }
        catch (System.Data.Common.DbException)
        {
            TempData["StatusMessage"] = "Booking change is unavailable because the SQL database cannot be reached. " + ShipCompany.Web.Infrastructure.DatabaseBootstrapper.UnreachableMessage();
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<BookingCreateViewModel> BuildCreateViewModelAsync(BookingCreateViewModel model)
    {
        var voyages = await _bookings.ListVoyagesAsync();
        var voyageItems = voyages
            .Where(v => v.IsBookable || v.VoyageId == model.VoyageId)
            .Select(v => new SelectListItem(
                $"{v.VoyageCode} · {v.VesselName} · {v.OriginPort} to {v.DestinationPort} · departs {v.DepartureDate:yyyy-MM-dd} · free {v.RemainingTons:0.##} t / {v.RemainingVolumeM3:0.##} m3",
                v.VoyageId.ToString(),
                v.VoyageId == model.VoyageId))
            .ToList();

        var customerItems = new List<SelectListItem>();
        if (User.IsInRole(Roles.Admin))
        {
            var customers = await _customers.ListAsync();
            var users = await _users.ListAsync();
            customerItems = users
                .Where(u => customers.Any(c => c.UserId == u.UserId))
                .OrderBy(u => u.FullName)
                .Select(u => new SelectListItem($"{u.FullName} ({u.UserName})", u.UserId.ToString(), u.UserId == model.CustomerId))
                .ToList();
        }

        return new BookingCreateViewModel
        {
            VoyageId = model.VoyageId,
            TotalWeightTons = model.TotalWeightTons,
            TotalVolumeM3 = model.TotalVolumeM3,
            Notes = model.Notes,
            CustomerId = model.CustomerId,
            Voyages = voyageItems,
            Customers = customerItems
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

    private async Task<bool> CanManageAsync(BookingListRow row)
    {
        return User.IsInRole(Roles.Admin) || await IsOwnerAsync(row);
    }

    private async Task<bool> IsOwnerAsync(BookingListRow row)
    {
        if (User.IsInRole(Roles.Admin))
        {
            return true;
        }

        var customerId = await ResolveCustomerIdAsync();
        var owned = await _bookings.ListBookingsAsync(customerId);
        return owned.Any(b => b.BookingId == row.BookingId);
    }
}
