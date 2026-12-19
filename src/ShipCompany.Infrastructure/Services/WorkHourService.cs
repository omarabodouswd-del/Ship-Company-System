using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class WorkHourService : IWorkHourService
{
    private readonly IRepository<WorkHour> _workHours;
    private readonly IRepository<CrewMember> _crew;
    private readonly ShipCompanyDbContext _db;

    public WorkHourService(IRepository<WorkHour> workHours, IRepository<CrewMember> crew, ShipCompanyDbContext db)
    {
        _workHours = workHours;
        _crew = crew;
        _db = db;
    }

    public async Task<List<WorkHourRow>> ListAsync(int? crewMemberId, CancellationToken cancellationToken = default)
    {
        var crews = await _crew.ListAsync(null, cancellationToken);
        var entries = await _workHours.ListAsync(
            crewMemberId is null ? null : w => w.CrewMemberId == crewMemberId, cancellationToken);
        return entries
            .Select(w => new WorkHourRow
            {
                WorkHourId = w.WorkHourId,
                CrewMemberId = w.CrewMemberId,
                CrewName = crews.FirstOrDefault(c => c.CrewMemberId == w.CrewMemberId)?.FullName ?? string.Empty,
                Position = crews.FirstOrDefault(c => c.CrewMemberId == w.CrewMemberId)?.Position ?? string.Empty,
                WorkDate = w.WorkDate,
                HoursWorked = w.HoursWorked,
                TaskDescription = w.TaskDescription,
            })
            .OrderByDescending(w => w.WorkDate)
            .ThenBy(w => w.CrewName)
            .ToList();
    }

    public async Task<WorkHourRow?> GetRowAsync(int workHourId, CancellationToken cancellationToken = default)
    {
        return (await ListAsync(null, cancellationToken)).FirstOrDefault(w => w.WorkHourId == workHourId);
    }

    public async Task<WorkHour> SaveAsync(WorkHour workHour, CancellationToken cancellationToken = default)
    {
        if (workHour.CrewMemberId == 0 || await _crew.GetAsync(workHour.CrewMemberId, cancellationToken) is null)
        {
            throw new InvalidOperationException("Crew member not found.");
        }

        if (workHour.WorkDate == default)
        {
            throw new InvalidOperationException("Work date is required.");
        }

        if (workHour.HoursWorked <= 0 || workHour.HoursWorked > 24)
        {
            throw new InvalidOperationException("Work hours must be greater than 0 and at most 24.");
        }

        if (await _workHours.AnyAsync(w => w.CrewMemberId == workHour.CrewMemberId && w.WorkDate == workHour.WorkDate && w.WorkHourId != workHour.WorkHourId, cancellationToken))
        {
            throw new InvalidOperationException("A work hour entry already exists for that crew member and date.");
        }

        if (workHour.WorkHourId == 0)
        {
            await _workHours.AddAsync(workHour, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return workHour;
        }

        var existing = await _workHours.GetAsync(workHour.WorkHourId, cancellationToken);
        if (existing is null)
        {
            throw new InvalidOperationException("Work hour entry not found.");
        }

        existing.CrewMemberId = workHour.CrewMemberId;
        existing.WorkDate = workHour.WorkDate;
        existing.HoursWorked = workHour.HoursWorked;
        existing.TaskDescription = workHour.TaskDescription;
        _workHours.Update(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return existing;
    }
}
