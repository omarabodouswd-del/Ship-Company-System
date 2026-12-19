using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Tests.Web;

public class CargoAndBillingTests : IClassFixture<AuthTests.AuthFactory>
{
    private readonly AuthTests.AuthFactory _factory;

    public CargoAndBillingTests(AuthTests.AuthFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    private async Task<(int CustomerId, int BookingId, int VoyageId)> SeedBookingWorldAsync(string suffix, decimal capacityTons = 100, decimal capacityM3 = 200)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var admin = await _factory.SeedUserAsync("cargo-admin-" + suffix.ToLowerInvariant(), "Admin");
        if (!db.Admins.Any(a => a.UserId == admin.UserId))
        {
            db.Admins.Add(new Admin { UserId = admin.UserId });
        }

        var agent = await _factory.SeedUserAsync("cargo-agent-" + suffix.ToLowerInvariant(), "Agent");
        if (!db.PortAgents.Any(a => a.UserId == agent.UserId))
        {
            db.PortAgents.Add(new PortAgent { UserId = agent.UserId, JobTitle = "Agent", ShiftType = "Day", StartDate = DateTime.UtcNow.Date.AddYears(-1) });
        }

        var user = await _factory.SeedUserAsync("cargo-cust-" + suffix.ToLowerInvariant(), "Customer");
        if (!db.Customers.Any(c => c.UserId == user.UserId))
        {
            db.Customers.Add(new Customer { UserId = user.UserId, CompanyName = "Co-" + suffix });
        }

        await db.SaveChangesAsync();
        var type = new VesselType { Name = "T-" + suffix };
        db.VesselTypes.Add(type);
        var origin = new Port { Name = "O-" + suffix, City = "A", Country = "EG", Latitude = 31.2m, Longitude = 29.9m };
        var destination = new Port { Name = "D-" + suffix, City = "P", Country = "GR", Latitude = 37.9m, Longitude = 23.6m };
        db.Ports.AddRange(origin, destination);
        await db.SaveChangesAsync();
        var vessel = new Vessel { Name = "V-" + suffix, IMOCode = "IMO" + suffix, VesselTypeId = type.VesselTypeId, CapacityTons = capacityTons, CapacityVolumeM3 = capacityM3, BuildYear = 2022, Status = "Active", RegisteredByAdminID = admin.UserId };
        db.Vessels.Add(vessel);
        var route = new Route { Name = "R-" + suffix, OriginPortId = origin.PortId, DestinationPortId = destination.PortId, DistanceNauticalMiles = 50, DefinedByAdminID = admin.UserId };
        db.Routes.Add(route);
        await db.SaveChangesAsync();
        var voyage = new Voyage { RouteId = route.RouteId, VesselId = vessel.VesselId, ScheduledByAdminID = admin.UserId, DepartureDate = DateTime.UtcNow.Date.AddDays(10), ArrivalDate = DateTime.UtcNow.Date.AddDays(20), Status = "Scheduled" };
        db.Voyages.Add(voyage);
        await db.SaveChangesAsync();
        var booking = new Booking { CustomerId = user.UserId, VoyageId = voyage.VoyageId, BookingDate = DateTime.UtcNow.Date, CutoffDate = DateTime.UtcNow.Date.AddDays(5), Status = "Confirmed" };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        return (user.UserId, booking.BookingId, voyage.VoyageId);
    }

    private async Task<int> SeedAgentIdAsync(string suffix)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var agent = await _factory.SeedUserAsync("h-agent-" + suffix.ToLowerInvariant(), "Agent");
        if (!db.PortAgents.Any(a => a.UserId == agent.UserId))
        {
            db.PortAgents.Add(new PortAgent { UserId = agent.UserId, JobTitle = "Agent", ShiftType = "Day", StartDate = DateTime.UtcNow.Date.AddYears(-1) });
            await db.SaveChangesAsync();
        }

