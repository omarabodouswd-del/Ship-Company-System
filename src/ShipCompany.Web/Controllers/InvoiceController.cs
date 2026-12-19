using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin + "," + Roles.Customer)]
public class InvoiceController : Controller
{
    private readonly IBillingService _billing;
    private readonly IRepository<Booking> _bookings;
    private readonly IRepository<User> _users;
    private readonly IRepository<Customer> _customers;

    public InvoiceController(IBillingService billing, IRepository<Booking> bookings, IRepository<User> users, IRepository<Customer> customers)
    {
        _billing = billing;
        _bookings = bookings;
        _users = users;
        _customers = customers;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var customerId = User.IsInRole(Roles.Admin) ? null : await ResolveCustomerIdAsync();
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Invoices", null) };
        return View(new InvoiceIndexViewModel { Rows = await _billing.ListInvoicesAsync(customerId) });
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Form()
    {
        var model = new InvoiceFormViewModel();
        return View(await PopulateAsync(model));
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(InvoiceFormViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var invoice = await _billing.CreateInvoiceAsync(model.BookingId, model.IssueDate, model.DueDate, model.TotalAmount, model.Currency);
                TempData["StatusMessage"] = $"Invoice {invoice.InvoiceCode} has been created.";
                TempData["StatusTone"] = "success";
                return RedirectToAction(nameof(Details), new { id = invoice.InvoiceId });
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
        var row = await _billing.GetInvoiceRowAsync(id);
        if (row is null)
        {
            return NotFound();
        }

        if (!User.IsInRole(Roles.Admin) && !await IsOwnerAsync(row))
        {
            return Forbid();
        }

        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel> { new("Invoices", "/Invoice"), new(row.InvoiceCode, null) };
        return View(new InvoiceDetailsViewModel { Row = row, Payments = await _billing.ListPaymentsAsync(id) });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RecordPayment(PaymentFormViewModel model)
    {
        try
        {
            var payment = await _billing.RecordPaymentAsync(model.InvoiceId, model.PaymentDate, model.Amount, model.Method, model.Reference);
            TempData["StatusMessage"] = $"Payment {payment.PaymentCode} recorded.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }
        catch (System.Data.Common.DbException)
        {
            TempData["StatusMessage"] = "Saving is unavailable because the SQL database cannot be reached. " + ShipCompany.Web.Infrastructure.DatabaseBootstrapper.UnreachableMessage();
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id = model.InvoiceId });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            await _billing.CancelInvoiceAsync(id);
            TempData["StatusMessage"] = "Invoice cancelled.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<InvoiceFormViewModel> PopulateAsync(InvoiceFormViewModel model)
    {
        var bookings = await _bookings.ListAsync();
        return new InvoiceFormViewModel
        {
            BookingId = model.BookingId,
            IssueDate = model.IssueDate,
            DueDate = model.DueDate,
            TotalAmount = model.TotalAmount,
            Currency = model.Currency,
            Bookings = bookings.Where(b => b.Status != "Cancelled").OrderByDescending(b => b.BookingId)
                .Select(b => new SelectListItem(b.BookingCode, b.BookingId.ToString(), b.BookingId == model.BookingId)).ToList(),
            Currencies = new List<string> { "EGP", "USD", "EUR" }
                .Select(c => new SelectListItem(c, c, c == model.Currency)).ToList()
        };
    }

    private async Task<bool> IsOwnerAsync(ShipCompany.Application.Models.InvoiceListRow row)
    {
        var customerId = await ResolveCustomerIdAsync();
        if (customerId is null)
        {
            return false;
        }

        var owned = await _billing.ListInvoicesAsync(customerId);
        return owned.Any(i => i.InvoiceId == row.InvoiceId);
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
