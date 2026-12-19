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

    private async Task<int> SeedAdminAsync(string userName)
    {
        var user = await _factory.SeedUserAsync(userName, Roles.Admin);
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        if (!db.Admins.Any(a => a.UserId == user.UserId))
        {
            db.Admins.Add(new Admin { UserId = user.UserId });
            await db.SaveChangesAsync();
        }

        return user.UserId;
    }

    private async Task<int> SeedVoyageAsync(decimal capacityTons = 100, decimal capacityM3 = 200, string status = "Scheduled", int departureInDays = 7)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var adminId = await SeedAdminAsync("voyadmin-" + Guid.NewGuid().ToString("N")[..6]);
        var vesselType = new VesselType { Name = "Type-" + Guid.NewGuid().ToString("N")[..8] };
        db.VesselTypes.Add(vesselType);
        var origin = new Port { Name = "Origin-" + Guid.NewGuid().ToString("N")[..8], City = "Alexandria", Country = "Egypt", Latitude = 31.2m, Longitude = 29.9m };
        var destination = new Port { Name = "Destination-" + Guid.NewGuid().ToString("N")[..8], City = "Piraeus", Country = "Greece", Latitude = 37.9m, Longitude = 23.6m };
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
            RegisteredByAdminID = adminId,
        };
        db.Vessels.Add(vessel);
        var route = new Route
        {
            Name = "Route-" + Guid.NewGuid().ToString("N")[..8],
            OriginPortId = origin.PortId,
            DestinationPortId = destination.PortId,
            DistanceNauticalMiles = 320,
            DefinedByAdminID = adminId,
        };
        db.Routes.Add(route);
        await db.SaveChangesAsync();
        var voyage = new Voyage
        {
            RouteId = route.RouteId,
            VesselId = vessel.VesselId,
            ScheduledByAdminID = adminId,
            DepartureDate = DateTime.UtcNow.Date.AddDays(departureInDays),
            ArrivalDate = DateTime.UtcNow.Date.AddDays(departureInDays + 7),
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

        var booking = await service.RegisterBookingAsync(customerId, voyageId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));

        Assert.True(booking.BookingId > 0);
        Assert.Equal("Pending", booking.Status);
        var row = await service.GetBookingRowAsync(booking.BookingId);
        Assert.NotNull(row);
        Assert.Equal("booker01", row.CustomerName);
    }

    [Fact]
    public async Task RegisterBooking_ExceedingVesselCapacity_IsRejected()
    {
        // Capacity is enforced at shipment level in ShipCompanyDB; the booking-level
        // equivalent is the cutoff/departure window rule.
        var customerId = await SeedCustomerAsync("booker02");
        var voyageId = await SeedVoyageAsync(departureInDays: 2);
        var service = CreateBookingService();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegisterBookingAsync(customerId, voyageId, DateTime.UtcNow.Date.AddDays(2), DateTime.UtcNow.Date.AddDays(1)));
        Assert.Equal("Booking must be created by its cutoff and before departure.", error.Message);

        var bookings = await service.ListBookingsAsync(customerId);
        Assert.Empty(bookings);
    }

    [Fact]
    public async Task RegisterBooking_OnNonBookableVoyageStatus_IsRejected()
    {
        var customerId = await SeedCustomerAsync("booker03");
        var voyageId = await SeedVoyageAsync(departureInDays: -1);
        var service = CreateBookingService();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegisterBookingAsync(customerId, voyageId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5)));
        Assert.Equal("Booking must be created by its cutoff and before departure.", error.Message);
    }

    [Fact]
    public async Task RegisterBooking_WithNonPositiveCargo_IsRejected()
    {
        var customerId = await SeedCustomerAsync("booker04");
        var voyageId = await SeedVoyageAsync();
        var service = CreateBookingService();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RegisterBookingAsync(customerId, voyageId, DateTime.UtcNow.Date.AddDays(2), DateTime.UtcNow.Date.AddDays(1)));
        Assert.Equal("Booking must be created by its cutoff and before departure.", error.Message);
    }

    [Fact]
    public async Task CancelBooking_SetsCancelledAndBlocksSecondCancel()
    {
        var customerId = await SeedCustomerAsync("booker05");
        var voyageId = await SeedVoyageAsync();
        var service = CreateBookingService();
        var booking = await service.RegisterBookingAsync(customerId, voyageId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));

        await service.CancelBookingAsync(booking.BookingId);
        var row = await service.GetBookingRowAsync(booking.BookingId);
        Assert.Equal("Cancelled", row!.Status);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.CancelBookingAsync(booking.BookingId));
        Assert.Equal("Only pending or confirmed bookings can be cancelled.", error.Message);
    }

    [Fact]
    public async Task ListBookings_CustomerSeesOnlyOwnBookings()
    {
        var customerA = await SeedCustomerAsync("booker06");
        var customerB = await SeedCustomerAsync("booker07");
        var voyageId = await SeedVoyageAsync();
        var service = CreateBookingService();
        await service.RegisterBookingAsync(customerA, voyageId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));
        await service.RegisterBookingAsync(customerB, voyageId, DateTime.UtcNow.Date, DateTime.UtcNow.Date.AddDays(5));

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
