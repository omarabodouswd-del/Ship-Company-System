using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Application.Models;

namespace ShipCompany.Web.Controllers;

[AllowAnonymous]
public sealed class OperationController : Controller
{
    internal const string ResultTempDataKey = "OperationResult";

    [HttpGet]
    public IActionResult Result()
    {
        var serialized = TempData[ResultTempDataKey] as string;
        if (string.IsNullOrWhiteSpace(serialized)) return RedirectToFallback();

        ResultViewModel? model;
        try
        {
            model = JsonSerializer.Deserialize<ResultViewModel>(serialized);
        }
        catch (JsonException)
        {
            return RedirectToFallback();
        }

        if (model is null) return RedirectToFallback();
        TempData.Keep(ResultTempDataKey);
        if (!Url.IsLocalUrl(model.ReturnUrl))
        {
            model = new ResultViewModel
            {
                Outcome = model.Outcome,
                Title = model.Title,
                Message = model.Message,
                Issues = model.Issues,
                Summary = model.Summary,
                ReturnUrl = "/",
                ReturnLabel = model.ReturnLabel,
                DisplayCulture = model.DisplayCulture
            };
        }

        return View("~/Views/Shared/Result.cshtml", model);
    }

    private IActionResult RedirectToFallback() => User.Identity?.IsAuthenticated == true
        ? RedirectToAction("Index", "Dashboard")
        : RedirectToAction("Login", "Account");
}
