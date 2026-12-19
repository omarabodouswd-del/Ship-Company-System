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
    private readonly IConfiguration? _configuration;

    public AccountController(IAuthenticationService? authenticationService = null, IConfiguration? configuration = null)
    {
        _authenticationService = authenticationService;
        _configuration = configuration;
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
            ModelState.AddModelError(string.Empty, "Sign-in is unavailable because the SQL database cannot be reached. " + ShipCompany.Web.Infrastructure.DatabaseBootstrapper.UnreachableMessage() + "");
            return View(model);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult SignUp()
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel>
        {
            new("Create account", null)
        };
        return View(new SignUpViewModel());
    }

    [HttpPost]
    public IActionResult SignUp(SignUpViewModel model)
    {
        ViewData["Breadcrumb"] = new List<BreadcrumbItemViewModel>
        {
            new("Create account", null)
        };

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var accountType = model.AccountType?.Trim().ToLowerInvariant();
        if (accountType != "customer" && accountType != "admin")
        {
            ModelState.AddModelError(nameof(SignUpViewModel.AccountType), "Choose a customer or admin account.");
            return View(model);
        }

        if (accountType == "admin")
        {
            var requiredCode = _configuration?["Signup:AdminAccessCode"];
            if (string.IsNullOrWhiteSpace(requiredCode) || !string.Equals(requiredCode, model.AdminAccessCode, StringComparison.Ordinal))
            {
                ModelState.AddModelError(nameof(SignUpViewModel.AdminAccessCode), "The admin access code is not valid.");
                return View(model);
            }
        }

        if (_authenticationService is null)
        {
            return View(model);
        }

        try
        {
            if (accountType == "admin")
            {
                _authenticationService.SignUpAdminAsync(model.UserName, model.Email, model.Password).GetAwaiter().GetResult();
            }
            else
            {
                _authenticationService.SignUpAsync(model.UserName, model.Email, model.Password).GetAwaiter().GetResult();
            }

            _authenticationService.SignInAsync(model.UserName, model.Password).GetAwaiter().GetResult();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
        catch (System.Data.Common.DbException)
        {
            ModelState.AddModelError(string.Empty, "Account creation is unavailable because the SQL database cannot be reached. " + ShipCompany.Web.Infrastructure.DatabaseBootstrapper.UnreachableMessage() + "");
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
                TempData["StatusTone"] = "success";
            }
            catch (InvalidOperationException ex)
            {
                TempData["StatusMessage"] = ex.Message;
                TempData["StatusTone"] = "danger";
            }
            catch (System.Data.Common.DbException)
            {
                TempData["StatusMessage"] = "Password change is unavailable because the SQL database cannot be reached. " + ShipCompany.Web.Infrastructure.DatabaseBootstrapper.UnreachableMessage() + "";
                TempData["StatusTone"] = "danger";
            }

            return RedirectToAction("Index", "Home");
        }

        TempData["StatusMessage"] = "Password change could not be validated. Check the dialog fields and try again.";
        TempData["StatusTone"] = "danger";
        return RedirectToAction("Index", "Home");
    }
}
