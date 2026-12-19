using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace ShipCompany.Tests.Web;

public class AuthorizationMatrixTests : IClassFixture<AuthTests.AuthFactory>
{
    private const string TestPassword = "Harbour!2026";
    private readonly AuthTests.AuthFactory _factory;

    public AuthorizationMatrixTests(AuthTests.AuthFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    private static async Task<string> FetchTokenAsync(HttpClient client, string path)
    {
        var html = await client.GetStringAsync(path);
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success);
        return match.Groups[1].Value;
    }

    private static async Task SignInAsync(HttpClient client, string userName)
    {
        var token = await FetchTokenAsync(client, "/Account/Login");
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["UserName"] = userName,
            ["Password"] = TestPassword,
            ["__RequestVerificationToken"] = token,
        });
        var response = await client.PostAsync("/Account/Login", form);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    [Theory]
    [InlineData("/Booking")]
    [InlineData("/Invoice")]
    [InlineData("/Claim")]
    [InlineData("/Crew")]
    [InlineData("/Maintenance")]
    [InlineData("/User")]
    [InlineData("/Report/Statistics")]
    [InlineData("/Report/Managerial")]
    [InlineData("/Voyage")]
    [InlineData("/Shipment")]
    public async Task Anonymous_IsChallengedToLogin(string path)
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location!.ToString());
    }

    [Theory]
    [InlineData("/Crew")]
    [InlineData("/Maintenance")]
    [InlineData("/Incident")]
    [InlineData("/VesselCert")]
    [InlineData("/User")]
    [InlineData("/Report/Managerial")]
    [InlineData("/Port")]
    [InlineData("/Shipment")]
    [InlineData("/Container")]
    [InlineData("/WorkHour")]
    public async Task Customer_IsDenied_AdminOnlyModules(string path)
    {
        await _factory.SeedUserAsync("e2e-customer", "Customer");
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await SignInAsync(client, "e2e-customer");

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/AccessDenied", response.Headers.Location!.ToString());
    }

    [Theory]
    [InlineData("/Booking")]
    [InlineData("/Invoice")]
    [InlineData("/Claim")]
    [InlineData("/Voyage")]
    [InlineData("/Report/Statistics")]
    public async Task Customer_CanAccess_SharedModules(string path)
    {
        await _factory.SeedUserAsync("e2e-customer2", "Customer");
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await SignInAsync(client, "e2e-customer2");

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("/Port")]
    [InlineData("/Vessel")]
    [InlineData("/Voyage")]
    [InlineData("/Booking")]
    [InlineData("/Shipment")]
    [InlineData("/Container")]
    [InlineData("/Invoice")]
    [InlineData("/Claim")]
    [InlineData("/Crew")]
    [InlineData("/Maintenance")]
    [InlineData("/Incident")]
    [InlineData("/VesselCert")]
    [InlineData("/User")]
    [InlineData("/Report/Statistics")]
    [InlineData("/Report/Managerial")]
    public async Task Admin_CanAccess_AllModules(string path)
    {
        await _factory.SeedUserAsync("e2e-admin", "Admin");
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await SignInAsync(client, "e2e-admin");

        var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CrewManager_CanAccess_WorkHours()
    {
        await _factory.SeedUserAsync("e2e-crewmanager", "CrewManager");
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await SignInAsync(client, "e2e-crewmanager");

        var response = await client.GetAsync("/WorkHour");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Customer_PostToAdminEndpoint_IsDenied()
    {
        await _factory.SeedUserAsync("e2e-customer3", "Customer");
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await SignInAsync(client, "e2e-customer3");

        var token = await FetchTokenAsync(client, "/Booking");
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["id"] = "1",
            ["isActive"] = "false",
            ["__RequestVerificationToken"] = token,
        });

        var response = await client.PostAsync("/User/ToggleActive", form);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/AccessDenied", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Admin_PostToCreateUser_PersistsAccount()
    {
        await _factory.SeedUserAsync("e2e-admin2", "Admin");
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await SignInAsync(client, "e2e-admin2");

        var token = await FetchTokenAsync(client, "/User/Form");
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["UserName"] = "e2e-created",
            ["Email"] = "e2e-created@example.com",
            ["FullName"] = "Created User",
            ["Role"] = "Customer",
            ["Password"] = "CreatedPass!2026",
            ["__RequestVerificationToken"] = token,
        });

        var response = await client.PostAsync("/User/Form", form);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompany.Infrastructure.Persistence.ShipCompanyDbContext>();
            Assert.Contains(db.Users, u => u.UserName == "e2e-created");
        }
    }
}
