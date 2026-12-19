using System.Security.Claims;
using ShipCompany.Web.UI;

namespace ShipCompany.Tests.Web;

public class NavigationMenuTests
{
    private static ClaimsPrincipal PrincipalWithRoles(params string[] roles)
    {
        var claims = new List<Claim> { new(ClaimTypes.Name, "demo") };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
    }

    [Fact]
    public void Admin_SeesOnlyWorkingItems()
    {
        var groups = NavigationMenu.ForUser(PrincipalWithRoles("Admin"), "/Home/Index");

        var items = groups.SelectMany(group => group.Items).ToList();
        Assert.All(items, item => Assert.True(item.IsEnabled));
        Assert.Contains(items, item => item.Text == "Overview");
        Assert.Contains(groups, group => group.Title == "Administration" && group.Items.Any(item => item.Text == "User Management" && item.IsEnabled));
    }

    [Fact]
    public void Customer_DoesNotSeeStaffOnlyGroups()
    {
        var groups = NavigationMenu.ForUser(PrincipalWithRoles("Customer"), "/Home/Index");

        Assert.DoesNotContain(groups, group => group.Title == "Administration");
        Assert.DoesNotContain(groups, group => group.Title == "Crew and Certifications");
        Assert.DoesNotContain(groups, group => group.Title == "Fleet Operations");
    }

    [Fact]
    public void Anonymous_SeesOnlyPublicItems()
    {
        var groups = NavigationMenu.ForUser(new ClaimsPrincipal(new ClaimsIdentity()), "/Home/Index");

        var items = groups.SelectMany(group => group.Items).ToList();
        Assert.All(items, item => Assert.True(item.IsEnabled));
        Assert.Contains(items, item => item.Text == "Overview");
        Assert.Contains(items, item => item.Text == "Voyages" && item.Url == "/Voyage");
    }

    [Fact]
    public void ActiveItem_MatchesCurrentPath()
    {
        var groups = NavigationMenu.ForUser(PrincipalWithRoles("Admin"), "/Voyage");

        var item = groups.SelectMany(group => group.Items).Single(item => item.Url == "/Voyage");
        Assert.True(item.IsActive);
    }
}
