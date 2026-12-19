using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;

namespace ShipCompany.Application.Services;

public interface ICrewService
{
    Task<List<CrewListRow>> ListCrewAsync(CancellationToken cancellationToken = default);
    Task<CrewDetailRow?> GetCrewDetailAsync(int crewMemberId, CancellationToken cancellationToken = default);
    Task<CrewMember> SaveCrewAsync(CrewMember crewMember, CancellationToken cancellationToken = default);
    Task<List<CertificationRow>> ListCertificationsAsync(int? crewMemberId, CancellationToken cancellationToken = default);
    Task<CertificationRow?> GetCertificationRowAsync(int certificationId, CancellationToken cancellationToken = default);
    Task<Certification> SaveCertificationAsync(Certification certification, CancellationToken cancellationToken = default);
    Task AssignCrewAsync(int crewMemberId, int voyageId, string role, DateTime assignedOn, CancellationToken cancellationToken = default);
    Task ReleaseAssignmentAsync(int crewMemberId, int voyageId, CancellationToken cancellationToken = default);
}
