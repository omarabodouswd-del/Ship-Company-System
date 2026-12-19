using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class IncidentService : IIncidentService
{
    private static readonly string[] Severities = { "Low", "Medium", "High", "Critical" };
    private readonly ShipCompanyDbContext _db;

    public IncidentService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<List<IncidentListRow>> ListIncidentsAsync(int? portId, CancellationToken cancellationToken = default)
    {
        var query = _db.PortIncidents.AsNoTracking()
            .Join(_db.Ports, i => i.PortId, p => p.PortId, (i, p) => new { i, p })
            .Join(_db.PortAgents, x => x.i.ReportedByAgentID, a => a.UserId, (x, a) => new { x.i, x.p, a })
            .Join(_db.Users, x => x.a.UserId, u => u.UserId, (x, u) => new { x.i, x.p, u });
        if (portId is > 0)
        {
            query = query.Where(x => x.i.PortId == portId);
        }

        return await query
            .OrderByDescending(x => x.i.IncidentDate)
            .Select(x => new IncidentListRow
            {
                IncidentId = x.i.IncidentId,
                PortId = x.i.PortId,
                PortName = x.p.Name,
                ShipmentId = x.i.ShipmentId,
                ShipmentLabel = null,
                IncidentDate = x.i.IncidentDate,
                IncidentType = x.i.IncidentType,
                Severity = x.i.Severity,
                Description = x.i.Description,
                ReportedByAgentName = x.u.FullName
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IncidentListRow?> GetIncidentRowAsync(int incidentId, CancellationToken cancellationToken = default)
    {
        return await ListIncidentsAsync(null, cancellationToken)
            .ContinueWith(t => t.Result.FirstOrDefault(i => i.IncidentId == incidentId), cancellationToken);
    }

    public async Task<PortIncident> SaveIncidentAsync(PortIncident incident, CancellationToken cancellationToken = default)
    {
        if (!await _db.Ports.AnyAsync(p => p.PortId == incident.PortId, cancellationToken))
        {
            throw new InvalidOperationException("Port not found.");
        }

        if (!await _db.PortAgents.AnyAsync(a => a.UserId == incident.ReportedByAgentID, cancellationToken))
        {
            throw new InvalidOperationException("A reporting port agent is required.");
        }

        if (incident.ShipmentId is > 0 && !await _db.Shipments.AnyAsync(s => s.ShipmentId == incident.ShipmentId, cancellationToken))
        {
            throw new InvalidOperationException("Shipment not found.");
        }

        if (string.IsNullOrWhiteSpace(incident.IncidentType))
        {
            throw new InvalidOperationException("The incident type is required.");
        }

        if (!Severities.Contains(incident.Severity))
        {
            throw new InvalidOperationException("Unknown severity.");
        }

        if (incident.IncidentDate == default)
        {
            throw new InvalidOperationException("The incident date is required.");
        }

        if (incident.IncidentId == 0)
        {
            _db.PortIncidents.Add(incident);
        }
        else
        {
            var existing = await _db.PortIncidents.FirstOrDefaultAsync(i => i.IncidentId == incident.IncidentId, cancellationToken)
                ?? throw new InvalidOperationException("Incident not found.");
            existing.PortId = incident.PortId;
            existing.ReportedByAgentID = incident.ReportedByAgentID;
            existing.ShipmentId = incident.ShipmentId;
            existing.IncidentType = incident.IncidentType;
            existing.Description = incident.Description;
            existing.IncidentDate = incident.IncidentDate;
            existing.Severity = incident.Severity;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return incident;
    }
}
