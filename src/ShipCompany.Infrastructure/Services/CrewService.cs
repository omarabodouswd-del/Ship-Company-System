using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Abstractions;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class CrewService : ICrewService
{
    private static readonly string[] CrewStatuses = { "Active", "OnLeave", "Inactive" };
    private readonly ShipCompanyDbContext _db;
    private readonly IRepository<CrewMember> _crew;
    private readonly IRepository<CrewCertification> _certifications;
    private readonly IRepository<VoyageAssignment> _assignments;
    private readonly IRepository<Voyage> _voyages;

    public CrewService(
        IRepository<CrewMember> crew,
        IRepository<CrewCertification> certifications,
        IRepository<VoyageAssignment> assignments,
        IRepository<Voyage> voyages, ShipCompanyDbContext db)
    {
        _crew = crew;
        _certifications = certifications;
        _assignments = assignments;
        _voyages = voyages;
        _db = db;
    }

    public async Task<List<CrewListRow>> ListCrewAsync(CancellationToken cancellationToken = default)
    {
        var crews = await _crew.ListAsync(null, cancellationToken);
        var assignments = await _assignments.ListAsync(null, cancellationToken);
        return crews
            .Select(c => new CrewListRow
            {
                CrewMemberId = c.CrewMemberId,
                FullName = c.FullName,
                Nationality = c.Nationality,
                Position = c.Position,
                HireDate = c.HireDate,
                Status = c.Status,
                ActiveAssignments = assignments.Count(a => a.CrewMemberId == c.CrewMemberId),
            })
            .OrderBy(c => c.FullName)
            .ToList();
    }

    public async Task<CrewDetailRow?> GetCrewDetailAsync(int crewMemberId, CancellationToken cancellationToken = default)
    {
        var crew = await _crew.GetAsync(crewMemberId, cancellationToken);
        if (crew is null)
        {
            return null;
        }

        var certifications = await ListCertificationsAsync(crewMemberId, cancellationToken);
        var allAssignments = await _assignments.ListAsync(a => a.CrewMemberId == crewMemberId, cancellationToken);
        var allVoyages = await _voyages.ListAsync(null, cancellationToken);
        var assignments = allAssignments
            .Join(allVoyages, a => a.VoyageId, v => v.VoyageId, (a, v) => new CrewAssignmentRow
            {
                VoyageAssignmentId = a.VoyageAssignmentId,
                VoyageId = v.VoyageId,
                VoyageCode = v.VoyageCode,
                Role = a.AssignedRole,
                AssignmentStart = a.AssignmentStart,
                AssignmentEnd = a.AssignmentEnd,
            })
            .OrderByDescending(a => a.AssignmentStart)
            .ToList();

        return new CrewDetailRow
        {
            CrewMemberId = crew.CrewMemberId,
            FullName = crew.FullName,
            Nationality = crew.Nationality,
            Position = crew.Position,
            HireDate = crew.HireDate,
            PhoneNumber = crew.PhoneNumber,
            Status = crew.Status,
            Certifications = certifications,
            Assignments = assignments,
        };
    }

    public async Task<CrewMember> SaveCrewAsync(CrewMember crewMember, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(crewMember.FullName))
        {
            throw new InvalidOperationException("Crew member name is required.");
        }

        if (string.IsNullOrWhiteSpace(crewMember.Nationality))
        {
            throw new InvalidOperationException("Crew member nationality is required.");
        }

        if (string.IsNullOrWhiteSpace(crewMember.Position))
        {
            throw new InvalidOperationException("Crew member position is required.");
        }

        if (!CrewStatuses.Contains(crewMember.Status))
        {
            throw new InvalidOperationException("Unknown crew member status.");
        }

        if (crewMember.CrewMemberId == 0)
        {
            await _crew.AddAsync(crewMember, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return crewMember;
        }

        var existing = await _crew.GetAsync(crewMember.CrewMemberId, cancellationToken);
        if (existing is null)
        {
            throw new InvalidOperationException("Crew member not found.");
        }

        existing.FullName = crewMember.FullName;
        existing.Nationality = crewMember.Nationality;
        existing.Position = crewMember.Position;
        existing.HireDate = crewMember.HireDate;
        existing.PhoneNumber = crewMember.PhoneNumber;
        existing.Status = crewMember.Status;
        _crew.Update(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task<List<CertificationRow>> ListCertificationsAsync(int? crewMemberId, CancellationToken cancellationToken = default)
    {
        var crews = await _crew.ListAsync(null, cancellationToken);
        var certifications = await _certifications.ListAsync(
            crewMemberId is null ? null : c => c.CrewMemberId == crewMemberId, cancellationToken);
        return certifications
            .Select(c => new CertificationRow
            {
                CrewCertificationId = c.CrewCertificationId,
                CrewMemberId = c.CrewMemberId,
                CrewName = crews.FirstOrDefault(x => x.CrewMemberId == c.CrewMemberId)?.FullName ?? string.Empty,
                CertificationName = c.CertificationName,
                CertificationCode = c.CertificationCode,
                IssuingAuthority = c.IssuingAuthority,
                IssueDate = c.IssueDate,
                ExpiryDate = c.ExpiryDate,
            })
            .OrderBy(c => c.ExpiryDate)
            .ToList();
    }

    public async Task<CertificationRow?> GetCertificationRowAsync(int crewCertificationId, CancellationToken cancellationToken = default)
    {
        var row = await _certifications.GetAsync(crewCertificationId, cancellationToken);
        if (row is null)
        {
            return null;
        }

        var crew = await _crew.GetAsync(row.CrewMemberId, cancellationToken);
        return new CertificationRow
        {
            CrewCertificationId = row.CrewCertificationId,
            CrewMemberId = row.CrewMemberId,
            CrewName = crew?.FullName ?? string.Empty,
            CertificationName = row.CertificationName,
            CertificationCode = row.CertificationCode,
            IssuingAuthority = row.IssuingAuthority,
            IssueDate = row.IssueDate,
            ExpiryDate = row.ExpiryDate,
        };
    }

    public async Task<CrewCertification> SaveCertificationAsync(CrewCertification certification, CancellationToken cancellationToken = default)
    {
        if (certification.CrewMemberId == 0 || await _crew.GetAsync(certification.CrewMemberId, cancellationToken) is null)
        {
            throw new InvalidOperationException("Crew member not found.");
        }

        if (string.IsNullOrWhiteSpace(certification.CertificationName))
        {
            throw new InvalidOperationException("Certification name is required.");
        }

        if (string.IsNullOrWhiteSpace(certification.CertificationCode))
        {
            throw new InvalidOperationException("Certification code is required.");
        }

        if (string.IsNullOrWhiteSpace(certification.IssuingAuthority))
        {
            throw new InvalidOperationException("Issuing authority is required.");
        }

        if (certification.ExpiryDate <= certification.IssueDate)
        {
            throw new InvalidOperationException("Certification expiry date must be later than the issue date.");
        }

        if (await _certifications.AnyAsync(c => c.CertificationCode == certification.CertificationCode && c.CrewCertificationId != certification.CrewCertificationId, cancellationToken))
        {
            throw new InvalidOperationException("Certification code must be unique.");
        }

        if (certification.CrewCertificationId == 0)
        {
            await _certifications.AddAsync(certification, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return certification;
        }

        var existing = await _certifications.GetAsync(certification.CrewCertificationId, cancellationToken);
        if (existing is null)
        {
            throw new InvalidOperationException("Certification not found.");
        }

        existing.CertificationName = certification.CertificationName;
        existing.CertificationCode = certification.CertificationCode;
        existing.IssuingAuthority = certification.IssuingAuthority;
        existing.IssueDate = certification.IssueDate;
        existing.ExpiryDate = certification.ExpiryDate;
        _certifications.Update(existing);
        await _db.SaveChangesAsync(cancellationToken);
        return existing;
    }

    public async Task ReleaseAssignmentAsync(int voyageAssignmentId, CancellationToken cancellationToken = default)
    {
        var assignment = await _assignments.GetAsync(voyageAssignmentId, cancellationToken);
        if (assignment is null)
        {
            throw new InvalidOperationException("Assignment not found.");
        }

        _assignments.Remove(assignment);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
