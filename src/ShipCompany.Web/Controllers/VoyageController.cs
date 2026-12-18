using Microsoft.AspNetCore.Mvc;

namespace ShipCompany.Web.Controllers;

public sealed class VoyageController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
