using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = "Customer")]
public sealed class CustomerController(ICustomerService customer) : ResultControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] VoyageSearchForm search)
    {
        return View(await customer.GetWorkspaceAsync(CurrentUserId, search));
    }

    [HttpPost]
    public async Task<IActionResult> SaveProfile(CustomerProfileForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Profile was not saved", "/Customer#profile", "Return to my profile");
        var result = await customer.SaveProfileAsync(CurrentUserId, form);
        if (result.Outcome == "Success" && result.Summary.TryGetValue("Account", out var displayName))
        {
            var claims = User.Claims.Where(claim => claim.Type != ClaimTypes.Name).ToList();
            claims.Add(new Claim(ClaimTypes.Name, displayName));
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), new AuthenticationProperties
            {
                IsPersistent = false,
                AllowRefresh = true
            });
        }
        return ShowResult(result, "/Customer#profile", "Return to my profile");
    }

    [HttpPost]
    public async Task<IActionResult> SaveBooking(BookingForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Booking was not saved", "/Customer#bookings", "Return to my bookings");
        return ShowResult(await customer.SaveBookingAsync(CurrentUserId, form), "/Customer#bookings", "Return to my bookings");
    }

    [HttpPost]
    public async Task<IActionResult> CancelBooking(int bookingId) => ShowResult(await customer.CancelBookingAsync(CurrentUserId, bookingId), "/Customer#bookings", "Return to my bookings");

    [HttpPost]
    public async Task<IActionResult> PayInvoice(PaymentForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Invoice payment was not recorded", "/Customer#invoices", "Return to invoices and payments");
        return ShowResult(await customer.PayInvoiceAsync(CurrentUserId, form), "/Customer#invoices", "Return to invoices and payments");
    }

    [HttpPost]
    public async Task<IActionResult> SaveClaim(ClaimForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Cargo claim was not saved", "/Customer#claims", "Return to my claims");
        return ShowResult(await customer.SaveClaimAsync(CurrentUserId, form), "/Customer#claims", "Return to my claims");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteClaim(int claimId) => ShowResult(await customer.DeleteClaimAsync(CurrentUserId, claimId), "/Customer#claims", "Return to my claims");
}
