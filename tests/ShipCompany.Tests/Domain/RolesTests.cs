using ShipCompany.Domain.Constants;

namespace ShipCompany.Tests.Domain;

public class RolesTests
{
    [Fact]
    public void RoleNames_AreStable_ForAuthorizationPolicies()
    {
        Assert.Equal("Admin", Roles.Admin);
        Assert.Equal("Customer", Roles.Customer);
        Assert.Equal("PortAgent", Roles.PortAgent);
        Assert.Equal("CrewManager", Roles.CrewManager);
    }
}
