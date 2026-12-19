using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class VoyageService : IVoyageService
{
    private static readonly string[] Statuses = { "Scheduled", "In Transit", "Completed", "Cancelled", "Delayed" };
    private static readonly string[] TerminalStatuses = { "Completed", "Cancelled" };
    private readonly ShipCompanyDbContext _db;
    private readonly CrewService _crew;

    public VoyageService(ShipCompanyDbContext db)
    {
        _db = db;
        _crew = new CrewService(db);
    }

    public async Task<IReadOnlyList<VoyageScheduleRow>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Voyages.AsNoTracking()
            .Join(_db.Vessels, v => v.VesselId, s => s.VesselId, (v, s) => new { v, s })
            .Join(_db.Routes, x => x.v.RouteId, r => r.RouteId, (x, r) => new { x.v, x.s, r })
            .OrderBy(x => x.v.DepartureDate)
            .Select(x => new VoyageScheduleRow(
                x.v.VoyageId,
                x.s.Name,
                x.r.Name,
                x.v.DepartureDate,
                x.v.ArrivalDate,
                x.v.Status,
                x.v.DepartureApproved))
            .ToListAsync(cancellationToken);
    }

    public async Task<Voyage?> GetAsync(int voyageId, CancellationToken cancellationToken = default)
    {
        return await _db.Voyages.AsNoTracking().FirstOrDefaultAsync(v => v.VoyageId == voyageId, cancellationToken);
    }

    public async Task<Voyage> ScheduleAsync(int routeId, int vesselId, int scheduledByAdminId, DateTime departureDate, DateTime arrivalDate, CancellationToken cancellationToken = default)
    {
        if (!await _db.Admins.AnyAsync(a => a.UserId == scheduledByAdminId, cancellationToken))
        {
            throw new InvalidOperationException("Admin not found.");
        }

        var voyage = new Voyage
        {
            RouteId = routeId,
            VesselId = vesselId,
            ScheduledByAdminID = scheduledByAdminId,
            DepartureDate = departureDate.Date,
            ArrivalDate = arrivalDate.Date,
            Status = "Scheduled",
            DepartureApproved = false,
            ScheduledOn = DateTime.UtcNow
        };
        await ValidateAsync(voyage, 0, cancellationToken);
        _db.Voyages.Add(voyage);
        await _db.SaveChangesAsync(cancellationToken);
        return voyage;
    }

    public async Task UpdateScheduleAsync(int voyageId, int routeId, int vesselId, DateTime departureDate, DateTime arrivalDate, CancellationToken cancellationToken = default)
    {
        var voyage = await _db.Voyages.FirstOrDefaultAsync(v => v.VoyageId == voyageId, cancellationToken)
            ?? throw new InvalidOperationException("Voyage not found.");
        voyage.RouteId = routeId;
        voyage.VesselId = vesselId;
        voyage.DepartureDate = departureDate.Date;
        voyage.ArrivalDate = arrivalDate.Date;
        await ValidateAsync(voyage, voyageId, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidateAsync(Voyage voyage, int selfId, CancellationToken cancellationToken)
    {
        if (!await _db.Routes.AnyAsync(r => r.RouteId == voyage.RouteId, cancellationToken))
        {
            throw new InvalidOperationException("Route not found.");
        }

        if (!await _db.Vessels.AnyAsync(v => v.VesselId == voyage.VesselId, cancellationToken))
        {
            throw new InvalidOperationException("Vessel not found.");
        }

        if (voyage.ArrivalDate.Date < voyage.DepartureDate.Date)
        {
            throw new InvalidOperationException("The arrival date must be on or after the departure date.");
        }

        var overlap = await _db.Voyages.AsNoTracking()
            .AnyAsync(o => o.VesselId == voyage.VesselId
                && o.VoyageId != selfId
                && o.Status != "Cancelled"
                && voyage.Status != "Cancelled"
                && voyage.DepartureDate <= o.ArrivalDate
                && o.DepartureDate <= voyage.ArrivalDate, cancellationToken);
        if (overlap)
        {
            throw new InvalidOperationException("Voyage overlap: vessel already committed on those dates.");
        }
    }

    public async Task TransitionAsync(int voyageId, string toStatus, CancellationToken cancellationToken = default)
    {
        var voyage = await _db.Voyages.FirstOrDefaultAsync(v => v.VoyageId == voyageId, cancellationToken)
            ?? throw new InvalidOperationException("Voyage not found.");

        if (!Statuses.Contains(toStatus))
        {
            throw new InvalidOperationException("Unknown voyage status.");
        }

        if (TerminalStatuses.Contains(voyage.Status) || voyage.Status == toStatus)
        {
            throw new InvalidOperationException("Invalid voyage status transition.");
        }

        voyage.Status = toStatus;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ApproveDepartureAsync(int voyageId, int agentUserId, CancellationToken cancellationToken = default)
    {
        var voyage = await _db.Voyages.FirstOrDefaultAsync(v => v.VoyageId == voyageId, cancellationToken)
            ?? throw new InvalidOperationException("Voyage not found.");
        if (!await _db.PortAgents.AnyAsync(a => a.UserId == agentUserId, cancellationToken))
        {
            throw new InvalidOperationException("Port agent not found.");
        }

        if (voyage.DepartureApproved)
        {
            throw new InvalidOperationException("Departure is already approved for this voyage.");
        }

        voyage.DepartureApproved = true;
        voyage.VerifiedByAgentID = agentUserId;
        voyage.VerifiedOn = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AssignmentRow>> ListAssignmentsAsync(int voyageId, CancellationToken cancellationToken = default)
    {
        return await _db.CrewAssignments.AsNoTracking()
            .Where(a => a.VoyageId == voyageId)
            .Join(_db.CrewMembers, a => a.CrewMemberId, c => c.CrewMemberId, (a, c) => new { a, c })
            .Select(x => new AssignmentRow(
                x.a.CrewMemberId,
                x.a.VoyageId,
                x.c.FullName,
                x.a.Role,
                x.a.AssignedOn,
                x.a.HoursWorked))
            .ToListAsync(cancellationToken);
    }

    public Task AssignCrewAsync(int voyageId, int crewMemberId, string assignedRole, DateTime assignedOn, CancellationToken cancellationToken = default)
    {
        return _crew.AssignCrewAsync(crewMemberId, voyageId, assignedRole, assignedOn, cancellationToken);
    }

    public Task RemoveAssignmentAsync(int voyageId, int crewMemberId, CancellationToken cancellationToken = default)
    {
        return _crew.ReleaseAssignmentAsync(crewMemberId, voyageId, cancellationToken);
    }
}
