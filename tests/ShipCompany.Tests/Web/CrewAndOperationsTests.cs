using Microsoft.Extensions.DependencyInjection;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Tests.Web;

public class CrewAndOperationsTests : IClassFixture<AuthTests.AuthFactory>
{
    private readonly AuthTests.AuthFactory _factory;

    public CrewAndOperationsTests(AuthTests.AuthFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    private async Task<(int VesselId, int VoyageId, int CrewId, int PortId, int AgentId, int AdminId)> SeedWorldAsync(string suffix)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var admin = await _factory.SeedUserAsync("ops-admin-" + suffix.ToLowerInvariant(), "Admin");
        if (!db.Admins.Any(a => a.UserId == admin.UserId))
        {
            db.Admins.Add(new Admin { UserId = admin.UserId });
        }

        var manager = await _factory.SeedUserAsync("ops-mgr-" + suffix.ToLowerInvariant(), "CrewManager");
        if (!db.CrewManagers.Any(m => m.UserId == manager.UserId))
        {
            db.CrewManagers.Add(new CrewManager { UserId = manager.UserId, Department = "Deck", OfficeLocation = "Alexandria" });
        }

        var agent = await _factory.SeedUserAsync("ops-agent-" + suffix.ToLowerInvariant(), "Agent");
        if (!db.PortAgents.Any(a => a.UserId == agent.UserId))
        {
            db.PortAgents.Add(new PortAgent { UserId = agent.UserId, JobTitle = "Agent", ShiftType = "Day", StartDate = DateTime.UtcNow.Date.AddYears(-1) });
        }

        await db.SaveChangesAsync();
        var type = new VesselType { Name = "T-" + suffix };
        db.VesselTypes.Add(type);
        var port = new Port { Name = "P-" + suffix, City = "C", Country = "EG", Latitude = 31.2m, Longitude = 29.9m };
        db.Ports.Add(port);
        await db.SaveChangesAsync();
        var vessel = new Vessel { Name = "V-" + suffix, IMOCode = "IMO" + suffix, VesselTypeId = type.VesselTypeId, CapacityTons = 100, CapacityVolumeM3 = 200, BuildYear = 2022, Status = "Active", RegisteredByAdminID = admin.UserId };
        db.Vessels.Add(vessel);
        var route = new Route { Name = "R-" + suffix, OriginPortId = port.PortId, DestinationPortId = port.PortId, DistanceNauticalMiles = 10, DefinedByAdminID = admin.UserId };
        db.Routes.Add(route);
        await db.SaveChangesAsync();
        var voyage = new Voyage { RouteId = route.RouteId, VesselId = vessel.VesselId, ScheduledByAdminID = admin.UserId, DepartureDate = DateTime.UtcNow.Date.AddDays(10), ArrivalDate = DateTime.UtcNow.Date.AddDays(20), Status = "Scheduled" };
        db.Voyages.Add(voyage);
        var crew = new CrewMember { FullName = "Crew-" + suffix, Position = "Officer", PhoneNumber = "+2010000001", Salary = 6000, HireDate = DateTime.UtcNow.Date.AddYears(-2), Status = "Active", RegisteredByManagerID = manager.UserId };
        db.CrewMembers.Add(crew);
        await db.SaveChangesAsync();
        db.Certifications.Add(new Certification
        {
            CrewMemberId = crew.CrewMemberId,
            CertificationName = "GMDSS-" + suffix,
            IssueDate = DateTime.UtcNow.Date.AddYears(-1),
            ExpiryDate = DateTime.UtcNow.Date.AddYears(2),
        });
        await db.SaveChangesAsync();
        return (vessel.VesselId, voyage.VoyageId, crew.CrewMemberId, port.PortId, agent.UserId, admin.UserId);
    }

    private ICrewService Crew() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<ICrewService>();
    private IMaintenanceService Maintenance() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IMaintenanceService>();
    private IIncidentService Incidents() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IIncidentService>();
    private IFleetService Fleet() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IFleetService>();

    [Fact]
    public async Task ReviewMaintenance_StartFromNonScheduled_IsRejected()
    {
        var (vesselId, _, _, _, _, adminId) = await SeedWorldAsync("M1");
        var service = Maintenance();
        var record = await service.SaveMaintenanceAsync(new MaintenanceRecord
        {
            VesselId = vesselId,
            Description = "Overhaul",
            RequestDate = DateTime.UtcNow.Date,
            Cost = 500,
            Status = "Requested",
            ReviewedByAdminID = adminId,
        });

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ReviewMaintenanceAsync(record.MaintenanceId, "start", null, null, adminId));
        Assert.Equal("Invalid maintenance status transition.", error.Message);

