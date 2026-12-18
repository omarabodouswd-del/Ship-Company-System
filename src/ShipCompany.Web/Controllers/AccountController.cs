using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Web.Models;
using ShipCompany.Web.ViewModels;
using IAuthenticationService = ShipCompany.Application.Services.IAuthenticationService;

namespace ShipCompany.Web.Controllers;

public class AccountController : Controller
{
    private readonly IAuthenticationService? _authenticationService;

    public AccountController(IAuthenticationService? authenticationService = null)
    {
        _authenticationService = authenticationService;
    }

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

        if (_authenticationService is null)
        {
            return View(model);
        }

        try
        {
            _authenticationService.SignInAsync(model.UserName, model.Password).GetAwaiter().GetResult();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
        catch (System.Data.Common.DbException)
        {
            ModelState.AddModelError(string.Empty, "Sign-in is temporarily unavailable.");
            return View(model);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        if (_authenticationService is null)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
        else
        {
            await _authenticationService.SignOutAsync();
        }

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

    [HttpGet]
    public IActionResult ChangePassword()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel>
        {
            new("Change password", null)
        };
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (ModelState.IsValid && _authenticationService is not null && User.Identity?.Name is string userName)
        {
            try
            {
                await _authenticationService.ChangePasswordAsync(userName, model.CurrentPassword, model.NewPassword);
                await _authenticationService.SignInAsync(userName, model.NewPassword);
                TempData["StatusMessage"] = "Your password has been updated.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["StatusMessage"] = ex.Message;
            }
            catch (System.Data.Common.DbException)
            {
                TempData["StatusMessage"] = "Password change is temporarily unavailable.";
            }

            return RedirectToAction("Index", "Home");
        }

        TempData["StatusMessage"] = "Password change could not be validated. Check the dialog fields and try again.";
        return RedirectToAction("Index", "Home");
    }
}
