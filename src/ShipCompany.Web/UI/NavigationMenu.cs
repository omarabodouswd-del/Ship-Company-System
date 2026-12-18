using System.Security.Claims;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.UI;

public static class NavigationMenu
{
    private static readonly (string Text, string Url, string Icon, string[] Roles, bool Enabled)[] Screens =
    {
        ("Fleet Command", "/", "ship", new[] { Roles.Admin }, true),
        ("Voyage Scheduler", "/Voyage", "compass", new[] { Roles.Admin, Roles.Customer }, true),
        ("Cargo & Container Yard", "/Cargo", "boxes", new[] { Roles.Customer, Roles.PortAgent }, true),
        ("Port Operations", "/Port", "landmark", new[] { Roles.PortAgent }, false),
        ("Crew & Certifications", "/Crew", "users", new[] { Roles.CrewManager }, false),
        ("Billing & Claims", "/Billing", "receipt", new[] { Roles.Admin, Roles.Customer }, true),
        ("Executive Reports", "/Reports", "chart", new[] { Roles.Admin, Roles.CrewManager }, true)
    };

    public static IReadOnlyList<NavigationItemViewModel> ForUser(ClaimsPrincipal user, string currentPath)
    {
        var normalized = currentPath == "/Home/Index" ? "/" : currentPath;
        var authenticated = user.Identity?.IsAuthenticated == true;
        var items = new List<NavigationItemViewModel>();
        foreach (var screen in Screens)
        {
            if (authenticated && !user.FindAll(ClaimTypes.Role).Any(claim => screen.Roles.Contains(claim.Value)))
            {
                continue;
            }

            items.Add(new NavigationItemViewModel
            {
                Text = screen.Text,
                Url = screen.Url,
                Icon = screen.Icon,
                IsEnabled = screen.Enabled,
                IsActive = screen.Url == normalized
            });
        }

        return items;
    }
}
