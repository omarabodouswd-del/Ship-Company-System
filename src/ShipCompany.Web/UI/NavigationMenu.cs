using System.Security.Claims;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.ViewModels;

namespace ShipCompany.Web.UI;

public static class NavigationMenu
{
    public static IReadOnlyList<NavigationGroupViewModel> ForUser(ClaimsPrincipal user, string currentPath)
    {
        var groups = new[]
        {
            new
            {
                Title = "Dashboard",
                Items = new[]
                {
                    new { Text = "Overview", Url = "/Home/Index", Enabled = true, Roles = Array.Empty<string>() },
                    new { Text = "Cargo Yard Demo", Url = "/Cargo", Enabled = true, Roles = Array.Empty<string>() }
                }
            },
            new
            {
                Title = "Fleet Operations",
                Items = new[]
                {
                    new { Text = "Vessels", Url = "/Vessel", Enabled = true, Roles = new[] { Roles.Admin } },
                    new { Text = "Ports", Url = "/Port", Enabled = true, Roles = new[] { Roles.Admin } },
                    new { Text = "Vessel types", Url = "/VesselType", Enabled = true, Roles = new[] { Roles.Admin } },
                    new { Text = "Maintenance", Url = "/Maintenance", Enabled = false, Roles = new[] { Roles.Admin, Roles.CrewManager } },
                    new { Text = "Vessel Certificates", Url = "/VesselCertificate", Enabled = false, Roles = new[] { Roles.Admin, Roles.CrewManager, Roles.PortAgent } }
                }
            },
            new
            {
                Title = "Routes and Voyages",
                Items = new[]
                {
                    new { Text = "Routes", Url = "/Route", Enabled = false, Roles = new[] { Roles.Admin, Roles.PortAgent } },
                    new { Text = "Voyages", Url = "/Voyage", Enabled = true, Roles = Array.Empty<string>() },
                    new { Text = "Schedule a voyage", Url = "/Voyage/Form", Enabled = true, Roles = new[] { Roles.Admin } },
                    new { Text = "Routes", Url = "/Route", Enabled = true, Roles = new[] { Roles.Admin } },
                    new { Text = "Voyage Assignments", Url = "/VoyageAssignment", Enabled = false, Roles = new[] { Roles.Admin, Roles.CrewManager } }
                }
            },
            new
            {
                Title = "Bookings and Shipments",
                Items = new[]
                {
                    new { Text = "Book a voyage", Url = "/Booking/Create", Enabled = true, Roles = new[] { Roles.Admin, Roles.Customer } },
                    new { Text = "Bookings", Url = "/Booking", Enabled = true, Roles = new[] { Roles.Admin, Roles.Customer } },
                    new { Text = "Shipments", Url = "/Shipment", Enabled = false, Roles = new[] { Roles.Admin, Roles.Customer, Roles.PortAgent } },
                    new { Text = "Containers", Url = "/Container", Enabled = false, Roles = new[] { Roles.Admin, Roles.PortAgent } },
                    new { Text = "Cargo Claims", Url = "/CargoClaim", Enabled = false, Roles = new[] { Roles.Admin, Roles.Customer, Roles.PortAgent } }
                }
            },
            new
            {
                Title = "Billing and Payments",
                Items = new[]
                {
                    new { Text = "Invoices", Url = "/Invoice", Enabled = false, Roles = new[] { Roles.Admin, Roles.Customer } },
                    new { Text = "Payments", Url = "/Payment", Enabled = false, Roles = new[] { Roles.Admin, Roles.Customer } }
                }
            },
            new
            {
                Title = "Crew and Certifications",
                Items = new[]
                {
                    new { Text = "Crew Members", Url = "/CrewMember", Enabled = false, Roles = new[] { Roles.Admin, Roles.CrewManager } },
                    new { Text = "Crew Certifications", Url = "/CrewCertification", Enabled = false, Roles = new[] { Roles.Admin, Roles.CrewManager } },
                    new { Text = "Work Hours", Url = "/WorkHour", Enabled = false, Roles = new[] { Roles.Admin, Roles.CrewManager } }
                }
            },
            new
            {
                Title = "Reports",
                Items = new[]
                {
                    new { Text = "Result Page Demo", Url = "/Result", Enabled = true, Roles = Array.Empty<string>() },
                    new { Text = "Statistical Reports", Url = "/Report/Statistics", Enabled = false, Roles = new[] { Roles.Admin, Roles.CrewManager, Roles.PortAgent, Roles.Customer } },
                    new { Text = "Managerial Reports", Url = "/Report/Managerial", Enabled = false, Roles = new[] { Roles.Admin } }
                }
            },
            new
            {
                Title = "Administration",
                Items = new[]
                {
                    new { Text = "User Management", Url = "/User", Enabled = false, Roles = new[] { Roles.Admin } },
                    new { Text = "Settings", Url = "/Settings", Enabled = false, Roles = new[] { Roles.Admin } }
                }
            }
        };

        var result = new List<NavigationGroupViewModel>();

        foreach (var group in groups)
        {
            var items = new List<NavigationItemViewModel>();

            foreach (var item in group.Items)
            {
                if (!item.Enabled)
                {
                    continue;
                }

                if (item.Roles.Length > 0 && !item.Roles.Any(role => user.IsInRole(role)))
                {
                    continue;
                }

                items.Add(new NavigationItemViewModel
                {
                    Text = item.Text,
                    Url = item.Url,
                    IsEnabled = item.Enabled,
                    IsActive = item.Enabled && MatchesPath(item.Url, currentPath)
                });
            }

            if (items.Count > 0)
            {
                result.Add(new NavigationGroupViewModel
                {
                    Title = group.Title,
                    Items = items
                });
            }
        }

        return result;
    }

    private static bool MatchesPath(string url, string currentPath)
    {
        var normalized = (currentPath ?? "/").TrimEnd('/');

        if (normalized.Length == 0)
        {
            normalized = "/";
        }

        if (string.Equals(url, normalized, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return url != "/" && normalized.StartsWith(url + "/", StringComparison.OrdinalIgnoreCase);
    }
}
