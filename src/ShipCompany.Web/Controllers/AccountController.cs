using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Web.Models;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel>
        {
            new("Sign in", null)
        };
        return View(new LoginViewModel());
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel>
        {
            new("Sign in", null)
        };

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel>
        {
            new("Access denied", null)
        };
        return View();
    }

    [HttpPost]
    public IActionResult ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["StatusMessage"] = "Password change could not be validated. Check the dialog fields and try again.";
            return RedirectToAction("Index", "Home");
        }

        TempData["StatusMessage"] = "Password change validated successfully. It will be saved when the authentication module is connected.";
        return RedirectToAction("Index", "Home");
    }
}
