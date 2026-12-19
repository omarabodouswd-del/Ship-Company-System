using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;
using ShipCompany.Infrastructure.Security;

namespace ShipCompany.Tests.Web;

public class AuthTests : IClassFixture<AuthTests.AuthFactory>
{
    private const string TestPassword = "Harbour!2026";
    private readonly AuthFactory _factory;

    public AuthTests(AuthFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    public sealed class AuthFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = "AuthTestsDb-" + Guid.NewGuid().ToString("N");
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var options = services.Single(descriptor => descriptor.ServiceType == typeof(DbContextOptions<ShipCompanyDbContext>));
                services.Remove(options);
                var context = services.SingleOrDefault(descriptor => descriptor.ServiceType == typeof(ShipCompanyDbContext));
                if (context is not null)
                {
                    services.Remove(context);
                }

                services.AddDbContext<ShipCompanyDbContext>(configure => configure.UseInMemoryDatabase(_databaseName));
            });
        }

        public void ResetDatabase()
        {
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
        }

        public async Task<User> SeedUserAsync(string userName, string role, bool isActive = true, string password = TestPassword, bool mustChangePassword = false)
        {
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            var user = new User
            {
                UserName = userName,
                Email = userName + "@example.com",
                PasswordHash = new BCryptPasswordHasher().Hash(password),
                FullName = userName,
                IsActive = isActive,
                MustChangePassword = mustChangePassword,
                CreatedAt = DateTime.UtcNow
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
            if (role == Roles.Admin)
            {
                db.Admins.Add(new Admin { UserId = user.UserId });
            }
            else if (role == Roles.CrewManager)
            {
                db.CrewManagers.Add(new CrewManager { UserId = user.UserId });
            }
            else if (role == Roles.PortAgent)
            {
                db.PortAgents.Add(new PortAgent { UserId = user.UserId, CompanyName = userName, PortId = 1 });
            }
            else
            {
                db.Customers.Add(new Customer { UserId = user.UserId, CompanyName = userName });
            }

            await db.SaveChangesAsync();
            return user;
        }
    }

    private static async Task<string> FetchTokenAsync(HttpClient client, string path)
    {
        var html = await client.GetStringAsync(path);
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success);
        return match.Groups[1].Value;
    }

    private static async Task<HttpResponseMessage> PostLoginAsync(HttpClient client, string userName, string password)
    {
        var token = await FetchTokenAsync(client, "/Account/Login");
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["UserName"] = userName,
            ["Password"] = password,
            ["__RequestVerificationToken"] = token
        });
        return await client.PostAsync("/Account/Login", form);
    }

    [Fact]
    public async Task Login_WithValidCredentials_RedirectsAndShowsUser()
    {
        await _factory.SeedUserAsync("sailor01", Roles.Customer);
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await PostLoginAsync(client, "sailor01", TestPassword);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var home = await client.GetStringAsync("/");
        Assert.Contains("sailor01", home);
        Assert.Contains("Customer", home);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ShowsInvalidCredentialsMessage()
    {
        await _factory.SeedUserAsync("sailor02", Roles.Customer);
        var client = _factory.CreateClient();

        var response = await PostLoginAsync(client, "sailor02", "WrongPassword!2026");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Invalid user name or password.", html);
    }

    [Fact]
    public async Task Login_WithInactiveAccount_ShowsInactiveMessage()
    {
        await _factory.SeedUserAsync("sailor03", Roles.Customer, isActive: false);
        var client = _factory.CreateClient();

        var response = await PostLoginAsync(client, "sailor03", TestPassword);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("This account is inactive.", html);
    }

    [Fact]
    public async Task Login_RoleClaim_DrivesNavigationVisibility()
    {
        await _factory.SeedUserAsync("agent01x", Roles.PortAgent);
        await _factory.SeedUserAsync("admin01x", Roles.Admin);
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        await PostLoginAsync(client, "agent01x", TestPassword);
        var asAgent = await client.GetStringAsync("/");
        Assert.Contains("Overview", asAgent);
        Assert.DoesNotContain("soon-tag", asAgent);

        await PostLoginAsync(client, "admin01x", TestPassword);
        var asAdmin = await client.GetStringAsync("/");
        Assert.Contains("Overview", asAdmin);
        Assert.DoesNotContain("soon-tag", asAdmin);
    }

    [Fact]
    public async Task ChangePassword_VerifiesCurrentPassword_AndAcceptsNewPassword()
    {
        await _factory.SeedUserAsync("sailor04", Roles.Customer);
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await PostLoginAsync(client, "sailor04", TestPassword);

        var token = await FetchTokenAsync(client, "/Account/Login");
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["CurrentPassword"] = TestPassword,
            ["NewPassword"] = "NewHarbour!2026",
            ["ConfirmPassword"] = "NewHarbour!2026",
            ["__RequestVerificationToken"] = token
        });
        var change = await client.PostAsync("/Account/ChangePassword", form);
        Assert.Equal(HttpStatusCode.Redirect, change.StatusCode);

        var client2 = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var oldPasswordRejected = await PostLoginAsync(client2, "sailor04", TestPassword);
        Assert.Equal(HttpStatusCode.OK, oldPasswordRejected.StatusCode);
        Assert.Contains("Invalid user name or password.", await oldPasswordRejected.Content.ReadAsStringAsync());

        var client3 = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var newPasswordAccepted = await PostLoginAsync(client3, "sailor04", "NewHarbour!2026");
        Assert.Equal(HttpStatusCode.Redirect, newPasswordAccepted.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_WithWrongCurrentPassword_ReportsError()
    {
        await _factory.SeedUserAsync("sailor05", Roles.Customer);
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await PostLoginAsync(client, "sailor05", TestPassword);

        var token = await FetchTokenAsync(client, "/Account/Login");
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["CurrentPassword"] = "NotThePassword!2026",
            ["NewPassword"] = "NewHarbour!2026",
            ["ConfirmPassword"] = "NewHarbour!2026",
            ["__RequestVerificationToken"] = token
        });
        var change = await client.PostAsync("/Account/ChangePassword", form);
        Assert.Equal(HttpStatusCode.Redirect, change.StatusCode);

        var home = await client.GetStringAsync("/");
        Assert.Contains("Current password is incorrect.", home);
    }

    [Fact]
    public async Task ChangePassword_RejectsReuseOfCurrentPassword()
    {
        await _factory.SeedUserAsync("sailor06", Roles.Customer);
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await PostLoginAsync(client, "sailor06", TestPassword);

        var token = await FetchTokenAsync(client, "/Account/Login");
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["CurrentPassword"] = TestPassword,
            ["NewPassword"] = TestPassword,
            ["ConfirmPassword"] = TestPassword,
            ["__RequestVerificationToken"] = token
        });
        var change = await client.PostAsync("/Account/ChangePassword", form);
        Assert.Equal(HttpStatusCode.Redirect, change.StatusCode);

        var home = await client.GetStringAsync("/");
        Assert.Contains("The new password must be different from the current one.", home);
        Assert.Contains("alert-danger", home);

        var client2 = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var stillWorks = await PostLoginAsync(client2, "sailor06", TestPassword);
        Assert.Equal(HttpStatusCode.Redirect, stillWorks.StatusCode);
    }

    [Fact]
    public async Task ProvisionInitialAdmin_CreatesAdminFromEnvironment_OnlyOnce()
    {
        Environment.SetEnvironmentVariable("INITIAL_ADMIN_USERNAME", "captain01");
        Environment.SetEnvironmentVariable("INITIAL_ADMIN_PASSWORD", "FirstAdmin!2026");
        Environment.SetEnvironmentVariable("INITIAL_ADMIN_EMAIL", "captain01@example.com");
        try
        {
            using (var scope = _factory.Services.CreateScope())
            {
                var provisioning = scope.ServiceProvider.GetRequiredService<ShipCompany.Application.Services.IAccountProvisioningService>();
                await provisioning.ProvisionInitialAdminAsync();
                await provisioning.ProvisionInitialAdminAsync();
            }

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
                Assert.Equal(1, db.Users.Count(u => u.UserName == "captain01"));
                Assert.Equal(1, db.Admins.Count());
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable("INITIAL_ADMIN_USERNAME", null);
            Environment.SetEnvironmentVariable("INITIAL_ADMIN_PASSWORD", null);
            Environment.SetEnvironmentVariable("INITIAL_ADMIN_EMAIL", null);
        }
    }

    [Fact]
    public async Task SignUp_CreatesCustomerAccount_AndCanSignIn()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var auth = scope.ServiceProvider.GetRequiredService<ShipCompany.Application.Services.IAuthenticationService>();
            await auth.SignUpAsync("newclient01", "newclient01@example.com", "ClientPass!2026");
        }

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            Assert.Equal(1, db.Customers.Count());
        }

        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var response = await PostLoginAsync(client, "newclient01", "ClientPass!2026");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    [Fact]
    public async Task FirstLogin_WithMustChangeFlag_IsForcedToChangePassword()
    {
        await _factory.SeedUserAsync("admin02x", Roles.Admin, mustChangePassword: true);
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var login = await PostLoginAsync(client, "admin02x", TestPassword);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

        var home = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.Redirect, home.StatusCode);
        Assert.Contains("/Account/ChangePassword", home.Headers.Location?.OriginalString);

        var changePage = await client.GetStringAsync("/Account/ChangePassword");
        Assert.Contains("Update password", changePage);

        var token = await FetchTokenAsync(client, "/Account/ChangePassword");
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["CurrentPassword"] = TestPassword,
            ["NewPassword"] = "FirstAdmin!2026",
            ["ConfirmPassword"] = "FirstAdmin!2026",
            ["__RequestVerificationToken"] = token
        });
        var change = await client.PostAsync("/Account/ChangePassword", form);
        Assert.Equal(HttpStatusCode.Redirect, change.StatusCode);

        var homeAfter = await client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, homeAfter.StatusCode);
    }

    [Fact]
    public async Task ProvisionInitialAdmin_PartialEnvironment_FailsLoudly()
    {
        Environment.SetEnvironmentVariable("INITIAL_ADMIN_USERNAME", "captain02");
        Environment.SetEnvironmentVariable("INITIAL_ADMIN_PASSWORD", null);
        Environment.SetEnvironmentVariable("INITIAL_ADMIN_EMAIL", null);
        try
        {
            using var scope = _factory.Services.CreateScope();
            var provisioning = scope.ServiceProvider.GetRequiredService<ShipCompany.Application.Services.IAccountProvisioningService>();
            await Assert.ThrowsAsync<InvalidOperationException>(() => provisioning.ProvisionInitialAdminAsync());
        }
        finally
        {
            Environment.SetEnvironmentVariable("INITIAL_ADMIN_USERNAME", null);
        }
    }

    [Fact]
    public async Task CreateAccount_PortAgent_RequiresPortAssignment()
    {
        using (var scope = _factory.Services.CreateScope())
        {
            var provisioning = scope.ServiceProvider.GetRequiredService<ShipCompany.Application.Services.IAccountProvisioningService>();
            await Assert.ThrowsAsync<InvalidOperationException>(() => provisioning.CreateAccountAsync("agent09x", "agent09x@example.com", "AgentPass!2026", Roles.PortAgent));
            await provisioning.CreateAccountAsync("agent09x", "agent09x@example.com", "AgentPass!2026", Roles.PortAgent, portId: 3);
        }

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            var agent = db.PortAgents.Single();
            Assert.Equal(3, agent.PortId);
        }
    }

    [Fact]
    public void SignUp_AdminAccessCode_MatchesConfiguredValue()
    {
        using var scope = _factory.Services.CreateScope();
        var configuration = scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();

        Assert.Equal("202510845", configuration["Signup:AdminAccessCode"]);
    }

    [Fact]
    public async Task SignUp_Page_ShowsCustomerAndAdminOptions()
    {
        var client = _factory.CreateClient();

        var html = await client.GetStringAsync("/Account/SignUp");

        Assert.Contains("Customer account", html);
        Assert.Contains("Admin account", html);
        Assert.Contains("AdminAccessCode", html);
        Assert.Contains("__RequestVerificationToken", html);
    }

    [Fact]
    public async Task SignUp_Customer_CreatesAccountAndCanSignIn()
    {
        _factory.ResetDatabase();
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await PostSignUpAsync(client, "client02", "client02@example.com", "ClientPass!2026", "customer", null);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            Assert.Contains(db.Users, u => u.UserName == "client02");
            Assert.Contains(db.Customers, c => c.UserId == db.Users.Single(u => u.UserName == "client02").UserId);
        }

        var login = await PostLoginAsync(client, "client02", "ClientPass!2026");
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
    }

    [Fact]
    public async Task SignUp_Admin_WithWrongAccessCode_IsRejected()
    {
        _factory.ResetDatabase();
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await PostSignUpAsync(client, "adminx01", "adminx01@example.com", "AdminPass!2026", "admin", "000000000");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("access code", html, StringComparison.OrdinalIgnoreCase);
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            Assert.DoesNotContain(db.Users, u => u.UserName == "adminx01");
        }
    }

    [Fact]
    public async Task SignUp_Admin_WithCorrectAccessCode_CreatesAdminAndCanSignIn()
    {
        _factory.ResetDatabase();
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await PostSignUpAsync(client, "adminx02", "adminx02@example.com", "AdminPass!2026", "admin", "202510845");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            var user = db.Users.Single(u => u.UserName == "adminx02");
            Assert.Contains(db.Admins, a => a.UserId == user.UserId);
        }

        var login = await PostLoginAsync(client, "adminx02", "AdminPass!2026");
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
    }

    private static async Task<HttpResponseMessage> PostSignUpAsync(HttpClient client, string userName, string email, string password, string accountType, string? adminCode)
    {
        var page = await client.GetStringAsync("/Account/SignUp");
        var match = Regex.Match(page, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success);
        var fields = new Dictionary<string, string>
        {
            ["UserName"] = userName,
            ["Email"] = email,
            ["Password"] = password,
            ["ConfirmPassword"] = password,
            ["AccountType"] = accountType,
            ["__RequestVerificationToken"] = match.Groups[1].Value
        };
        if (adminCode is not null)
        {
            fields["AdminAccessCode"] = adminCode;
        }

        return await client.PostAsync("/Account/SignUp", new FormUrlEncodedContent(fields));
    }
}
