using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface IFleetService
{
    Task<IReadOnlyList<VesselListRow>> ListVesselsAsync(CancellationToken cancellationToken = default);
    Task<List<VesselCertificateRow>> ListVesselCertificatesAsync(int? vesselId, CancellationToken cancellationToken = default);
    Task<VesselCertificateRow?> GetVesselCertificateRowAsync(int vesselCertificateId, CancellationToken cancellationToken = default);
    Task<VesselCertificate> SaveVesselCertificateAsync(VesselCertificate certificate, CancellationToken cancellationToken = default);
    Task<Vessel?> GetVesselAsync(int vesselId, CancellationToken cancellationToken = default);
    Task SaveVesselAsync(Vessel vessel, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Port>> ListPortsAsync(CancellationToken cancellationToken = default);
    Task<Port?> GetPortAsync(int portId, CancellationToken cancellationToken = default);
    Task SavePortAsync(Port port, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VesselType>> ListVesselTypesAsync(CancellationToken cancellationToken = default);
    Task<VesselType?> GetVesselTypeAsync(int vesselTypeId, CancellationToken cancellationToken = default);
    Task SaveVesselTypeAsync(VesselType vesselType, CancellationToken cancellationToken = default);
}
