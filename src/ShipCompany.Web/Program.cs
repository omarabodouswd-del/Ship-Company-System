using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShipCompany.Domain.Constants;
using ShipCompany.Infrastructure.DependencyInjection;
using ShipCompany.Infrastructure.Persistence;
using ShipCompany.Web.Infrastructure;
using ShipCompany.Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.Filters.Add(new ShipCompany.Web.Filters.MustChangePasswordFilter());
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "ShipCompany.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

builder.Services.AddAuthorization(options =>
{
    options.DefaultPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole(Roles.Admin));

    options.AddPolicy("StaffAccess", policy =>
        policy.RequireRole(Roles.Admin, Roles.PortAgent, Roles.CrewManager));

    options.AddPolicy("CustomerAccess", policy =>
        policy.RequireRole(Roles.Customer));
});

builder.Services.AddInfrastructure(builder.Configuration);
DatabaseBootstrapper.TryEnableDemoFallback(builder.Services, builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ShipCompany.Application.Services.IAuthenticationService, ShipCompany.Infrastructure.Security.AuthenticationService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IAccountProvisioningService, ShipCompany.Infrastructure.Security.AccountProvisioningService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IBookingService, ShipCompany.Infrastructure.Services.BookingService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IFleetService, ShipCompany.Infrastructure.Services.FleetService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IRouteService, ShipCompany.Infrastructure.Services.RouteService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IVoyageService, ShipCompany.Infrastructure.Services.VoyageService>();
builder.Services.AddScoped<ShipCompany.Application.Services.ICargoService, ShipCompany.Infrastructure.Services.CargoService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IBillingService, ShipCompany.Infrastructure.Services.BillingService>();
builder.Services.AddScoped<ShipCompany.Application.Services.ICrewService, ShipCompany.Infrastructure.Services.CrewService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IMaintenanceService, ShipCompany.Infrastructure.Services.MaintenanceService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IIncidentService, ShipCompany.Infrastructure.Services.IncidentService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IReportService, ShipCompany.Infrastructure.Services.ReportService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IUserAdminService, ShipCompany.Infrastructure.Security.UserAdminService>();
builder.Services.AddScoped<ShipCompany.Application.Services.IWorkHourService, ShipCompany.Infrastructure.Services.WorkHourService>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

ShipCompany.Web.Infrastructure.DatabaseBootstrapper.ResolveAndProvision(app.Configuration, app.Environment, app.Logger);
if (DatabaseBootstrapper.DemoMode)
{
    using (var scope = app.Services.CreateScope())
    {
        DemoDataSeeder.Seed(scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>());
    }
}

using (var scope = app.Services.CreateScope())
{
    try
    {
        await scope.ServiceProvider.GetRequiredService<ShipCompany.Application.Services.IAccountProvisioningService>().ProvisionInitialAdminAsync();
    }
    catch (System.Data.Common.DbException ex)
    {
        app.Logger.LogError(ex, "Initial admin provisioning could not reach the database.");
    }
}

app.UseExceptionHandler();
app.UseStatusCodePagesWithReExecute("/Home/Error");
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

public partial class Program
{
}
