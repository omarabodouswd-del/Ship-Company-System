using System.Data;
using Microsoft.EntityFrameworkCore;
using ShipCompany.Application.Contracts;
using ShipCompany.Application.Models;
using ShipCompany.Domain.Entities;
using ShipCompany.Infrastructure.Data;

namespace ShipCompany.Infrastructure.Services;

public sealed class CrewManagerService(ShipCompanyDbContext db) : ICrewManagerService
{
    public async Task<CrewManagerWorkspace> GetWorkspaceAsync(int managerId)
    {
        var crewIds = db.CrewMembers.Where(x => x.RegisteredByManagerID == managerId).Select(x => x.CrewID);
        var members = await db.CrewMembers.AsNoTracking().Where(x => x.RegisteredByManagerID == managerId)
            .Include(x => x.Certifications)
            .Include(x => x.VoyageAssignments).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
            .Include(x => x.VoyageAssignments).ThenInclude(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
            .OrderBy(x => x.FullName).ToListAsync();
        var assignments = await db.CrewAssignments.AsNoTracking().Where(x => crewIds.Contains(x.CrewID))
            .Include(x => x.CrewMember)
            .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
            .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.DestinationPort)
            .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
            .OrderBy(x => x.Voyage.DepartureDate).ToListAsync();
        var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var monthEnd = monthStart.AddMonths(1);
        var activeCrew = members.Where(x => x.Status == "Active").ToList();
        return new CrewManagerWorkspace
        {
            CrewMembers = members,
            Certifications = await db.Certifications.AsNoTracking().Where(x => crewIds.Contains(x.CrewID)).Include(x => x.CrewMember).OrderBy(x => x.ExpiryDate).ToListAsync(),
            Assignments = assignments,
            Voyages = await db.Voyages.AsNoTracking().Include(x => x.Route).ThenInclude(x => x.OriginPort).Include(x => x.Route).ThenInclude(x => x.DestinationPort)
                .Include(x => x.Vessel)
                .Where(x => (x.Status == "Scheduled" || x.Status == "Boarding") && x.DepartureDate > DateTime.UtcNow).OrderBy(x => x.DepartureDate).ToListAsync(),
            MonthlyPayroll = activeCrew.Sum(x => x.Salary),
            HoursThisMonth = assignments.Where(x => x.Voyage.DepartureDate >= monthStart && x.Voyage.DepartureDate < monthEnd).Sum(x => x.HoursWorked)
        };
    }

