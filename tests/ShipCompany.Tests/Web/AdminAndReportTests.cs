using Microsoft.EntityFrameworkCore;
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
        var admin = await _factory.SeedUserAsync("rep-admin-" + suffix.ToLowerInvariant(), "Admin");
        if (!db.Admins.Any(a => a.UserId == admin.UserId))
        {
            db.Admins.Add(new Admin { UserId = admin.UserId });
        }

        var custUser = await _factory.SeedUserAsync("cust-" + suffix.ToLowerInvariant(), "Customer");
        if (!db.Customers.Any(c => c.UserId == custUser.UserId))
        {
            db.Customers.Add(new Customer { UserId = custUser.UserId, CompanyName = "Co-" + suffix });
        }

        await db.SaveChangesAsync();
        var type = new VesselType { Name = "T-" + suffix };
        db.VesselTypes.Add(type);
        var origin = new Port { Name = "Port-" + suffix, City = "A", Country = "EG", Latitude = 31.2m, Longitude = 29.9m };
        var destination = new Port { Name = "PD-" + suffix, City = "P", Country = "GR", Latitude = 37.9m, Longitude = 23.6m };
        db.Ports.AddRange(origin, destination);
        await db.SaveChangesAsync();
        var vessel = new Vessel { Name = "V-" + suffix, IMOCode = "IMO" + suffix, VesselTypeId = type.VesselTypeId, CapacityTons = 50, CapacityVolumeM3 = 100, BuildYear = 2020, Status = "Active", RegisteredByAdminID = admin.UserId };
        db.Vessels.Add(vessel);
        var route = new Route { Name = "R-" + suffix, OriginPortId = origin.PortId, DestinationPortId = destination.PortId, DistanceNauticalMiles = 200, DefinedByAdminID = admin.UserId };
        db.Routes.Add(route);
        await db.SaveChangesAsync();
        var voyage = new Voyage { RouteId = route.RouteId, VesselId = vessel.VesselId, ScheduledByAdminID = admin.UserId, DepartureDate = DateTime.UtcNow.Date.AddDays(10), ArrivalDate = DateTime.UtcNow.Date.AddDays(20), Status = "Scheduled" };
        db.Voyages.Add(voyage);
        await db.SaveChangesAsync();
        var booking = new Booking { CustomerId = custUser.UserId, VoyageId = voyage.VoyageId, BookingDate = DateTime.UtcNow.Date, CutoffDate = DateTime.UtcNow.Date.AddDays(5), Status = "Confirmed" };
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
        Assert.NotNull(row);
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
            db.Shipments.Add(new Shipment { BookingId = bookingId, CargoType = "Grain", Weight = 20, Volume = 20, ContainerCount = 1, Status = "In Transit" });
            await db.SaveChangesAsync();
        }

        var rows = await Reports().VoyageUtilizationAsync(null);
        var row = rows.Single(r => r.VoyageId == voyageId);
        Assert.Equal(20m, row.BookedWeight);
        Assert.Equal(40.00m, row.WeightUtilPct);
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
                BookingId = bookingId,
                IssueDate = DateTime.UtcNow.Date.AddDays(-30),
                DueDate = DateTime.UtcNow.Date.AddDays(-10),
                Amount = 1000,
                PaymentStatus = "Partial",
            });
            await db.SaveChangesAsync();
        }

        var rows = await Reports().OverdueInvoicesAsync(DateTime.UtcNow.Date);
        var row = rows.Single(r => r.Amount == 1000m);
        Assert.Equal("cust-o1", row.CustomerName);
        Assert.Equal("Partial", row.PaymentStatus);
    }

    [Fact]
    public async Task IncidentSummaryReport_GroupsByPortSeverity()
    {
        var (_, _, _) = await SeedRevenueWorldAsync("S1");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            var port = db.Ports.First(p => p.Name == "Port-S1");
            var agent = await _factory.SeedUserAsync("inc-agent-s1", "Agent");
            if (!db.PortAgents.Any(a => a.UserId == agent.UserId))
            {
                db.PortAgents.Add(new PortAgent { UserId = agent.UserId, JobTitle = "Agent", ShiftType = "Day", StartDate = DateTime.UtcNow.Date.AddYears(-1) });
                await db.SaveChangesAsync();
            }

            db.PortIncidents.Add(new PortIncident { PortId = port.PortId, ReportedByAgentID = agent.UserId, IncidentDate = DateTime.UtcNow.Date, IncidentType = "Fire", Severity = "High", Description = "Small fire" });
            db.PortIncidents.Add(new PortIncident { PortId = port.PortId, ReportedByAgentID = agent.UserId, IncidentDate = DateTime.UtcNow.Date, IncidentType = "Fire", Severity = "High", Description = "Another fire" });
            await db.SaveChangesAsync();
        }

        var rows = await Reports().IncidentSummaryAsync(null);
        var matching = rows.Where(r => r.PortName == "Port-S1" && r.IncidentType == "Fire").ToList();
        Assert.Equal(2, matching.Count);
        Assert.All(matching, r => Assert.Equal("High", r.Severity));
    }

    [Fact]
    public async Task ClaimSummaryReport_GroupsByStatus()
    {
        var (customerId, bookingId, _) = await SeedRevenueWorldAsync("CS1");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            var shipment = new Shipment { BookingId = bookingId, CargoType = "Machinery", Weight = 1, Volume = 1, ContainerCount = 1, Status = "Delivered" };
            db.Shipments.Add(shipment);
            await db.SaveChangesAsync();
            db.CargoClaims.Add(new CargoClaim { CustomerId = customerId, ShipmentId = shipment.ShipmentId, ClaimType = "Damage", ClaimDate = DateTime.UtcNow.Date, Description = "Damage", Status = "Resolved", Resolution = "Paid", ResolvedOn = DateTime.UtcNow.Date });
            db.CargoClaims.Add(new CargoClaim { CustomerId = customerId, ShipmentId = shipment.ShipmentId, ClaimType = "Delay", ClaimDate = DateTime.UtcNow.Date, Description = "Delay", Status = "Open" });
            await db.SaveChangesAsync();
        }

        var rows = await Reports().ClaimSummaryAsync();
        var resolved = rows.Single(r => r.Status == "Resolved");
        Assert.Equal(1, resolved.ClaimCount);
        var open = rows.Single(r => r.Status == "Open");
        Assert.Equal(1, open.ClaimCount);
    }

    [Fact]
    public async Task ExpiringCertificatesReport_FlagsWithinWindow()
    {
        var (vesselId, _, _) = await SeedRevenueWorldAsync("EC1");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            db.VesselCertificates.Add(new VesselCertificate { VesselId = vesselId, CertificateType = "Safety", Insurer = "Class", IssueDate = DateTime.UtcNow.Date.AddYears(-1), ExpiryDate = DateTime.UtcNow.Date.AddDays(10) });
            db.VesselCertificates.Add(new VesselCertificate { VesselId = vesselId, CertificateType = "Load Line", Insurer = "Class", IssueDate = DateTime.UtcNow.Date.AddYears(-1), ExpiryDate = DateTime.UtcNow.Date.AddYears(2) });
            await db.SaveChangesAsync();
        }

        var rows = await Reports().ExpiringCertificatesAsync(30);
        Assert.Single(rows);
        Assert.Equal("Safety", rows[0].CertificateName);
        Assert.Equal(10, rows[0].DaysToExpiry);
    }

    [Fact]
    public async Task CrewAvailabilityReport_MarksAssignedCrew()
    {
        var (_, voyageId, _) = await SeedRevenueWorldAsync("CA1");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            var manager = await _factory.SeedUserAsync("ca-mgr", "CrewManager");
            if (!db.CrewManagers.Any(m => m.UserId == manager.UserId))
            {
                db.CrewManagers.Add(new CrewManager { UserId = manager.UserId, Department = "Deck", OfficeLocation = "Alexandria" });
                await db.SaveChangesAsync();
            }

            var crew = new CrewMember { FullName = "Free Officer", Position = "Officer", Salary = 5000, HireDate = DateTime.UtcNow.Date, Status = "Active", RegisteredByManagerID = manager.UserId };
            var busy = new CrewMember { FullName = "Busy Officer", Position = "Officer", Salary = 5000, HireDate = DateTime.UtcNow.Date, Status = "Active", RegisteredByManagerID = manager.UserId };
            db.CrewMembers.AddRange(crew, busy);
            await db.SaveChangesAsync();
            db.CrewAssignments.Add(new CrewAssignment { VoyageId = voyageId, CrewMemberId = busy.CrewMemberId, Role = "Officer", AssignedOn = DateTime.UtcNow.Date, HoursWorked = 40 });
            await db.SaveChangesAsync();
        }

        var rows = await Reports().CrewAvailabilityAsync(DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddMonths(3));
        Assert.Equal(0, rows.Single(r => r.FullName == "Free Officer").AssignedVoyages);
        Assert.Equal(1, rows.Single(r => r.FullName == "Busy Officer").AssignedVoyages);
    }
}
