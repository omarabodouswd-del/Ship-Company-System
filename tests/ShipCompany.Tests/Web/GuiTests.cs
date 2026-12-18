using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ShipCompany.Tests.Web;

public class GuiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public GuiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Dashboard_ReturnsOk_WithCommandCenterHero()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("hero-panel", html);
        Assert.Contains("globe-stage", html);
        Assert.Contains("stat-card", html);
    }

    [Fact]
    public async Task Login_ReturnsOk_WithCinematicShell()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Account/Login");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("auth-shell", html);
        Assert.Contains("auth-card", html);
        Assert.Contains("harbor.js", html);
    }

    [Fact]
    public async Task StaticAssets_AreServed()
    {
        var client = _factory.CreateClient();

        var css = await client.GetAsync("/css/app.css");
        Assert.Equal(HttpStatusCode.OK, css.StatusCode);
        Assert.Contains("app-shell", await css.Content.ReadAsStringAsync());

        var harbor = await client.GetAsync("/js/harbor.js");
        Assert.Equal(HttpStatusCode.OK, harbor.StatusCode);
        Assert.Contains("startHarbor", await harbor.Content.ReadAsStringAsync());

        var globe = await client.GetAsync("/js/globe.js");
        Assert.Equal(HttpStatusCode.OK, globe.StatusCode);
        Assert.Contains("startGlobe", await globe.Content.ReadAsStringAsync());

        var three = await client.GetAsync("/lib/three/three.module.min.js");
        Assert.Equal(HttpStatusCode.OK, three.StatusCode);
    }

    [Fact]
    public async Task AppCss_DefinesProvidedDesignTokens()
    {
        var client = _factory.CreateClient();

        var css = await client.GetStringAsync("/css/app.css");

        Assert.Contains("--ocean-950: #040914", css);
        Assert.Contains("--ocean-900: #07111f", css);
        Assert.Contains("--cyan: #00f0ff", css);
        Assert.Contains("--amber: #f59e0b", css);
    }

    [Fact]
    public async Task AppCss_HasNoImportantOutsideReducedMotion()
    {
        var client = _factory.CreateClient();

        var css = await client.GetStringAsync("/css/app.css");
        var marker = css.IndexOf("@media (prefers-reduced-motion", StringComparison.Ordinal);

        Assert.True(marker > 0);
        var outsideReducedMotion = css.Substring(0, marker);
        Assert.DoesNotContain("!important", outsideReducedMotion);
    }

    [Fact]
    public async Task Pages_HaveNoInlineStyleAttributes()
    {
        var client = _factory.CreateClient();

        foreach (var path in new[] { "/", "/Account/Login", "/Result" })
        {
            var html = await client.GetStringAsync(path);
            Assert.DoesNotContain("style=\"", html);
        }
    }
}
