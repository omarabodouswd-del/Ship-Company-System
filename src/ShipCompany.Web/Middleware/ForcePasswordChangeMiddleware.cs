using System.Security.Claims;

namespace ShipCompany.Web.Middleware;

public sealed class ForcePasswordChangeMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;
        var allowed = path.StartsWithSegments("/Account/ChangePassword")
            || path.StartsWithSegments("/Operation/Result")
            || path.StartsWithSegments("/Account/Logout")
            || path.StartsWithSegments("/Account/AccessDenied");
        var mustChange = context.User.FindFirstValue("force_change") == "true";
        if (context.User.Identity?.IsAuthenticated == true && mustChange && !allowed)
        {
            context.Response.Redirect("/Account/ChangePassword");
            return;
        }
        await next(context);
    }
}
