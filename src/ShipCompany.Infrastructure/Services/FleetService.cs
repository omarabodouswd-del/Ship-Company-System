using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class FleetService : IFleetService
{
    private static readonly string[] VesselStatuses = { "Active", "In Port", "Maintenance", "Laid Up", "Retired" };
    private readonly ShipCompanyDbContext _db;

    public FleetService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<VesselListRow>> ListVesselsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Vessels.AsNoTracking()
            .Join(_db.VesselTypes, v => v.VesselTypeId, t => t.VesselTypeId, (v, t) => new { v, t })
            .Join(_db.Admins, x => x.v.RegisteredByAdminID, a => a.UserId, (x, a) => new { x.v, x.t, a })
            .Join(_db.Users, x => x.a.UserId, u => u.UserId, (x, u) => new { x.v, x.t, u })
            .OrderBy(x => x.v.Name)
            .Select(x => new VesselListRow(
                x.v.VesselId,
                x.v.Name,
                x.v.IMOCode,
                x.t.Name,
                x.v.CapacityTons,
                x.v.CapacityVolumeM3,
                x.v.BuildYear,
                x.v.Status,
                x.u.FullName,
                x.v.RegisteredOn))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<VesselCertificateRow>> ListVesselCertificatesAsync(int? vesselId, CancellationToken cancellationToken = default)
    {
        var query = _db.VesselCertificates.AsNoTracking()
            .Join(_db.Vessels, c => c.VesselId, v => v.VesselId, (c, v) => new { c, v });
        if (vesselId is > 0)
        {
            query = query.Where(x => x.c.VesselId == vesselId);
        }

        return await query
            .OrderBy(x => x.c.ExpiryDate)
            .Select(x => new VesselCertificateRow
            {
                CertificateId = x.c.CertificateId,
                VesselId = x.c.VesselId,
                VesselName = x.v.Name,
                CertificateType = x.c.CertificateType,
                Insurer = x.c.Insurer,
                IssueDate = x.c.IssueDate,
                ExpiryDate = x.c.ExpiryDate
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<VesselCertificateRow?> GetVesselCertificateRowAsync(int certificateId, CancellationToken cancellationToken = default)
    {
        var rows = await ListVesselCertificatesAsync(null, cancellationToken);
        return rows.FirstOrDefault(c => c.CertificateId == certificateId);
    }

    public async Task<VesselCertificate> SaveVesselCertificateAsync(VesselCertificate certificate, CancellationToken cancellationToken = default)
    {
        if (!await _db.Vessels.AnyAsync(v => v.VesselId == certificate.VesselId, cancellationToken))
        {
            throw new InvalidOperationException("Vessel not found.");
        }

        if (string.IsNullOrWhiteSpace(certificate.CertificateType))
        {
            throw new InvalidOperationException("The certificate type is required.");
        }

        if (certificate.ExpiryDate.Date <= certificate.IssueDate.Date)
        {
            throw new InvalidOperationException("The expiry date must be after the issue date.");
        }

        if (certificate.CertificateId == 0)
        {
            _db.VesselCertificates.Add(certificate);
        }
        else
        {
            var existing = await _db.VesselCertificates.FirstOrDefaultAsync(c => c.CertificateId == certificate.CertificateId, cancellationToken)
                ?? throw new InvalidOperationException("Vessel certificate not found.");
            existing.VesselId = certificate.VesselId;
            existing.CertificateType = certificate.CertificateType;
            existing.Insurer = certificate.Insurer;
            existing.IssueDate = certificate.IssueDate;
            existing.ExpiryDate = certificate.ExpiryDate;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return certificate;
    }

    public async Task<Vessel?> GetVesselAsync(int vesselId, CancellationToken cancellationToken = default)
    {
        return await _db.Vessels.AsNoTracking().FirstOrDefaultAsync(v => v.VesselId == vesselId, cancellationToken);
    }

    public async Task SaveVesselAsync(Vessel vessel, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(vessel.Name))
        {
            throw new InvalidOperationException("The vessel name is required.");
        }

        if (string.IsNullOrWhiteSpace(vessel.IMOCode))
        {
            throw new InvalidOperationException("The IMO number is required.");
        }

        if (vessel.CapacityTons <= 0)
        {
            throw new InvalidOperationException("Vessel weight capacity must be greater than 0.");
        }

        if (vessel.CapacityVolumeM3 <= 0)
        {
            throw new InvalidOperationException("Vessel volume capacity must be greater than 0.");
        }

        if (vessel.BuildYear is < 1970 or > 2030)
        {
            throw new InvalidOperationException("The build year must be between 1970 and 2030.");
        }

        if (!VesselStatuses.Contains(vessel.Status))
        {
            throw new InvalidOperationException("Unknown vessel status.");
        }

        if (!await _db.VesselTypes.AnyAsync(t => t.VesselTypeId == vessel.VesselTypeId, cancellationToken))
        {
            throw new InvalidOperationException("Vessel type not found.");
        }

        if (!await _db.Admins.AnyAsync(a => a.UserId == vessel.RegisteredByAdminID, cancellationToken))
        {
            throw new InvalidOperationException("Admin not found.");
        }

        if (await _db.Vessels.AnyAsync(v => v.IMOCode == vessel.IMOCode && v.VesselId != vessel.VesselId, cancellationToken))
        {
            throw new InvalidOperationException("That IMO number is already registered.");
        }

        if (vessel.VesselId == 0)
        {
            vessel.RegisteredOn = DateTime.UtcNow;
            _db.Vessels.Add(vessel);
        }
        else
        {
            var existing = await _db.Vessels.FirstOrDefaultAsync(v => v.VesselId == vessel.VesselId, cancellationToken)
                ?? throw new InvalidOperationException("Vessel not found.");
            existing.Name = vessel.Name;
            existing.IMOCode = vessel.IMOCode;
            existing.CapacityTons = vessel.CapacityTons;
            existing.CapacityVolumeM3 = vessel.CapacityVolumeM3;
            existing.BuildYear = vessel.BuildYear;
            existing.Status = vessel.Status;
            existing.VesselTypeId = vessel.VesselTypeId;
            existing.RegisteredByAdminID = vessel.RegisteredByAdminID;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Port>> ListPortsAsync(CancellationToken cancellationToken = default)
    {
        return await _db.Ports.AsNoTracking().OrderBy(p => p.Name).ToListAsync(cancellationToken);
    }

    public async Task<Port?> GetPortAsync(int portId, CancellationToken cancellationToken = default)
    {
        return await _db.Ports.AsNoTracking().FirstOrDefaultAsync(p => p.PortId == portId, cancellationToken);
    }

    public async Task SavePortAsync(Port port, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(port.Name))
        {
            throw new InvalidOperationException("The port name is required.");
        }

        if (string.IsNullOrWhiteSpace(port.City))
        {
            throw new InvalidOperationException("The city is required.");
        }

        if (string.IsNullOrWhiteSpace(port.Country))
        {
            throw new InvalidOperationException("The country is required.");
        }

        if (port.Latitude is < -90 or > 90)
        {
            throw new InvalidOperationException("The latitude must be between -90 and 90.");
        }

        if (port.Longitude is < -180 or > 180)
        {
            throw new InvalidOperationException("The longitude must be between -180 and 180.");
        }

        if (await _db.Ports.AnyAsync(p => p.Name == port.Name && p.PortId != port.PortId, cancellationToken))
        {
            throw new InvalidOperationException("A port with that name already exists.");
        }

        if (port.PortId == 0)
        {
            _db.Ports.Add(port);
        }
        else
        {
            var existing = await _db.Ports.FirstOrDefaultAsync(p => p.PortId == port.PortId, cancellationToken)
                ?? throw new InvalidOperationException("Port not found.");
            existing.Name = port.Name;
            existing.City = port.City;
            existing.Country = port.Country;
            existing.Latitude = port.Latitude;
            existing.Longitude = port.Longitude;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<VesselType>> ListVesselTypesAsync(CancellationToken cancellationToken = default)
    {
        return await _db.VesselTypes.AsNoTracking().OrderBy(t => t.Name).ToListAsync(cancellationToken);
    }

    public async Task<VesselType?> GetVesselTypeAsync(int vesselTypeId, CancellationToken cancellationToken = default)
    {
        return await _db.VesselTypes.AsNoTracking().FirstOrDefaultAsync(t => t.VesselTypeId == vesselTypeId, cancellationToken);
    }

    public async Task SaveVesselTypeAsync(VesselType vesselType, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(vesselType.Name))
        {
            throw new InvalidOperationException("The vessel type name is required.");
        }

        if (await _db.VesselTypes.AnyAsync(t => t.Name == vesselType.Name && t.VesselTypeId != vesselType.VesselTypeId, cancellationToken))
        {
            throw new InvalidOperationException("A vessel type with that name already exists.");
        }

        if (vesselType.VesselTypeId == 0)
        {
            _db.VesselTypes.Add(vesselType);
        }
        else
        {
            var existing = await _db.VesselTypes.FirstOrDefaultAsync(t => t.VesselTypeId == vesselType.VesselTypeId, cancellationToken)
                ?? throw new InvalidOperationException("Vessel type not found.");
            existing.Name = vesselType.Name;
            existing.Description = vesselType.Description;
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
