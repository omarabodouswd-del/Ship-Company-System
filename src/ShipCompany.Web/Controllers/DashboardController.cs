using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ShipCompany.Web.Controllers;

[Authorize]
public sealed class DashboardController : Controller
{
    public IActionResult Index()
    {
        return User.IsInRole("Admin") ? RedirectToAction("Index", "Admin")
            : User.IsInRole("Customer") ? RedirectToAction("Index", "Customer")
            : User.IsInRole("PortAgent") ? RedirectToAction("Index", "PortAgent")
            : User.IsInRole("CrewManager") ? RedirectToAction("Index", "CrewManager")
            : RedirectToAction("AccessDenied", "Account");
    }
}
