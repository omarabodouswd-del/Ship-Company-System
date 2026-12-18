using Microsoft.AspNetCore.Mvc;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

public class CargoController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["Title"] = "Cargo Yard";
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel>
        {
            new("Dashboard", "/"),
            new("Cargo Yard Demo", null)
        };
        return View();
    }
}
