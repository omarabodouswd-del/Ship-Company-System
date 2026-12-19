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

    private async Task<(int VesselId, int VoyageId, int CrewId)> SeedWorldAsync(string suffix)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShipCompanyDbContext>();
        var type = new VesselType { Name = "T-" + suffix };
        db.VesselTypes.Add(type);
        var port = new Port { Name = "P-" + suffix, City = "C", Country = "EG", Code = "P" + suffix };
        db.Ports.Add(port);
        await db.SaveChangesAsync();
        var vessel = new Vessel { Name = "V-" + suffix, IMOCode = "IMO" + suffix, VesselTypeId = type.VesselTypeId, CapacityTons = 100, CapacityVolumeM3 = 200, BuildYear = 2022, Status = "Active", HomePortId = port.PortId };
        db.Vessels.Add(vessel);
        var route = new Route { Name = "R-" + suffix, OriginPortId = port.PortId, DestinationPortId = port.PortId, DistanceNauticalMiles = 10, EstimatedDurationHours = 5, IsActive = true };
        db.Routes.Add(route);
        await db.SaveChangesAsync();
        var voyage = new Voyage { VoyageCode = "VOY-" + suffix, RouteId = route.RouteId, VesselId = vessel.VesselId, DepartureDate = DateTime.UtcNow.AddDays(10), ArrivalDate = DateTime.UtcNow.AddDays(20), Status = "Scheduled" };
        db.Voyages.Add(voyage);
        var crew = new CrewMember { FullName = "Crew-" + suffix, Nationality = "EG", Position = "Officer", HireDate = DateTime.UtcNow.Date.AddYears(-2), Status = "Active" };
        db.CrewMembers.Add(crew);
        await db.SaveChangesAsync();
        db.CrewCertifications.Add(new CrewCertification
        {
            CrewMemberId = crew.CrewMemberId,
            CertificationName = "GMDSS-" + suffix,
            CertificationCode = "GMDSS-" + suffix,
            IssuingAuthority = "Authority",
            IssueDate = DateTime.UtcNow.Date.AddYears(-1),
            ExpiryDate = DateTime.UtcNow.Date.AddYears(2),
        });
        await db.SaveChangesAsync();
        return (vessel.VesselId, voyage.VoyageId, crew.CrewMemberId);
    }

    private ICrewService Crew() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<ICrewService>();
    private IMaintenanceService Maintenance() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IMaintenanceService>();
    private IIncidentService Incidents() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IIncidentService>();
    private IFleetService Fleet() => _factory.Services.CreateScope().ServiceProvider.GetRequiredService<IFleetService>();

    [Fact]
    public async Task ReviewMaintenance_ApproveFromNonScheduled_IsRejected()
    {
        var (vesselId, _, _) = await SeedWorldAsync("M1");
        var service = Maintenance();
        var record = await service.SaveMaintenanceAsync(new Maintenance
        {
            VesselId = vesselId,
            MaintenanceType = "Engine",
            Description = "Overhaul",
            StartDate = DateTime.UtcNow.Date.AddDays(5),
            Cost = 500,
            Status = "Scheduled",
        });

        await service.ReviewMaintenanceAsync(record.MaintenanceId, "Approve", null, null);
        var inProgress = await service.GetMaintenanceRowAsync(record.MaintenanceId);
        Assert.Equal("InProgress", inProgress!.Status);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ReviewMaintenanceAsync(record.MaintenanceId, "Approve", null, null));
        Assert.Equal("Only scheduled maintenance can be approved.", error.Message);
    }

    [Fact]
    public async Task ReviewMaintenance_Reschedule_RequiresValidWindow()
    {
        var (vesselId, _, _) = await SeedWorldAsync("M2");
        var service = Maintenance();
        var record = await service.SaveMaintenanceAsync(new Maintenance
        {
            VesselId = vesselId,
            MaintenanceType = "Hull",
            Description = "Repaint",
            StartDate = DateTime.UtcNow.Date.AddDays(3),
            Cost = 200,
            Status = "Scheduled",
        });

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ReviewMaintenanceAsync(record.MaintenanceId, "Reschedule", null, null));
        Assert.Equal("Reschedule requires a valid new date window.", error.Message);

        await service.ReviewMaintenanceAsync(record.MaintenanceId, "Reschedule", DateTime.UtcNow.Date.AddDays(10), DateTime.UtcNow.Date.AddDays(15));
        var moved = await service.GetMaintenanceRowAsync(record.MaintenanceId);
        Assert.Equal(DateTime.UtcNow.Date.AddDays(10), moved!.StartDate);
    }

    [Fact]
    public async Task SaveCertification_WithExpiryBeforeIssue_IsRejected()
    {
        var (_, _, crewId) = await SeedWorldAsync("C1");
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Crew().SaveCertificationAsync(new CrewCertification
            {
                CrewMemberId = crewId,
                CertificationName = "Bad cert",
                CertificationCode = "BAD-C1",
                IssuingAuthority = "Authority",
                IssueDate = DateTime.UtcNow.Date,
                ExpiryDate = DateTime.UtcNow.Date.AddDays(-1),
            }));
        Assert.Equal("Certification expiry date must be later than the issue date.", error.Message);
    }

    [Fact]
    public async Task AssignCrew_WindowOutsideVoyage_IsRejected()
    {
        var (_, voyageId, crewId) = await SeedWorldAsync("A1");
        using var scope = _factory.Services.CreateScope();
        var voyages = scope.ServiceProvider.GetRequiredService<IVoyageService>();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            voyages.AssignCrewAsync(voyageId, crewId, "Officer", DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(15)));
        Assert.Equal("Assignment window must fall inside the voyage window.", error.Message);

        await voyages.AssignCrewAsync(voyageId, crewId, "Officer", DateTime.UtcNow.AddDays(11), DateTime.UtcNow.AddDays(18));
        var assignments = await voyages.ListAssignmentsAsync(voyageId);
        Assert.Single(assignments);
        Assert.Equal("Officer", assignments[0].AssignedRole);
    }

    [Fact]
    public async Task CloseIncident_MarksResolved()
    {
        var (vesselId, voyageId, _) = await SeedWorldAsync("I1");
        var service = Incidents();
        var incident = await service.SaveIncidentAsync(new Incident
        {
            VesselId = vesselId,
            VoyageId = voyageId,
            IncidentDate = DateTime.UtcNow,
            IncidentType = "Weather",
            Severity = "Medium",
            Description = "Rough seas damaged a hatch.",
        });
        Assert.StartsWith("INC-", incident.IncidentCode);

        await service.CloseIncidentAsync(incident.IncidentId);
        var row = await service.GetIncidentRowAsync(incident.IncidentId);
        Assert.True(row!.IsResolved);
    }

    [Fact]
    public async Task SaveVesselCertificate_GeneratesCodeAndValidatesDates()
    {
        var (vesselId, _, _) = await SeedWorldAsync("V1");
        var service = Fleet();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.SaveVesselCertificateAsync(new VesselCertificate
            {
                VesselId = vesselId,
                CertificateName = "Safety",
                IssuingAuthority = "Class",
                IssueDate = DateTime.UtcNow.Date,
                ExpiryDate = DateTime.UtcNow.Date,
            }));
        Assert.Equal("Certificate expiry date must be later than the issue date.", error.Message);

        var saved = await service.SaveVesselCertificateAsync(new VesselCertificate
        {
            VesselId = vesselId,
            CertificateName = "Safety Management",
            IssuingAuthority = "Class NK",
            IssueDate = DateTime.UtcNow.Date.AddMonths(-1),
            ExpiryDate = DateTime.UtcNow.Date.AddYears(1),
        });
        Assert.StartsWith("VC-", saved.CertificateCode);
    }

    [Fact]
    public async Task SaveWorkHour_EnforcesDailyEntryRules()
    {
        var (_, _, crewId) = await SeedWorldAsync("W1");
        using var scope = _factory.Services.CreateScope();
        var workHours = scope.ServiceProvider.GetRequiredService<IWorkHourService>();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            workHours.SaveAsync(new WorkHour { CrewMemberId = crewId, WorkDate = DateTime.UtcNow.Date, HoursWorked = 25 }));
        Assert.Equal("Work hours must be greater than 0 and at most 24.", error.Message);

        await workHours.SaveAsync(new WorkHour { CrewMemberId = crewId, WorkDate = DateTime.UtcNow.Date, HoursWorked = 8, TaskDescription = "Watch duty" });

        var duplicate = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            workHours.SaveAsync(new WorkHour { CrewMemberId = crewId, WorkDate = DateTime.UtcNow.Date, HoursWorked = 4 }));
        Assert.Equal("A work hour entry already exists for that crew member and date.", duplicate.Message);

        var rows = await workHours.ListAsync(crewId);
        var row = Assert.Single(rows);
        Assert.Equal(8m, row.HoursWorked);
    }
}
