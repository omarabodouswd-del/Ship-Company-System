using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public sealed class UserController : Controller
{
    private readonly IUserAdminService _userAdmin;

    public UserController(IUserAdminService userAdmin)
    {
        _userAdmin = userAdmin;
    }

    public async Task<IActionResult> Index()
    {
        return View(new UserAdminIndexViewModel { Rows = await _userAdmin.ListUsersAsync() });
    }

    public async Task<IActionResult> Form(int? id)
    {
        if (id is null)
        {
            return View(new UserAdminFormViewModel());
        }

        var row = await _userAdmin.GetUserRowAsync(id.Value);
        if (row is null)
        {
            TempData["StatusMessage"] = "Account not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        return View(new UserAdminFormViewModel
        {
            UserId = row.UserId,
            UserName = row.UserName,
            Email = row.Email,
            FullName = row.FullName,
            PhoneNumber = row.PhoneNumber,
            Role = row.Role,
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Form(UserAdminFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            if (model.IsEdit)
            {
                await _userAdmin.UpdateUserAsync(model.UserId, model.FullName, model.Email, model.PhoneNumber);
                TempData["StatusMessage"] = "Account updated.";
                TempData["StatusTone"] = "success";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrEmpty(model.Password))
            {
                ModelState.AddModelError(string.Empty, "Password must be at least 10 characters.");
                return View(model);
            }

            var userId = await _userAdmin.CreateUserAsync(model.UserName, model.Email, model.Password, model.FullName, model.Role, model.PortId);
            TempData["StatusMessage"] = "Account created.";
            TempData["StatusTone"] = "success";
            return RedirectToAction(nameof(Form), new { id = userId });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
        catch (System.Data.Common.DbException)
        {
            ModelState.AddModelError(string.Empty, "Saving is unavailable because the SQL database cannot be reached. " + ShipCompany.Web.Infrastructure.DatabaseBootstrapper.UnreachableMessage());
            return View(model);
        }
    }

    public async Task<IActionResult> ResetPassword(int id)
    {
        var row = await _userAdmin.GetUserRowAsync(id);
        if (row is null)
        {
            TempData["StatusMessage"] = "Account not found.";
            TempData["StatusTone"] = "warning";
            return RedirectToAction(nameof(Index));
        }

        return View(new UserResetPasswordViewModel { UserId = row.UserId, UserName = row.UserName });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(UserResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _userAdmin.ResetPasswordAsync(model.UserId, model.NewPassword);
            TempData["StatusMessage"] = "Password reset. The user must change it at next sign-in.";
            TempData["StatusTone"] = "success";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id, bool isActive)
    {
        try
        {
            await _userAdmin.SetActiveAsync(id, isActive);
            TempData["StatusMessage"] = isActive ? "Account activated." : "Account deactivated.";
            TempData["StatusTone"] = "success";
        }
        catch (InvalidOperationException ex)
        {
            TempData["StatusMessage"] = ex.Message;
            TempData["StatusTone"] = "danger";
        }

        return RedirectToAction(nameof(Index));
    }
}
