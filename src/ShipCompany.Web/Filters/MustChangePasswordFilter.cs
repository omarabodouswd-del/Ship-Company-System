using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ShipCompany.Web.Filters;

public sealed class MustChangePasswordFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var user = context.HttpContext.User;
        if (user.Identity?.IsAuthenticated != true || !user.HasClaim("mustchangepassword", "true"))
        {
            return;
        }

        if (context.ActionDescriptor is ControllerActionDescriptor action &&
            action.ControllerName == "Account" &&
            (action.ActionName == "ChangePassword" || action.ActionName == "Logout"))
        {
            return;
        }

        context.Result = new RedirectToActionResult("ChangePassword", "Account", null);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
