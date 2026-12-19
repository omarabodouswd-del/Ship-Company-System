using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class MaintenanceService : IMaintenanceService
{
    private static readonly string[] Statuses = { "Requested", "Scheduled", "In Progress", "Completed", "Rejected" };

    private static readonly Dictionary<string, string[]> Transitions = new()
    {
        ["Requested"] = new[] { "Scheduled", "Rejected" },
        ["Scheduled"] = new[] { "In Progress", "Completed", "Rejected" },
        ["In Progress"] = new[] { "Completed" }
    };

    private readonly ShipCompanyDbContext _db;

    public MaintenanceService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<List<MaintenanceListRow>> ListMaintenanceAsync(int? vesselId, CancellationToken cancellationToken = default)
    {
        var query = _db.MaintenanceRecords.AsNoTracking()
            .Join(_db.Vessels, m => m.VesselId, v => v.VesselId, (m, v) => new { m, v })
            .Join(_db.Admins, x => x.m.ReviewedByAdminID, a => a.UserId, (x, a) => new { x.m, x.v, a })
            .Join(_db.Users, x => x.a.UserId, u => u.UserId, (x, u) => new { x.m, x.v, u });
        if (vesselId is > 0)
        {
            query = query.Where(x => x.m.VesselId == vesselId);
        }

        return await query
            .OrderByDescending(x => x.m.RequestDate)
            .Select(x => new MaintenanceListRow
            {
                MaintenanceId = x.m.MaintenanceId,
                VesselId = x.m.VesselId,
                VesselName = x.v.Name,
                Description = x.m.Description,
                RequestDate = x.m.RequestDate,
                ScheduledDate = x.m.ScheduledDate,
                CompletionDate = x.m.CompletionDate,
                Cost = x.m.Cost,
                Status = x.m.Status,
                ReviewedByName = x.u.FullName,
                ReviewedOn = x.m.ReviewedOn
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<MaintenanceListRow?> GetMaintenanceRowAsync(int maintenanceId, CancellationToken cancellationToken = default)
    {
        var rows = await ListMaintenanceAsync(null, cancellationToken);
        return rows.FirstOrDefault(m => m.MaintenanceId == maintenanceId);
    }

    public async Task<MaintenanceRecord> SaveMaintenanceAsync(MaintenanceRecord maintenance, CancellationToken cancellationToken = default)
    {
        if (!await _db.Vessels.AnyAsync(v => v.VesselId == maintenance.VesselId, cancellationToken))
        {
            throw new InvalidOperationException("Vessel not found.");
        }

        if (!await _db.Admins.AnyAsync(a => a.UserId == maintenance.ReviewedByAdminID, cancellationToken))
        {
            throw new InvalidOperationException("Admin not found.");
        }

        if (maintenance.RequestDate == default)
        {
            throw new InvalidOperationException("The request date is required.");
        }

        if (maintenance.Cost < 0)
        {
            throw new InvalidOperationException("The cost must be zero or more.");
        }

        if (!Statuses.Contains(maintenance.Status))
        {
            throw new InvalidOperationException("Invalid maintenance status.");
        }

        if (maintenance.MaintenanceId == 0)
        {
            _db.MaintenanceRecords.Add(maintenance);
        }
        else
        {
            var existing = await _db.MaintenanceRecords.FirstOrDefaultAsync(m => m.MaintenanceId == maintenance.MaintenanceId, cancellationToken)
                ?? throw new InvalidOperationException("Maintenance record not found.");
            existing.VesselId = maintenance.VesselId;
            existing.ReviewedByAdminID = maintenance.ReviewedByAdminID;
            existing.Description = maintenance.Description;
            existing.RequestDate = maintenance.RequestDate;
            existing.ScheduledDate = maintenance.ScheduledDate;
            existing.CompletionDate = maintenance.CompletionDate;
            existing.Cost = maintenance.Cost;
            existing.Status = maintenance.Status;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return maintenance;
    }

    public async Task ReviewMaintenanceAsync(int maintenanceId, string decision, DateTime? newScheduledDate, DateTime? newCompletionDate, int reviewedByAdminId, CancellationToken cancellationToken = default)
    {
        var record = await _db.MaintenanceRecords.FirstOrDefaultAsync(m => m.MaintenanceId == maintenanceId, cancellationToken)
            ?? throw new InvalidOperationException("Maintenance record not found.");

        if (!await _db.Admins.AnyAsync(a => a.UserId == reviewedByAdminId, cancellationToken))
        {
            throw new InvalidOperationException("Admin not found.");
        }

        var target = (decision ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "schedule" => "Scheduled",
            "start" => "In Progress",
            "complete" => "Completed",
            "reject" => "Rejected",
            _ => throw new InvalidOperationException("Invalid maintenance status transition.")
        };

        if (!Transitions.TryGetValue(record.Status, out var allowed) || !allowed.Contains(target))
        {
            throw new InvalidOperationException("Invalid maintenance status transition.");
        }

        if (target == "Scheduled" && newScheduledDate is null)
        {
            throw new InvalidOperationException("The scheduled date is required.");
        }

        if (target == "Completed" && newCompletionDate is null)
        {
            throw new InvalidOperationException("The completion date is required.");
        }

        record.Status = target;
        record.ScheduledDate = target == "Scheduled" ? newScheduledDate?.Date : record.ScheduledDate;
        record.CompletionDate = target == "Completed" ? newCompletionDate?.Date : record.CompletionDate;
        record.ReviewedByAdminID = reviewedByAdminId;
        record.ReviewedOn = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }
}
