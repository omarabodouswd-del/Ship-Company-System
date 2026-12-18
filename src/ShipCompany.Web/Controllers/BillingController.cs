using Microsoft.AspNetCore.Mvc;

namespace ShipCompany.Web.Controllers;

public sealed class BillingController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
