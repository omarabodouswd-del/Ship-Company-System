using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Tests.Web;

public class FleetAndVoyageTests : IClassFixture<AuthTests.AuthFactory>
{
    private readonly AuthTests.AuthFactory _factory;

    public FleetAndVoyageTests(AuthTests.AuthFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    private async Task<(int VesselId, int RouteId)> SeedFleetAsync(string suffix, decimal capacityTons = 100)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var type = new VesselType { Name = "T-" + suffix };
        db.VesselTypes.Add(type);
        var origin = new Port { Name = "O-" + suffix, City = "Alexandria", Country = "Egypt", Code = "O" + suffix };
        var destination = new Port { Name = "D-" + suffix, City = "Piraeus", Country = "Greece", Code = "D" + suffix };
        db.Ports.AddRange(origin, destination);
        await db.SaveChangesAsync();
        var vessel = new Vessel
        {
            Name = "V-" + suffix,
            IMOCode = "IMO" + suffix,
            VesselTypeId = type.VesselTypeId,
            CapacityTons = capacityTons,
            CapacityVolumeM3 = capacityTons * 2,
            BuildYear = 2021,
            Status = "Active",
            HomePortId = origin.PortId
        };
        db.Vessels.Add(vessel);
        var route = new Route
        {
            Name = "R-" + suffix,
            OriginPortId = origin.PortId,
            DestinationPortId = destination.PortId,
            DistanceNauticalMiles = 100,
            EstimatedDurationHours = 24,
            IsActive = true
        };
        db.Routes.Add(route);
        await db.SaveChangesAsync();
        return (vessel.VesselId, route.RouteId);
    }

