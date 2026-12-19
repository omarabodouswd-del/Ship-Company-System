using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface IIncidentService
{
    Task<List<IncidentListRow>> ListIncidentsAsync(int? portId, CancellationToken cancellationToken = default);
    Task<IncidentListRow?> GetIncidentRowAsync(int incidentId, CancellationToken cancellationToken = default);
    Task<PortIncident> SaveIncidentAsync(PortIncident incident, CancellationToken cancellationToken = default);
}
