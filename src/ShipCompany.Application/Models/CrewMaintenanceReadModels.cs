namespace ShipCompany.Application.Models;

public sealed class CrewListRow
{
    public int CrewMemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public int ActiveAssignments { get; set; }
}

public sealed class CrewDetailRow
{
    public int CrewMemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public string? PhoneNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<CertificationRow> Certifications { get; set; } = new();
    public List<CrewAssignmentRow> Assignments { get; set; } = new();
}

public sealed class CertificationRow
{
    public int CrewCertificationId { get; set; }
    public int CrewMemberId { get; set; }
    public string CrewName { get; set; } = string.Empty;
    public string CertificationName { get; set; } = string.Empty;
    public string CertificationCode { get; set; } = string.Empty;
    public string IssuingAuthority { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
}

public sealed class CrewAssignmentRow
{
    public int VoyageAssignmentId { get; set; }
    public int VoyageId { get; set; }
    public string VoyageCode { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime AssignmentStart { get; set; }
    public DateTime AssignmentEnd { get; set; }
}

public sealed class MaintenanceListRow
{
    public int MaintenanceId { get; set; }
    public int VesselId { get; set; }
    public string VesselName { get; set; } = string.Empty;
    public string MaintenanceType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Cost { get; set; }
    public string Status { get; set; } = string.Empty;
}

public sealed class IncidentListRow
{
    public int IncidentId { get; set; }
    public string IncidentCode { get; set; } = string.Empty;
    public int VesselId { get; set; }
    public string VesselName { get; set; } = string.Empty;
    public int? VoyageId { get; set; }
    public string? VoyageCode { get; set; }
    public DateTime IncidentDate { get; set; }
    public string IncidentType { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
}

public sealed class VesselCertificateRow
{
    public int VesselCertificateId { get; set; }
    public int VesselId { get; set; }
    public string VesselName { get; set; } = string.Empty;
    public string CertificateName { get; set; } = string.Empty;
    public string CertificateCode { get; set; } = string.Empty;
    public string IssuingAuthority { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
}
