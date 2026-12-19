using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public sealed class WorkHourRow
{
    public int WorkHourId { get; set; }
    public int CrewMemberId { get; set; }
    public string CrewName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public DateTime WorkDate { get; set; }
    public decimal HoursWorked { get; set; }
    public string? TaskDescription { get; set; }
}

public interface IWorkHourService
{
    Task<List<WorkHourRow>> ListAsync(int? crewMemberId, CancellationToken cancellationToken = default);
    Task<WorkHourRow?> GetRowAsync(int workHourId, CancellationToken cancellationToken = default);
    Task<WorkHour> SaveAsync(WorkHour workHour, CancellationToken cancellationToken = default);
}