    public async Task<OperationResult> SaveCrewMemberAsync(int managerId, CrewMemberForm form)
    {
        try
        {
            if (form.Status is not "Active" and not "OnLeave" and not "Retired") return Invalid("Choose a supported crew status.");
            if (form.HireDate == default) return Invalid("A hire date is required.");
            if (form.HireDate.Date > DateTime.UtcNow.Date) return Invalid("Hire date cannot be in the future.");
            var item = form.CrewID.HasValue
                ? await db.CrewMembers.SingleOrDefaultAsync(x => x.CrewID == form.CrewID.Value && x.RegisteredByManagerID == managerId)
                : null;
            if (form.CrewID.HasValue && item is null) return Missing("Crew member");
            item ??= new CrewMember { RegisteredByManagerID = managerId, RegisteredOn = DateTime.UtcNow };
            item.FullName = form.FullName.Trim();
            item.Rank = form.Rank.Trim();
            item.Phone = form.Phone.Trim();
            item.Salary = form.Salary;
            item.HireDate = form.HireDate.Date;
            item.Status = form.Status;
            if (!form.CrewID.HasValue) db.CrewMembers.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Crew member was not saved");
            if (persistError1 is not null) return persistError1;
            var saved = await db.CrewMembers.AsNoTracking().SingleAsync(x => x.CrewID == item.CrewID && x.RegisteredByManagerID == managerId);
            return OperationResult.Succeeded("Crew member saved", saved.FullName, new Dictionary<string, string>
            {
                ["Crew member"] = saved.FullName,
                ["Rank"] = saved.Rank,
                ["Status"] = saved.Status,
                ["Monthly salary"] = saved.Salary.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Crew member was not saved");
        }
    }

    public async Task<OperationResult> DeleteCrewMemberAsync(int managerId, int crewId)
    {
        try
        {
            var item = await db.CrewMembers.SingleOrDefaultAsync(x => x.CrewID == crewId && x.RegisteredByManagerID == managerId);
            if (item is null) return Missing("Crew member");
            db.CrewMembers.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Crew member was not removed");
            if (persistError1 is not null) return persistError1;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.CrewMembers.AsNoTracking(), x => x.CrewID == crewId && x.RegisteredByManagerID == managerId, "Crew member was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return OperationResult.Succeeded("Crew member removed", "The crew member was removed from SQL Server.", new Dictionary<string, string> { ["Removed"] = item.FullName });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Crew member was not removed");
        }
    }

    public async Task<OperationResult> SaveCertificationAsync(int managerId, CertificationForm form)
    {
        try
        {
            if (form.IssueDate == default || form.ExpiryDate == default) return Invalid("Certification issue and expiry dates are required.");
            if (form.ExpiryDate.Date < form.IssueDate.Date) return Invalid("Expiry date must be on or after the issue date.");
            if (!await db.CrewMembers.AnyAsync(x => x.CrewID == form.CrewID && x.RegisteredByManagerID == managerId)) return Missing("Crew member");
            var item = form.CertificationID.HasValue
                ? await db.Certifications.SingleOrDefaultAsync(x => x.CertificationID == form.CertificationID.Value && x.CrewMember.RegisteredByManagerID == managerId)
                : null;
            if (form.CertificationID.HasValue && item is null) return Missing("Certification");
            item ??= new Certification();
            item.CrewID = form.CrewID;
            item.CertificationName = form.CertificationName.Trim();
            item.IssueDate = form.IssueDate.Date;
            item.ExpiryDate = form.ExpiryDate.Date;
            if (!form.CertificationID.HasValue) db.Certifications.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Certification was not saved");
            if (persistError1 is not null) return persistError1;
            var saved = await db.Certifications.AsNoTracking().Include(x => x.CrewMember)
                .SingleAsync(x => x.CertificationID == item.CertificationID && x.CrewMember.RegisteredByManagerID == managerId);
            return OperationResult.Succeeded("Crew certification saved", saved.CertificationName, new Dictionary<string, string>
            {
                ["Crew member"] = saved.CrewMember.FullName,
                ["Certification"] = saved.CertificationName,
                ["Expiry"] = saved.ExpiryDate.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Certification was not saved");
        }
    }

    public async Task<OperationResult> DeleteCertificationAsync(int managerId, int certificationId)
    {
        try
        {
            var item = await db.Certifications.Include(x => x.CrewMember).SingleOrDefaultAsync(x => x.CertificationID == certificationId && x.CrewMember.RegisteredByManagerID == managerId);
            if (item is null) return Missing("Certification");
            var summary = new Dictionary<string, string> { ["Crew member"] = item.CrewMember.FullName, ["Certification"] = item.CertificationName };
            db.Certifications.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Certification was not removed");
            if (persistError1 is not null) return persistError1;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.Certifications.AsNoTracking(), x => x.CertificationID == certificationId && x.CrewMember.RegisteredByManagerID == managerId, "Certification was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return OperationResult.Succeeded("Crew certification removed", "The certification record was removed from SQL Server.", summary);
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Certification was not removed");
        }
    }

    public async Task<OperationResult> SaveAssignmentAsync(int managerId, CrewAssignmentForm form)
    {
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var member = await db.CrewMembers.Include(x => x.Certifications).SingleOrDefaultAsync(x => x.CrewID == form.CrewID && x.RegisteredByManagerID == managerId);
            if (member is null) return Missing("Crew member");
            if (member.Status != "Active") return OperationResult.Failed("Conflict", "Crew member was not assigned", "Only active crew members can be assigned to voyages.");
            var voyage = await db.Voyages.Include(x => x.Route).ThenInclude(x => x.OriginPort).Include(x => x.Route).ThenInclude(x => x.DestinationPort)
                .SingleOrDefaultAsync(x => x.VoyageID == form.VoyageID);
            if (voyage is null) return Missing("Voyage");
            if (form.AssignedOn == default) return Invalid("An assignment date is required.");
            if (voyage.Status == "Cancelled" || form.AssignedOn > voyage.DepartureDate) return Invalid("The assignment date must be on or before the voyage departure.");
            if (!member.Certifications.Any(x => x.IssueDate <= voyage.DepartureDate && x.ExpiryDate >= voyage.DepartureDate))
            {
                return OperationResult.Failed("Conflict", "Crew member was not assigned", "At least one certification must be valid on the voyage departure date.");
            }
            var overlap = await db.CrewAssignments.AnyAsync(x => x.CrewID == form.CrewID && x.VoyageID != form.VoyageID && x.Voyage.Status != "Cancelled"
                && x.Voyage.DepartureDate < voyage.ArrivalDate && x.Voyage.ArrivalDate > voyage.DepartureDate);
            if (overlap) return OperationResult.Failed("Conflict", "Crew member was not assigned", "This crew member already has an overlapping voyage assignment.");
            var item = await db.CrewAssignments.SingleOrDefaultAsync(x => x.CrewID == form.CrewID && x.VoyageID == form.VoyageID);
            var isNew = item is null;
            item ??= new CrewAssignment { CrewID = form.CrewID, VoyageID = form.VoyageID };
            item.Role = form.Role.Trim();
            item.AssignedOn = form.AssignedOn;
            item.HoursWorked = form.HoursWorked;
            if (isNew) db.CrewAssignments.Add(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Crew assignment was not saved");
            if (persistError1 is not null) return persistError1;
            var commitError = await DatabaseErrorTranslator.TryCommitAsync(transaction, "Crew assignment was not saved");
            if (commitError is not null) return commitError;
            var saved = await db.CrewAssignments.AsNoTracking().Include(x => x.CrewMember).Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleAsync(x => x.CrewID == form.CrewID && x.VoyageID == form.VoyageID && x.CrewMember.RegisteredByManagerID == managerId);
            return OperationResult.Succeeded("Voyage assignment saved", saved.CrewMember.FullName, new Dictionary<string, string>
            {
                ["Crew member"] = saved.CrewMember.FullName,
                ["Voyage route"] = saved.Voyage.Route.OriginPort.Name,
                ["Vessel"] = $"{saved.Voyage.Vessel.Name} · {saved.Voyage.Vessel.IMONumber}",
                ["Operator"] = saved.Voyage.Vessel.OperatorCompany,
                ["Role"] = saved.Role,
                ["Hours"] = saved.HoursWorked.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Crew assignment was not saved");
        }
    }

    public async Task<OperationResult> RecordWorkHoursAsync(int managerId, WorkHourForm form)
    {
        try
        {
            var item = await db.CrewAssignments.Include(x => x.CrewMember).Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .SingleOrDefaultAsync(x => x.CrewID == form.CrewID && x.VoyageID == form.VoyageID && x.CrewMember.RegisteredByManagerID == managerId);
            if (item is null) return Missing("Voyage assignment");
            item.HoursWorked = form.HoursWorked;
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Work hours were not saved");
            if (persistError1 is not null) return persistError1;
            var saved = await db.CrewAssignments.AsNoTracking().Include(x => x.CrewMember)
                .Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleAsync(x => x.CrewID == form.CrewID && x.VoyageID == form.VoyageID && x.CrewMember.RegisteredByManagerID == managerId);
            return OperationResult.Succeeded("Work hours saved", "Hours worked were updated on the crew assignment in SQL Server.", new Dictionary<string, string>
            {
                ["Crew member"] = saved.CrewMember.FullName,
                ["Route"] = saved.Voyage.Route.OriginPort.Name,
                ["Vessel"] = $"{saved.Voyage.Vessel.Name} · {saved.Voyage.Vessel.IMONumber}",
                ["Operator"] = saved.Voyage.Vessel.OperatorCompany,
                ["Hours"] = saved.HoursWorked.ToString("N2", System.Globalization.CultureInfo.InvariantCulture)
            });
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Work hours were not saved");
        }
    }

    public async Task<OperationResult> DeleteAssignmentAsync(int managerId, int crewId, int voyageId)
    {
        try
        {
            var item = await db.CrewAssignments.Include(x => x.CrewMember).Include(x => x.Voyage).ThenInclude(x => x.Route).ThenInclude(x => x.OriginPort)
                .Include(x => x.Voyage).ThenInclude(x => x.Vessel)
                .SingleOrDefaultAsync(x => x.CrewID == crewId && x.VoyageID == voyageId && x.CrewMember.RegisteredByManagerID == managerId);
            if (item is null) return Missing("Voyage assignment");
            var summary = new Dictionary<string, string>
            {
                ["Crew member"] = item.CrewMember.FullName,
                ["Route"] = item.Voyage.Route.OriginPort.Name,
                ["Vessel"] = $"{item.Voyage.Vessel.Name} · {item.Voyage.Vessel.IMONumber}",
                ["Operator"] = item.Voyage.Vessel.OperatorCompany
            };
            db.CrewAssignments.Remove(item);
            var persistError1 = await DatabaseErrorTranslator.TrySaveChangesAsync(db, "Crew assignment was not removed");
            if (persistError1 is not null) return persistError1;
            var deleteVerification = await DatabaseErrorTranslator.VerifyDeletedAsync(db.CrewAssignments.AsNoTracking(), x => x.CrewID == crewId && x.VoyageID == voyageId && x.CrewMember.RegisteredByManagerID == managerId, "Crew assignment was not removed");
            if (deleteVerification is not null) return deleteVerification;
            return OperationResult.Succeeded("Voyage assignment removed", "The crew assignment was removed from SQL Server.", summary);
        }
        catch (Exception exception) when (DatabaseErrorTranslator.IsDatabaseException(exception))
        {
            return DatabaseErrorTranslator.ToOperationResult(exception, "Crew assignment was not removed");
        }
    }

    private static OperationResult Missing(string entity) => OperationResult.Failed("Failure", $"{entity} was not found", "Reload the workspace and try again.");
    private static OperationResult Invalid(string message) => OperationResult.Failed("Validation", "The change was not saved", message);
}
