using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Constants;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;
using ShipCompany.Infrastructure.Security;

namespace ShipCompany.Tests.Web;

public class CargoAndBillingTests : IClassFixture<AuthTests.AuthFactory>
{
    private readonly AuthTests.AuthFactory _factory;

    public CargoAndBillingTests(AuthTests.AuthFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    private async Task<(int CustomerId, int BookingId, int VoyageId)> SeedBookingWorldAsync(string suffix, decimal capacityTons = 100)
    {
        var user = await _factory.SeedUserAsync("cust-" + suffix, Roles.Customer);
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        if (!db.Customers.Any(c => c.UserId == user.UserId))
        {
            db.Customers.Add(new Customer { UserId = user.UserId, CompanyName = "Co-" + suffix });
            await db.SaveChangesAsync();
        }

        var type = new VesselType { Name = "T-" + suffix };
        db.VesselTypes.Add(type);
        var origin = new Port { Name = "O-" + suffix, City = "A", Country = "EG", Code = "O" + suffix };
        var destination = new Port { Name = "D-" + suffix, City = "P", Country = "GR", Code = "D" + suffix };
        db.Ports.AddRange(origin, destination);
        await db.SaveChangesAsync();
        var vessel = new Vessel { Name = "V-" + suffix, IMOCode = "IMO" + suffix, VesselTypeId = type.VesselTypeId, CapacityTons = capacityTons, CapacityVolumeM3 = capacityTons * 2, BuildYear = 2022, Status = "Active", HomePortId = origin.PortId };
        db.Vessels.Add(vessel);
        var route = new Route { Name = "R-" + suffix, OriginPortId = origin.PortId, DestinationPortId = destination.PortId, DistanceNauticalMiles = 50, EstimatedDurationHours = 10, IsActive = true };
        db.Routes.Add(route);
        await db.SaveChangesAsync();
        var voyage = new Voyage { VoyageCode = "VOY-" + suffix, RouteId = route.RouteId, VesselId = vessel.VesselId, DepartureDate = DateTime.UtcNow.AddDays(10), ArrivalDate = DateTime.UtcNow.AddDays(20), Status = "Scheduled" };
        db.Voyages.Add(voyage);
        await db.SaveChangesAsync();
        var booking = new Booking { BookingCode = "BK-" + suffix, CustomerId = user.UserId, VoyageId = voyage.VoyageId, BookingDate = DateTime.UtcNow, TotalWeightTons = 5, TotalVolumeM3 = 5, Status = "Confirmed" };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        return (user.UserId, booking.BookingId, voyage.VoyageId);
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

        var invoice = await service.CreateInvoiceAsync(bookingId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(14), 1500, "USD");

        Assert.StartsWith("INV-", invoice.InvoiceCode);
        Assert.Equal("Unpaid", invoice.Status);
        Assert.Equal(0m, invoice.PaidAmount);
    }

    [Fact]
    public async Task CreateInvoice_ForCancelledBooking_IsRejected()
    {
        var (_, bookingId, _) = await SeedBookingWorldAsync("B2");
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
            var booking = db.Bookings.First(b => b.BookingId == bookingId);
            booking.Status = "Cancelled";
            await db.SaveChangesAsync();
        }

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Billing().CreateInvoiceAsync(bookingId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(7), 100, "USD"));
        Assert.Equal("Invoices cannot be created for cancelled bookings.", error.Message);
    }

    [Fact]
    public async Task RecordPayment_SyncsInvoiceStatus()
    {
        var (_, bookingId, _) = await SeedBookingWorldAsync("B3");
        var billing = Billing();
        var invoice = await billing.CreateInvoiceAsync(bookingId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(14), 1000, "USD");

        await billing.RecordPaymentAsync(invoice.InvoiceId, DateTime.UtcNow.Date, 400, "BankTransfer", "TX-1");
        var partial = await billing.GetInvoiceRowAsync(invoice.InvoiceId);
        Assert.Equal("PartiallyPaid", partial!.Status);
        Assert.Equal(400, partial.PaidAmount);

        await billing.RecordPaymentAsync(invoice.InvoiceId, DateTime.UtcNow.Date, 600, "Cash", null);
        var full = await billing.GetInvoiceRowAsync(invoice.InvoiceId);
        Assert.Equal("FullyPaid", full!.Status);
        Assert.Equal(1000, full.PaidAmount);
    }

    [Fact]
    public async Task RecordPayment_ExceedingInvoiceTotal_IsRejected()
    {
        var (_, bookingId, _) = await SeedBookingWorldAsync("B4");
        var billing = Billing();
        var invoice = await billing.CreateInvoiceAsync(bookingId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(14), 500, "EGP");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            billing.RecordPaymentAsync(invoice.InvoiceId, DateTime.UtcNow.Date, 600, "Cash", null));
        Assert.Equal("Payment would exceed the invoice total.", error.Message);
    }

    [Fact]
    public async Task SaveShipment_ExceedingVoyageCapacity_IsRejected()
    {
        var (_, bookingId, voyageId) = await SeedBookingWorldAsync("B5", capacityTons: 10);
        var cargo = Cargo();

        await cargo.SaveShipmentAsync(new Shipment { ShipmentCode = "S-B5-1", BookingId = bookingId, VoyageId = voyageId, WeightTons = 6, VolumeM3 = 6, Status = "Pending" });

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            cargo.SaveShipmentAsync(new Shipment { ShipmentCode = "S-B5-2", BookingId = bookingId, VoyageId = voyageId, WeightTons = 6, VolumeM3 = 6, Status = "Pending" }));
        Assert.Equal("Shipment cargo weight would reach or exceed the vessel capacity for this voyage.", error.Message);
    }

    [Fact]
    public async Task SubmitClaim_GeneratesCodeAndRequiresReviewSequence()
    {
        var (_, bookingId, voyageId) = await SeedBookingWorldAsync("B6");
        var cargo = Cargo();
        await cargo.SaveShipmentAsync(new Shipment { ShipmentCode = "S-B6", BookingId = bookingId, VoyageId = voyageId, WeightTons = 2, VolumeM3 = 2, Status = "Pending" });
        var shipmentId = (await cargo.ListShipmentsAsync(null)).First(s => s.ShipmentCode == "S-B6").ShipmentId;

        await cargo.SubmitClaimAsync(new CargoClaim { ShipmentId = shipmentId, ClaimDate = DateTime.UtcNow.Date, ClaimAmount = 250, Description = "Damaged pallets" });
        var claim = (await cargo.ListClaimsAsync(null)).Single();
        Assert.StartsWith("CLM-", claim.ClaimCode);
        Assert.Equal("Submitted", claim.Status);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => cargo.DecideClaimAsync(claim.CargoClaimId, "Approve"));
        Assert.Equal("Only claims under review can be approved.", error.Message);

        await cargo.DecideClaimAsync(claim.CargoClaimId, "StartReview");
        await cargo.DecideClaimAsync(claim.CargoClaimId, "Approve");
        var approved = await cargo.GetClaimRowAsync(claim.CargoClaimId);
        Assert.Equal("Approved", approved!.Status);
        Assert.NotNull(approved.ResolutionDate);
    }
}
