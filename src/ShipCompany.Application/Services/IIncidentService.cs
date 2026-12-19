using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface IIncidentService
{
    Task<List<IncidentListRow>> ListIncidentsAsync(int? vesselId, CancellationToken cancellationToken = default);
    Task<IncidentListRow?> GetIncidentRowAsync(int incidentId, CancellationToken cancellationToken = default);
    Task<Incident> SaveIncidentAsync(Incident incident, CancellationToken cancellationToken = default);
    Task CloseIncidentAsync(int incidentId, CancellationToken cancellationToken = default);
}
