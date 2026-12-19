using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public class FleetService : IFleetService
{
    private readonly ShipCompanyDbContext _db;

    public FleetService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<List<VesselCertificateRow>> ListVesselCertificatesAsync(int? vesselId, CancellationToken cancellationToken = default)
    {
        var query =
            from c in _db.VesselCertificates.AsNoTracking()
            join v in _db.Vessels.AsNoTracking() on c.VesselId equals v.VesselId
            where vesselId == null || c.VesselId == vesselId
            orderby c.ExpiryDate
            select new VesselCertificateRow
            {
                VesselCertificateId = c.VesselCertificateId,
                VesselId = c.VesselId,
                VesselName = v.Name,
                CertificateName = c.CertificateName,
                CertificateCode = c.CertificateCode,
                IssuingAuthority = c.IssuingAuthority,
                IssueDate = c.IssueDate,
                ExpiryDate = c.ExpiryDate,
            };

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<VesselCertificateRow?> GetVesselCertificateRowAsync(int vesselCertificateId, CancellationToken cancellationToken = default)
    {
        return (await ListVesselCertificatesAsync(null, cancellationToken))
            .FirstOrDefault(c => c.VesselCertificateId == vesselCertificateId);
    }

    public async Task<VesselCertificate> SaveVesselCertificateAsync(VesselCertificate certificate, CancellationToken cancellationToken = default)
    {
        if (certificate.VesselId == 0 || !await _db.Vessels.AnyAsync(v => v.VesselId == certificate.VesselId, cancellationToken))
        {
            throw new InvalidOperationException("Vessel not found.");
        }

        if (string.IsNullOrWhiteSpace(certificate.CertificateName))
        {
            throw new InvalidOperationException("Certificate name is required.");
        }

        if (string.IsNullOrWhiteSpace(certificate.IssuingAuthority))
        {
            throw new InvalidOperationException("Issuing authority is required.");
        }

        if (certificate.ExpiryDate <= certificate.IssueDate)
        {
            throw new InvalidOperationException("Certificate expiry date must be later than the issue date.");
        }

        if (certificate.VesselCertificateId == 0)
        {
            var sequence = await _db.VesselCertificates.CountAsync(cancellationToken) + 1;
            certificate.CertificateCode = $"VC-{DateTime.UtcNow:yyyy}-{sequence:0000}";
            _db.VesselCertificates.Add(certificate);
            await _db.SaveChangesAsync(cancellationToken);
            return certificate;
        }

        var existing = await _db.VesselCertificates.FirstOrDefaultAsync(c => c.VesselCertificateId == certificate.VesselCertificateId, cancellationToken);
        if (existing is null)
        {
            throw new InvalidOperationException("Vessel certificate not found.");
        }

        existing.CertificateName = certificate.CertificateName;
        existing.IssuingAuthority = certificate.IssuingAuthority;
        existing.IssueDate = certificate.IssueDate;
        existing.ExpiryDate = certificate.ExpiryDate;
        await _db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task<IReadOnlyList<VesselListRow>> ListVesselsAsync(CancellationToken cancellationToken = default)
    {
        var query =
            from v in _db.Vessels.AsNoTracking()
            join t in _db.VesselTypes.AsNoTracking() on v.VesselTypeId equals t.VesselTypeId
            join p in _db.Ports.AsNoTracking() on v.HomePortId equals p.PortId
            orderby v.Name
            select new VesselListRow(v.VesselId, v.Name, v.IMOCode, t.Name, p.Name, v.CapacityTons, v.CapacityVolumeM3, v.BuildYear, v.Status);

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Vessel?> GetVesselAsync(int vesselId, CancellationToken cancellationToken = default)
    {
        return await _db.Vessels.AsNoTracking().FirstOrDefaultAsync(v => v.VesselId == vesselId, cancellationToken);
    }

    public async Task SaveVesselAsync(Vessel vessel, CancellationToken cancellationToken = default)
    {
        if (vessel.CapacityTons <= 0 || vessel.CapacityVolumeM3 <= 0)
        {
            throw new InvalidOperationException("Vessel capacities must be positive.");
        }

        if (vessel.BuildYear < 1990 || vessel.BuildYear > 2026)
        {
            throw new InvalidOperationException("Build year must be between 1990 and 2026.");
        }

        if (vessel.Status is not ("Active" or "UnderMaintenance" or "Retired"))
        {
            throw new InvalidOperationException("Status must be Active, UnderMaintenance, or Retired.");
        }

        if (await _db.Vessels.AnyAsync(v => v.Name == vessel.Name && v.VesselId != vessel.VesselId, cancellationToken))
        {
            throw new InvalidOperationException("A vessel with this name already exists.");
        }

        if (await _db.Vessels.AnyAsync(v => v.IMOCode == vessel.IMOCode && v.VesselId != vessel.VesselId, cancellationToken))
        {
            throw new InvalidOperationException("A vessel with this IMO code already exists.");
        }

        if (!await _db.VesselTypes.AnyAsync(t => t.VesselTypeId == vessel.VesselTypeId, cancellationToken))
        {
            throw new InvalidOperationException("Vessel type not found.");
        }

        if (!await _db.Ports.AnyAsync(p => p.PortId == vessel.HomePortId, cancellationToken))
        {
            throw new InvalidOperationException("Home port not found.");
        }

        if (vessel.VesselId == 0)
        {
            _db.Vessels.Add(vessel);
        }
        else
        {
            _db.Vessels.Update(vessel);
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
        if (await _db.Ports.AnyAsync(p => p.Code == port.Code && p.PortId != port.PortId, cancellationToken))
        {
            throw new InvalidOperationException("A port with this code already exists.");
        }

        if (await _db.Ports.AnyAsync(p => p.Name == port.Name && p.City == port.City && p.PortId != port.PortId, cancellationToken))
        {
            throw new InvalidOperationException("A port with this name and city already exists.");
        }

        if (port.PortId == 0)
        {
            _db.Ports.Add(port);
        }
        else
        {
            _db.Ports.Update(port);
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
        if (await _db.VesselTypes.AnyAsync(t => t.Name == vesselType.Name && t.VesselTypeId != vesselType.VesselTypeId, cancellationToken))
        {
            throw new InvalidOperationException("A vessel type with this name already exists.");
        }

        if (vesselType.VesselTypeId == 0)
        {
            _db.VesselTypes.Add(vesselType);
        }
        else
        {
            _db.VesselTypes.Update(vesselType);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
