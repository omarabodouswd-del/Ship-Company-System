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
    public async Task Dashboard_ReturnsOk_WithFleetCommandSurface()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("hero-panel", html);
        Assert.Contains("lane-row", html);
        Assert.Contains("metric-tile", html);
        Assert.Contains("Fleet register", html);
        Assert.Contains("MV Northern Star", html);
    }

    [Fact]
    public async Task Login_ReturnsOk_WithSplitHeroPanel()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Account/Login");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("auth-shell", html);
        Assert.Contains("auth-card", html);
        Assert.Contains("auth-hero-art", html);
        Assert.DoesNotContain("harbor.js", html);
    }

    [Fact]
    public async Task StaticAssets_AreServed()
    {
        var client = _factory.CreateClient();

        var css = await client.GetAsync("/css/app.css");
        Assert.Equal(HttpStatusCode.OK, css.StatusCode);
        Assert.Contains("app-shell", await css.Content.ReadAsStringAsync());

        var charts = await client.GetAsync("/js/charts.js");
        Assert.Equal(HttpStatusCode.OK, charts.StatusCode);

        foreach (var removed in new[] { "/js/harbor.js", "/js/globe.js", "/js/ship.js", "/js/cargo.js", "/lib/three/three.module.min.js" })
        {
            var gone = await client.GetAsync(removed);
            Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        }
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

        foreach (var path in new[] { "/", "/Voyage", "/Billing", "/Reports", "/Account/Login", "/Result", "/Cargo", "/Account/ChangePassword" })
        {
            var html = await client.GetStringAsync(path);
            Assert.DoesNotContain("style=\"", html);
        }
    }

    [Fact]
    public async Task CargoYard_ReturnsOk_WithYardMapAndManifest()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/Cargo");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("yard-map", html);
        Assert.Contains("yard-slot", html);
        Assert.Contains("Yard manifest", html);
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
    public async Task Dashboard_ShowsFleetMetricsAndReadiness()
    {
        var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/");

        Assert.Contains("Fleet under command", html);
        Assert.Contains("Voyages underway", html);
        Assert.Contains("Port calls today", html);
        Assert.Contains("Compliance posture", html);
        Assert.Contains("Fleet readiness", html);
        Assert.Contains("Compliance attention", html);
    }

    [Fact]
    public async Task Shell_MatchesPelagicConsoleDesign()
    {
        var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/");

        Assert.Contains("PELAGIC", html);
        Assert.Contains("MARITIME INTELLIGENCE".ToUpperInvariant(), html.ToUpperInvariant());
        Assert.Contains("Operations console", html);
        Assert.Contains("Operations live", html);
        Assert.Contains("Fleet Command", html);
        Assert.Contains("Maritime operations /", html);
        Assert.Contains("No new alerts. All systems operational.", html);
        Assert.Contains("SECURE SESSION".ToUpperInvariant(), html.ToUpperInvariant());
        Assert.Contains("New operation", html);
        Assert.Contains("topbar-bell-dot", html);
    }

    [Fact]
    public async Task Stylesheet_MatchesProvidedGlobalShellRules()
    {
        var client = _factory.CreateClient();

        var css = await client.GetStringAsync("/css/app.css");

        Assert.Contains("::-webkit-scrollbar", css);
        Assert.Contains("#164e63", css);
        Assert.Contains("border-radius: 99px", css);
    }

    [Fact]
    public async Task Stylesheet_UnifiesThemeThroughBootstrapVariables()
    {
        var client = _factory.CreateClient();

        var css = await client.GetStringAsync("/css/app.css");

        Assert.Contains("--bs-body-bg: var(--ocean-950)", css);
        Assert.Contains("--bs-card-bg: var(--ocean-800)", css);
        Assert.Contains("--bs-table-color: var(--color-text)", css);
        Assert.Contains("--bs-modal-bg: var(--ocean-800)", css);
    }

    [Fact]
    public async Task Reports_ShowsD3ChartsWithLoadingStates()
    {
        var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/Reports");

        Assert.Contains("charts.js", html);
        Assert.Contains("Voyage revenue trend", html);
        Assert.Contains("Fleet utilization by route group", html);
        Assert.Contains("Gross voyage revenue", html);
        Assert.Contains("Export report data", html);
        Assert.Contains("d3-shape", html);
    }

    [Fact]
    public async Task D3ShapeAssets_AreServed()
    {
        var client = _factory.CreateClient();

        foreach (var path in new[] { "/lib/d3-shape/d3-shape.min.mjs", "/lib/d3-shape/d3-path.mjs", "/js/charts.js" })
        {
            var response = await client.GetAsync(path);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }

    [Fact]
    public async Task Pages_ContainNoThreeDSceneLoaders()
    {
        var client = _factory.CreateClient();

        foreach (var path in new[] { "/", "/Account/Login", "/Cargo" })
        {
            var html = await client.GetStringAsync(path);
            Assert.DoesNotContain("three.module", html);
            Assert.DoesNotContain("startHarbor", html);
            Assert.DoesNotContain("startGlobe", html);
            Assert.DoesNotContain("startShip", html);
            Assert.DoesNotContain("startCargo", html);
            Assert.DoesNotContain("data-harbor-host", html);
            Assert.DoesNotContain("data-globe", html);
        }
    }

    [Fact]
    public async Task Shell_ShowsOperationButtonAndMetricTiles()
    {
        var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/");
        var css = await client.GetStringAsync("/css/app.css");

        Assert.Contains("New operation", html);
        Assert.Contains("data-quick-menu", html);
        Assert.Contains("metric-icon", html);
        Assert.Contains("toast-stack", css);
        Assert.Contains("toast-item", css);
    }

    [Fact]
    public async Task VoyageScheduler_ShowsFinderAndStatusPills()
    {
        var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/Voyage");

        Assert.Contains("Voyage finder", html);
        Assert.Contains("Search sailings", html);
        Assert.Contains("Search operations", html);
        Assert.Contains("Gulf Singapore Line", html);
        Assert.Contains("pill-amber", html);
        Assert.Contains("pill-cyan", html);
        Assert.Contains("Inspect", html);
    }

    [Fact]
    public async Task Billing_ShowsInvoicesAndClaims()
    {
        var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/Billing");

        Assert.Contains("Open receivables", html);
        Assert.Contains("Invoices &amp; payments", html);
        Assert.Contains("Cargo claims", html);
        Assert.Contains("Pay now", html);
        Assert.Contains("New claim", html);
        Assert.Contains("Nile Delta Trading", html);
    }

}
