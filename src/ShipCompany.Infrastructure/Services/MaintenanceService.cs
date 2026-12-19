using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class MaintenanceService : IMaintenanceService
{
    private static readonly string[] MaintenanceTypes = { "Engine", "Hull", "Electrical", "Safety", "Docking", "Other" };
    private static readonly string[] MaintenanceStatuses = { "Scheduled", "InProgress", "Completed", "Cancelled" };
    private static readonly Dictionary<string, string[]> MaintenanceTransitions = new()
    {
        ["Scheduled"] = new[] { "InProgress", "Completed", "Cancelled" },
        ["InProgress"] = new[] { "Completed", "Cancelled" },
        ["Completed"] = Array.Empty<string>(),
        ["Cancelled"] = Array.Empty<string>(),
    };

    private readonly ShipCompanyDbContext _db;
    private readonly IRepository<Maintenance> _maintenance;
    private readonly IRepository<Vessel> _vessels;

    public MaintenanceService(IRepository<Maintenance> maintenance, IRepository<Vessel> vessels, ShipCompanyDbContext db)
    {
        _maintenance = maintenance;
        _vessels = vessels;
        _db = db;
    }

    public async Task<List<MaintenanceListRow>> ListMaintenanceAsync(int? vesselId, CancellationToken cancellationToken = default)
    {
        var vessels = await _vessels.ListAsync(null, cancellationToken);
        var records = await _maintenance.ListAsync(
            vesselId is null ? null : m => m.VesselId == vesselId, cancellationToken);
        return records
            .Select(m => new MaintenanceListRow
            {
                MaintenanceId = m.MaintenanceId,
                VesselId = m.VesselId,
                VesselName = vessels.FirstOrDefault(v => v.VesselId == m.VesselId)?.Name ?? string.Empty,
                MaintenanceType = m.MaintenanceType,
                Description = m.Description,
                StartDate = m.StartDate,
                EndDate = m.EndDate,
                Cost = m.Cost,
                Status = m.Status,
            })
            .OrderByDescending(m => m.StartDate)
            .ToList();
    }

    public async Task<MaintenanceListRow?> GetMaintenanceRowAsync(int maintenanceId, CancellationToken cancellationToken = default)
    {
        var rows = await ListMaintenanceAsync(null, cancellationToken);
        return rows.FirstOrDefault(m => m.MaintenanceId == maintenanceId);
    }

    public async Task<Maintenance> SaveMaintenanceAsync(Maintenance maintenance, CancellationToken cancellationToken = default)
    {
        if (maintenance.VesselId == 0 || await _vessels.GetAsync(maintenance.VesselId, cancellationToken) is null)
        {
            throw new InvalidOperationException("Vessel not found.");
        }

        if (!MaintenanceTypes.Contains(maintenance.MaintenanceType))
        {
            throw new InvalidOperationException("Unknown maintenance type.");
        }

        if (string.IsNullOrWhiteSpace(maintenance.Description))
        {
            throw new InvalidOperationException("Maintenance description is required.");
        }

        if (maintenance.Cost < 0)
        {
            throw new InvalidOperationException("Maintenance cost must not be negative.");
        }

        if (maintenance.EndDate is not null && maintenance.EndDate < maintenance.StartDate)
        {
            throw new InvalidOperationException("Maintenance end date must not precede the start date.");
        }

        if (!MaintenanceStatuses.Contains(maintenance.Status))
        {
            throw new InvalidOperationException("Unknown maintenance status.");
        }

        if (maintenance.MaintenanceId == 0)
        {
            await _maintenance.AddAsync(maintenance, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return maintenance;
        }

        var existing = await _maintenance.GetAsync(maintenance.MaintenanceId, cancellationToken);
        if (existing is null)
        {
            throw new InvalidOperationException("Maintenance record not found.");
        }

        if (existing.Status != maintenance.Status
            && !MaintenanceTransitions[existing.Status].Contains(maintenance.Status))
        {
            throw new InvalidOperationException("Invalid maintenance status transition.");
        }

        existing.VesselId = maintenance.VesselId;
        existing.MaintenanceType = maintenance.MaintenanceType;
        existing.Description = maintenance.Description;
        existing.StartDate = maintenance.StartDate;
        existing.EndDate = maintenance.EndDate;
        existing.Cost = maintenance.Cost;
        existing.Status = maintenance.Status;
        _maintenance.Update(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task ReviewMaintenanceAsync(int maintenanceId, string decision, DateTime? newStartDate, DateTime? newEndDate, CancellationToken cancellationToken = default)
    {
        var existing = await _maintenance.GetAsync(maintenanceId, cancellationToken);
        if (existing is null)
        {
            throw new InvalidOperationException("Maintenance record not found.");
        }

        switch (decision)
        {
            case "Approve":
                if (existing.Status != "Scheduled")
                {
                    throw new InvalidOperationException("Only scheduled maintenance can be approved.");
                }

                existing.Status = "InProgress";
                break;
            case "Reject":
                if (existing.Status != "Scheduled" && existing.Status != "InProgress")
                {
                    throw new InvalidOperationException("Only scheduled or in-progress maintenance can be rejected.");
                }

                existing.Status = "Cancelled";
                break;
            case "Reschedule":
                if (existing.Status != "Scheduled")
                {
                    throw new InvalidOperationException("Only scheduled maintenance can be rescheduled.");
                }

                if (newStartDate is null || (newEndDate is not null && newEndDate < newStartDate))
                {
                    throw new InvalidOperationException("Reschedule requires a valid new date window.");
                }

                existing.StartDate = newStartDate.Value.Date;
                existing.EndDate = newEndDate?.Date;
                break;
            default:
                throw new InvalidOperationException("Unknown maintenance decision.");
        }

        _maintenance.Update(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