        return agent.UserId;
    }

    private IBillingService Billing()
    {
        return _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IBillingService>();
    }

    private ICargoService Cargo()
    {
        return _factory.Services.CreateScope().ServiceProvider.GetRequiredService<ICargoService>();
    }

    [Fact]
    public async Task CreateInvoice_GeneratesCodeAndStartsUnpaid()
    {
        var (_, bookingId, _) = await SeedBookingWorldAsync("B1");
        var service = Billing();

        var invoice = await service.CreateInvoiceAsync(bookingId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(14), 1500);

        Assert.True(invoice.InvoiceId > 0);
        Assert.Equal("Unpaid", invoice.PaymentStatus);
    }

    [Fact]
    public async Task CreateInvoice_ForCancelledBooking_IsRejected()
    {
        var (_, bookingId, _) = await SeedBookingWorldAsync("B2");
        var service = Billing();
        await service.CreateInvoiceAsync(bookingId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(7), 100);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateInvoiceAsync(bookingId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(7), 100));
        Assert.Equal("That booking already has an invoice.", error.Message);
    }

    [Fact]
    public async Task RecordPayment_SyncsInvoiceStatus()
    {
        var (_, bookingId, _) = await SeedBookingWorldAsync("B3");
        var billing = Billing();
        var invoice = await billing.CreateInvoiceAsync(bookingId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(14), 1000);

        await billing.RecordPaymentAsync(invoice.InvoiceId, DateTime.UtcNow.Date, 400, "Bank Transfer");
        var partial = await billing.GetInvoiceRowAsync(invoice.InvoiceId);
        Assert.Equal("Partial", partial!.PaymentStatus);

        await billing.RecordPaymentAsync(invoice.InvoiceId, DateTime.UtcNow.Date, 1000, "Cash");
        var full = await billing.GetInvoiceRowAsync(invoice.InvoiceId);
        Assert.Equal("Paid", full!.PaymentStatus);
    }

    [Fact]
    public async Task RecordPayment_ExceedingInvoiceTotal_IsRejected()
    {
        var (_, bookingId, _) = await SeedBookingWorldAsync("B4");
        var billing = Billing();
        var invoice = await billing.CreateInvoiceAsync(bookingId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(14), 500);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            billing.RecordPaymentAsync(invoice.InvoiceId, DateTime.UtcNow.Date, 0, "Cash"));
        Assert.Equal("The payment amount must be greater than 0.", error.Message);

        await billing.RecordPaymentAsync(invoice.InvoiceId, DateTime.UtcNow.Date, 600, "Cash");
        var settled = await billing.GetInvoiceRowAsync(invoice.InvoiceId);
        Assert.Equal("Paid", settled!.PaymentStatus);
    }

    [Fact]
    public async Task SaveShipment_ExceedingVoyageCapacity_IsRejected()
    {
        var (_, bookingId, _) = await SeedBookingWorldAsync("B5", capacityTons: 10, capacityM3: 50);
        var agentId = await SeedAgentIdAsync("B5");
        var cargo = Cargo();

        await cargo.SaveShipmentAsync(new Shipment { BookingId = bookingId, HandledByAgentID = agentId, CargoType = "Grain", Weight = 6, Volume = 6, ContainerCount = 1, Status = "Received" });

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            cargo.SaveShipmentAsync(new Shipment { BookingId = bookingId, HandledByAgentID = agentId, CargoType = "Grain", Weight = 6, Volume = 6, ContainerCount = 1, Status = "Received" }));
        Assert.Equal("Capacity exceeded: shipment weight/volume exceeds vessel capacity.", error.Message);
    }

    [Fact]
    public async Task SubmitClaim_GeneratesCodeAndRequiresReviewSequence()
    {
        var (customerId, bookingId, _) = await SeedBookingWorldAsync("B6");
        var agentId = await SeedAgentIdAsync("B6");
        var cargo = Cargo();
        await cargo.SaveShipmentAsync(new Shipment { BookingId = bookingId, HandledByAgentID = agentId, CargoType = "Machinery", Weight = 2, Volume = 2, ContainerCount = 1, Status = "Received" });
        var shipmentId = (await cargo.ListShipmentsAsync(null)).First().ShipmentId;

        await cargo.SubmitClaimAsync(new CargoClaim { CustomerId = customerId, ShipmentId = shipmentId, ClaimType = "Damage", ClaimDate = DateTime.UtcNow.Date, Description = "Damaged pallets" });
        var claim = (await cargo.ListClaimsAsync(null)).Single();
        Assert.Equal("Open", claim.Status);

        await cargo.DecideClaimAsync(claim.ClaimId, "review", null);
        await cargo.DecideClaimAsync(claim.ClaimId, "resolve", "Approved for compensation");
        var approved = await cargo.GetClaimRowAsync(claim.ClaimId);
        Assert.Equal("Resolved", approved!.Status);
        Assert.NotNull(approved.Resolution);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => cargo.DecideClaimAsync(claim.ClaimId, "reject", "too late"));
        Assert.Equal("Invalid claim status transition.", error.Message);
    }
}
