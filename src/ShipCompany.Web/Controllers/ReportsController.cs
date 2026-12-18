using Microsoft.AspNetCore.Mvc;

namespace ShipCompany.Web.Controllers;

public sealed class ReportsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
