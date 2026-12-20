using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.Controllers;

public sealed class AccountController(IAccountService accounts) : ResultControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginForm());
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(LoginForm form, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(form);
        var account = await accounts.AuthenticateAsync(form.Username, form.Password);
        if (account is null)
        {
            ModelState.AddModelError(string.Empty, Localize("The username or password is not valid."));
            return View(form);
        }
        await SignInAsync(account);
        if (account.RequiresPasswordChange) return RedirectToAction(nameof(ChangePassword));
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
        return RedirectToAction("Index", "Dashboard");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult SignUp() => View(new CustomerSignUpForm());

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> SignUp(CustomerSignUpForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Customer account was not created", Url.Action(nameof(SignUp))!, "Return to sign up");
        var result = await accounts.RegisterCustomerAsync(form);
        if (result.Outcome != "Success") return ShowResult(result, Url.Action(nameof(SignUp))!, "Return to sign up");
        var account = await accounts.AuthenticateAsync(form.Username, form.Password);
        if (account is null) return ShowResult(result, Url.Action(nameof(Login))!, "Sign in to your account");
        await SignInAsync(account);
        TempData["CustomerWelcome"] = "Customer account created. Your saved profile and workspace are ready.";
        return RedirectToAction("Index", "Customer");
    }

    [Authorize]
    [HttpGet]
    public IActionResult ChangePassword() => View(new PasswordChangeForm());

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> ChangePassword(PasswordChangeForm form)
    {
        if (!ModelState.IsValid) return ShowValidation("Password was not changed", Url.Action(nameof(ChangePassword))!, "Return to password change");
        var result = await accounts.ChangePasswordAsync(CurrentUserId, form);
        if (result.Outcome != "Success") return ShowResult(result, Url.Action(nameof(ChangePassword))!, "Return to password change");
        var identity = User.FindFirstValue("login_name") ?? string.Empty;
        var account = await accounts.AuthenticateAsync(identity, form.NewPassword);
        if (account is not null) await SignInAsync(account);
        return ShowResult(result, Url.Action("Index", "Dashboard")!, "Open dashboard");
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied() => View();

    private async Task SignInAsync(AuthenticatedUser account)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.UserID.ToString()),
            new(ClaimTypes.Name, account.DisplayName),
            new(ClaimTypes.Role, account.Role),
            new("login_name", account.Username),
            new("force_change", account.RequiresPasswordChange ? "true" : "false")
        };
        if (account.PortID.HasValue) claims.Add(new Claim("port_id", account.PortID.Value.ToString()));
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), new AuthenticationProperties
        {
            IsPersistent = false,
            AllowRefresh = true
        });
    }
}
