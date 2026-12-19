using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface IVoyageService
{
    Task<IReadOnlyList<VoyageScheduleRow>> ListAsync(CancellationToken cancellationToken = default);
    Task<Voyage?> GetAsync(int voyageId, CancellationToken cancellationToken = default);
    Task<Voyage> ScheduleAsync(int routeId, int vesselId, int scheduledByAdminId, DateTime departureDate, DateTime arrivalDate, CancellationToken cancellationToken = default);
    Task UpdateScheduleAsync(int voyageId, int routeId, int vesselId, DateTime departureDate, DateTime arrivalDate, CancellationToken cancellationToken = default);
    Task TransitionAsync(int voyageId, string toStatus, CancellationToken cancellationToken = default);
    Task ApproveDepartureAsync(int voyageId, int agentUserId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AssignmentRow>> ListAssignmentsAsync(int voyageId, CancellationToken cancellationToken = default);
    Task AssignCrewAsync(int voyageId, int crewMemberId, string assignedRole, DateTime assignedOn, CancellationToken cancellationToken = default);
    Task RemoveAssignmentAsync(int voyageId, int crewMemberId, CancellationToken cancellationToken = default);
}
