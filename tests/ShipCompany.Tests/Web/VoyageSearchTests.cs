using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Tests.Web;

public class VoyageSearchTests : IClassFixture<AuthTests.AuthFactory>
{
    private const string TestPassword = "Harbour!2026";
    private readonly AuthTests.AuthFactory _factory;

    public VoyageSearchTests(AuthTests.AuthFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    private async Task SeedTwoVoyagesAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var type = new VesselType { Name = "SearchType" };
        db.VesselTypes.Add(type);
        var alex = new Port { Name = "Alexandria", City = "Alexandria", Country = "EG", Code = "ALY" };
        var pir = new Port { Name = "Piraeus", City = "Piraeus", Country = "GR", Code = "PIR" };
        db.Ports.AddRange(alex, pir);
        await db.SaveChangesAsync();
        var vessel = new Vessel { Name = "SearchVessel", IMOCode = "IMOSEARCH", VesselTypeId = type.VesselTypeId, CapacityTons = 100, CapacityVolumeM3 = 200, BuildYear = 2022, Status = "Active", HomePortId = alex.PortId };
        db.Vessels.Add(vessel);
        var routeA = new Route { Name = "ALY-PIR", OriginPortId = alex.PortId, DestinationPortId = pir.PortId, DistanceNauticalMiles = 600, EstimatedDurationHours = 48, IsActive = true };
        var routeB = new Route { Name = "PIR-ALY", OriginPortId = pir.PortId, DestinationPortId = alex.PortId, DistanceNauticalMiles = 600, EstimatedDurationHours = 48, IsActive = true };
        db.Routes.AddRange(routeA, routeB);
        await db.SaveChangesAsync();
        db.Voyages.Add(new Voyage { VoyageCode = "VOY-ALY-OUT", RouteId = routeA.RouteId, VesselId = vessel.VesselId, DepartureDate = new DateTime(2027, 1, 10), ArrivalDate = new DateTime(2027, 1, 12), Status = "Scheduled" });
        db.Voyages.Add(new Voyage { VoyageCode = "VOY-PIR-OUT", RouteId = routeB.RouteId, VesselId = vessel.VesselId, DepartureDate = new DateTime(2027, 1, 10), ArrivalDate = new DateTime(2027, 1, 12), Status = "Scheduled" });
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task SearchVoyages_FiltersByPortsAndDeparture()
    {
        await SeedTwoVoyagesAsync();
        using var scope = _factory.Services.CreateScope();
        var bookings = scope.ServiceProvider.GetRequiredService<IBookingService>();

        var fromAlexandria = await bookings.SearchVoyagesAsync("Alexandria", null, null);
        Assert.Single(fromAlexandria);
        Assert.Equal("VOY-ALY-OUT", fromAlexandria[0].VoyageCode);

        var toPiraeus = await bookings.SearchVoyagesAsync(null, "piraeus", null);
        Assert.Single(toPiraeus);
        Assert.Equal("VOY-ALY-OUT", toPiraeus[0].VoyageCode);

        var onDate = await bookings.SearchVoyagesAsync(null, null, new DateTime(2027, 1, 10));
        Assert.Equal(2, onDate.Count);

        var combined = await bookings.SearchVoyagesAsync("Alexandria", "Piraeus", new DateTime(2027, 1, 10));
        Assert.Single(combined);

        var empty = await bookings.SearchVoyagesAsync("Alexandria", "Piraeus", new DateTime(2027, 2, 1));
        Assert.Empty(empty);
    }

    [Fact]
    public async Task VoyagePage_AppliesSearchFilters()
    {
        await SeedTwoVoyagesAsync();
        await _factory.SeedUserAsync("search-admin", "Admin");
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var tokenResponse = await client.GetStringAsync("/Account/Login");
        var token = System.Text.RegularExpressions.Regex.Match(tokenResponse, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
        var login = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["UserName"] = "search-admin",
            ["Password"] = TestPassword,
            ["__RequestVerificationToken"] = token,
        }));
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

        var filtered = await client.GetStringAsync("/Voyage?origin=Alexandria");
        Assert.Contains("VOY-ALY-OUT", filtered);
        Assert.DoesNotContain("VOY-PIR-OUT", filtered);

        var all = await client.GetStringAsync("/Voyage");
        Assert.Contains("VOY-ALY-OUT", all);
        Assert.Contains("VOY-PIR-OUT", all);
    }
}
