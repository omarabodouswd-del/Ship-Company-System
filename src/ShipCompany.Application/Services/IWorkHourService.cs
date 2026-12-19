using ShipCompany.Application.Models;

namespace ShipCompany.Application.Services;

public interface IWorkHourService
{
    Task<List<CrewAssignmentRow>> ListAsync(int? crewMemberId, CancellationToken cancellationToken = default);
    Task<CrewAssignmentRow?> GetRowAsync(int crewMemberId, int voyageId, CancellationToken cancellationToken = default);
    Task SaveHoursAsync(int crewMemberId, int voyageId, decimal hoursWorked, CancellationToken cancellationToken = default);
}
