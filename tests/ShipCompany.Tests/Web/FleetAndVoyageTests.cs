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

    private async Task<int> SeedAdminAsync(string userName)
    {
        var user = await _factory.SeedUserAsync(userName, "Admin");
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        if (!db.Admins.Any(a => a.UserId == user.UserId))
        {
            db.Admins.Add(new Admin { UserId = user.UserId });
            await db.SaveChangesAsync();
        }

        return user.UserId;
    }

    private async Task<int> SeedAgentAsync(string userName)
    {
        var user = await _factory.SeedUserAsync(userName, "Agent");
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        if (!db.PortAgents.Any(a => a.UserId == user.UserId))
        {
            db.PortAgents.Add(new PortAgent { UserId = user.UserId, JobTitle = "Agent", ShiftType = "Day", StartDate = DateTime.UtcNow.Date.AddYears(-1) });
            await db.SaveChangesAsync();
        }

        return user.UserId;
    }

    private async Task<(int VesselId, int RouteId)> SeedFleetAsync(string suffix, decimal capacityTons = 100)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var adminId = await SeedAdminAsync("fleet-" + suffix.ToLowerInvariant());
        var type = new VesselType { Name = "T-" + suffix };
        db.VesselTypes.Add(type);
        var origin = new Port { Name = "O-" + suffix, City = "Alexandria", Country = "Egypt", Latitude = 31.2m, Longitude = 29.9m };
        var destination = new Port { Name = "D-" + suffix, City = "Piraeus", Country = "Greece", Latitude = 37.9m, Longitude = 23.6m };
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
            RegisteredByAdminID = adminId,
        };
        db.Vessels.Add(vessel);
        var route = new Route
        {
            Name = "R-" + suffix,
            OriginPortId = origin.PortId,
            DestinationPortId = destination.PortId,
            DistanceNauticalMiles = 100,
            DefinedByAdminID = adminId,
        };
        db.Routes.Add(route);
        await db.SaveChangesAsync();
        return (vessel.VesselId, route.RouteId);
    }

    private async Task<int> SeedCrewWithCertAsync(string suffix, DateTime issueDate, DateTime expiryDate)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var manager = await _factory.SeedUserAsync("mgr-" + suffix.ToLowerInvariant(), "CrewManager");
        if (!db.CrewManagers.Any(m => m.UserId == manager.UserId))
        {
            db.CrewManagers.Add(new CrewManager { UserId = manager.UserId, Department = "Deck", OfficeLocation = "Alexandria" });
            await db.SaveChangesAsync();
        }

        var crew = new CrewMember { FullName = "C-" + suffix, Position = "Officer", PhoneNumber = "+2010000000", Salary = 5000, HireDate = DateTime.UtcNow.Date.AddYears(-2), Status = "Active", RegisteredByManagerID = manager.UserId };
        db.CrewMembers.Add(crew);
        await db.SaveChangesAsync();
        db.Certifications.Add(new Certification
        {
            CrewMemberId = crew.CrewMemberId,
            CertificationName = "GOC",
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
        var adminId = await SeedAdminAsync("sched-a1");
        var service = VoyageService();
        await service.ScheduleAsync(routeId, vesselId, adminId, DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(20));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ScheduleAsync(routeId, vesselId, adminId, DateTime.UtcNow.Date.AddDays(15), DateTime.UtcNow.Date.AddDays(25)));
        Assert.Equal("Voyage overlap: vessel already committed on those dates.", error.Message);
    }

    [Fact]
    public async Task ScheduleVoyage_ArrivalBeforeDeparture_IsRejected()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A2");
        var adminId = await SeedAdminAsync("sched-a2");
        var service = VoyageService();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ScheduleAsync(routeId, vesselId, adminId, DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(5)));
        Assert.Equal("The arrival date must be on or after the departure date.", error.Message);
    }

    [Fact]
    public async Task TransitionVoyage_IllegalTransition_IsRejected()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A3");
        var adminId = await SeedAdminAsync("sched-a3");
        var service = VoyageService();
        var voyage = await service.ScheduleAsync(routeId, vesselId, adminId, DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(20));

        await service.TransitionAsync(voyage.VoyageId, "In Transit");
        await service.TransitionAsync(voyage.VoyageId, "Completed");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.TransitionAsync(voyage.VoyageId, "Scheduled"));
        Assert.Equal("Invalid voyage status transition.", error.Message);
    }

    [Fact]
    public async Task ApproveDeparture_MarksDepartureApproved()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A4");
        var adminId = await SeedAdminAsync("sched-a4");
        var agentId = await SeedAgentAsync("agent-a4");
        var service = VoyageService();
        var voyage = await service.ScheduleAsync(routeId, vesselId, adminId, DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(20));

        await service.ApproveDepartureAsync(voyage.VoyageId, agentId);

        var updated = await service.GetAsync(voyage.VoyageId);
        Assert.True(updated!.DepartureApproved);
        Assert.Equal(agentId, updated.VerifiedByAgentID);
    }

    [Fact]
    public async Task ApproveDeparture_Twice_IsRejected()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A5");
        var adminId = await SeedAdminAsync("sched-a5");
        var agentId = await SeedAgentAsync("agent-a5");
        var service = VoyageService();
        var voyage = await service.ScheduleAsync(routeId, vesselId, adminId, DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(20));
        await service.ApproveDepartureAsync(voyage.VoyageId, agentId);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.ApproveDepartureAsync(voyage.VoyageId, agentId));
        Assert.Equal("Departure is already approved for this voyage.", error.Message);
    }

    [Fact]
    public async Task AssignCrew_RequiresCertificationCoveringTheFullWindow()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A6");
        var adminId = await SeedAdminAsync("sched-a6");
        var voyage = await VoyageService().ScheduleAsync(routeId, vesselId, adminId, DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(20));
        var crewId = await SeedCrewWithCertAsync("A6", DateTime.UtcNow.Date.AddDays(-30), DateTime.UtcNow.Date.AddDays(5));
        var service = VoyageService();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AssignCrewAsync(voyage.VoyageId, crewId, "Second Officer", DateTime.UtcNow.Date.AddDays(10)));
        Assert.Equal("Crew member has expired certification before voyage departure.", error.Message);
    }

    [Fact]
    public async Task AssignCrew_OverlappingAssignments_AreRejected()
    {
        var (vesselId, routeId) = await SeedFleetAsync("A7");
        var (vesselId2, routeId2) = await SeedFleetAsync("A7B");
        var adminId = await SeedAdminAsync("sched-a7");
        var service = VoyageService();
        var first = await service.ScheduleAsync(routeId, vesselId, adminId, DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(20));
        var second = await service.ScheduleAsync(routeId2, vesselId2, adminId, DateTime.UtcNow.Date.AddDays(12), DateTime.UtcNow.Date.AddDays(22));
        var crewId = await SeedCrewWithCertAsync("A7", DateTime.UtcNow.Date.AddDays(1), DateTime.UtcNow.Date.AddDays(60));

        await service.AssignCrewAsync(first.VoyageId, crewId, "Engineer", DateTime.UtcNow.Date.AddDays(10));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AssignCrewAsync(second.VoyageId, crewId, "Engineer", DateTime.UtcNow.Date.AddDays(12)));
        Assert.Equal("Crew overlap: crew already assigned to overlapping voyage.", error.Message);
    }

    [Fact]
    public async Task SaveVessel_DuplicateIMO_IsRejected()
    {
        var (vesselId, _) = await SeedFleetAsync("A8");
        var service = FleetService();
        var existing = await service.GetVesselAsync(vesselId);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.SaveVesselAsync(new Vessel
        {
            Name = "V-OTHER-A8",
            IMOCode = existing!.IMOCode,
            VesselTypeId = existing.VesselTypeId,
            CapacityTons = 10,
            CapacityVolumeM3 = 10,
            BuildYear = 2022,
            Status = "Active",
            RegisteredByAdminID = existing.RegisteredByAdminID,
        }));
        Assert.Equal("That IMO number is already registered.", error.Message);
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
        }));
        Assert.Equal("The origin and destination ports must be different.", error.Message);
    }
}
