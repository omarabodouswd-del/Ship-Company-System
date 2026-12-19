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
    public async Task AppJs_IncludesTablePaginationWiring()
    {
        var client = _factory.CreateClient();

        var appJs = await client.GetStringAsync("/js/app.js");
        var css = await client.GetStringAsync("/css/app.css");

        Assert.Contains("data-table-paginate", appJs);
        Assert.Contains("pagination-bar", css);
        Assert.Contains("pagination-info", css);
    }

    [Fact]
    public async Task Dashboard_ReturnsOk_WithCommandCenterHero()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("hero-panel", html);
        Assert.Contains("stat-card", html);
        Assert.DoesNotContain("/js/globe.js", html);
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
        Assert.DoesNotContain("/js/harbor.js", html);
    }

    [Fact]
    public async Task StaticAssets_AreServed()
    {
        var client = _factory.CreateClient();

        var css = await client.GetAsync("/css/app.css");
        Assert.Equal(HttpStatusCode.OK, css.StatusCode);
        Assert.Contains("app-shell", await css.Content.ReadAsStringAsync());

        var appJs = await client.GetAsync("/js/app.js");
        Assert.Equal(HttpStatusCode.OK, appJs.StatusCode);

        var charts = await client.GetAsync("/js/charts.js");
        Assert.Equal(HttpStatusCode.OK, charts.StatusCode);

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/js/harbor.js")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/js/globe.js")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/js/cargo.js")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/lib/three/three.module.min.js")).StatusCode);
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

        foreach (var path in new[] { "/", "/Account/Login", "/Result", "/Cargo", "/Account/ChangePassword" })
        {
            var html = await client.GetStringAsync(path);
            Assert.DoesNotContain("style=\"", html);
        }
    }

    [Fact]
    public async Task CargoYard_ReturnsOk_WithManifest()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Cargo");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("/js/cargo.js", html);
        Assert.Contains("MSCU4100000", html);
        Assert.Contains("Preview yard data", html);
    }

    [Fact]
    public async Task ChangePassword_PostWithoutAntiforgeryToken_IsRejected()
    {
        var client = _factory.CreateClient();
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["CurrentPassword"] = "old-password",
            ["NewPassword"] = "new-password-10",
            ["ConfirmPassword"] = "new-password-10"
        });

        var response = await client.PostAsync("/Account/ChangePassword", form);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_PostWithTokenAndValidModel_RedirectsHome()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var login = await client.GetStringAsync("/Account/Login");
        var match = System.Text.RegularExpressions.Regex.Match(login, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success);
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["CurrentPassword"] = "old-password",
            ["NewPassword"] = "new-password-10",
            ["ConfirmPassword"] = "new-password-10",
            ["__RequestVerificationToken"] = match.Groups[1].Value
        });

        var response = await client.PostAsync("/Account/ChangePassword", form);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = response.Headers.Location?.OriginalString ?? string.Empty;
        Assert.True(location == "/" || location.StartsWith("/Home"));
    }

    [Fact]
    public async Task Dashboard_ShowsVoyageSearchAndAccountStatusBanner()
    {
        var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/");

        Assert.Contains("Voyage search", html);
        Assert.Contains("Container positions", html);
        Assert.Contains("Fleet under command", html);
    }

    [Fact]
    public async Task Stylesheet_UnifiesThemeThroughBootstrapVariables()
    {
        var client = _factory.CreateClient();

        var css = await client.GetStringAsync("/css/app.css");

        Assert.Contains("html:root", css);
        Assert.Contains("--bs-body-bg: var(--ocean-950)", css);
        Assert.Contains("--bs-card-bg: var(--ocean-800)", css);
        Assert.Contains("--bs-table-color: var(--color-text)", css);
        Assert.Contains("--bs-modal-bg: var(--ocean-800)", css);
    }
}