    private async Task<int> SeedCrewWithCertAsync(string suffix, DateTime issueDate, DateTime expiryDate)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var crew = new CrewMember { FullName = "C-" + suffix, Nationality = "EG", Position = "Officer", HireDate = DateTime.UtcNow.Date.AddYears(-2), Status = "Active" };
        db.CrewMembers.Add(crew);
        await db.SaveChangesAsync();
        db.CrewCertifications.Add(new CrewCertification
        {
            CrewMemberId = crew.CrewMemberId,
            CertificationName = "GOC",
            CertificationCode = "GOC-" + suffix,
            IssuingAuthority = "SMA",
            IssueDate = issueDate,
            ExpiryDate = expiryDate
        });
        await db.SaveChangesAsync();
        return crew.CrewMemberId;
    }

    private IVoyageService VoyageService()
    {
        return _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IVoyageService>();
    }

    private IFleetService FleetService()
    {
        return _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IFleetService>();
    }

    private IRouteService RouteService()
    {
        return _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IRouteService>();
    }

    [Fact]
    public async Task ScheduleVoyage_OverlappingWindowsForSameVessel_AreRejected()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A1");
        var service = VoyageService();
        await service.ScheduleAsync("VOY-A1", routeId, vesselId, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(20));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ScheduleAsync("VOY-A1B", routeId, vesselId, DateTime.UtcNow.AddDays(15), DateTime.UtcNow.AddDays(25)));
        Assert.Equal("Voyage windows overlap for the same vessel.", error.Message);
    }

    [Fact]
    public async Task ScheduleVoyage_ArrivalBeforeDeparture_IsRejected()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A2");
        var service = VoyageService();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ScheduleAsync("VOY-A2", routeId, vesselId, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(5)));
        Assert.Equal("Arrival must be after departure.", error.Message);
    }

    [Fact]
    public async Task TransitionVoyage_IllegalTransition_IsRejected()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A3");
        var service = VoyageService();
        var voyage = await service.ScheduleAsync("VOY-A3", routeId, vesselId, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(20));

        await service.TransitionAsync(voyage.VoyageId, "InTransit");
        await service.TransitionAsync(voyage.VoyageId, "Completed");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.TransitionAsync(voyage.VoyageId, "Scheduled"));
        Assert.Equal("Invalid voyage status transition.", error.Message);
    }

    [Fact]
    public async Task ApproveDeparture_MovesScheduledVoyageToInTransit()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A4");
        var service = VoyageService();
        var voyage = await service.ScheduleAsync("VOY-A4", routeId, vesselId, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(20));

        await service.ApproveDepartureAsync(voyage.VoyageId);

        var updated = await service.GetAsync(voyage.VoyageId);
        Assert.Equal("InTransit", updated!.Status);
    }

    [Fact]
    public async Task ApproveDeparture_FromCompletedVoyage_IsRejected()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A5");
        var service = VoyageService();
        var voyage = await service.ScheduleAsync("VOY-A5", routeId, vesselId, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(20));
        await service.TransitionAsync(voyage.VoyageId, "InTransit");
        await service.TransitionAsync(voyage.VoyageId, "Completed");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.ApproveDepartureAsync(voyage.VoyageId));
        Assert.Equal("Departure can only be approved for scheduled, loading, or delayed voyages.", error.Message);
    }

    [Fact]
    public async Task AssignCrew_RequiresCertificationCoveringTheFullWindow()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A6");
        var voyage = await VoyageService().ScheduleAsync("VOY-A6", routeId, vesselId, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(20));
        var crewId = await SeedCrewWithCertAsync("A6", DateTime.UtcNow.Date.AddDays(5), DateTime.UtcNow.Date.AddDays(15));
        var service = VoyageService();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AssignCrewAsync(voyage.VoyageId, crewId, "Second Officer", DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(20)));
        Assert.Equal("Assignment requires a certification valid for its full window.", error.Message);

        await service.AssignCrewAsync(voyage.VoyageId, crewId, "Second Officer", DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(15));
        var assignments = await service.ListAssignmentsAsync(voyage.VoyageId);
        Assert.Single(assignments);
    }

    [Fact]
    public async Task AssignCrew_OverlappingAssignments_AreRejected()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A7");
        var (vesselId2, routeId2) = await SeedFleetAsync("A7B");
        var service = VoyageService();
        var first = await service.ScheduleAsync("VOY-A7", routeId, vesselId, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(20));
        var second = await service.ScheduleAsync("VOY-A7B", routeId2, vesselId2, DateTime.UtcNow.AddDays(12), DateTime.UtcNow.AddDays(22));
        var crewId = await SeedCrewWithCertAsync("A7", DateTime.UtcNow.Date.AddDays(1), DateTime.UtcNow.Date.AddDays(60));

        await service.AssignCrewAsync(first.VoyageId, crewId, "Engineer", DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(20));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AssignCrewAsync(second.VoyageId, crewId, "Engineer", DateTime.UtcNow.Date.AddDays(12), DateTime.UtcNow.Date.AddDays(22)));
        Assert.Equal("Crew member has overlapping voyage assignments.", error.Message);
    }

    [Fact]
    public async Task SaveVessel_DuplicateName_IsRejected()
    {
        var (vesselId, _) = await SeedFleetAsync("A8");
        var service = FleetService();
        var existing = await service.GetVesselAsync(vesselId);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveVesselAsync(new Vessel
        {
            Name = existing!.Name,
            IMOCode = "IMO-OTHER-A8",
            VesselTypeId = existing.VesselTypeId,
            CapacityTons = 10,
            CapacityVolumeM3 = 10,
            BuildYear = 2022,
            Status = "Active",
            HomePortId = existing.HomePortId
        }));
        Assert.Equal("A vessel with this name already exists.", error.Message);
    }

    [Fact]
    public async Task SaveRoute_OriginEqualsDestination_IsRejected()
    {
        var service = RouteService();
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveRouteAsync(new Route
        {
            Name = "R-BAD",
            OriginPortId = 1,
            DestinationPortId = 1,
            DistanceNauticalMiles = 10,
            EstimatedDurationHours = 5,
            IsActive = true
        }));
        Assert.Equal("Origin and destination ports must differ.", error.Message);
    }
}
