using Microsoft.EntityFrameworkCore;
using ShipCompany.Infrastructure.Persistence;
using ShipCompany.Infrastructure.Services;
using Xunit;

namespace ShipCompany.Tests.Web;

public class DemoModeTests
{
    private static ShipCompanyDbContext NewDemoDb()
    {
        var options = new DbContextOptionsBuilder<ShipCompanyDbContext>()
            .UseInMemoryDatabase("DemoSeedTest-" + Guid.NewGuid())
            .Options;
        return new ShipCompanyDbContext(options);
    }

    [Fact]
    public void DemoSeed_Populates_Every_Screen_With_Bookable_Voyages()
    {
        using var db = NewDemoDb();
        DemoDataSeeder.Seed(db);

        Assert.True(db.Ports.Count() >= 5);
        Assert.True(db.Vessels.Count() >= 3);
        Assert.True(db.Routes.Count() >= 3);
        Assert.True(db.Admins.Count() >= 1);
        Assert.True(db.Customers.Count() >= 1);
        Assert.True(db.CrewManagers.Count() >= 1);
        Assert.True(db.PortAgents.Count() >= 1);
        var bookable = db.Voyages.Count(v => v.Status == "Scheduled" || v.Status == "Loading");
        Assert.True(bookable >= 2, "Demo data must offer bookable voyages.");
        Assert.True(db.Invoices.Count() >= 2);
        Assert.True(db.CrewMembers.Count() >= 3);
        Assert.True(db.MaintenanceRecords.Count() >= 2);
        Assert.True(db.PortIncidents.Count() >= 1);
        Assert.True(db.CrewAssignments.Count() >= 2);
    }

    [Fact]
    public async Task DemoData_Supports_The_Booking_Flow()
    {
        await using var db = NewDemoDb();
        DemoDataSeeder.Seed(db);
        var service = new BookingService(db);
        var voyage = db.Voyages.First(v => v.Status == "Scheduled");
        var customer = db.Customers.First();

        var booking = await service.RegisterBookingAsync(customer.UserId, voyage.VoyageId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));

        Assert.NotNull(booking);
        Assert.Equal(voyage.VoyageId, booking.VoyageId);
        var list = await service.ListBookingsAsync(customer.UserId);
        Assert.Contains(list, b => b.VoyageId == voyage.VoyageId);
    }

    [Fact]
    public async Task DemoData_Supports_Reports()
    {
        await using var db = NewDemoDb();
        DemoDataSeeder.Seed(db);
        var reports = new ReportService(db);

        var utilization = await reports.VoyageUtilizationAsync(DateTime.UtcNow.Date.AddMonths(-1));
        var overdue = await reports.OverdueInvoicesAsync(DateTime.UtcNow.Date);
        var claims = await reports.ClaimSummaryAsync();
        var crew = await reports.CrewAvailabilityAsync(DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddMonths(3));

        Assert.NotNull(utilization);
        Assert.NotNull(overdue);
        Assert.NotNull(claims);
        Assert.NotNull(crew);
    }
}