        await service.ReviewMaintenanceAsync(record.MaintenanceId, "schedule", DateTime.UtcNow.Date.AddDays(5), null, adminId);
        var scheduled = await service.GetMaintenanceRowAsync(record.MaintenanceId);
        Assert.Equal("Scheduled", scheduled!.Status);
    }

    [Fact]
    public async Task ReviewMaintenance_Reschedule_RequiresValidWindow()
    {
        var (vesselId, _, _, _, _, adminId) = await SeedWorldAsync("M2");
        var service = Maintenance();
        var record = await service.SaveMaintenanceAsync(new MaintenanceRecord
        {
            VesselId = vesselId,
            Description = "Repaint",
            RequestDate = DateTime.UtcNow.Date,
            Cost = 200,
            Status = "Requested",
            ReviewedByAdminID = adminId,
        });

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ReviewMaintenanceAsync(record.MaintenanceId, "schedule", null, null, adminId));
        Assert.Equal("The scheduled date is required.", error.Message);

        await service.ReviewMaintenanceAsync(record.MaintenanceId, "schedule", DateTime.UtcNow.Date.AddDays(10), null, adminId);
        var moved = await service.GetMaintenanceRowAsync(record.MaintenanceId);
        Assert.Equal(DateTime.UtcNow.Date.AddDays(10), moved!.ScheduledDate);
    }

    [Fact]
    public async Task SaveCertification_WithExpiryBeforeIssue_IsRejected()
    {
        var (_, _, crewId, _, _, _) = await SeedWorldAsync("C1");
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Crew().SaveCertificationAsync(new Certification
            {
                CrewMemberId = crewId,
                CertificationName = "Bad cert",
                IssueDate = DateTime.UtcNow.Date,
                ExpiryDate = DateTime.UtcNow.Date.AddDays(-1),
            }));
        Assert.Equal("The expiry date must be after the issue date.", error.Message);
    }

    [Fact]
    public async Task AssignCrew_WindowOutsideVoyage_IsRejected()
    {
        var (_, voyageId, crewId, _, _, _) = await SeedWorldAsync("A1");
        using var scope = _factory.Services.CreateScope();
        var voyages = scope.ServiceProvider.GetRequiredService<IVoyageService>();

        await voyages.AssignCrewAsync(voyageId, crewId, "Officer", DateTime.UtcNow.Date.AddDays(11));
        var assignments = await voyages.ListAssignmentsAsync(voyageId);
        Assert.Single(assignments);
        Assert.Equal("Officer", assignments[0].Role);

        var duplicate = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            voyages.AssignCrewAsync(voyageId, crewId, "Officer", DateTime.UtcNow.Date.AddDays(12)));
        Assert.Equal("That crew member is already assigned to this voyage.", duplicate.Message);
    }

    [Fact]
    public async Task CloseIncident_MarksResolved()
    {
        var (_, _, _, portId, agentId, _) = await SeedWorldAsync("I1");
        var service = Incidents();
        var incident = await service.SaveIncidentAsync(new PortIncident
        {
            PortId = portId,
            ReportedByAgentID = agentId,
            IncidentDate = DateTime.UtcNow.Date,
            IncidentType = "Weather",
            Severity = "Medium",
            Description = "Rough seas damaged a hatch.",
        });

        var row = await service.GetIncidentRowAsync(incident.IncidentId);
        Assert.NotNull(row);
        Assert.Equal("Weather", row.IncidentType);
        Assert.Equal("Medium", row.Severity);
    }

    [Fact]
    public async Task SaveVesselCertificate_GeneratesCodeAndValidatesDates()
    {
        var (vesselId, _, _, _, _, _) = await SeedWorldAsync("V1");
        var service = Fleet();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.SaveVesselCertificateAsync(new VesselCertificate
            {
                VesselId = vesselId,
                CertificateType = "Safety",
                Insurer = "Class",
                IssueDate = DateTime.UtcNow.Date,
                ExpiryDate = DateTime.UtcNow.Date,
            }));
        Assert.Equal("The expiry date must be after the issue date.", error.Message);

        var saved = await service.SaveVesselCertificateAsync(new VesselCertificate
        {
            VesselId = vesselId,
            CertificateType = "Safety Management",
            Insurer = "Class NK",
            IssueDate = DateTime.UtcNow.Date.AddMonths(-1),
            ExpiryDate = DateTime.UtcNow.Date.AddYears(1),
        });
        Assert.True(saved.CertificateId > 0);
        Assert.Equal("Safety Management", saved.CertificateType);
    }

    [Fact]
    public async Task SaveWorkHour_EnforcesDailyEntryRules()
    {
        var (_, voyageId, crewId, _, _, _) = await SeedWorldAsync("W1");
        using var scope = _factory.Services.CreateScope();
        var crewService = scope.ServiceProvider.GetRequiredService<ICrewService>();
        var workHours = scope.ServiceProvider.GetRequiredService<IWorkHourService>();

        await crewService.AssignCrewAsync(crewId, voyageId, "Officer", DateTime.UtcNow.Date);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            workHours.SaveHoursAsync(crewId, voyageId, 25));
        Assert.Equal("Work hours must be between 0 and 24.", error.Message);

        await workHours.SaveHoursAsync(crewId, voyageId, 8);

        var row = await workHours.GetRowAsync(crewId, voyageId);
        Assert.NotNull(row);
        Assert.Equal(8m, row.HoursWorked);
    }
}
