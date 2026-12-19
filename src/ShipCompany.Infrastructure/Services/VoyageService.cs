using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public class VoyageService : IVoyageService
{
    private static readonly Dictionary<string, string[]> AllowedTransitions = new()
    {
        ["Scheduled"] = new[] { "Loading", "InTransit", "Delayed", "Cancelled" },
        ["Loading"] = new[] { "InTransit", "Delayed", "Cancelled" },
        ["InTransit"] = new[] { "Completed", "Delayed" },
        ["Delayed"] = new[] { "InTransit", "Completed", "Cancelled" }
    };

    private readonly ShipCompanyDbContext _db;

    public VoyageService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<VoyageScheduleRow>> ListAsync(CancellationToken cancellationToken = default)
    {
        var query =
            from v in _db.Voyages.AsNoTracking()
            join ves in _db.Vessels.AsNoTracking() on v.VesselId equals ves.VesselId
            join r in _db.Routes.AsNoTracking() on v.RouteId equals r.RouteId
            orderby v.DepartureDate descending
            select new VoyageScheduleRow(v.VoyageId, v.VoyageCode, ves.Name, r.Name, v.DepartureDate, v.ArrivalDate, v.Status);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Voyage?> GetAsync(int voyageId, CancellationToken cancellationToken = default)
    {
        return await _db.Voyages.AsNoTracking().FirstOrDefaultAsync(v => v.VoyageId == voyageId, cancellationToken);
    }

    public async Task<Voyage> ScheduleAsync(string voyageCode, int routeId, int vesselId, DateTime departureDate, DateTime arrivalDate, CancellationToken cancellationToken = default)
    {
        var voyage = new Voyage
        {
            VoyageCode = voyageCode,
            RouteId = routeId,
            VesselId = vesselId,
            DepartureDate = departureDate,
            ArrivalDate = arrivalDate,
            Status = "Scheduled"
        };

        await ValidateScheduleAsync(voyage, cancellationToken);
        _db.Voyages.Add(voyage);
        await _db.SaveChangesAsync(cancellationToken);
        return voyage;
    }

    public async Task UpdateScheduleAsync(int voyageId, string voyageCode, int routeId, int vesselId, DateTime departureDate, DateTime arrivalDate, CancellationToken cancellationToken = default)
    {
        var voyage = await _db.Voyages.FirstOrDefaultAsync(v => v.VoyageId == voyageId, cancellationToken)
            ?? throw new InvalidOperationException("Voyage not found.");

        voyage.VoyageCode = voyageCode;
        voyage.RouteId = routeId;
        voyage.VesselId = vesselId;
        voyage.DepartureDate = departureDate;
        voyage.ArrivalDate = arrivalDate;

        await ValidateScheduleAsync(voyage, cancellationToken);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task TransitionAsync(int voyageId, string toStatus, CancellationToken cancellationToken = default)
    {
        var voyage = await _db.Voyages.FirstOrDefaultAsync(v => v.VoyageId == voyageId, cancellationToken)
            ?? throw new InvalidOperationException("Voyage not found.");

        if (!AllowedTransitions.TryGetValue(voyage.Status, out var next) || !next.Contains(toStatus))
        {
            throw new InvalidOperationException("Invalid voyage status transition.");
        }

        voyage.Status = toStatus;
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ApproveDepartureAsync(int voyageId, CancellationToken cancellationToken = default)
    {
        var voyage = await (
            from v in _db.Voyages
            join ves in _db.Vessels on v.VesselId equals ves.VesselId
            where v.VoyageId == voyageId
            select new { Voyage = v, Vessel = ves }
            ).FirstOrDefaultAsync(cancellationToken);

        if (voyage is null)
        {
            throw new InvalidOperationException("Voyage not found.");
        }

        if (voyage.Voyage.Status is not ("Scheduled" or "Loading" or "Delayed"))
        {
            throw new InvalidOperationException("Departure can only be approved for scheduled, loading, or delayed voyages.");
        }

        var load = await _db.Shipments.AsNoTracking()
            .Where(s => s.VoyageId == voyageId && s.Status != "Cancelled")
            .GroupBy(s => 1)
            .Select(g => new { Tons = g.Sum(s => s.WeightTons), M3 = g.Sum(s => s.VolumeM3) })
            .FirstOrDefaultAsync(cancellationToken);
        var loadTons = load?.Tons ?? 0m;
        var loadM3 = load?.M3 ?? 0m;

        if (loadTons >= voyage.Vessel.CapacityTons)
        {
            throw new InvalidOperationException("Cargo weight reaches or exceeds the vessel capacity.");
        }

        if (loadM3 >= voyage.Vessel.CapacityVolumeM3)
        {
            throw new InvalidOperationException("Cargo volume reaches or exceeds the vessel capacity.");
        }

        voyage.Voyage.Status = "InTransit";
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AssignmentRow>> ListAssignmentsAsync(int voyageId, CancellationToken cancellationToken = default)
    {
        var query =
            from a in _db.VoyageAssignments.AsNoTracking()
            join c in _db.CrewMembers.AsNoTracking() on a.CrewMemberId equals c.CrewMemberId
            join v in _db.Voyages.AsNoTracking() on a.VoyageId equals v.VoyageId
            where a.VoyageId == voyageId
            orderby a.AssignmentStart, c.FullName
            select new AssignmentRow(a.VoyageAssignmentId, a.VoyageId, v.VoyageCode, c.FullName, a.AssignedRole, a.AssignmentStart, a.AssignmentEnd);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task AssignCrewAsync(int voyageId, int crewMemberId, string assignedRole, DateTime assignmentStart, DateTime assignmentEnd, CancellationToken cancellationToken = default)
    {
        if (assignmentEnd < assignmentStart)
        {
            throw new InvalidOperationException("Assignment end must be on or after the start.");
        }

        if (!await _db.Voyages.AnyAsync(v => v.VoyageId == voyageId, cancellationToken))
        {
            throw new InvalidOperationException("Voyage not found.");
        }

        if (!await _db.CrewMembers.AnyAsync(c => c.CrewMemberId == crewMemberId, cancellationToken))
        {
            throw new InvalidOperationException("Crew member not found.");
        }

        if (await _db.VoyageAssignments.AnyAsync(a => a.VoyageId == voyageId && a.CrewMemberId == crewMemberId, cancellationToken))
        {
            throw new InvalidOperationException("This crew member is already assigned to this voyage.");
        }

        var voyageWindow = await _db.Voyages.AsNoTracking()
            .Where(v => v.VoyageId == voyageId)
            .Select(v => new { v.DepartureDate, v.ArrivalDate })
            .FirstAsync(cancellationToken);

        if (assignmentStart < voyageWindow.DepartureDate.Date || assignmentEnd > voyageWindow.ArrivalDate.Date)
        {
            throw new InvalidOperationException("Assignment window must fall inside the voyage window.");
        }

        var overlapping = await (
            from a in _db.VoyageAssignments.AsNoTracking()
            join v in _db.Voyages.AsNoTracking() on a.VoyageId equals v.VoyageId
            where a.CrewMemberId == crewMemberId && v.Status != "Cancelled"
                && assignmentStart <= a.AssignmentEnd && a.AssignmentStart <= assignmentEnd
            select a
            ).AnyAsync(cancellationToken);

        if (overlapping)
        {
            throw new InvalidOperationException("Crew member has overlapping voyage assignments.");
        }

        var certified = await _db.CrewCertifications.AsNoTracking()
            .AnyAsync(c => c.CrewMemberId == crewMemberId && c.IssueDate <= assignmentStart && c.ExpiryDate >= assignmentEnd, cancellationToken);

        if (!certified)
        {
            throw new InvalidOperationException("Assignment requires a certification valid for its full window.");
        }

        _db.VoyageAssignments.Add(new VoyageAssignment
        {
            VoyageId = voyageId,
            CrewMemberId = crewMemberId,
            AssignedRole = assignedRole,
            AssignmentStart = assignmentStart,
            AssignmentEnd = assignmentEnd
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAssignmentAsync(int voyageAssignmentId, CancellationToken cancellationToken = default)
    {
        var assignment = await _db.VoyageAssignments.FirstOrDefaultAsync(a => a.VoyageAssignmentId == voyageAssignmentId, cancellationToken)
            ?? throw new InvalidOperationException("Assignment not found.");
        _db.VoyageAssignments.Remove(assignment);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidateScheduleAsync(Voyage voyage, CancellationToken cancellationToken)
    {
        if (voyage.ArrivalDate <= voyage.DepartureDate)
        {
            throw new InvalidOperationException("Arrival must be after departure.");
        }

        if (await _db.Voyages.AnyAsync(v => v.VoyageCode == voyage.VoyageCode && v.VoyageId != voyage.VoyageId, cancellationToken))
        {
            throw new InvalidOperationException("A voyage with this code already exists.");
        }

        if (!await _db.Routes.AnyAsync(r => r.RouteId == voyage.RouteId, cancellationToken))
        {
            throw new InvalidOperationException("Route not found.");
        }

        if (!await _db.Vessels.AnyAsync(v => v.VesselId == voyage.VesselId, cancellationToken))
        {
            throw new InvalidOperationException("Vessel not found.");
        }

        var overlapping = await _db.Voyages.AsNoTracking()
            .AnyAsync(v => v.VesselId == voyage.VesselId && v.VoyageId != voyage.VoyageId && v.Status != "Cancelled" && voyage.Status != "Cancelled"
                && voyage.DepartureDate < v.ArrivalDate && v.DepartureDate < voyage.ArrivalDate, cancellationToken);

        if (overlapping)
        {
            throw new InvalidOperationException("Voyage windows overlap for the same vessel.");
        }
    }
}
