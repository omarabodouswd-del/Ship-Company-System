using Microsoft.Extensions.DependencyInjection;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Tests.Web;

public class AdminAndReportTests : IClassFixture<AuthTests.AuthFactory>
{
    private readonly AuthTests.AuthFactory _factory;

    public AdminAndReportTests(AuthTests.AuthFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    private IUserAdminService UserAdmin() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IUserAdminService>();
    private IReportService Reports() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IReportService>();

    private async Task<(int VesselId, int VoyageId, int BookingId)> SeedRevenueWorldAsync(string suffix)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var customer = await _factory.SeedUserAsync("cust-" + suffix, "Customer");
        var customerRow = db.Customers.FirstOrDefault(c => c.UserId == customer.UserId);
        if (customerRow is null)
        {
            db.Customers.Add(new Customer { UserId = customer.UserId, CompanyName = "Co-" + suffix });
        }
        else
        {
            customerRow.CompanyName = "Co-" + suffix;
        }

        await db.SaveChangesAsync();

        var type = new VesselType { Name = "T-" + suffix };
        db.VesselTypes.Add(type);
        var port = new Port { Name = "Port-" + suffix, City = "C", Country = "EG", Code = "PT" + suffix };
        db.Ports.Add(port);
        await db.SaveChangesAsync();
        var vessel = new Vessel { Name = "V-" + suffix, IMOCode = "IMO" + suffix, VesselTypeId = type.VesselTypeId, CapacityTons = 50, CapacityVolumeM3 = 100, BuildYear = 2022, Status = "Active", HomePortId = port.PortId };
        db.Vessels.Add(vessel);
        var route = new Route { Name = "Route-" + suffix, OriginPortId = port.PortId, DestinationPortId = port.PortId, DistanceNauticalMiles = 20, EstimatedDurationHours = 8, IsActive = true };
        db.Routes.Add(route);
        await db.SaveChangesAsync();
        var voyage = new Voyage { VoyageCode = "VOY-" + suffix, RouteId = route.RouteId, VesselId = vessel.VesselId, DepartureDate = DateTime.UtcNow.AddDays(-5), ArrivalDate = DateTime.UtcNow.AddDays(5), Status = "InTransit" };
        db.Voyages.Add(voyage);
        await db.SaveChangesAsync();
        var booking = new Booking { BookingCode = "BK-" + suffix, CustomerId = customer.UserId, VoyageId = voyage.VoyageId, BookingDate = DateTime.UtcNow.AddDays(-10), TotalWeightTons = 10, TotalVolumeM3 = 10, Status = "Confirmed" };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        return (vessel.VesselId, voyage.VoyageId, booking.BookingId);
    }

    [Fact]
    public async Task ResetPassword_ReusingCurrent_IsRejected()
    {
        var admin = UserAdmin();
        var userId = await admin.CreateUserAsync("reset-user", "reset@example.com", "OriginalPass!23", "Reset User", "Customer", null);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            admin.ResetPasswordAsync(userId, "OriginalPass!23"));
        Assert.Equal("The new password must be different from the current one.", error.Message);

        await admin.ResetPasswordAsync(userId, "BrandNewPass!45");
        var row = await admin.GetUserRowAsync(userId);
        Assert.True(row!.MustChangePassword);
    }

    [Fact]
    public async Task CreateUser_DuplicateUserName_IsRejected()
    {
        var admin = UserAdmin();
        await admin.CreateUserAsync("dup-user", "dup1@example.com", "SomePass!1234", "Dup User", "Customer", null);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            admin.CreateUserAsync("dup-user", "dup2@example.com", "SomePass!1234", "Dup User", "Customer", null));
        Assert.Equal("That user name or email is already registered.", error.Message);
    }

    [Fact]
    public async Task DeactivateUser_FlagsInactive()
    {
        var admin = UserAdmin();
        var userId = await admin.CreateUserAsync("off-user", "off@example.com", "SomePass!1234", "Off User", "CrewManager", null);

        await admin.SetActiveAsync(userId, false);
        var row = await admin.GetUserRowAsync(userId);
        Assert.False(row!.IsActive);
        Assert.Equal("CrewManager", row.Role);
    }

    [Fact]
    public async Task VoyageUtilizationReport_ComputesPercent()
    {
        var (_, voyageId, bookingId) = await SeedRevenueWorldAsync("U1");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            db.Shipments.Add(new Shipment { ShipmentCode = "S-U1", BookingId = bookingId, VoyageId = voyageId, WeightTons = 20, VolumeM3 = 20, Status = "InTransit" });
            await db.SaveChangesAsync();
        }

        var rows = await Reports().VoyageUtilizationAsync(null);
        var row = rows.Single(r => r.VoyageCode == "VOY-U1");
        Assert.Equal(20m, row.LoadTons);
        Assert.Equal(40.00m, row.UtilizationPercent);
    }

    [Fact]
    public async Task OverdueInvoicesReport_FlagsPastDueOutstanding()
    {
        var (_, _, bookingId) = await SeedRevenueWorldAsync("O1");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            db.Invoices.Add(new Invoice
            {
                InvoiceCode = "INV-O1",
                BookingId = bookingId,
                IssueDate = DateTime.UtcNow.Date.AddDays(-30),
                DueDate = DateTime.UtcNow.Date.AddDays(-10),
                TotalAmount = 1000,
                PaidAmount = 250,
                Currency = "USD",
                Status = "PartiallyPaid",
            });
            await db.SaveChangesAsync();
        }

        var rows = await Reports().OverdueInvoicesAsync(DateTime.UtcNow.Date);
        var row = rows.Single(r => r.InvoiceCode == "INV-O1");
        Assert.Equal(750m, row.OutstandingAmount);
        Assert.Equal("Co-O1", row.CompanyName);
    }

    [Fact]
    public async Task IncidentSummaryReport_GroupsByPortSeverity()
    {
        var (vesselId, _, _) = await SeedRevenueWorldAsync("S1");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            db.Incidents.Add(new Incident { IncidentCode = "INC-S1-1", VesselId = vesselId, IncidentDate = DateTime.UtcNow, IncidentType = "Fire", Severity = "High", Description = "Small fire", IsResolved = true });
            db.Incidents.Add(new Incident { IncidentCode = "INC-S1-2", VesselId = vesselId, IncidentDate = DateTime.UtcNow, IncidentType = "Fire", Severity = "High", Description = "Another fire", IsResolved = false });
            await db.SaveChangesAsync();
        }

        var rows = await Reports().IncidentSummaryAsync(null);
        var row = rows.Single(r => r.HomePort == "Port-S1" && r.IncidentType == "Fire");
        Assert.Equal(2, row.IncidentCount);
        Assert.Equal(1, row.ResolvedCount);
    }
}
