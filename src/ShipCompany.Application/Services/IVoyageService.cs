using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface IVoyageService
{
    Task<IReadOnlyList<VoyageScheduleRow>> ListAsync(CancellationToken cancellationToken = default);
    Task<Voyage?> GetAsync(int voyageId, CancellationToken cancellationToken = default);
    Task<Voyage> ScheduleAsync(string voyageCode, int routeId, int vesselId, DateTime departureDate, DateTime arrivalDate, CancellationToken cancellationToken = default);
    Task UpdateScheduleAsync(int voyageId, string voyageCode, int routeId, int vesselId, DateTime departureDate, DateTime arrivalDate, CancellationToken cancellationToken = default);
    Task TransitionAsync(int voyageId, string toStatus, CancellationToken cancellationToken = default);
    Task ApproveDepartureAsync(int voyageId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AssignmentRow>> ListAssignmentsAsync(int voyageId, CancellationToken cancellationToken = default);
    Task AssignCrewAsync(int voyageId, int crewMemberId, string assignedRole, DateTime assignmentStart, DateTime assignmentEnd, CancellationToken cancellationToken = default);
    Task RemoveAssignmentAsync(int voyageAssignmentId, CancellationToken cancellationToken = default);
}
