using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class WorkHourService : IWorkHourService
{
    private readonly ShipCompanyDbContext _db;

    public WorkHourService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<List<CrewAssignmentRow>> ListAsync(int? crewMemberId, CancellationToken cancellationToken = default)
    {
        var query = _db.CrewAssignments.AsNoTracking()
            .Join(_db.CrewMembers, a => a.CrewMemberId, c => c.CrewMemberId, (a, c) => new { a, c })
            .Join(_db.Voyages, x => x.a.VoyageId, v => v.VoyageId, (x, v) => new { x.a, x.c, v })
            .Join(_db.Routes, x => x.v.RouteId, r => r.RouteId, (x, r) => new { x.a, x.c, x.v, r })
            .Join(_db.Vessels, x => x.v.VesselId, s => s.VesselId, (x, s) => new { x.a, x.c, x.v, x.r, s });
        if (crewMemberId is > 0)
        {
            query = query.Where(x => x.a.CrewMemberId == crewMemberId);
        }

        return await query
            .OrderBy(x => x.c.FullName)
            .Select(x => new CrewAssignmentRow
            {
                CrewMemberId = x.a.CrewMemberId,
                CrewName = x.c.FullName,
                VoyageId = x.a.VoyageId,
                VoyageLabel = "Voyage " + x.a.VoyageId + " · " + x.r.Name + " · " + x.s.Name,
                Role = x.a.Role,
                AssignedOn = x.a.AssignedOn,
                HoursWorked = x.a.HoursWorked
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<CrewAssignmentRow?> GetRowAsync(int crewMemberId, int voyageId, CancellationToken cancellationToken = default)
    {
        var rows = await ListAsync(crewMemberId, cancellationToken);
        return rows.FirstOrDefault(r => r.VoyageId == voyageId);
    }

    public async Task SaveHoursAsync(int crewMemberId, int voyageId, decimal hoursWorked, CancellationToken cancellationToken = default)
    {
        var assignment = await _db.CrewAssignments.FirstOrDefaultAsync(a => a.CrewMemberId == crewMemberId && a.VoyageId == voyageId, cancellationToken)
            ?? throw new InvalidOperationException("Crew assignment not found.");

        if (hoursWorked < 0 || hoursWorked > 24)
        {
            throw new InvalidOperationException("Work hours must be between 0 and 24.");
        }

        assignment.HoursWorked = hoursWorked;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
