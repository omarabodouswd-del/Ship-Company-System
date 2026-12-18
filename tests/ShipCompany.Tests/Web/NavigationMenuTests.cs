using System.Security.Claims;
using ShipCompany.Domain.Constants;
using ShipCompany.Web.UI;
using ShipCompany.Web.ViewModels;
using Xunit;

namespace ShipCompany.Tests.Web;

public sealed class NavigationMenuTests
{
    [Fact]
    public void AdminSeesExactlyTheFourCoreScreens()
    {
        var items = NavigationMenu.ForUser(PrincipalWithRoles(Roles.Admin), "/");

        Assert.Equal(4, items.Count);
        Assert.Equal(new[] { "Fleet Command", "Voyage Scheduler", "Billing & Claims", "Executive Reports" }, items.Select(item => item.Text).ToArray());
        Assert.All(items, item => Assert.True(item.IsEnabled));
    }

    [Fact]
    public void CustomerSeesVoyageCargoAndBillingScreens()
    {
        var items = NavigationMenu.ForUser(PrincipalWithRoles(Roles.Customer), "/Voyage");

        Assert.Equal(new[] { "Voyage Scheduler", "Cargo & Container Yard", "Billing & Claims" }, items.Select(item => item.Text).ToArray());
    }

    [Fact]
    public void CrewManagerSeesCrewSoonItemAndReports()
    {
        var items = NavigationMenu.ForUser(PrincipalWithRoles(Roles.CrewManager), "/Reports");

        Assert.Equal(new[] { "Crew & Certifications", "Executive Reports" }, items.Select(item => item.Text).ToArray());
        Assert.False(items.Single(item => item.Text == "Crew & Certifications").IsEnabled);
        Assert.True(items.Single(item => item.Text == "Executive Reports").IsEnabled);
    }

    [Fact]
    public void PortAgentSeesCargoAndPortSoonItem()
    {
        var items = NavigationMenu.ForUser(PrincipalWithRoles(Roles.PortAgent), "/Cargo");

        Assert.Equal(new[] { "Cargo & Container Yard", "Port Operations" }, items.Select(item => item.Text).ToArray());
        Assert.False(items.Single(item => item.Text == "Port Operations").IsEnabled);
    }

    [Fact]
    public void AnonymousSeesEveryScreenWithSoonItemsMarked()
    {
        var items = NavigationMenu.ForUser(new ClaimsPrincipal(new ClaimsIdentity()), "/");

        Assert.Equal(7, items.Count);
        Assert.Equal(2, items.Count(item => !item.IsEnabled));
        Assert.Equal(new[] { "Port Operations", "Crew & Certifications" }, items.Where(item => !item.IsEnabled).Select(item => item.Text).ToArray());
    }

    [Fact]
    public void ActiveScreenMatchesCurrentPath()
    {
        var onFleet = NavigationMenu.ForUser(PrincipalWithRoles(Roles.Admin), "/");
        Assert.True(onFleet.Single(item => item.Text == "Fleet Command").IsActive);
        Assert.False(onFleet.Single(item => item.Text == "Voyage Scheduler").IsActive);

        var onBilling = NavigationMenu.ForUser(PrincipalWithRoles(Roles.Admin), "/Billing");
        Assert.True(onBilling.Single(item => item.Text == "Billing & Claims").IsActive);

        var onHomeIndex = NavigationMenu.ForUser(PrincipalWithRoles(Roles.Admin), "/Home/Index");
        Assert.True(onHomeIndex.Single(item => item.Text == "Fleet Command").IsActive);
    }

    [Fact]
    public void IconsAreAssignedPerScreen()
    {
        var items = NavigationMenu.ForUser(PrincipalWithRoles(Roles.Admin), "/");

        Assert.Equal("ship", items.Single(item => item.Text == "Fleet Command").Icon);
        Assert.Equal("compass", items.Single(item => item.Text == "Voyage Scheduler").Icon);
        Assert.Equal("receipt", items.Single(item => item.Text == "Billing & Claims").Icon);
        Assert.Equal("chart", items.Single(item => item.Text == "Executive Reports").Icon);
    }

    private static ClaimsPrincipal PrincipalWithRoles(params string[] roles)
    {
        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "nav-test") }, "Test");
        foreach (var role in roles)
        {
            identity.AddClaim(new Claim(ClaimTypes.Role, role));
        }

        return new ClaimsPrincipal(identity);
    }
}
