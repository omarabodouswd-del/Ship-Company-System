using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Models;
using ShipCompany.Application.Services;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Persistence;

namespace ShipCompany.Infrastructure.Services;

public sealed class CrewService : ICrewService
{
    private static readonly string[] CrewStatuses = { "Active", "On Leave", "Suspended", "Retired" };
    private readonly ShipCompanyDbContext _db;

    public CrewService(ShipCompanyDbContext db)
    {
        _db = db;
    }

    public async Task<List<CrewListRow>> ListCrewAsync(CancellationToken cancellationToken = default)
    {
        return await _db.CrewMembers.AsNoTracking()
            .Join(_db.CrewManagers, c => c.RegisteredByManagerID, m => m.UserId, (c, m) => new { c, m })
            .Join(_db.Users, x => x.m.UserId, u => u.UserId, (x, u) => new { x.c, u })
            .Select(x => new CrewListRow
            {
                CrewMemberId = x.c.CrewMemberId,
                FullName = x.c.FullName,
                Position = x.c.Position,
                Salary = x.c.Salary,
                HireDate = x.c.HireDate,
                Status = x.c.Status,
                RegisteredByManagerName = x.u.FullName,
                ActiveAssignments = _db.CrewAssignments.Count(a => a.CrewMemberId == x.c.CrewMemberId)
            })
            .OrderBy(x => x.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<CrewDetailRow?> GetCrewDetailAsync(int crewMemberId, CancellationToken cancellationToken = default)
    {
        var row = await _db.CrewMembers.AsNoTracking()
            .Where(c => c.CrewMemberId == crewMemberId)
            .Select(c => new CrewDetailRow
            {
                CrewMemberId = c.CrewMemberId,
                FullName = c.FullName,
                Position = c.Position,
                Salary = c.Salary,
                HireDate = c.HireDate,
                PhoneNumber = c.PhoneNumber,
                Status = c.Status,
                RegisteredByManagerID = c.RegisteredByManagerID
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (row is null)
        {
            return null;
        }

        row.Certifications = await ListCertificationsAsync(crewMemberId, cancellationToken);
        row.Assignments = await _db.CrewAssignments.AsNoTracking()
            .Where(a => a.CrewMemberId == crewMemberId)
            .Join(_db.Voyages, a => a.VoyageId, v => v.VoyageId, (a, v) => new { a, v })
            .Select(x => new CrewAssignmentRow
            {
                CrewMemberId = x.a.CrewMemberId,
                CrewName = row.FullName,
                VoyageId = x.a.VoyageId,
                VoyageLabel = "Voyage " + x.a.VoyageId,
                Role = x.a.Role,
                AssignedOn = x.a.AssignedOn,
                HoursWorked = x.a.HoursWorked
            })
            .ToListAsync(cancellationToken);
        return row;
    }

    public async Task<CrewMember> SaveCrewAsync(CrewMember crewMember, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(crewMember.FullName))
        {
            throw new InvalidOperationException("Full name is required.");
        }

        if (string.IsNullOrWhiteSpace(crewMember.Position))
        {
            throw new InvalidOperationException("Rank is required.");
        }

        if (crewMember.Salary < 0)
        {
            throw new InvalidOperationException("Salary must be zero or more.");
        }

        if (!CrewStatuses.Contains(crewMember.Status))
        {
            throw new InvalidOperationException("Unknown crew status.");
        }

        if (!await _db.CrewManagers.AnyAsync(m => m.UserId == crewMember.RegisteredByManagerID, cancellationToken))
        {
            throw new InvalidOperationException("Crew manager not found.");
        }

        if (crewMember.CrewMemberId == 0)
        {
            crewMember.RegisteredOn = DateTime.UtcNow;
            _db.CrewMembers.Add(crewMember);
        }
        else
        {
            var existing = await _db.CrewMembers.FirstOrDefaultAsync(c => c.CrewMemberId == crewMember.CrewMemberId, cancellationToken)
                ?? throw new InvalidOperationException("Crew member not found.");
            existing.FullName = crewMember.FullName;
            existing.Position = crewMember.Position;
            existing.PhoneNumber = crewMember.PhoneNumber;
            existing.Salary = crewMember.Salary;
            existing.HireDate = crewMember.HireDate;
            existing.Status = crewMember.Status;
            existing.RegisteredByManagerID = crewMember.RegisteredByManagerID;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return crewMember;
    }

    public async Task<List<CertificationRow>> ListCertificationsAsync(int? crewMemberId, CancellationToken cancellationToken = default)
    {
        var query = _db.Certifications.AsNoTracking()
            .Join(_db.CrewMembers, c => c.CrewMemberId, m => m.CrewMemberId, (c, m) => new { c, m });
        if (crewMemberId is > 0)
        {
            query = query.Where(x => x.c.CrewMemberId == crewMemberId);
        }

        return await query
            .OrderBy(x => x.c.ExpiryDate)
            .Select(x => new CertificationRow
            {
                CertificationId = x.c.CertificationId,
                CrewMemberId = x.c.CrewMemberId,
                CrewName = x.m.FullName,
                CertificationName = x.c.CertificationName,
                IssueDate = x.c.IssueDate,
                ExpiryDate = x.c.ExpiryDate
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<CertificationRow?> GetCertificationRowAsync(int certificationId, CancellationToken cancellationToken = default)
    {
        var rows = await ListCertificationsAsync(null, cancellationToken);
        return rows.FirstOrDefault(c => c.CertificationId == certificationId);
    }

    public async Task<Certification> SaveCertificationAsync(Certification certification, CancellationToken cancellationToken = default)
    {
        if (!await _db.CrewMembers.AnyAsync(c => c.CrewMemberId == certification.CrewMemberId, cancellationToken))
        {
            throw new InvalidOperationException("Crew member not found.");
        }

        if (string.IsNullOrWhiteSpace(certification.CertificationName))
        {
            throw new InvalidOperationException("The certification name is required.");
        }

        if (certification.ExpiryDate.Date <= certification.IssueDate.Date)
        {
            throw new InvalidOperationException("The expiry date must be after the issue date.");
        }

        if (certification.CertificationId == 0)
        {
            _db.Certifications.Add(certification);
        }
        else
        {
            var existing = await _db.Certifications.FirstOrDefaultAsync(c => c.CertificationId == certification.CertificationId, cancellationToken)
                ?? throw new InvalidOperationException("Certification not found.");
            existing.CrewMemberId = certification.CrewMemberId;
            existing.CertificationName = certification.CertificationName;
            existing.IssueDate = certification.IssueDate;
            existing.ExpiryDate = certification.ExpiryDate;
        }

        await _db.SaveChangesAsync(cancellationToken);
        return certification;
    }

    public async Task AssignCrewAsync(int crewMemberId, int voyageId, string role, DateTime assignedOn, CancellationToken cancellationToken = default)
    {
        if (!await _db.CrewMembers.AnyAsync(c => c.CrewMemberId == crewMemberId, cancellationToken))
        {
            throw new InvalidOperationException("Crew member not found.");
        }

        var voyage = await _db.Voyages.FirstOrDefaultAsync(v => v.VoyageId == voyageId, cancellationToken)
            ?? throw new InvalidOperationException("Voyage not found.");

        if (string.IsNullOrWhiteSpace(role))
        {
            throw new InvalidOperationException("The assigned role is required.");
        }

        if (await _db.CrewAssignments.AnyAsync(a => a.CrewMemberId == crewMemberId && a.VoyageId == voyageId, cancellationToken))
        {
            throw new InvalidOperationException("That crew member is already assigned to this voyage.");
        }

        if (await _db.Certifications.AnyAsync(c => c.CrewMemberId == crewMemberId && c.ExpiryDate < voyage.DepartureDate, cancellationToken))
        {
            throw new InvalidOperationException("Crew member has expired certification before voyage departure.");
        }

        var overlapping = await _db.CrewAssignments.AsNoTracking()
            .Where(a => a.CrewMemberId == crewMemberId && a.VoyageId != voyageId)
            .Join(_db.Voyages, a => a.VoyageId, v => v.VoyageId, (a, v) => v)
            .AnyAsync(v => v.DepartureDate <= voyage.ArrivalDate && voyage.DepartureDate <= v.ArrivalDate, cancellationToken);
        if (overlapping)
        {
            throw new InvalidOperationException("Crew overlap: crew already assigned to overlapping voyage.");
        }

        _db.CrewAssignments.Add(new CrewAssignment
        {
            CrewMemberId = crewMemberId,
            VoyageId = voyageId,
            Role = role,
            AssignedOn = assignedOn.Date,
            HoursWorked = 0
        });
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ReleaseAssignmentAsync(int crewMemberId, int voyageId, CancellationToken cancellationToken = default)
    {
        var assignment = await _db.CrewAssignments.FirstOrDefaultAsync(a => a.CrewMemberId == crewMemberId && a.VoyageId == voyageId, cancellationToken)
            ?? throw new InvalidOperationException("Crew assignment not found.");
        _db.CrewAssignments.Remove(assignment);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
