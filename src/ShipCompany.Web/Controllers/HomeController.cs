using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Web.Models;

namespace ShipCompany.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItem>
        {
            new("Dashboard", null)
        };
        return View();
    }

    public IActionResult Error()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItem>
        {
            new("Error", null)
        };
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
