using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class IncidentService : IIncidentService
{
    private static readonly string[] IncidentTypes = { "Collision", "Fire", "Mechanical", "Weather", "Security", "Other" };
    private static readonly string[] Severities = { "Low", "Medium", "High", "Critical" };
    private readonly ShipCompanyDbContext _db;
    private readonly IRepository<Incident> _incidents;
    private readonly IRepository<Vessel> _vessels;
    private readonly IRepository<Voyage> _voyages;

    public IncidentService(IRepository<Incident> incidents, IRepository<Vessel> vessels, IRepository<Voyage> voyages, ShipCompanyDbContext db)
    {
        _incidents = incidents;
        _vessels = vessels;
        _voyages = voyages;
        _db = db;
    }

    public async Task<List<IncidentListRow>> ListIncidentsAsync(int? vesselId, CancellationToken cancellationToken = default)
    {
        var vessels = await _vessels.ListAsync(null, cancellationToken);
        var voyages = await _voyages.ListAsync(null, cancellationToken);
        var records = await _incidents.ListAsync(
            vesselId is null ? null : i => i.VesselId == vesselId, cancellationToken);
        return records
            .Select(i => new IncidentListRow
            {
                IncidentId = i.IncidentId,
                IncidentCode = i.IncidentCode,
                VesselId = i.VesselId,
                VesselName = vessels.FirstOrDefault(v => v.VesselId == i.VesselId)?.Name ?? string.Empty,
                VoyageId = i.VoyageId,
                VoyageCode = voyages.FirstOrDefault(v => v.VoyageId == i.VoyageId)?.VoyageCode,
                IncidentDate = i.IncidentDate,
                IncidentType = i.IncidentType,
                Severity = i.Severity,
                Description = i.Description,
                IsResolved = i.IsResolved,
            })
            .OrderByDescending(i => i.IncidentDate)
            .ToList();
    }

    public async Task<IncidentListRow?> GetIncidentRowAsync(int incidentId, CancellationToken cancellationToken = default)
    {
        var rows = await ListIncidentsAsync(null, cancellationToken);
        return rows.FirstOrDefault(i => i.IncidentId == incidentId);
    }

    public async Task<Incident> SaveIncidentAsync(Incident incident, CancellationToken cancellationToken = default)
    {
        if (incident.VesselId == 0 || await _vessels.GetAsync(incident.VesselId, cancellationToken) is null)
        {
            throw new InvalidOperationException("Vessel not found.");
        }

        if (incident.VoyageId is not null && await _voyages.GetAsync(incident.VoyageId.Value, cancellationToken) is null)
        {
            throw new InvalidOperationException("Voyage not found.");
        }

        if (!IncidentTypes.Contains(incident.IncidentType))
        {
            throw new InvalidOperationException("Unknown incident type.");
        }

        if (!Severities.Contains(incident.Severity))
        {
            throw new InvalidOperationException("Unknown incident severity.");
        }

        if (string.IsNullOrWhiteSpace(incident.Description))
        {
            throw new InvalidOperationException("Incident description is required.");
        }

        if (incident.IncidentId == 0)
        {
            incident.IncidentCode = await NextCodeAsync(cancellationToken);
            await _incidents.AddAsync(incident, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return incident;
        }

        var existing = await _incidents.GetAsync(incident.IncidentId, cancellationToken);
        if (existing is null)
        {
            throw new InvalidOperationException("Incident not found.");
        }

        existing.VesselId = incident.VesselId;
        existing.VoyageId = incident.VoyageId;
        existing.IncidentDate = incident.IncidentDate;
        existing.IncidentType = incident.IncidentType;
        existing.Severity = incident.Severity;
        existing.Description = incident.Description;
        _incidents.Update(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task CloseIncidentAsync(int incidentId, CancellationToken cancellationToken = default)
    {
        var existing = await _incidents.GetAsync(incidentId, cancellationToken);
        if (existing is null)
        {
            throw new InvalidOperationException("Incident not found.");
        }

        existing.IsResolved = true;
        _incidents.Update(existing);
        await _db.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> NextCodeAsync(CancellationToken cancellationToken)
    {
        var all = await _incidents.ListAsync(null, cancellationToken);
        var sequence = all.Select(i => i.IncidentId).DefaultIfEmpty(0).Max() + 1;
        return $"INC-{DateTime.UtcNow:yyyy}-{sequence:0000}";
    }
}
