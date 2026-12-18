using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ShipCompany.Tests.Web;

public class StartupTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public StartupTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Dashboard_ReturnsOk_WithRoleAwareShell()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("app-sidebar", html);
        Assert.Contains("app-topbar", html);
    }

    [Fact]
    public async Task ResultDemo_ReturnsOk_WithResultPanel()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Result");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("result-panel", html);
        Assert.Contains("BK-DEMO-2026-0142", html);
    }

    [Fact]
    public async Task ResultDemo_SearchVariant_ReturnsOk_WithFilterSummary()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Result?demo=search");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("filter-chip", html);
        Assert.Contains("SHP-DEMO-10041", html);
    }

    [Fact]
    public async Task Login_ReturnsOk_WithAntiforgeryToken()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Account/Login");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("__RequestVerificationToken", html);
    }

    [Fact]
    public async Task AccessDenied_ReturnsOk()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Account/AccessDenied");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UnknownPath_ReturnsNotFound_WithErrorPageBody()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/no-such-page");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Something went wrong", html);
    }

    [Fact]
    public async Task PostWithoutAntiforgeryToken_IsRejected()
    {
        var client = _factory.CreateClient();
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["UserName"] = "admin",
            ["Password"] = "secret"
        });

        var response = await client.PostAsync("/Account/Login", form);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
