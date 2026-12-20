using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Contracts;
using ShipCompany.Infrastructure.Data;
using ShipCompany.Infrastructure.Services;
using ShipCompany.Web;
using ShipCompany.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);
var isDevelopment = string.Equals(builder.Environment.EnvironmentName, "Development", StringComparison.OrdinalIgnoreCase);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString)) throw new InvalidOperationException("Configure ConnectionStrings__DefaultConnection before starting the web application.");

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.ModelBinderProviders.Insert(0, new FlexibleDecimalModelBinderProvider());
    options.ModelBinderProviders.Insert(0, new FlexibleDateTimeModelBinderProvider());
})
    .AddViewLocalization()
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(SharedResource)));
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[] { new System.Globalization.CultureInfo("en"), new System.Globalization.CultureInfo("ar") };
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.RequestCultureProviders.Clear();
    options.RequestCultureProviders.Add(new CookieRequestCultureProvider());
});
builder.Services.AddDbContext<ShipCompanyDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IInitialAdminProvisioner>(serviceProvider => new InitialAdminProvisioner(
    serviceProvider.GetRequiredService<ShipCompanyDbContext>(),
    builder.Configuration,
    isDevelopment));
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IPortAgentService, PortAgentService>();
builder.Services.AddScoped<ICrewManagerService, CrewManagerService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "ShipCompany.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
});
builder.Services.AddAuthorization();
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    options.ForwardLimit = 1;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();
app.UseForwardedHeaders();
app.UseRequestLocalization();
app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        if (context.Response.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) == true)
        {
            context.Response.ContentType = "text/html; charset=utf-8";
        }

        return Task.CompletedTask;
    });
    await next();
});
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseMiddleware<ForcePasswordChangeMiddleware>();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Dashboard}/{action=Index}/{id?}");

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
    bool canConnect;
    try
    {
        canConnect = await db.Database.CanConnectAsync();
    }
    catch (Exception exception)
    {
        app.Logger.LogCritical(exception, "The configured SQL Server connection could not be verified.");
        throw new InvalidOperationException("Application startup aborted: SQL Server is unavailable. Check ConnectionStrings__DefaultConnection and verify that the database server is running.", exception);
    }

    if (!canConnect)
    {
        throw new InvalidOperationException("Application startup aborted: SQL Server is unavailable. Check ConnectionStrings__DefaultConnection and verify that the database server is running.");
    }

    try
    {
        await scope.ServiceProvider.GetRequiredService<IInitialAdminProvisioner>().EnsureExistsAsync();
    }
    catch (InvalidOperationException)
    {
        throw;
    }
    catch (Exception exception)
    {
        app.Logger.LogCritical(exception, "SQL Server is reachable, but schema verification or initial administrator provisioning failed.");
        throw new InvalidOperationException("Application startup aborted: SQL Server is reachable, but the documented schema or initial administrator could not be initialized. Apply database/01_schema.sql and configure the initial administrator environment variables.", exception);
    }
}

app.Run();
