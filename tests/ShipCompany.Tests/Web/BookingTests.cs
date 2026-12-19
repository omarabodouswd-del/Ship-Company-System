using System.Net;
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

public class BookingTests : IClassFixture<AuthTests.AuthFactory>
{
    private readonly AuthTests.AuthFactory _factory;

    public BookingTests(AuthTests.AuthFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    private async Task<int> SeedCustomerAsync(string userName)
    {
        var user = await _factory.SeedUserAsync(userName, Roles.Customer);
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        if (!db.Customers.Any(c => c.UserId == user.UserId))
        {
            db.Customers.Add(new Customer { UserId = user.UserId, CompanyName = userName });
            await db.SaveChangesAsync();
        }

        return user.UserId;
    }

    private async Task<int> SeedVoyageAsync(decimal capacityTons = 100, decimal capacityM3 = 200, string status = "Scheduled")
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var vesselType = new VesselType { Name = "Type-" + Guid.NewGuid().ToString("N")[..8] };
        db.VesselTypes.Add(vesselType);
        var origin = new Port { Name = "Origin-" + Guid.NewGuid().ToString("N")[..8], City = "Alexandria", Country = "Egypt", Code = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant() };
        var destination = new Port { Name = "Destination-" + Guid.NewGuid().ToString("N")[..8], City = "Piraeus", Country = "Greece", Code = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant() };
        db.Ports.AddRange(origin, destination);
        await db.SaveChangesAsync();
        var vessel = new Vessel
        {
            Name = "Vessel-" + Guid.NewGuid().ToString("N")[..8],
            IMOCode = "IMO" + Guid.NewGuid().ToString("N")[..7].ToUpperInvariant(),
            VesselTypeId = vesselType.VesselTypeId,
            CapacityTons = capacityTons,
            CapacityVolumeM3 = capacityM3,
            BuildYear = 2020,
            Status = "Active",
            HomePortId = origin.PortId
        };
        db.Vessels.Add(vessel);
        var route = new Route
        {
            Name = "Route-" + Guid.NewGuid().ToString("N")[..8],
            OriginPortId = origin.PortId,
            DestinationPortId = destination.PortId,
            DistanceNauticalMiles = 320,
            EstimatedDurationHours = 40,
            IsActive = true
        };
        db.Routes.Add(route);
        await db.SaveChangesAsync();
        var voyage = new Voyage
        {
            VoyageCode = "VOY-" + Guid.NewGuid().ToString("N")[..8].ToUpperInvariant(),
            RouteId = route.RouteId,
            VesselId = vessel.VesselId,
            DepartureDate = DateTime.UtcNow.AddDays(7),
            ArrivalDate = DateTime.UtcNow.AddDays(14),
            Status = status
        };
        db.Voyages.Add(voyage);
        await db.SaveChangesAsync();
        return voyage.VoyageId;
    }

    private IBookingService CreateBookingService()
    {
        var scope = _factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<IBookingService>();
    }

    [Fact]
    public async Task RegisterBooking_PersistsPendingBookingWithCode()
    {
        var customerId = await SeedCustomerAsync("booker01");
        var voyageId = await SeedVoyageAsync();
        var service = CreateBookingService();

        var booking = await service.RegisterBookingAsync(customerId, voyageId, 5, 8, "palletized grain");

        Assert.StartsWith("BK-", booking.BookingCode);
        Assert.Equal("Pending", booking.Status);
        var row = await service.GetBookingRowAsync(booking.BookingId);
        Assert.NotNull(row);
        Assert.Equal("booker01", row.CustomerName);
        Assert.Equal(5, row.TotalWeightTons);
    }

    [Fact]
    public async Task RegisterBooking_ExceedingVesselCapacity_IsRejected()
    {
        var customerId = await SeedCustomerAsync("booker02");
        var voyageId = await SeedVoyageAsync(capacityTons: 10, capacityM3: 50);
        var service = CreateBookingService();

        await service.RegisterBookingAsync(customerId, voyageId, 6, 10, null);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegisterBookingAsync(customerId, voyageId, 6, 10, null));
        Assert.Equal("Booking weight would exceed the vessel capacity for this voyage.", error.Message);

        var bookings = await service.ListBookingsAsync(customerId);
        Assert.Single(bookings);
    }

    [Fact]
    public async Task RegisterBooking_OnNonBookableVoyageStatus_IsRejected()
    {
        var customerId = await SeedCustomerAsync("booker03");
        var voyageId = await SeedVoyageAsync(status: "InTransit");
        var service = CreateBookingService();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegisterBookingAsync(customerId, voyageId, 5, 5, null));
        Assert.Equal("Bookings are only accepted for scheduled or loading voyages.", error.Message);
    }

    [Fact]
    public async Task RegisterBooking_WithNonPositiveCargo_IsRejected()
    {
        var customerId = await SeedCustomerAsync("booker04");
        var voyageId = await SeedVoyageAsync();
        var service = CreateBookingService();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegisterBookingAsync(customerId, voyageId, 0, 5, null));
        Assert.Equal("Booking weight and volume must be positive.", error.Message);
    }

    [Fact]
    public async Task CancelBooking_SetsCancelledAndBlocksSecondCancel()
    {
        var customerId = await SeedCustomerAsync("booker05");
        var voyageId = await SeedVoyageAsync();
        var service = CreateBookingService();
        var booking = await service.RegisterBookingAsync(customerId, voyageId, 5, 5, null);

        await service.CancelBookingAsync(booking.BookingId);
        var row = await service.GetBookingRowAsync(booking.BookingId);
        Assert.Equal("Cancelled", row!.Status);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.CancelBookingAsync(booking.BookingId));
        Assert.Equal("Invalid booking status transition.", error.Message);
    }

    [Fact]
    public async Task ListBookings_CustomerSeesOnlyOwnBookings()
    {
        var customerA = await SeedCustomerAsync("booker06");
        var customerB = await SeedCustomerAsync("booker07");
        var voyageId = await SeedVoyageAsync();
        var service = CreateBookingService();
        await service.RegisterBookingAsync(customerA, voyageId, 5, 5, null);
        await service.RegisterBookingAsync(customerB, voyageId, 5, 5, null);

        var rowsA = await service.ListBookingsAsync(customerA);
        Assert.All(rowsA, row => Assert.Equal("booker06", row.CustomerName));
        Assert.Single(rowsA);

        var allRows = await service.ListBookingsAsync(null);
        Assert.Equal(2, allRows.Count);
    }

    [Fact]
    public async Task BookingPages_RedirectAnonymousUsersToLogin()
    {
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var response = await client.GetAsync("/Booking");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location!.ToString());
    }
}
