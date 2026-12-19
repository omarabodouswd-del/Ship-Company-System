using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface ICrewService
{
    Task<List<CrewListRow>> ListCrewAsync(CancellationToken cancellationToken = default);
    Task<CrewDetailRow?> GetCrewDetailAsync(int crewMemberId, CancellationToken cancellationToken = default);
    Task<CrewMember> SaveCrewAsync(CrewMember crewMember, CancellationToken cancellationToken = default);
    Task<List<CertificationRow>> ListCertificationsAsync(int? crewMemberId, CancellationToken cancellationToken = default);
    Task<CertificationRow?> GetCertificationRowAsync(int crewCertificationId, CancellationToken cancellationToken = default);
    Task<CrewCertification> SaveCertificationAsync(CrewCertification certification, CancellationToken cancellationToken = default);
    Task ReleaseAssignmentAsync(int voyageAssignmentId, CancellationToken cancellationToken = default);
}
