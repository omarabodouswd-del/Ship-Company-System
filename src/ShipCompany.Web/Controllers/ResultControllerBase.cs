using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using ShipCompany.Application.Models;
using ShipCompany.Web;

namespace ShipCompany.Web.Controllers;

public abstract class ResultControllerBase : Controller
{
    protected int CurrentUserId => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    protected string Localize(string value)
    {
        var localizer = HttpContext.RequestServices.GetRequiredService<IStringLocalizer<SharedResource>>();
        return localizer.DisplayMessage(value);
    }

    protected IActionResult ShowResult(OperationResult result, string returnUrl, string returnLabel = "Return to workspace")
    {
        TempData[OperationController.ResultTempDataKey] = JsonSerializer.Serialize(new ResultViewModel
        {
            Outcome = result.Outcome,
            Title = result.Title,
            Message = result.Message,
            Issues = result.Issues,
            Summary = result.Summary,
            ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : "/",
            ReturnLabel = returnLabel,
            DisplayCulture = System.Globalization.CultureInfo.CurrentCulture.TwoLetterISOLanguageName
        });
        return RedirectToAction(nameof(OperationController.Result), "Operation");
    }

    protected IActionResult ShowValidation(string title, string returnUrl, string returnLabel = "Return to workspace")
    {
        var issues = ModelState.Values.SelectMany(x => x.Errors)
            .Select(x => string.IsNullOrWhiteSpace(x.ErrorMessage) ? "The submitted value is invalid." : x.ErrorMessage)
            .Distinct()
            .ToArray();
        return ShowResult(OperationResult.Failed("Validation", title, "Check the listed fields and submit the operation again.", issues), returnUrl, returnLabel);
    }
}
